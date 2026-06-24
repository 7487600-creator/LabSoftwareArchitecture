using LabSoftwareArchitecture.Interfaces;

namespace LabSoftwareArchitecture.Components
{
    public class Speaker : IPeripheral
    {
        public string GetPeripheralType() => "External Speakers";
        public bool CanOutputAudio() => true;
    }

    public class Headset : IPeripheral
    {
        public string GetPeripheralType() => "Gaming Headset";
        public bool CanOutputAudio() => true;
    }

    public class Printer : IPeripheral
    {
        public string GetPeripheralType() => "Laser Printer";
        public bool CanOutputAudio() => false;
    }
}