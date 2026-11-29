namespace LaboratoryWork5.Components.Systems
{
    public interface IActuator
    {
        bool IsOn { get; }

        void TurnOn();

        void TurnOff();
    }
}
