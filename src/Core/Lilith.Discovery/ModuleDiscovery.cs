using System.Collections.Immutable;
using System.Reflection;
using Lilith.Abstractions;
using Lilith.Abstractions.Attributes;

namespace Lilith.Discovery;

public static class ModuleDiscovery
{
    
    public static DiscoveredModule? Discover(Type type)
    {
        
        var module = type.GetCustomAttribute<LilithModuleAttribute>();
        if(module is null)
            return null;

        List<string> required = new();
        List<string> provides = new();

        var req = type.GetCustomAttributes<RequiresAttribute>();
        foreach(var r in req) required.Add(r.Capability);

        var pro = type.GetCustomAttributes<ProvidesAttribute>();
        foreach(var p in pro) provides.Add(p.Capability);

        var descr = new ModuleDescriptor(module.Id, required.ToImmutableArray(), provides.ToImmutableArray());

        return new DiscoveredModule(descr, type);

    }

    public static ImmutableArray<DiscoveredModule> Discover(Assembly assembly)
    {
        List<DiscoveredModule> discoveredModules = new();
        
        Type[] types = assembly.GetTypes();

        foreach(var t in types)
        {
            var desc = Discover(t);
            if(desc is not null) discoveredModules.Add(desc);
        }


        return discoveredModules.ToImmutableArray();

    }


}