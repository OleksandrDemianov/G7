using LaboratoryWork5.Components.Sensors;
using LaboratoryWork5.Components.Equipment;
using LaboratoryWork5.Components.Systems;

namespace LaboratoryWork5.Components
{
    public class GrainStorageControlSystem
    {
        public GrainTemperatureSensor TemperatureSensor { get; }
        public GrainHumiditySensor HumiditySensor { get; }
        public GrainLevelSensor LevelSensor { get; }
        
        // Датчик рівня зерна у приймальному бункері
        public GrainLevelSensor IntakeLevelSensor { get; }

        // Рівень заповнення пилозбірника
        public double DustCollectorLevel { get; private set; } = 0.0;

        // Дискретний сигнал заповнення пилозбірника
        public bool IsDustCollectorFull => DustCollectorLevel >= 100.0;

        public AerationFan AerationFan { get; }
        public LoadingConveyor LoadingConveyor { get; }
        public LoadingConveyor Conveyor1 { get; }
        public UnloadingConveyor UnloadingConveyor { get; }
        public UnloadingConveyor Conveyor2 { get; }
        public BucketElevator BucketElevator { get; }

        public LoadingGate LoadingGate { get; }
        public LoadingGate DoserGate { get; }
        public UnloadingGate UnloadingGate { get; }

        public AspirationSystem AspirationSystem { get; }
        public VentilationSystem VentilationSystem { get; }
        public LightingSystem LightingSystem { get; }

        public PowerSystem PowerSystem { get; }
        public FireAlarmSystem FireAlarmSystem { get; }

        // Режими керування обладнанням
        public bool AerationAutoMode { get; private set; } = true;
        public bool UnloadingAutoMode { get; private set; } = true;
        public bool UnloadingGateAutoMode { get; private set; } = true;
        public bool LoadingGateAutoMode { get; private set; } = true;
        public bool AspirationAutoMode { get; private set; } = true;
        public bool Conveyor2AutoMode { get; private set; } = true;
        public bool NoriaAutoMode { get; private set; } = true;
        public bool LoadingConveyorAutoMode { get; private set; } = true;
        public bool DoserAutoMode { get; private set; } = true;
        public bool Conveyor1AutoMode { get; private set; } = true;

        // Команди ручного керування обладнанням
        private bool _manualAerationOn;
        private bool _manualUnloadingOn;
        private bool _manualUnloadingGateOpen;
        private bool _manualLoadingGateOpen;
        private bool _manualAspirationOn;
        private bool _manualConveyor2On;
        private bool _manualNoriaOn;
        private bool _manualLoadingConveyorOn;
        private bool _manualDoserOpen;
        private bool _manualConveyor1On;
        public GrainStorageControlSystem()
        {
            TemperatureSensor = new GrainTemperatureSensor();
            HumiditySensor = new GrainHumiditySensor();
            LevelSensor = new GrainLevelSensor();
            IntakeLevelSensor = new GrainLevelSensor();

            AerationFan = new AerationFan();
            LoadingConveyor = new LoadingConveyor();
            Conveyor1 = new LoadingConveyor();
            UnloadingConveyor = new UnloadingConveyor();
            Conveyor2 = new UnloadingConveyor();
            BucketElevator = new BucketElevator();

            LoadingGate = new LoadingGate();
            DoserGate = new LoadingGate();
            UnloadingGate = new UnloadingGate();

            AspirationSystem = new AspirationSystem();
            VentilationSystem = new VentilationSystem();
            LightingSystem = new LightingSystem();

            PowerSystem = new PowerSystem();
            FireAlarmSystem = new FireAlarmSystem();
        }

        // Автоматичний режим вентилятора
        public void SetAerationAuto()
        {
            AerationAutoMode = true;
            _manualAerationOn = false;
        }

        // Перехід вентилятора у ручний режим
        public void SetAerationManual()
        {
            AerationAutoMode = false;
            _manualAerationOn =
                AerationFan.IsOn && !FireAlarmSystem.IsAlarmActive;
        }

