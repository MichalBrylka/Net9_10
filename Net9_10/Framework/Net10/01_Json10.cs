using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace Net9_10.Framework.Net10;

internal partial class JsonDemo(DemoRunner demo) : Runnable(demo, order: 1, group: "Framework .NET 10", description: "01. Json .NET 10")
{
    public override void Run()
    {
        DumpUri("https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-10/libraries#serialization", dumpQrCode: true);

        Action[] actions = [ReferenceHandlerInCodeGen, DisallowDuplicateProperties, StrictSerialization];

        foreach (var action in actions)
        {
            DrawLine(action.Method.Name);
            action();
        }
    }

    public override async Task RunAsync()
    {
        Func<Task>[] actions = [PipeReaderSupport];

        foreach (var action in actions)
        {
            DrawLine(action.Method.Name);
            await action();
        }
    }



    private void ReferenceHandlerInCodeGen()
    {
        var me = new Employee() { Name = "Mike" };
        me.Manager = me;

        DumpJson(JsonSerializer.Serialize(me, ContextWithPreserveReference.Default.Employee));//{ "$id": "1", "Name": "Mike", "Manager": { "$ref": "1" } }
    }

    [JsonSourceGenerationOptions(ReferenceHandler = JsonKnownReferenceHandler.Preserve)]
    [JsonSerializable(typeof(Employee))]
    internal partial class ContextWithPreserveReference : JsonSerializerContext;

    internal class Employee
    {
        public string Name { get; set; } = null!;

        public Employee Manager { get; set; } = null!;
    }




    private void DisallowDuplicateProperties()
    {
        const string jsonText = """{ "Value": 1, "Value": -1 }""";

        var json = DumpJson(jsonText, "Duplicated properties");
        Dump(JsonSerializer.Deserialize<MyRecord>(json)); // Value: -1

        JsonSerializerOptions options = new() { AllowDuplicateProperties = false };
        ExpectFailure<JsonException>(() => JsonSerializer.Deserialize<MyRecord>(jsonText, options),
            "Duplicate property 'Value' encountered"
        );
        ExpectFailure<ArgumentException>(() => JsonSerializer.Deserialize<JsonObject>(jsonText, options),
            "An item with the same key has already been added"
        );
        ExpectFailure<JsonException>(() => JsonSerializer.Deserialize<Dictionary<string, int>>(jsonText, options),
            "Duplicate properties not allowed during deserialization"
        );

        JsonDocumentOptions docOptions = new() { AllowDuplicateProperties = false };
        //JsonDocument.Parse(json, docOptions);   // throws JsonException        
    }

    record MyRecord(int Value);


    private void StrictSerialization()
    {
        Dump(JsonSerializerOptions.Strict, "JsonSerializerOptions.Strict");
    }

    private async Task PipeReaderSupport()
    {

    }
}

