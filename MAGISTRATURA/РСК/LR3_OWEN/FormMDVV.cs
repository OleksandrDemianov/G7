using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace MDVV
{
    public partial class FormMDVV : Form
    {
        private const int deviceAddress = 16;
        private bool portOpened = false;

        private TextBox spInput;
        private TextBox logOutput;

        public FormMDVV()
        {
            InitializeComponent();
            CreateOwenInterface();
        }

        private void CreateOwenInterface()
        {
            Controls.Clear();

            Text = "LR3 - OWEN Test Console";
            ClientSize = new Size(580, 350);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            Label title = new Label();
            title.Text = "OWEN MASTER | COM3 | 9600 | 8-N-1";
            title.Font = new Font("Arial", 12, FontStyle.Bold);
            title.SetBounds(20, 15, 540, 30);
            Controls.Add(title);

            Label address = new Label();
            address.Text = "Device address: 16";
            address.SetBounds(20, 50, 250, 25);
            Controls.Add(address);

            AddButton("Read PV", 20, 85,
                buttonReadROE_Click);

            AddButton("Read rEAd", 20, 125,
                buttonReadREAD_Click);

            AddButton("Read in-t", 20, 165,
                buttonReadRCN_Click);

            Label spLabel = new Label();
            spLabel.Text = "SP value:";
            spLabel.SetBounds(220, 85, 100, 25);
            Controls.Add(spLabel);

            spInput = new TextBox();
            spInput.Text = "45.25";
            spInput.SetBounds(320, 85, 200, 30);
            Controls.Add(spInput);

            AddButton("Write SP", 320, 125,
                buttonWriteROE_Click);

            logOutput = new TextBox();
            logOutput.Multiline = true;
            logOutput.ReadOnly = true;
            logOutput.ScrollBars = ScrollBars.Vertical;
            logOutput.SetBounds(20, 210, 540, 120);
            Controls.Add(logOutput);
        }

        private void AddButton(
            string caption, int x, int y,
            EventHandler handler)
        {
            Button button = new Button();
            button.Text = caption;
            button.SetBounds(x, y, 180, 32);
            button.Click += handler;
            Controls.Add(button);
        }

        private void Log(string message)
        {
            logOutput.AppendText(
                DateTime.Now.ToString("HH:mm:ss")
                + " | " + message
                + Environment.NewLine);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                int result = NativeMethods.OpenPort(
                    2, 2, 0, 1, 0, 1);

                portOpened = result == 0;

                if (portOpened)
                    Log("COM3 opened successfully");
                else
                    Log("OpenPort error: " + result);
            }
            catch (Exception ex)
            {
                Log(ex.Message);
            }
        }

        private void Form1_FormClosed(
            object sender, FormClosedEventArgs e)
        {
            if (portOpened)
                NativeMethods.ClosePort();
        }

        private void ReadFloat(string parameter)
        {
            if (!portOpened)
            {
                Log("COM3 is not open");
                return;
            }

            float value = 0;
            int time = 0;

            int result = NativeMethods.ReadIEEE32(
                deviceAddress, 0, parameter,
                ref value, ref time, -1);

            if (result == 0)
                Log(parameter + " = " + value);
            else
                Log("Read " + parameter
                    + " error: " + result);
        }

        private void buttonReadROE_Click(
            object sender, EventArgs e)
        {
            ReadFloat("PV");
        }

        private void buttonReadREAD_Click(
            object sender, EventArgs e)
        {
            ReadFloat("rEAd");
        }

        private void buttonReadRCN_Click(
            object sender, EventArgs e)
        {
            if (!portOpened)
            {
                Log("COM3 is not open");
                return;
            }

            uint value = 0;

            int result = NativeMethods.ReadUInt(
                deviceAddress, 0, "in-t",
                ref value, -1);

            if (result == 0)
                Log("in-t = " + value);
            else
                Log("Read in-t error: " + result);
        }

        private void buttonWriteROE_Click(
            object sender, EventArgs e)
        {
            if (!portOpened)
            {
                Log("COM3 is not open");
                return;
            }

            float value;

            if (!float.TryParse(
                spInput.Text.Replace(',', '.'),
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out value))
            {
                Log("Invalid SP value");
                return;
            }

            int result = NativeMethods.WriteIEEE32(
                deviceAddress, 0, "SP", value, -1);

            if (result == 0)
                Log("SP written: " + value);
            else
                Log("Write SP error: " + result);
        }
    }

    partial class NativeMethods
    {
        [DllImport("owen_io.dll",
            CallingConvention = CallingConvention.StdCall)]
        public static extern int OpenPort(
            int n, int speed, int part,
            int bits, int stop, int vid);

        [DllImport("owen_io.dll",
            CallingConvention = CallingConvention.StdCall)]
        public static extern int ClosePort();

        [DllImport("owen_io.dll",
            CallingConvention = CallingConvention.StdCall,
            CharSet = CharSet.Ansi)]
        public static extern int ReadIEEE32(
            int adr, int adr_type, string command,
            ref float value, ref int time, int index);

        [DllImport("owen_io.dll",
            CallingConvention = CallingConvention.StdCall,
            CharSet = CharSet.Ansi)]
        public static extern int ReadUInt(
            int adr, int adr_type, string command,
            ref uint value, int index);

        [DllImport("owen_io.dll",
            CallingConvention = CallingConvention.StdCall,
            CharSet = CharSet.Ansi)]
        public static extern int WriteIEEE32(
            int adr, int adr_type, string command,
            float value, int index);
    }
}