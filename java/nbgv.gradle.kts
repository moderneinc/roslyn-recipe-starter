// Compute version from Nerdbank.GitVersioning CLI
val nbgvJson = providers.exec {
    commandLine("nbgv", "get-version", "-f", "json")
}.standardOutput.asText.get()

@Suppress("UNCHECKED_CAST")
val nbgv = groovy.json.JsonSlurper().parseText(nbgvJson) as Map<String, Any>

val versionMajor = (nbgv["VersionMajor"] as Number).toInt()
val versionMinor = (nbgv["VersionMinor"] as Number).toInt()
val versionHeight = (nbgv["VersionHeight"] as Number).toInt()
val isPublicRelease = nbgv["PublicRelease"] as Boolean
val gitCommitIdShort = nbgv["GitCommitIdShort"] as String
val buildingRef = nbgv["BuildingRef"] as String

val branchName = buildingRef
    .removePrefix("refs/heads/")
    .removePrefix("refs/tags/")
    .replace(Regex("[^a-zA-Z0-9.-]"), ".")

// Detect which nebula release task was requested
val requestedTasks = gradle.startParameter.taskNames
val isFinalRelease = requestedTasks.any { it == "final" }
val isCandidateRelease = requestedTasks.any { it == "candidate" }
val isDevSnapshotRelease = requestedTasks.any { it == "devSnapshot" }
val isSnapshotRelease = requestedTasks.any { it == "snapshot" }

// Major.Minor from NBGV, patch always 0 (NBGV auto-increments patch via VersionHeight, ignored on Java side)
val baseVersion = "$versionMajor.$versionMinor.0"

// Follow nebula versioning conventions:
// - final:                                        MAJOR.MINOR.0
// - candidate:                                    MAJOR.MINOR.0-rc.HEIGHT
// - snapshot (public branch):                     MAJOR.MINOR.0-SNAPSHOT
// - snapshot (feature branch):                    MAJOR.MINOR.0-dev.HEIGHT-SNAPSHOT+branch.shortcommit
// - devSnapshot / non-public branches (default):  MAJOR.MINOR.0-dev.HEIGHT+branch.shortcommit
// - default (public branch):   1                   MAJOR.MINOR.0-SNAPSHOT
val computedVersion = when {
    isFinalRelease -> baseVersion
    isCandidateRelease -> "$baseVersion-rc.$versionHeight"
    isSnapshotRelease && isPublicRelease -> "$baseVersion-SNAPSHOT"
    isSnapshotRelease -> "$baseVersion-$branchName-SNAPSHOT"
    isDevSnapshotRelease || !isPublicRelease ->
        "$baseVersion-dev.$versionHeight+$branchName.$gitCommitIdShort"
    else -> "$baseVersion-SNAPSHOT"
}
version = computedVersion
extra["release.version"] = computedVersion

// Override again in afterEvaluate to ensure NBGV version takes precedence over nebula
afterEvaluate {
    version = computedVersion
    extra["release.version"] = computedVersion
}

tasks.register("printVersion") {
    group = "versioning"
    description = "Prints the computed version properties from NBGV"
    doLast {
        println("version:          ${project.version}")
        println("release.version:  ${project.extra["release.version"]}")
        println("publicRelease:    $isPublicRelease")
        println("branch:           $branchName")
        println("gitCommitIdShort: $gitCommitIdShort")
        println("versionMajor:     $versionMajor")
        println("versionMinor:     $versionMinor")
        println("versionHeight:    $versionHeight")
    }
}
