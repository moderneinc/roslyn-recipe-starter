using System;
using System.Linq;
using GlobExpressions;
using Nuke.Common;
using Nuke.Common.IO;
using Nuke.Common.Tooling;
using Nuke.Common.Tools.NerdbankGitVersioning;
using Nuke.Common.Tools.NuGet;
using Serilog; 

partial class Build
{
    
    [Parameter("Confirm you want to push to NuGet [Y(es) or N(o)]")] 
    readonly string ShouldPush = null!;
    
    readonly AbsolutePath TemplateConfigDirectory = RootDirectory / ".template.config";
    const string NugetPackageId = "Moderne.RoslynTemplate";
    NerdbankGitVersioning TemplateVersion { get; set; } = null!;

    AbsolutePath TemplatePackage => ArtifactsDirectory / $"{NugetPackageId}.{TemplateVersion.NuGetPackageVersion}.nupkg";
    

    protected override void OnBuildInitialized()
    {
        TemplateVersion = NerdbankGitVersioningTasks.NerdbankGitVersioningGetVersion(c => c
            .DisableProcessOutputLogging()
            .SetProcessWorkingDirectory(TemplateConfigDirectory)
            .SetFormat(NerdbankGitVersioningFormat.json)
        ).Result;
    }

    Target CleanObjBin => _ => _
        .Executes(() =>
        {
            var dirsToDelete = Glob.Directories(RootDirectory, "**/bin").Union(Glob.Directories(RootDirectory, "**/obj"));
            foreach (var dir in dirsToDelete)
            {
                (RootDirectory / dir).DeleteDirectory();
                Log.Logger.Information("Deleted {Directory}", dir);
            }
        });
    
    Target PublishTemplate => _ => _
        .Description("Generate template NuGet package")
        .Executes(() =>
        {
            // if dir is empty it causes nuget ignore to glitch out and create folder in output, throw a dummy file in there
            var markerFile = ArtifactsDirectory / "OK";
            markerFile.TouchFile();
            
            NuGetTasks.NuGetPack(s => s
                .SetTargetPath(RootDirectory / "template.nuspec")
                .SetNoDefaultExcludes(true)
                .EnableNoPackageAnalysis()
                .SetProperty("ContinuousIntegrationBuild", "true")
                .SetVersion(TemplateVersion.NuGetPackageVersion)
                .SetOutputDirectory(ArtifactsDirectory));
            
            
            markerFile.DeleteFile();
        });

    // Target ReleaseTemplate => _ => _
    //     .Description("Publishes the template package to NuGet feed")
    //     .DependsOn(PublishTemplate)
    //     .Requires(() => NugetApiKey)
    //     .Requires(() => ShouldPush)
    //     .Requires(() => ShouldPush.ToLower() == "y" || ShouldPush.ToLower() == "yes")
    //     .Executes(() =>
    //     {
    //         
    //         Assert.True(File.Exists(TemplatePackage), $"{TemplatePackage} not found");
    //         var packages = new []{ TemplatePackage, LifecyclePackage, BuildPackage, AnalyzerPackage, LibPackage, TestPackage };
    //         var packageNameAndVersionRegex = new Regex(@"(?<PackageName>.+)\.(?<Version>(?:[0-9]+\.){2}(?:[0-9]+)(?:-.+)*)\.nupkg$");
    //         var packageDetails = packages.Select(x =>
    //         {
    //             var match = packageNameAndVersionRegex.Match(x.Name);
    //             if (!match.Success)
    //                 throw new Exception("Regex match failed");
    //             return (Name: match.Groups["PackageName"].Value, Version: match.Groups["Version"].Value, Path: x);
    //         }).ToList();
    //         IDictionary<string,string> newPackages = new Dictionary<string,string>();
    //         IDictionary<string,string> existingPackages = new Dictionary<string,string>();
    //         foreach (var (name, version, path) in packageDetails)
    //         {
    //             var output = NuGetTasks.NuGet($"push {path} -Source {NuGetSource} -ApiKey {NugetApiKey} -SkipDuplicate");
    //             var shortName = name.Replace("CloudFoundry.Buildpack.V2.", "").Replace("CloudFoundry.Buildpack.V2", "Template");
    //             if(output.StdToText()?.Contains("Conflict") ?? false)
    //                 existingPackages.Add(shortName, version);
    //             else
    //                 newPackages.Add(shortName, version);
    //         }
    //
    //         ReportSummary(d => d
    //             .Apply(x => x.AddDictionary(newPackages))
    //             .When(existingPackages.Any(), x => x
    //                 .AddPair("Existing", string.Join(',', existingPackages.Keys))));
    //
    //         // NuGetTasks.NuGetPush(s => s
    //         //     .SetSource(NuGetSource)
    //         //     .SetApiKey(NugetApiKey)
    //         //     .CombineWith(packages, (o,oo) => o
    //         //         .SetTargetPath(oo)));
    //         // Log.Logger.Block($"Package '{NugetPackageId}' version {TemplateVersion.NuGetPackageVersion} published to {NuGetSource}");
    //     });
}