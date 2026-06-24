using System;
using LabSoftwareArchitecture.Components;
using LabSoftwareArchitecture.Entities;

namespace LabSoftwareArchitecture
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8; // Для коректного відображення українського тексту
            Console.WriteLine("=== Демонстрація симуляції пристроїв ===\n");

            // 1. Створення компонентів заліза
            var ram = new Ram();
            var rom = new Rom();
            var video = new DedicatedVideoCard();

            // 2. Створення пристрою (Комп'ютер)
            var myPc = new Computer(ram, rom, video);

            // 3. Підписка на події об'єкту (Логування винесено з бізнес-класів у консоль)
            myPc.OnStateChanged += message => Console.WriteLine($"[СТАН]: {message}");
            myPc.OnActionAttempted += (message, isSuccess) =>
            {
                Console.ForegroundColor = isSuccess ? ConsoleColor.Green : ConsoleColor.Red;
                Console.WriteLine($"[ДІЯ]: {message}");
                Console.ResetColor();
            };

            // 4. Створення екземплярів програмного забезпечення
            var word = new Software("MS Word", AppType.Work, requiresNetwork: false);
            var game = new Software("Euro Truck Simulator 2", AppType.Game, requiresNetwork: false);
            var youtube = new Software("YouTube", AppType.Video, requiresNetwork: true);

            // --- СЦЕНАРІЇ ДЕМОНСТРАЦІЇ ---

            // Сценарій 1: Спроба запустити не встановлене ПЗ
            myPc.RunSoftware(word);
            Console.WriteLine();

            // Сценарій 2: Встановлюємо ПЗ і запускаємо без підключеного звуку
            myPc.InstallSoftware(game);
            myPc.RunSoftware(game);
            Console.WriteLine();

            // Сценарій 3: Підключаємо аудіо-периферію і запускаємо гру знову
            myPc.ConnectPeripheral(new Headset());
            myPc.RunSoftware(game);
            Console.WriteLine();

            // Сценарій 4: Спроба запустити програму, що вимагає інтернет, без мережі
            myPc.InstallSoftware(youtube);
            myPc.RunSoftware(youtube);
            Console.WriteLine();

            // Сценарій 5: Підключаємо мережу і успішно користуємось
            myPc.ConnectNetwork();
            myPc.RunSoftware(youtube);

            Console.ReadLine();
        }
    }
}