using LabSoftwareArchitecture.Interfaces;

namespace LabSoftwareArchitecture.Components
{
    public class Ram : IMemory
    {
        public string GetMemoryInfo() => "16GB DDR4 RAM";
    }

    public class Rom : IMemory
    {
        public string GetMemoryInfo() => "512GB SSD";
    }

    public class DedicatedVideoCard : IVideoCard
    {
        public string GetVideoCardInfo() => "RTX 3060";
    }
}