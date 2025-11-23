using ExternalLib;

namespace Net9_10.Framework.Net10;

//https://andrewlock.net/exploring-dotnet-10-preview-features-9-easier-reflection-with-unsafeaccessortype/
internal class ReflectionKiller(DemoRunner demo) : Runnable(demo, order: 4, group: "Framework .NET 10", description: "04. ReflectionKiller with types")
{
    public override void Run()
    {
        var publicClass = new PublicClass();

        object privateClass = GetByMethod(publicClass);

        string value = GetSomeValue(privateClass);
        Dump(value);
    }


    //[UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_private")]
    //static extern ref readonly PrivateClass GetByField(PublicClass instance);
    //                           👆 ❌ Can't reference PrivateClass

    //[UnsafeAccessor(UnsafeAccessorKind.Method, Name = "GetPrivate")]
    //static extern PrivateClass GetByMethod(PublicClass instance);
    //              👆 ❌ Can't reference PrivateClass

    //[UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_SomeValue")]
    //static extern string GetSomeValue(PrivateClass instance);
    //                                 👆 ❌ Can't reference PrivateClass

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "GetPrivate")]
    [return: UnsafeAccessorType("ExternalLib.PrivateClass, ExternalLib")] // 👈 Specify target return type using string
    static extern object GetByMethod(PublicClass instance);
    //            👆 use object as return type

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_SomeValue")]
    static extern string GetSomeValue([UnsafeAccessorType("ExternalLib.PrivateClass, ExternalLib")] object instance);
    // Specify target type in attribute 👆 and use object as instance type 👆    
}