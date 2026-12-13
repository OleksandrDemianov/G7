namespace LaboratoryWork5.Components.Models
{
    public class ActuatorState
    {
        public string Topic { get; set; } = "";

        public bool IsOn { get; set; }

        public bool? AutoMode { get; set; }

        public string Reason { get; set; } = "";

        public DateTimeOffset ChangedAtUtc { get; set; }
    }
}