        // Ручне керування вентилятором
        public bool SetAerationManual(bool isOn)
        {
            if (isOn && FireAlarmSystem.IsAlarmActive)
            {
                return false;
            }

            AerationAutoMode = false;
            _manualAerationOn = isOn;

            return true;
        }

        // Автоматичний режим транспортера
        public void SetUnloadingAuto()
        {
            UnloadingAutoMode = true;
            _manualUnloadingOn = false;
        }

        // Перехід транспортера у ручний режим
        public void SetUnloadingManual()
        {
            UnloadingAutoMode = false;
            _manualUnloadingOn =
                UnloadingConveyor.IsRunning &&
                !FireAlarmSystem.IsAlarmActive;
        }

        // Ручне керування транспортером
        public bool SetUnloadingManual(bool isOn)
        {
            if (isOn && FireAlarmSystem.IsAlarmActive)
            {
                return false;
            }

            UnloadingAutoMode = false;
            _manualUnloadingOn = isOn;

            return true;
        }

        // Автоматичний режим засувки
        public void SetUnloadingGateAuto()
        {
            UnloadingGateAutoMode = true;
            _manualUnloadingGateOpen = false;
        }

        // Перехід засувки у ручний режим
        public void SetUnloadingGateManual()
        {
            UnloadingGateAutoMode = false;

            _manualUnloadingGateOpen =
                UnloadingGate.IsOpen &&
                UnloadingConveyor.IsRunning &&
                !FireAlarmSystem.IsAlarmActive;
        }

        // Ручне керування засувкою
        public bool SetUnloadingGateManual(bool isOpen)
        {
            if (UnloadingGateAutoMode)
            {
                return false;
            }

            if (isOpen &&
                (!UnloadingConveyor.IsRunning ||
                 FireAlarmSystem.IsAlarmActive))
            {
                return false;
            }

            _manualUnloadingGateOpen = isOpen;

            return true;
        }

        // Автоматичний режим засувки завантаження
        public void SetLoadingGateAuto()
        {
            LoadingGateAutoMode = true;
            _manualLoadingGateOpen = false;
        }

        // Перехід засувки завантаження у ручний режим
        public void SetLoadingGateManual()
        {
            LoadingGateAutoMode = false;

            _manualLoadingGateOpen =
                LoadingGate.IsOpen &&
                !FireAlarmSystem.IsAlarmActive;
        }

        // Ручне керування засувкою завантаження
        public bool SetLoadingGateManual(bool isOpen)
        {
            // Заборона ручного керування в автоматичному режимі
            if (LoadingGateAutoMode)
            {
                return false;
            }

            // Заборона відкриття під час пожежної тривоги
            if (isOpen && FireAlarmSystem.IsAlarmActive)
            {
                return false;
            }

            // Збереження команди оператора
            _manualLoadingGateOpen = isOpen;

            return true;
        }

        // Автоматичний режим аспірації
        public void SetAspirationAuto()
        {
            AspirationAutoMode = true;
            _manualAspirationOn = false;
        }

        // Перехід аспірації у ручний режим
        public void SetAspirationManual()
        {
            AspirationAutoMode = false;

            _manualAspirationOn =
                AspirationSystem.IsOn &&
                !FireAlarmSystem.IsAlarmActive;
        }

        // Ручне керування системою аспірації
        public bool SetAspirationManual(bool isOn)
        {
            // Заборона ручного керування в режимі АВТО
            if (AspirationAutoMode)
            {
                return false;
            }

            // Заборона запуску під час пожежної тривоги
            if (isOn && FireAlarmSystem.IsAlarmActive)
            {
                return false;
            }

            // Збереження команди оператора
            _manualAspirationOn = isOn;

            return true;
        }

        // Автоматичний режим транспортера 2
        public void SetConveyor2Auto()
        {
            Conveyor2AutoMode = true;
            _manualConveyor2On = false;
        }

        // Перехід транспортера 2 у ручний режим
        public void SetConveyor2Manual()
        {
            Conveyor2AutoMode = false;

            _manualConveyor2On =
                Conveyor2.IsRunning &&
                !FireAlarmSystem.IsAlarmActive;
        }

