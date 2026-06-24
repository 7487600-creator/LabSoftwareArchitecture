using LabSoftwareArchitecture.Interfaces;

namespace LabSoftwareArchitecture.Entities
{
    public class Computer : Device
    {
        public Computer(IMemory ram, IMemory storage, IVideoCard video)
            : base(ram, storage, video) { }
    }

    public class Smartphone : Device
    {
        public Smartphone(IMemory ram, IMemory storage, IVideoCard video)
            : base(ram, storage, video) { }
    }
}