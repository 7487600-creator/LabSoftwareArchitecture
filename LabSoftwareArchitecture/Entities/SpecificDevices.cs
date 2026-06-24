using LabSoftwareArchitecture.Interfaces;
using LabSoftwareArchitecture.PowerStrategies; // Обов'язково додаємо доступ до папки зі стратегіями

namespace LabSoftwareArchitecture.Entities
{
    public class Computer : Device
    {
        // Тепер приймаємо 4 аргументи і прокидаємо їх у base(...)
        public Computer(IMemory ram, IMemory storage, IVideoCard video, IPowerStrategy initialPower)
            : base(ram, storage, video, initialPower) { }
    }

    public class Smartphone : Device
    {
        // Аналогічно для смартфона
        public Smartphone(IMemory ram, IMemory storage, IVideoCard video, IPowerStrategy initialPower)
            : base(ram, storage, video, initialPower) { }
    }
}