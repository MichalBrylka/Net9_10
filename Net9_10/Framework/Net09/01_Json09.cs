using System.ComponentModel;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Schema;
using System.Text.Json.Serialization;
using Microsoft.CodeAnalysis;
using Net9_10.Features.CS14;

namespace Net9_10.Framework.Net09;

internal partial class Json09Demo(DemoRunner demo) : Runnable(demo, order: 1, group: "Framework .NET 9", description: "01. Json")
{
    public override void Run()
    {
        DumpUri("https://devblogs.microsoft.com/dotnet/system-text-json-in-dotnet-9/", dumpQrCode: true);

        Action[] actions = [SchemaExporter, StreamMultipleJsons, RespectingNullableAnnotations, CustomizeEnumName, OutOfOrderMetadataReads, CustomIndentation, DeepEquals];

        foreach (var action in actions)
        {
            DrawLine(action.Method.Name);
            action();
        }
    }

    public override async Task RunAsync()
    {
        Func<Task>[] actions = [DeserializeMultipleJsons];

        foreach (var action in actions)
        {
            DrawLine(action.Method.Name);
            await action();
        }
    }

    private void SchemaExporter()
    {
        JsonSerializerOptions options = new(JsonSerializerOptions.Default)
        {
            PropertyNamingPolicy = JsonNamingPolicy.KebabCaseUpper, //EMPLOYED-AT
            NumberHandling = JsonNumberHandling.WriteAsString, //"pattern": "^-?(?:0|[1-9]\\d*)$"
            UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow, //"additionalProperties": false
        };

        JsonSchemaExporterOptions exporterOptions = new()
        {
            TreatNullObliviousAsNonNullable = true, // Marks root-level types as non-nullable: "type": "object" instead of ["object", "null"]
            TransformSchemaNode = (context, schema) =>
            {
                ICustomAttributeProvider? attributeProvider = context.PropertyInfo is not null ? context.PropertyInfo.AttributeProvider : context.TypeInfo.Type;

                DescriptionAttribute? descriptionAttr = attributeProvider?
                    .GetCustomAttributes(inherit: true)
                    .Select(attr => attr as DescriptionAttribute)
                    .FirstOrDefault(attr => attr is not null);

                if (descriptionAttr != null)
                {
                    if (schema is not JsonObject jObj)
                    {
                        JsonValueKind valueKind = schema.GetValueKind();
                        Debug.Assert(valueKind is JsonValueKind.True or JsonValueKind.False);
                        schema = jObj = [];
                        if (valueKind is JsonValueKind.False)
                            jObj.Add("not", true);
                    }

                    jObj.Insert(0, "description", descriptionAttr.Description);
                }

                return schema;
            }
        };

        JsonNode schema = options.GetJsonSchemaAsNode(typeof(Person), exporterOptions);
        Dump(schema);
    }

    [Description("Record used to hold information about humble person")]
    record Person(
        [property: Description("Person name and family name")] string Name,
        int Age,
        Address? Address = null,
        Company? EmployedAt = null
        );

    record Company(string Name, List<Person> Employees);

    record Address(string Street, string City, string? ZipCode = null);



    private void StreamMultipleJsons()
    {
        var json = Dump("null {} 1 \r\n [1,2,3] <NotJson/>", "Parsing JSON:");

        JsonReaderOptions options = new() { AllowMultipleValues = true };
        Utf8JsonReader reader = new(Encoding.UTF8.GetBytes(json), options);

        reader.Read();
        Dump(reader.TokenType); // Null

        reader.Read();
        Dump(reader.TokenType); // StartObject
        reader.Skip();

        reader.Read();
        Dump(reader.TokenType); // Number

        reader.Read();
        Dump(reader.TokenType); // StartArray
        reader.Skip();

        try
        {
            reader.Read();// False
        }
        catch (Exception e)
        {
            Dump(e, "Expected exception");
        }
    }

    private async Task DeserializeMultipleJsons()
    {
        ReadOnlySpan<byte> utf8Json = """[1] [1, 2] [3, 4, 5] [5, 6, 7, 8, 9]"""u8;
        using var stream = new MemoryStream(utf8Json.ToArray());

        await foreach (var item in JsonSerializer.DeserializeAsyncEnumerable<int[]>(stream, topLevelValues: true))
            Dump(item);
    }

