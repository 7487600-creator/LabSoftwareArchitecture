using System;
using System.Collections.Generic;
using System.Linq;
using LabSoftwareArchitecture.Interfaces;

namespace LabSoftwareArchitecture.Entities
{
    public abstract class Device
    {
        protected IMemory Ram { get; }
        protected IMemory Storage { get; }
        protected IVideoCard Video { get; }

        public bool IsNetworkConnected { get; private set; }
        private readonly List<Software> _installedSoftware = new();
        private readonly List<IPeripheral> _connectedPeripherals = new();

        public event Action<string>? OnStateChanged;
        public event Action<string, bool>? OnActionAttempted;

        protected Device(IMemory ram, IMemory storage, IVideoCard video)
        {
            Ram = ram;
            Storage = storage;
            Video = video;
        }

        public void ConnectNetwork()
        {
            IsNetworkConnected = true;
            OnStateChanged?.Invoke($"{GetType().Name}: Підключено до мережі.");
        }

        public void InstallSoftware(Software sw)
        {
            if (!_installedSoftware.Contains(sw))
            {
                _installedSoftware.Add(sw);
                OnStateChanged?.Invoke($"{GetType().Name}: Встановлено ПЗ '{sw.Name}'.");
            }
        }

        public void ConnectPeripheral(IPeripheral peripheral)
        {
            _connectedPeripherals.Add(peripheral);
            OnStateChanged?.Invoke($"{GetType().Name}: Підключено пристрій '{peripheral.GetPeripheralType()}'.");
        }

        public void RunSoftware(Software sw)
        {
            if (!_installedSoftware.Contains(sw))
            {
                OnActionAttempted?.Invoke($"Помилка: ПЗ '{sw.Name}' не встановлено на {GetType().Name}.", false);
                return;
            }

            if (sw.RequiresNetwork && !IsNetworkConnected)
            {
                OnActionAttempted?.Invoke($"Помилка: Для роботи '{sw.Name}' потрібне підключення до мережі.", false);
                return;
            }

            bool hasAudio = _connectedPeripherals.Any(p => p.CanOutputAudio());
            string warning = "";

            if (!hasAudio && (sw.Type == AppType.Game || sw.Type == AppType.Video))
            {
                warning = " (Попередження: Немає динаміків/гарнітури, звук відсутній!)";
            }

            string actionVerb = sw.Type switch
            {
                AppType.Work => "Працюємо в",
                AppType.Game => "Граємо в",
                AppType.Video => "Дивимось відео через",
                _ => "Запущено"
            };

            OnActionAttempted?.Invoke($"Успіх: {actionVerb} '{sw.Name}'.{warning}", true);
        }
    }
}