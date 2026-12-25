
Type type = typeof(ChatModule);

Console.WriteLine(type.Name);

foreach(var attr in type.CustomAttributes)
{

    Console.WriteLine($"[Attribute] TYPE : {attr.AttributeType}");
    Console.WriteLine($"[Attribute] CONSTRUCTOR ARGS LIST : {attr.ConstructorArguments}");
    foreach(var name in attr.ConstructorArguments)
    {
        Console.WriteLine($"[Attribute : Layer 1] type : {name.ArgumentType}");
        Console.WriteLine($"[Attribute : Layer 1] value : {name.Value}");
    }

}