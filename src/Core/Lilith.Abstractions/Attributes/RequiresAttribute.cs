
namespace Lilith.Abstractions.Attributes;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
public sealed class RequiresAttribute : Attribute
{
    
    public string Capability { get; }

    public RequiresAttribute(string capability)
    {
        Capability = capability;
    }

}