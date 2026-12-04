using GrainStorageScada.Web.Models;
using GrainStorageScada.Web.Services;

namespace GrainStorageScada.Web.Notifications
{
    public class AlarmMonitor
    {
        private static readonly TimeSpan Cooldown =
            TimeSpan.FromMinutes(1);

        private readonly SchemeConfigService _scheme;
        private readonly NotificationService _notifications;

        private readonly Dictionary<string, AlarmState> _states = new();
        private readonly object _lock = new();

        public AlarmMonitor(
            SchemeConfigService scheme,
            NotificationService notifications)
        {
            _scheme = scheme;
            _notifications = notifications;
        }

        public async Task CheckAsync(SensorReading reading)
        {
            var thresholds = _scheme.GetThresholds();

            if (!thresholds.TryGetValue(reading.Topic, out int max))
            {
                return;
            }

            string sensorName = reading.Topic switch
            {
                "grainstorage/1/sensors/temperature" => "Температура зерна",
                "grainstorage/1/sensors/humidity" => "Вологість зерна",
                "grainstorage/1/sensors/level" => "Рівень зерна",
                _ => reading.Topic
            };

            string? message = null;

            lock (_lock)
            {
                AlarmState state = GetState(reading.Topic);

                bool exceeded = reading.Value > max;
                string time = DateTime.Now.ToString("HH:mm:ss");

                if (exceeded)
                {
                    state.Active = true;
                    DateTime now = DateTime.UtcNow;

                    if (!state.AlarmSent &&
                        now - state.LastAlarmSentUtc >= Cooldown)
                    {
                        state.AlarmSent = true;
                        state.LastAlarmSentUtc = now;

                        message = "АВАРІЯ " + time + "\n"
                            + sensorName + ": "
                            + reading.Value.ToString("F1")
                            + " " + reading.Unit
                            + " (поріг " + max + ")";
                    }
                }
                else if (state.Active)
                {
                    state.Active = false;

                    if (state.AlarmSent)
                    {
                        state.AlarmSent = false;

                        message = "НОРМА " + time + "\n"
                            + sensorName + ": "
                            + reading.Value.ToString("F1")
                            + " " + reading.Unit
                            + " (поріг " + max + ")";
                    }
                }
            }

            if (message != null)
            {
                await _notifications.SendAsync(message);
            }
        }

        private AlarmState GetState(string topic)
        {
            if (!_states.ContainsKey(topic))
            {
                _states[topic] = new AlarmState();
            }

            return _states[topic];
        }

        private class AlarmState
        {
            public bool Active { get; set; }
            public bool AlarmSent { get; set; }

            public DateTime LastAlarmSentUtc { get; set; }
                = DateTime.MinValue;
        }
    }
}
