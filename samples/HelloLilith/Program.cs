

using System.Reflection;
using Lilith.Abstractions;
using Lilith.Discovery;

var assembly = Assembly.GetExecutingAssembly();

var discoverModules = ModuleDiscovery.Discover(assembly);

foreach(var m in discoverModules)
{
    if(!typeof(ILilithModule).IsAssignableFrom(m.ImplementationType))
        continue;
    
    ILilithModule? module = Activator.CreateInstance(m.ImplementationType) as ILilithModule;
    if(module is not null)
    {
        Console.WriteLine($"Module[{m.Descriptor.Id}] : {module.ToString()}");
    }
}