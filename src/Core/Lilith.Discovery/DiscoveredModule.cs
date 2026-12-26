
using Lilith.Abstractions;

namespace Lilith.Discovery;

public sealed record DiscoveredModule
{
    
    public ModuleDescriptor Descriptor {get;}
    public Type ImplementationType {get;}

    public DiscoveredModule(ModuleDescriptor descriptor, Type type)
    {
        Descriptor = descriptor;
        ImplementationType = type;
    }

}