    private void RespectingNullableAnnotations()
    {
        HighlightCsharp("""
            record NullableVsOptional(
                string RequiredNonNullable,
                string? RequiredNullable,
                string OptionalNonNullable = "default",
                string? OptionalNullable = null);
            """);


        JsonSerializerOptions options = new() { RespectNullableAnnotations = true };

        ExpectFailure<JsonException>(() => JsonSerializer.Serialize(new PersonThatDoesNotLikeNullName(Name: null!, Age: 10), options));
        ExpectFailure<JsonException>(() => JsonSerializer.Deserialize<PersonThatDoesNotLikeNullName>("""{"Name":null}""", options));

        Dump(JsonSerializer.Deserialize<PersonThatDoesNotLikeNullName>("{}", options), "Nullable vs optional:");

        JsonSerializerOptions requiredParams = new() { RespectRequiredConstructorParameters = true };
        ExpectFailure<JsonException>(() => JsonSerializer.Deserialize<PersonThatDoesNotLikeNullName>("""{}""", requiredParams));


        DumpXml("""
            <ItemGroup> 
              <!-- To enable RespectNullableAnnotations by default in .NET 9 and later, add the following to your project file: -->
              <RuntimeHostConfigurationOption Include="System.Text.Json.Serialization.RespectNullableAnnotationsDefault" Value="true" />
                            
              <RuntimeHostConfigurationOption Include="System.Text.Json.Serialization.RespectRequiredConstructorParametersDefault" Value="true" />
            </ItemGroup>
            """);
    }

    record PersonThatDoesNotLikeNullName(string Name, int Age = 66);



    private void CustomizeEnumName()
    {
        Dump(JsonSerializer.Serialize(DaysOfWeek.Monday | DaysOfWeek.Sunday));

        Dump(JsonSerializer.Deserialize<DaysOfWeek>("""
            "Monday, Niedziela"
            """));

        ExpectFailure<JsonException>(() => JsonSerializer.Deserialize<DaysOfWeek>("""
            "Monday, Sunday"
            """));
    }

    [Flags, JsonConverter(typeof(JsonStringEnumConverter))]
    public enum DaysOfWeek
    {
        None = 0,
        Monday = 1 << 0, // 1
        Tuesday = 1 << 1, // 2
        Wednesday = 1 << 2, // 4
        Thursday = 1 << 3, // 8
        Friday = 1 << 4, // 16
        Saturday = 1 << 5, // 32
        [JsonStringEnumMemberName("Niedziela")]
        Sunday = 1 << 6, // 64

        Weekdays = Monday | Tuesday | Wednesday | Thursday | Friday,
        Weekend = Saturday | Sunday,
        All = Weekdays | Weekend
    }

    private void OutOfOrderMetadataReads()
    {
        //string jsonCar = """{"$type":"car","Brand":"Toyota"}""";
        //string jsonBoat = """{"$type":"boat","Speed":55.5}""";

        JsonSerializerOptions options = new() { ReferenceHandler = ReferenceHandler.Preserve };
        Vehicle value = new Car("Volvo");
        DumpJson(JsonSerializer.Serialize(value, options), "Metadata placed first (ReferenceHandler = ReferenceHandler.Preserve)");//{ "$id": "1", "$type": "car", "Brand": "Volvo" }

        ExpectFailure<JsonException>(() => JsonSerializer.Deserialize<Vehicle>("""{"Name":"Volvo","$type":"car"}"""), "not the first property in the deserialized JSON object");

        options = new() { AllowOutOfOrderMetadataProperties = true };
        Dump(JsonSerializer.Deserialize<Vehicle>("""{ "Brand": "Volvo", "$type": "car" }""", options), "AllowOutOfOrderMetadataProperties = true");
    }


    [JsonDerivedType(typeof(Car), "car")]
    [JsonDerivedType(typeof(Boat), "boat")]
    record Vehicle;
    record Car(string Brand) : Vehicle;
    record Boat(float Speed) : Vehicle;



    private void CustomIndentation()
    {
        JsonSerializerOptions options = new()
        {
            WriteIndented = true,
            IndentCharacter = ' ',
            IndentSize = 6,
        };

        Dump(JsonSerializer.Serialize(new { Value = 42, Complex = new { Real = 3.14, Imag = -1 } }, options));
    }

    private void DeepEquals()
    {
        JsonNode left = DumpJson("10e-3", "left");
        JsonNode right = DumpJson("0.001", "right");
        Dump(JsonNode.DeepEquals(left, right), "JsonNode.DeepEquals"); // false

        JsonElement left1 = JsonDocument.Parse("""{ "number": 10e-3 } """).RootElement;
        JsonElement right1 = JsonDocument.Parse("""{ "number": 0.001 } """).RootElement;
        Dump(left1.ToString(), "left");
        Dump(right1.ToString(), "right");
        Dump(JsonElement.DeepEquals(left1, right1), "JsonElement.DeepEquals"); // false



        var node = JsonNode.Parse("""{"Name" : "Mike", "Age" : 39, "Prop" : { "NestedProp" : 42 } }""")!;
        DumpJson(node.ToJsonString(), "Original");

        var other = node.DeepClone();
        DumpJson(other.ToJsonString(), "Cloned");

        Dump(JsonNode.DeepEquals(node, other), "Are same");

        other["Name"] = "Peter";
        Dump(JsonNode.DeepEquals(node, other), "Are NOT same after modification");

        other["Name"] = "Mike";
        Dump(JsonNode.DeepEquals(node, other), "Are same again");
    }
}

