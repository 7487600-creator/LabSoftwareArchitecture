namespace LabSoftwareArchitecture.Interfaces
{
    public interface IPeripheral
    {
        string GetPeripheralType();
        bool CanOutputAudio();
    }
}