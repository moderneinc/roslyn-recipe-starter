using Microsoft.CodeAnalysis.Testing;

namespace MyAnalyzer.Tests.Verifiers;

public static class Assemblies
{
    private const string Net100Version = "10.0.0-rc.2.25502.107";
    private const string Net90Version = "9.0.0";

    private static readonly Lazy<ReferenceAssemblies> _lazyAspNet100 = new(() => ReferenceAssemblies.Net.Net100.AddPackage("Microsoft.AspNetCore.App.Ref"));
    private static readonly Lazy<ReferenceAssemblies> _lazyAspNet90 = new(() => ReferenceAssemblies.Net.Net90.AddPackage("Microsoft.AspNetCore.App.Ref"));
    
    public static ReferenceAssemblies AspNet100 => ReferenceAssemblies.Net.Net100.AddPackage("Microsoft.AspNetCore.App.Ref");
    public static ReferenceAssemblies AspNet90 => ReferenceAssemblies.Net.Net90.AddPackage("Microsoft.AspNetCore.App.Ref");
    public static ReferenceAssemblies Net90 => ReferenceAssemblies.Net.Net90;
    public static ReferenceAssemblies Net100 => ReferenceAssemblies.Net.Net100;

    public static ReferenceAssemblies AddPackage(this ReferenceAssemblies referenceAssemblies, string package)
    {
        return referenceAssemblies.AddPackage(package, referenceAssemblies.ReferenceAssemblyPackage!.Version);
    }
    public static ReferenceAssemblies AddPackage(this ReferenceAssemblies referenceAssemblies, string package, string version)
    {
        if(referenceAssemblies.ReferenceAssemblyPackage?.Version == null)
            throw new InvalidOperationException("ReferenceAssemblyPackage.Version is null");
        return referenceAssemblies.AddPackages([new PackageIdentity(package, version)]);
    }
}
//
// class Usage
// {
//     static void Test()
//     {
//         Assemblies.Net10
//     }
// }