using System;
using System.IO.Ports;
using System.Text;
using System.Buffers.Binary;

namespace LR3_OWEN_Slave
{
    internal class Program
    {
        const byte Address = 16;

        const ushort HashPV = 0xB8DF;
        const ushort HashSP = 0x9107;
        const ushort HashREAD = 0x8784;
        const ushort HashINT = 0x932D;

        static float PV = 25.5f;
        static float SP = 0.0f;
        static float READ = 452.6347f;
        static ushort INT = 150;

        static void Main(string[] args)
        {
            Console.Title = "LR3 - OWEN Slave";

            using SerialPort port = new SerialPort(
                "COM4", 9600, Parity.None, 8, StopBits.One);

            port.Encoding = Encoding.ASCII;
            port.Handshake = Handshake.None;
            port.ReadTimeout = 100;
            port.WriteTimeout = 1000;

            try
            {
                port.Open();

                Console.WriteLine("OWEN SLAVE | COM4 | 9600 | 8-N-1");
                Console.WriteLine($"Device address: {Address}");
                Console.WriteLine("COM4 opened successfully");
                Console.WriteLine();
                Console.WriteLine($"PV = {PV}");
                Console.WriteLine($"SP = {SP}");
                Console.WriteLine($"rEAd = {READ}");
                Console.WriteLine($"in-t = {INT}");
                Console.WriteLine();
                Console.WriteLine("R - Change rEAd value");
                Console.WriteLine("ESC - Exit");
                Console.WriteLine("Waiting for requests...");
                Console.WriteLine();

                StringBuilder frame = new StringBuilder();
                bool receiving = false;

                while (true)
                {
                    if (Console.KeyAvailable)
                    {
                        var key = Console.ReadKey(true).Key;

                        if (key == ConsoleKey.Escape)
                            break;

                        if (key == ConsoleKey.R)
                        {
                            READ = READ == 452.6347f
                                ? 123.45f
                                : 452.6347f;

                            Console.WriteLine($"New rEAd = {READ}");
                        }
                    }

                    try
                    {
                        int ch = port.ReadByte();

                        if (ch == '#')
                        {
                            frame.Clear();
                            receiving = true;
                        }
                        else if (ch == 13 && receiving)
                        {
                            receiving = false;
                            ProcessFrame(port, frame.ToString());
                            frame.Clear();
                        }
                        else if (receiving)
                        {
                            frame.Append((char)ch);

                            if (frame.Length > 42)
                            {
                                receiving = false;
                                frame.Clear();
                            }
                        }
                    }
                    catch (TimeoutException)
                    {
                        // Waiting for the next request.
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR: " + ex.Message);
                Console.ReadKey();
            }
        }

        static void ProcessFrame(SerialPort port, string frame)
        {
            byte[]? request = Decode(frame);

            if (request == null || request.Length < 6)
            {
                Console.WriteLine("Invalid frame");
                return;
            }

            Console.WriteLine(
                $"{DateTime.Now:HH:mm:ss} RX ASCII: #{frame}\\r");

            Console.WriteLine(
                "RX HEX: " + BitConverter.ToString(request));

            int length = request[1] & 0x0F;

            if (request.Length != length + 6)
            {
                Console.WriteLine("Invalid frame length");
                return;
            }

            ushort receivedCRC =
                BinaryPrimitives.ReadUInt16BigEndian(
                    request.AsSpan(request.Length - 2));

            ushort calculatedCRC =
                CalculateCRC(request.AsSpan(0, request.Length - 2));

            if (receivedCRC != calculatedCRC)
            {
                Console.WriteLine("CRC ERROR");
                return;
            }

            Console.WriteLine($"CRC OK: {receivedCRC:X4}");

            if (request[0] != Address)
                return;

            bool read = (request[1] & 0x10) != 0;

            ushort hash =
                BinaryPrimitives.ReadUInt16BigEndian(
                    request.AsSpan(2, 2));

            byte[] responseData;

            if (read)
            {
                switch (hash)
                {
                    case HashPV:
                        responseData = FloatToBytes(PV);
                        Console.WriteLine($"Read PV = {PV}");
                        break;

                    case HashSP:
                        responseData = FloatToBytes(SP);
                        Console.WriteLine($"Read SP = {SP}");
                        break;

                    case HashREAD:
                        responseData = FloatToBytes(READ);
                        Console.WriteLine($"Read rEAd = {READ}");
                        break;

                    case HashINT:
                        responseData = new byte[2];

                        BinaryPrimitives.WriteUInt16BigEndian(
                            responseData, INT);

                        Console.WriteLine($"Read in-t = {INT}");
                        break;

                    default:
                        Console.WriteLine(
                            $"Unknown parameter: {hash:X4}");
                        return;
                }
            }
            else if (hash == HashSP &&
                     (length == 4 || length == 3))
            {
                byte[] data = new byte[4];

                Array.Copy(request, 4, data, 0, length);

                int bits =
                    BinaryPrimitives.ReadInt32BigEndian(data);

                SP = BitConverter.Int32BitsToSingle(bits);

                Console.WriteLine($"Write SP = {SP}");

                responseData = request.AsSpan(4, length).ToArray();
            }
            else
            {
                Console.WriteLine("Unsupported write request");
                return;
            }

            SendResponse(port, hash, responseData);
        }

        static void SendResponse(
            SerialPort port, ushort hash, byte[] data)
        {
            byte[] response = new byte[6 + data.Length];

            response[0] = Address;
            response[1] = (byte)data.Length;

            BinaryPrimitives.WriteUInt16BigEndian(
                response.AsSpan(2, 2), hash);

            data.CopyTo(response, 4);

            ushort crc = CalculateCRC(
                response.AsSpan(0, response.Length - 2));

            BinaryPrimitives.WriteUInt16BigEndian(
                response.AsSpan(response.Length - 2), crc);

            string ascii = Encode(response);

            port.Write(ascii);

            Console.WriteLine(
                "TX HEX: " + BitConverter.ToString(response));

            Console.WriteLine(
                "TX ASCII: " + ascii.TrimEnd('\r') + "\\r");

            Console.WriteLine($"TX CRC: {crc:X4}");
            Console.WriteLine();
        }

        static byte[] FloatToBytes(float value)
        {
            byte[] data = new byte[4];

            BinaryPrimitives.WriteInt32BigEndian(
                data, BitConverter.SingleToInt32Bits(value));

            return data;
        }

        static ushort CalculateCRC(ReadOnlySpan<byte> data)
        {
            ushort crc = 0;

            foreach (byte b in data)
            {
                crc ^= (ushort)(b << 8);

                for (int i = 0; i < 8; i++)
                {
                    if ((crc & 0x8000) != 0)
                        crc = (ushort)((crc << 1) ^ 0x8F57);
                    else
                        crc = (ushort)(crc << 1);
                }
            }

            return crc;
        }

        static string Encode(byte[] data)
        {
            StringBuilder result = new StringBuilder("#");

            foreach (byte b in data)
            {
                result.Append((char)('G' + (b >> 4)));
                result.Append((char)('G' + (b & 0x0F)));
            }

            result.Append('\r');

            return result.ToString();
        }

        static byte[]? Decode(string frame)
        {
            if (frame.Length % 2 != 0)
                return null;

            byte[] data = new byte[frame.Length / 2];

            for (int i = 0; i < data.Length; i++)
            {
                int high = frame[i * 2] - 'G';
                int low = frame[i * 2 + 1] - 'G';

                if (high < 0 || high > 15 ||
                    low < 0 || low > 15)
                    return null;

                data[i] = (byte)((high << 4) | low);
            }

            return data;
        }
    }
}