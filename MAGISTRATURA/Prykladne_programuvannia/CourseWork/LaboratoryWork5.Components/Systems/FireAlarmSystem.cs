using System;

namespace LaboratoryWork5.Components.Systems
{
    public class FireAlarmSystem
    {
        // Номер зони пожежної тривоги (0 — норма)
        public int ActiveFireZone { get; private set; }

        // Стан пожежних сповіщувачів
        public bool Detector1Active => ActiveFireZone == 1;
        public bool Detector2Active => ActiveFireZone == 2;
        public bool Detector3Active => ActiveFireZone == 3;

        // Загальний стан пожежної сигналізації
        public bool IsAlarmActive => ActiveFireZone != 0;

        // Імітація виникнення пожежі у випадковій зоні
        public void ActivateAlarm()
        {
            if (IsAlarmActive)
            {
                return;
            }

            ActiveFireZone = Random.Shared.Next(1, 4);
        }

        // Скидання пожежної тривоги
        public void ResetAlarm()
        {
            ActiveFireZone = 0;
        }

        // Отримання поточного стану
        public string GetState()
        {
            return IsAlarmActive
                ? "Пожежна тривога"
                : "Нормальний стан";
        }
    }
}