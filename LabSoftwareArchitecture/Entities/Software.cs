namespace LabSoftwareArchitecture.Entities
{
    public class Software
    {
        public string Name { get; }
        public AppType Type { get; }
        public bool RequiresNetwork { get; }

        public Software(string name, AppType type, bool requiresNetwork)
        {
            Name = name;
            Type = type;
            RequiresNetwork = requiresNetwork;
        }
    }
}