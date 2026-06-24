using System;
using LabSoftwareArchitecture.Components;
using LabSoftwareArchitecture.Entities;
using LabSoftwareArchitecture.PowerStrategies;
using LabSoftwareArchitecture.Events;

namespace LabSoftwareArchitecture
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== Лабораторна 3: Шаблони Strategy та Observer ===\n");

            // Створення комп'ютера. Початкова стратегія - Мережа.
            var pc = new Computer(new Ram(), new Rom(), new DedicatedVideoCard(), new MainsPower());

            // Спостерігач (Observer) підписується на події
            pc.OnActionAttempted += HandleDeviceEvent;

            var game = new Software("Euro Truck Simulator 2", AppType.Game, false);
            pc.InstallSoftware(game);

            // Працюємо від мережі
            pc.RunSoftware(game, 120);

            Console.WriteLine("\n--- Вимкнули світло, переходимо на ДБЖ ---");
            pc.SetPowerStrategy(new UpsPower());
            pc.RunSoftware(game, 20); // Успіх (ДБЖ тримає 30 хв)
            pc.RunSoftware(game, 15); // Помилка (ДБЖ розрядився)

            Console.WriteLine("\n--- Переходимо на потужний акумулятор (7000 мАг) ---");
            pc.SetPowerStrategy(new BatteryPower(7000));
            pc.RunSoftware(game, 180); // Інтенсивна гра 3 години (віднімає 75% заряду)

            Console.ReadLine();
        }

        // Обробник подій (відокремлений UI)
        static void HandleDeviceEvent(object? sender, DeviceEventArgs e)
        {
            Console.ForegroundColor = e.IsSuccess ? ConsoleColor.Green : ConsoleColor.Red;
            Console.WriteLine($"[ПРИСТРІЙ]: {e.Message}");
            Console.ResetColor();
        }
    }
}