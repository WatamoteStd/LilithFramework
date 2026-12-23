
namespace Lilith.Abstractions.Attributes;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
public sealed class ProvidesAttribute : Attribute
{
    
    public string Capability { get; }

    public ProvidesAttribute(string capability)
    {
        Capability = capability;
    }

}