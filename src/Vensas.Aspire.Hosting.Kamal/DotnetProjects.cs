using System.Diagnostics.CodeAnalysis;
using Aspire.Hosting;
using Aspire.Hosting.ApplicationModel;

namespace Vensas.Aspire.Hosting.Kamal;

/// <summary>
/// Finds the .NET project behind a resource. Aspire 17 adds projects with <c>AddDotnetProject</c>, which creates a
/// <c>DotnetProjectResource</c> rather than a <see cref="ProjectResource"/>; both carry an
/// <see cref="IProjectMetadata"/> annotation with the project path, so that annotation is what is checked.
/// </summary>
internal static class DotnetProjects
{
    public static bool TryGetProjectPath(IResource resource, [NotNullWhen(true)] out string? projectPath)
    {
        projectPath = resource.TryGetLastAnnotation<IProjectMetadata>(out var metadata) ? metadata.ProjectPath : null;
        return !string.IsNullOrEmpty(projectPath);
    }
}
