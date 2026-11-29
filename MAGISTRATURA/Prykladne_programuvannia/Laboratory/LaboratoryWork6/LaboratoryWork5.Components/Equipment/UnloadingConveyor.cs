using System;
using System.Collections.Generic;
using System.Text;
using LaboratoryWork5.Components.Systems;

namespace LaboratoryWork5.Components.Equipment
{
    public class UnloadingConveyor : IActuator
    {
        public bool IsRunning { get; private set; }

        public bool IsOn => IsRunning;

        public void TurnOn()
        {
            Start();
        }

        public void TurnOff()
        {
            Stop();
        }

        public void Start()
        {
            IsRunning = true;
        }

        public void Stop()
        {
            IsRunning = false;
        }

        public string GetState()
        {
            return IsRunning ? "Працює" : "Зупинено";
        }
    }
}

