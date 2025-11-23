namespace Net9_10.Features.CS14;

public sealed class FieldBackedProperties(DemoRunner demo) : Runnable(demo, order: 6, group: "C# 14", description: "06. field backed properties")
{
    public override void Run()
    {
        Section("field backed properties");

        var p = new PersonWithFieldBackedProperty { Name = "Bob  " };
        AnsiConsole.MarkupLine($"Person.Name = [cyan]'{p.Name}'[/]");

        HighlightDecompiledCSharp(typeof(PersonWithFieldBackedProperty));
    }
}

class PersonWithFieldBackedProperty
{
    public required string Name
    {
        get => field;
        set => field = (value ?? throw new ArgumentNullException(nameof(value))).Trim();
    }
}


class FaultyField
{
    private string field = string.Empty;

    public required string Name
    {
        get => this.field;
        set => @field = (value ?? throw new ArgumentNullException(nameof(value))).Trim();
    }
}

/*public static JsonSerializerOptions Strict
        {
            [RequiresUnreferencedCode(JsonSerializer.SerializationUnreferencedCodeMessage)]
            [RequiresDynamicCode(JsonSerializer.SerializationRequiresDynamicCodeMessage)]
            get => field ?? GetOrCreateSingleton(ref field, JsonSerializerDefaults.Strict);
        }
 [RequiresUnreferencedCode(JsonSerializer.SerializationUnreferencedCodeMessage)]
 [RequiresDynamicCode(JsonSerializer.SerializationRequiresDynamicCodeMessage)]
 private static JsonSerializerOptions GetOrCreateSingleton(
     ref JsonSerializerOptions? location,
     JsonSerializerDefaults defaults)
 {
     var options = new JsonSerializerOptions(defaults)
     {
         // Because we're marking the default instance as read-only,
         // we need to specify a resolver instance for the case where
         // reflection is disabled by default: use one that returns null for all types.

         TypeInfoResolver = JsonSerializer.IsReflectionEnabledByDefault
             ? DefaultJsonTypeInfoResolver.DefaultInstance
             : JsonTypeInfoResolver.Empty,

         _isReadOnly = true,
     };

     return Interlocked.CompareExchange(ref location, options, null) ?? options;
 }
 */
