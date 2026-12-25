using System.Collections.Immutable;
using System.Reflection;
using Lilith.Abstractions;
using Lilith.Abstractions.Attributes;

namespace Lilith.Discovery;

public static class ModuleDiscovery
{
    
    public static ModuleDescriptor? Discover(Type type)
    {
        
        var module = type.GetCustomAttribute<LilithModuleAttribute>();
        if(module is null)
            return null;

        List<string> requires = [];
        List<string> provides = [];

        var req = type.GetCustomAttributes<RequiresAttribute>();
        foreach(var r in req) requires.Add(r.Capability);

        var pro = type.GetCustomAttributes<ProvidesAttribute>();
        foreach(var p in pro) provides.Add(p.Capability);

        return new ModuleDescriptor(module.Id, requires.ToImmutableArray(), provides.ToImmutableArray());

    }

}