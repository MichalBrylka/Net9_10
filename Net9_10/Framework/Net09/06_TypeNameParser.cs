using System.Reflection.Metadata;
using System.Text.Json;

namespace Net9_10.Framework.Net09;

internal class TypeNameParser(DemoRunner demo) : Runnable(demo, order: 6, group: "Framework .NET 9", description: "06. TypeName parser")
{
    public override void Run()
    {
        DrawLine("TypeName parser");

        //<PackageReference Include="System.Reflection.Metadata" Version="9.0.10" />

        var binder = new RestrictedSerializationBinder([typeof(LoginMessage), typeof(ChatMessage)]);

        string json1 = """
        {
            "$type": "LoginMessage",
            "User": "Alice"
        }
        """;

        string json2 = """
        {
            "$type": "EvilNamespace.EvilType",
            "Payload": "Hacked!"
        }
        """;

        try
        {
            var msg = MessageDeserializer.Deserialize(json1, binder);
            msg.Handle(); // ✅ OK: User 'Alice' logged in.
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        try
        {
            var msg = MessageDeserializer.Deserialize(json2, binder);
            msg.Handle(); // 🚫 Will throw: Not allowed
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    public abstract class Message
    {
        public abstract void Handle();
    }

    public class LoginMessage : Message
    {
        public string User { get; set; } = "";
        public override void Handle() => Console.WriteLine($"User '{User}' logged in.");
    }

    public class ChatMessage : Message
    {
        public string From { get; set; } = "";
        public string Text { get; set; } = "";
        public override void Handle() => Console.WriteLine($"{From}: {Text}");
    }


    internal class RestrictedSerializationBinder(Type[] allowedTypes)
    {
        Dictionary<string, Type> AllowList { get; set; } = allowedTypes.ToDictionary(type => type.Name!);

        public Type? GetType(ReadOnlySpan<char> untrustedInput)
        {
            if (!TypeName.TryParse(untrustedInput, out TypeName? parsed))
                throw new InvalidOperationException($"Invalid type name: '{untrustedInput}'");


            if (AllowList.TryGetValue(parsed.FullName, out Type? type))
                return type;
            else if (parsed.IsSimple
                && parsed.AssemblyName is not null
                && parsed.AssemblyName.Name == "MyTrustedAssembly")
                return Type.GetType(parsed.AssemblyQualifiedName, throwOnError: true);
            else
                throw new InvalidOperationException($"Not allowed: '{untrustedInput}'");
        }
    }

    public static class MessageDeserializer
    {
        public static Message Deserialize(string json, RestrictedSerializationBinder binder)
        {
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            if (!root.TryGetProperty("$type", out var typeProp))
                throw new InvalidOperationException("Missing $type property");

            var typeName = typeProp.GetString()!;
            var type = binder.GetType(typeName);

            var obj = (Message?)JsonSerializer.Deserialize(root.GetRawText(), type!);
            return obj ?? throw new InvalidOperationException("Deserialization failed");
        }
    }
}

