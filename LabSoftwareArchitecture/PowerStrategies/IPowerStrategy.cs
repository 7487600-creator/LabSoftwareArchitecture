namespace LabSoftwareArchitecture.PowerStrategies
{
    // ШАБЛОН: Strategy (Інтерфейс)
    public interface IPowerStrategy
    {
        bool ConsumePower(int minutes, bool isIntensive, out string message);
        string GetStatus();
    }
}