        // Ручне керування транспортером 2
        public bool SetConveyor2Manual(bool isOn)
        {
            // Заборона ручного керування в режимі АВТО
            if (Conveyor2AutoMode)
            {
                return false;
            }

            // Заборона запуску під час пожежної тривоги
            if (isOn && FireAlarmSystem.IsAlarmActive)
            {
                return false;
            }

            // Збереження команди оператора
            _manualConveyor2On = isOn;

            return true;
        }

        // Автоматичний режим норії
        public void SetNoriaAuto()
        {
            NoriaAutoMode = true;
            _manualNoriaOn = false;
        }

        // Перехід норії у ручний режим
        public void SetNoriaManual()
        {
            NoriaAutoMode = false;

            _manualNoriaOn =
                BucketElevator.IsRunning &&
                !FireAlarmSystem.IsAlarmActive;
        }

        // Ручне керування норією
        public bool SetNoriaManual(bool isOn)
        {
            // Заборона ручного керування в режимі АВТО
            if (NoriaAutoMode)
            {
                return false;
            }

            // Заборона запуску під час пожежної тривоги
            if (isOn && FireAlarmSystem.IsAlarmActive)
            {
                return false;
            }

            _manualNoriaOn = isOn;

            return true;
        }

        // Автоматичний режим завантажувального транспортера
        public void SetLoadingConveyorAuto()
        {
            LoadingConveyorAutoMode = true;
            _manualLoadingConveyorOn = false;
        }

        // Перехід завантажувального транспортера у ручний режим
        public void SetLoadingConveyorManual()
        {
            LoadingConveyorAutoMode = false;

            _manualLoadingConveyorOn =
                LoadingConveyor.IsRunning &&
                !FireAlarmSystem.IsAlarmActive;
        }

        // Ручне керування завантажувальним транспортером
        public bool SetLoadingConveyorManual(bool isOn)
        {
            // Заборона ручного керування в режимі АВТО
            if (LoadingConveyorAutoMode)
            {
                return false;
            }

            // Заборона запуску під час пожежної тривоги
            if (isOn && FireAlarmSystem.IsAlarmActive)
            {
                return false;
            }

            // Збереження команди оператора
            _manualLoadingConveyorOn = isOn;

            return true;
        }

        // Автоматичний режим дозатора
        public void SetDoserAuto()
        {
            DoserAutoMode = true;
            _manualDoserOpen = false;
        }

        // Перехід дозатора у ручний режим
        public void SetDoserManual()
        {
            DoserAutoMode = false;

            _manualConveyor1On =
                Conveyor1.IsRunning &&
                DoserGate.IsOpen &&
                IntakeLevelSensor.Level > 0.0 &&
                !IsDustCollectorFull &&
                !FireAlarmSystem.IsAlarmActive;
        }

        // Ручне керування дозатором
        public bool SetDoserManual(bool isOpen)
        {
            // Заборона ручного керування в режимі АВТО
            if (DoserAutoMode)
            {
                return false;
            }

            // Блокування відкриття засувки дозатора
            if (isOpen &&
                (!LoadingConveyor.IsRunning ||
                 FireAlarmSystem.IsAlarmActive))
            {
                return false;
            }

            // Збереження команди оператора
            _manualDoserOpen = isOpen;

            return true;
        }

        // Автоматичний режим транспортера 1
        public void SetConveyor1Auto()
        {
            Conveyor1AutoMode = true;
            _manualConveyor1On = false;
        }

        // Перехід транспортера 1 у ручний режим
        public void SetConveyor1Manual()
        {
            Conveyor1AutoMode = false;

            _manualConveyor1On =
                Conveyor1.IsRunning &&
                DoserGate.IsOpen &&
                !FireAlarmSystem.IsAlarmActive;
        }

