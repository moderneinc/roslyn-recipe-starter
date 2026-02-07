
using System;
using BuildAnalyzers;
using Nuke.Common;
using Nuke.Common.Tooling;
using Serilog;

partial class GradleTasks
{

    public GradleTasks()
    {

        SetToolPath(NukeBuild.RootDirectory / "java" / (EnvironmentInfo.IsWin ? "gradlew.bat" : "gradlew"));
    }
}
partial class GradleSettings
{
    public GradleSettings()
    {
        Set(() => ProcessWorkingDirectory, NukeBuild.RootDirectory / "java");
    }
}

partial class KnownGradleTasks
{
    public override string ToString() => base.ToString().ToCamelCase();
}
