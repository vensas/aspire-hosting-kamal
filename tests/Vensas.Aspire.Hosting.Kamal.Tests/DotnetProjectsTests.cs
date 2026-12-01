using Aspire.Hosting;
using Aspire.Hosting.ApplicationModel;

namespace Vensas.Aspire.Hosting.Kamal.Tests;

public class DotnetProjectsTests
{
    [Fact]
    public void A_project_added_by_path_is_an_app_with_its_project_path()
    {
        var builder = DistributedApplication.CreateBuilder();
        var projectPath = Path.Combine(RepositoryRoot(), "samples", "KamalSample.Api", "KamalSample.Api.csproj");
        var api = builder.AddDotnetProject("api", projectPath).Resource;
        var environment = new KamalEnvironmentResource("kamal");

        Assert.True(DotnetProjects.TryGetProjectPath(api, out var found));
        Assert.Equal(Path.GetFullPath(projectPath), Path.GetFullPath(found));
        Assert.True(new KamalServiceResource("api-kamal", api, environment).IsApp);
    }

    [Fact]
    public void A_container_is_not_an_app()
    {
        var builder = DistributedApplication.CreateBuilder();
        var postgres = builder.AddContainer("postgres", "postgres").Resource;

        Assert.False(DotnetProjects.TryGetProjectPath(postgres, out _));
        Assert.False(new KamalServiceResource("postgres-kamal", postgres, new KamalEnvironmentResource("kamal")).IsApp);
    }

    private static string RepositoryRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "Vensas.Aspire.Hosting.Kamal.sln")))
            directory = directory.Parent;

        return directory?.FullName ?? throw new InvalidOperationException("The repository root was not found.");
    }
}
