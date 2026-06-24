using System;
using System.Collections.Generic;
using System.Linq;
using LabSoftwareArchitecture.Interfaces;
using LabSoftwareArchitecture.PowerStrategies;
using LabSoftwareArchitecture.Events;

namespace LabSoftwareArchitecture.Entities
{
    public abstract class Device
    {
        protected IMemory Ram { get; }
        protected IMemory Storage { get; }
        protected IVideoCard Video { get; }

        public bool IsNetworkConnected { get; private set; }
        private IPowerStrategy _powerStrategy; // Композиція стратегії живлення

        private readonly List<Software> _installedSoftware = new();
        private readonly List<IPeripheral> _connectedPeripherals = new();

        // ШАБЛОН: Observer (Підписка на події)
        public event EventHandler<DeviceEventArgs>? OnActionAttempted;

        protected Device(IMemory ram, IMemory storage, IVideoCard video, IPowerStrategy initialPower)
        {
            Ram = ram;
            Storage = storage;
            Video = video;
            _powerStrategy = initialPower;
        }

        // Динамічна зміна стратегії живлення (Strategy)
        public void SetPowerStrategy(IPowerStrategy newPowerStrategy)
        {
            _powerStrategy = newPowerStrategy;
            Notify($"Змінено джерело живлення на: {newPowerStrategy.GetStatus()}", true);
        }

        public void InstallSoftware(Software sw)
        {
            if (!_installedSoftware.Contains(sw)) _installedSoftware.Add(sw);
        }

        // Оновлений метод запуску з урахуванням часу та живлення
        public void RunSoftware(Software sw, int durationMinutes)
        {
            if (!_installedSoftware.Contains(sw))
            {
                Notify($"Помилка: ПЗ '{sw.Name}' не встановлено.", false);
                return;
            }

            bool isIntensive = (sw.Type == AppType.Game || sw.Type == AppType.Video);

            // Перевірка живлення (виклик Стратегії)
            if (!_powerStrategy.ConsumePower(durationMinutes, isIntensive, out string powerMsg))
            {
                Notify($"Збій живлення пристрою: {powerMsg}", false);
                return;
            }

            Notify($"Успіх: Робота в '{sw.Name}' ({durationMinutes} хв). {powerMsg}", true);
        }

        private void Notify(string message, bool isSuccess)
        {
            // Генерація події
            OnActionAttempted?.Invoke(this, new DeviceEventArgs(message, isSuccess));
        }
    }
}