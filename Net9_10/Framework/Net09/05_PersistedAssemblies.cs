using System.Reflection.Emit;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;

namespace Net9_10.Framework.Net09;

internal class PersistedAssemblies(DemoRunner demo) : Runnable(demo, order: 5, group: "Framework .NET 9", description: "05. Persisted assemblies")
{
    public override void Run()
    {
        DrawLine("Persisted assemblies");

        const string assemblyPath = "MyAssembly.exe";

        CreateAndSaveAssembly(assemblyPath);
        UseAssembly(assemblyPath);
    }

    public static void CreateAndSaveAssembly(string assemblyPath)
    {
        // 1️. Create persisted assembly builder
        PersistedAssemblyBuilder ab = new(new AssemblyName("MyAssembly"), typeof(object).Assembly);

        // 2️. Define module and type
        TypeBuilder tb = ab.DefineDynamicModule("MyModule")
            .DefineType("MyType", TypeAttributes.Public | TypeAttributes.Class);

        // 3️. Define Multiply method: public static int Multiply(int a, int b)
        MethodBuilder multiplyMethod = tb.DefineMethod(
            "Multiply",
            MethodAttributes.Public | MethodAttributes.Static,
            typeof(int),
            [typeof(int), typeof(int)]);

        ILGenerator il = multiplyMethod.GetILGenerator();

        // IL: return a * b;
        il.Emit(OpCodes.Ldarg_0);   // load first arg
        il.Emit(OpCodes.Ldarg_1);   // load second arg
        il.Emit(OpCodes.Mul);       // multiply
        il.Emit(OpCodes.Ret);       // return result

        tb.CreateType();

        // 4️. Build metadata and PE
        var metadataBuilder = ab.GenerateMetadata(out BlobBuilder ilStream, out BlobBuilder fieldData);

        PEHeaderBuilder peHeaderBuilder = new(imageCharacteristics: Characteristics.ExecutableImage);

        ManagedPEBuilder peBuilder = new(
            header: peHeaderBuilder,
            metadataRootBuilder: new MetadataRootBuilder(metadataBuilder),
            ilStream: ilStream,
            mappedFieldData: fieldData,
            entryPoint: MetadataTokens.MethodDefinitionHandle(multiplyMethod.MetadataToken));

        // 5️. Serialize PE to disk
        BlobBuilder peBlob = new();
        peBuilder.Serialize(peBlob);

        using var fileStream = new FileStream(assemblyPath, FileMode.Create, FileAccess.Write);
        peBlob.WriteContentTo(fileStream);
    }

    public static void UseAssembly(string assemblyPath)
    {
        // 6️. Load the generated assembly and call the method      
        if (Assembly.LoadFrom(assemblyPath)?.GetType("MyType")?.GetMethod("Multiply") is { } method)
        {
            object? result = method.Invoke(null, [6, 7]);
            Console.WriteLine($"Multiply(6, 7) = {result}");
        }
        else
        {
            Console.WriteLine("Method not found!");
            return;
        }
    }
}

