namespace Net9_10.Framework.Net10;

internal partial class DotnetRun(DemoRunner demo) : Runnable(demo, order: 3, group: "Framework .NET 10", description: "03. dotnet run")
{
    public override void Run()
    {
        Dump("""            
            dotnet run VulnerabilityScanner.cs -- --recurse --path .
            
            #:package Cocona.Lite@2.2.0
            
            #:property LangVersion=preview
            
            #:sdk Microsoft.NET.Sdk.Web

            dotnet project convert VulnerabilityScanner.cs
            """);
    }
}

