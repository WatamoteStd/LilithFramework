
namespace Lilith.Abstractions.Attributes;


[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public sealed class LilithModuleAttribute : Attribute
{
    
    public string Id {get;}

    public LilithModuleAttribute(string id)
    {
        Id = id;
    }

}