        // Ручне керування транспортером 1
        public bool SetConveyor1Manual(bool isOn)
        {
            // Заборона ручного керування в режимі АВТО
            if (Conveyor1AutoMode)
            {
                return false;
            }

            // Блокування пуску транспортера 1
            if (isOn &&
                (!DoserGate.IsOpen ||
                IntakeLevelSensor.Level <= 0.0 ||
                IsDustCollectorFull ||
                FireAlarmSystem.IsAlarmActive))
            {
                return false;
            }

            // Збереження команди оператора
            _manualConveyor1On = isOn;

            return true;
        }

        // Поповнення приймального бункера зерном
        public bool RefillIntakeHopper()
        {
            // Заборона поповнення під час пожежної тривоги
            if (FireAlarmSystem.IsAlarmActive)
            {
                return false;
            }

            IntakeLevelSensor.SetLevel(100.0);

            return true;
        }

        // Моделювання накопичення пилу в пилозбірнику
        public void AccumulateDust()
        {
            if (FireAlarmSystem.IsAlarmActive)
            {
                return;
            }

            // Накопичення пилу під час завантаження зерна
            if (AspirationSystem.IsOn &&
                Conveyor1.IsRunning &&
                DoserGate.IsOpen &&
                LoadingConveyor.IsRunning &&
                BucketElevator.IsRunning &&
                LoadingGate.IsOpen &&
                IntakeLevelSensor.Level > 0.0)
            {
                DustCollectorLevel = Math.Min(
                    100.0,
                    DustCollectorLevel + 1.0);
            }
        }

        // Очищення пилозбірника
        public bool CleanDustCollector()
        {
            // Блокування очищення під час роботи обладнання
            if (AspirationSystem.IsOn ||
                Conveyor1.IsRunning ||
                FireAlarmSystem.IsAlarmActive)
            {
                return false;
            }

            DustCollectorLevel = 0.0;

            return true;
        }

        // Безпечне скидання пожежної тривоги
        public bool ResetFireAlarmSafely()
        {
            if (!FireAlarmSystem.IsAlarmActive)
            {
                return false;
            }

            // Аварійна зупинка обладнання та скидання команд
            AutomaticControl();

            // Переведення всього обладнання у ручний режим
            AerationAutoMode = false;
            UnloadingAutoMode = false;
            UnloadingGateAutoMode = false;
            LoadingGateAutoMode = false;
            AspirationAutoMode = false;
            Conveyor2AutoMode = false;
            NoriaAutoMode = false;
            LoadingConveyorAutoMode = false;
            DoserAutoMode = false;
            Conveyor1AutoMode = false;

            // Скидання пожежної тривоги
            FireAlarmSystem.ResetAlarm();

            return true;
        }

        // Загальне перемикання режиму керування
        public bool SetAllModes(bool autoMode)
        {
            // Блокування під час пожежної тривоги
            if (FireAlarmSystem.IsAlarmActive)
            {
                return false;
            }

            // Збереження поточного стану обладнання
            _manualAerationOn = !autoMode && AerationFan.IsOn;
            _manualUnloadingOn = !autoMode && UnloadingConveyor.IsRunning;
            _manualUnloadingGateOpen = !autoMode && UnloadingGate.IsOpen;
            _manualLoadingGateOpen = !autoMode && LoadingGate.IsOpen;
            _manualAspirationOn = !autoMode && AspirationSystem.IsOn;
            _manualConveyor2On = !autoMode && Conveyor2.IsRunning;
            _manualNoriaOn = !autoMode && BucketElevator.IsRunning;
            _manualLoadingConveyorOn = !autoMode && LoadingConveyor.IsRunning;
            _manualDoserOpen = !autoMode && DoserGate.IsOpen;
            _manualConveyor1On = !autoMode && Conveyor1.IsRunning;

            // Перемикання режимів усього обладнання
            AerationAutoMode = autoMode;
            UnloadingAutoMode = autoMode;
            UnloadingGateAutoMode = autoMode;
            LoadingGateAutoMode = autoMode;
            AspirationAutoMode = autoMode;
            Conveyor2AutoMode = autoMode;
            NoriaAutoMode = autoMode;
            LoadingConveyorAutoMode = autoMode;
            DoserAutoMode = autoMode;
            Conveyor1AutoMode = autoMode;

            return true;
        }

