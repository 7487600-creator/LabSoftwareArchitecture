using System;

namespace LabSoftwareArchitecture.PowerStrategies
{
    // ШАБЛОН: Strategy (Конкретні стратегії)

    // 1. Мережа (необмежено)
    public class MainsPower : IPowerStrategy
    {
        public bool ConsumePower(int minutes, bool isIntensive, out string message)
        {
            message = "Працює від електромережі.";
            return true;
        }
        public string GetStatus() => "Мережа підключена";
    }

    // 2. ДБЖ (максимум 30 хв)
    public class UpsPower : IPowerStrategy
    {
        private int _remainingMinutes = 30;

        public bool ConsumePower(int minutes, bool isIntensive, out string message)
        {
            if (_remainingMinutes >= minutes)
            {
                _remainingMinutes -= minutes;
                message = $"ДБЖ використано на {minutes} хв. Залишилось: {_remainingMinutes} хв.";
                return true;
            }
            message = "Джерело безперебійного живлення розряджено!";
            return false;
        }
        public string GetStatus() => $"ДБЖ ({_remainingMinutes} хв)";
    }

    // 3. Акумулятор
    public class BatteryPower : IPowerStrategy
    {
        private double _remainingEnergy; // У відсотках (100.0)
        private readonly double _intensiveDrainRate;
        private readonly double _normalDrainRate;

        // capacity parameter: e.g., 3000 or 7000
        public BatteryPower(int capacityMah)
        {
            _remainingEnergy = 100.0;
            // Розрахунок споживання енергії на 1 хвилину (%)
            if (capacityMah <= 3000)
            {
                _normalDrainRate = 100.0 / (48 * 60);    // 48 год
                _intensiveDrainRate = 100.0 / (16 * 60); // 16 год
            }
            else
            {
                _normalDrainRate = 100.0 / (12 * 60);    // 12 год
                _intensiveDrainRate = 100.0 / (4 * 60);  // 4 год
            }
        }

        public bool ConsumePower(int minutes, bool isIntensive, out string message)
        {
            double energyNeeded = minutes * (isIntensive ? _intensiveDrainRate : _normalDrainRate);

            if (_remainingEnergy >= energyNeeded)
            {
                _remainingEnergy -= energyNeeded;
                message = $"Батарея використана. Залишок заряду: {_remainingEnergy:F1}%";
                return true;
            }
            message = "Батарея повністю розряджена!";
            return false;
        }

        public string GetStatus() => $"Батарея ({_remainingEnergy:F1}%)";
    }
}