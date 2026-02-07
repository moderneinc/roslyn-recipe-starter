
using Nuke.Common.Tools.NerdbankGitVersioning;

public static class VersionExtensions
{
    public static string GetMavenSnapshotVersion(this NerdbankGitVersioning version)
    {
        return $"{version.MajorMinorVersion}.{version.BuildNumber}-SNAPSHOT";
    }
}