        public void AutomaticControl()
        {
            // Пріоритетне аварійне блокування
            if (FireAlarmSystem.IsAlarmActive)
            {
                // Закриття засувок
                LoadingGate.Close();
                UnloadingGate.Close();
                DoserGate.Close();
                Conveyor1.Stop();

                // Зупинка обладнання
                LoadingConveyor.Stop();
                UnloadingConveyor.Stop();
                Conveyor2.Stop();
                BucketElevator.Stop();
                AerationFan.TurnOff();
                AspirationSystem.TurnOff();

                // Скидання команд ручного керування
                _manualAerationOn = false;
                _manualUnloadingOn = false;
                _manualUnloadingGateOpen = false;
                _manualLoadingGateOpen = false;
                _manualAspirationOn = false;
                _manualConveyor2On = false;
                _manualNoriaOn = false;
                _manualLoadingConveyorOn = false;
                _manualDoserOpen = false;
                _manualConveyor1On = false;

                return;
            }

            double temperature = TemperatureSensor.Temperature;
            double humidity = HumiditySensor.Humidity;

            // Блокування аерації при порожньому силосі
            if (LevelSensor.Level <= 0.0)
            {
                AerationFan.TurnOff();
                _manualAerationOn = false;
            }
            // Автоматичний режим вентилятора
            else if (AerationAutoMode)
            {
                if (!AerationFan.IsOn &&
                    (temperature >= 30 || humidity >= 18))
                {
                    AerationFan.TurnOn();
                }
                else if (AerationFan.IsOn &&
                         temperature <= 22 && humidity <= 14)
                {
                    AerationFan.TurnOff();
                }
            }
            // Ручний режим вентилятора
            else
            {
                if (_manualAerationOn)
                {
                    AerationFan.TurnOn();
                }
                else
                {
                    AerationFan.TurnOff();
                }
            }

            double level = LevelSensor.Level;

            // Блокування розвантаження при порожньому силосі
            if (level <= 0.0)
            {
                UnloadingGate.Close();
                UnloadingConveyor.Stop();
                Conveyor2.Stop();

                _manualUnloadingOn = false;
                _manualUnloadingGateOpen = false;
                _manualConveyor2On = false;
            }
            else
            {
                // Автоматичний режим транспортера
                if (UnloadingAutoMode)
                {
                    if (!UnloadingConveyor.IsRunning && level >= 100.0)
                    {
                        UnloadingConveyor.Start();
                    }
                }
                // Ручний режим транспортера
                else
                {
                    if (_manualUnloadingOn &&
                        Conveyor2.IsRunning)
                    {
                        UnloadingConveyor.Start();
                    }
                    else
                    {
                        UnloadingGate.Close();
                        UnloadingConveyor.Stop();
                        _manualUnloadingOn = false;
                    }
                }


                    // Керування транспортером 2
                    if (Conveyor2AutoMode)
                {
                    if (UnloadingConveyor.IsRunning)
                    {
                        Conveyor2.Start();
                    }
                    else
                    {
                        Conveyor2.Stop();
                    }
                }
                else
                {
                    if (_manualConveyor2On)
                    {
                        Conveyor2.Start();
                    }
                    else
                    {
                        Conveyor2.Stop();
                    }
                }
            }

            // Керування норією
            if (NoriaAutoMode)
            {
                // Пуск норії після відкриття засувки
                // та ввімкнення аспірації
                if (LoadingGate.IsOpen &&
                    AspirationSystem.IsOn)
                {
                    BucketElevator.Start();
                }
                else
                {
                    BucketElevator.Stop();
                }
            }
            else
            {
                // Ручний режим норії з технологічним блокуванням
                if (_manualNoriaOn &&
                    LoadingGate.IsOpen &&
                    AspirationSystem.IsOn)
                {
                    BucketElevator.Start();
                }
                else
                {
                    BucketElevator.Stop();
                    _manualNoriaOn = false;
                }
            }

            // Керування завантажувальним транспортером
            if (LoadingConveyorAutoMode)
            {
                // Автоматичний режим
                if (BucketElevator.IsRunning)
                {
                    LoadingConveyor.Start();
                }
                else
                {
                    LoadingConveyor.Stop();
                }
            }
            else
            {
                // Ручний режим з технологічним блокуванням
                if (_manualLoadingConveyorOn &&
                    BucketElevator.IsRunning)
                {
                    LoadingConveyor.Start();
                }
                else
                {
                    LoadingConveyor.Stop();
                    _manualLoadingConveyorOn = false;
                }
            }

            // Керування дозатором
            if (!LoadingConveyor.IsRunning)
            {
                // Блокування подачі зерна при зупинці транспортера
                DoserGate.Close();
                _manualDoserOpen = false;
            }
            else if (DoserAutoMode)
            {
                // Автоматичне відкриття засувки дозатора
                DoserGate.Open();
            }
            else
            {
                // Ручне керування дозатором
                if (_manualDoserOpen)
                {
                    DoserGate.Open();
                }
                else
                {
                    DoserGate.Close();
                }
            }

            // Керування транспортером 1
            if (!DoserGate.IsOpen ||
                IntakeLevelSensor.Level <= 0.0 ||
                IsDustCollectorFull)
            {
                // Блокування подачі зерна при закритому дозаторі,
                // порожньому бункері або заповненому пилозбірнику
                Conveyor1.Stop();
                _manualConveyor1On = false;
            }
            else if (Conveyor1AutoMode)
            {
                // Автоматичний пуск транспортера 1
                Conveyor1.Start();
            }
            else
            {
                // Ручне керування транспортером 1
                if (_manualConveyor1On)
                {
                    Conveyor1.Start();
                }
                else
                {
                    Conveyor1.Stop();
                }
            }

            // Керування засувкою завантаження
            if (LoadingGateAutoMode)
            {
                // Умови автоматичного завантаження силосу
                if (level < 100.0 &&
                    IntakeLevelSensor.Level > 0.0 &&
                    !IsDustCollectorFull &&
                    !UnloadingConveyor.IsRunning &&
                    !UnloadingGate.IsOpen &&
                    !Conveyor2.IsOn)
                {
                    LoadingGate.Open();
                }
                else
                {
                    LoadingGate.Close();
                }
            }
            else
            {
                // Ручне керування засувкою
                if (_manualLoadingGateOpen)
                {
                    LoadingGate.Open();
                }
                else
                {
                    LoadingGate.Close();
                }
            }

            // Блокування завантаження за верхнім рівнем зерна
            if (level >= 100.0)
            {
                Conveyor1.Stop();
                DoserGate.Close();
                LoadingConveyor.Stop();
                BucketElevator.Stop();
                LoadingGate.Close();

                _manualConveyor1On = false;
                _manualDoserOpen = false;
                _manualLoadingConveyorOn = false;
                _manualNoriaOn = false;
                _manualLoadingGateOpen = false;
            }

            // Керування системою аспірації
            if (!LoadingGate.IsOpen)
            {
                AspirationSystem.TurnOff();
                _manualAspirationOn = false;
            }
            else if (AspirationAutoMode)
            {
                AspirationSystem.TurnOn();
            }
            else
            {
                if (_manualAspirationOn)
                {
                    AspirationSystem.TurnOn();
                }
                else
                {
                    AspirationSystem.TurnOff();
                }
            }

            // Керування засувкою розвантаження
            if (!UnloadingConveyor.IsRunning)
            {
                UnloadingGate.Close();
                _manualUnloadingGateOpen = false;
            }
            else if (UnloadingGateAutoMode)
            {
                UnloadingGate.Open();
            }
            else
            {
                if (_manualUnloadingGateOpen)
                {
                    UnloadingGate.Open();
                }
                else
                {
                    UnloadingGate.Close();
                }
            }
        }
    }
}
