
using LaboratoryWork5.Components.Systems;

namespace LaboratoryWork5.Components.Equipment
{
    public class AerationFan : IActuator
    {
        public bool IsOn { get; private set; }

        public void TurnOn()
        {
            IsOn = true;
        }

        public void TurnOff()
        {
            IsOn = false;
        }

        public string GetState()
        {
            return IsOn ? "Увімкнено" : "Вимкнено";
        }
    }
}
