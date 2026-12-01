# Changelog

## 0.2.0 – 2026-12-01

- Requires Aspire 17: `Aspire.Hosting` 17.0.0 (from 13.6.4).
- Projects added with `AddDotnetProject(name, path)`, Aspire 17's replacement for the obsolete
  `AddProject<T>`, are published as Kamal apps with a generated Dockerfile. Before, their
  `DotnetProjectResource` was taken for a container without an image and publishing failed. A
  project is now recognized by its `IProjectMetadata` annotation, which `AddProject<T>` resources
  carry too.
- The generated Dockerfile takes the .NET version from the nearest `Directory.Build.props` when the
  project file sets no `TargetFramework`. Before, such a project got the .NET 10 images.
- The sample AppHost uses `AddDotnetProject`.

## 0.1.2 – 2026-11-07

- Bump `Aspire.Hosting` dependency to 13.6.4 (from 13.5.2). This also lifts the
  transitive `MessagePack` dependency to 2.5.307, resolving advisory
  GHSA-qhrr-8q5h-9q3h.
- Sample AppHost now references `Aspire.Hosting.AppHost`, `Aspire.Hosting.PostgreSQL`
  and `Aspire.Hosting.Redis` 13.6.4.

## 0.1.1 – 2026-08-25

- Bump `Aspire.Hosting` dependency to 13.5.2 (from 13.4.6).
- Sample AppHost now references `Aspire.Hosting.AppHost` 13.5.2 alongside the
  PostgreSQL/Redis integrations, matching the updated Aspire SDK.

## 0.1.0 – 2026-07-05

Initial release, published as `Vensas.Aspire.Hosting.Kamal` (the `Aspire.` package
ID prefix is reserved by Microsoft on NuGet.org).

- `AddKamalEnvironment(...)`: Kamal compute environment for Aspire 13.4+ built on the
  pipeline API (`aspire publish` / `aspire deploy`).
- Emits `config/deploy.yml` (plus `deploy.<name>.yml` per additional app), `.kamal/secrets`
  with dotenv interpolation and zero literal secrets, generated multi-stage Dockerfiles for
  project resources, and a README describing the first-deploy steps.
- Container resources are published as Kamal accessories (env, volumes, entrypoint,
  external ports); secret parameters and connection strings are routed through
  `env.secret`.
- `PublishAsKamalService` / `PublishAsKamalAccessory` customization hooks over the typed
  `deploy.yml` model; environment-level fluent config (`WithServers`, `WithRegistry`,
  `WithProxyHostSuffix`, `ConfigureDeployConfig`).
- `aspire deploy` integration that runs `kamal deploy` per generated config when the CLI
  is available.
- CI pipeline: PRs and pushes to `main` are built and tested; merges to `main`
  publish the package to NuGet.org via Trusted Publishing (OIDC, no stored API
  key). Duplicate versions are skipped, so bumping `<Version>` in the csproj
  triggers a release.
- NuGet package metadata: README, project/repository URL.
- Dependabot monitors NuGet packages and GitHub Actions weekly.
- NuGet lock files (`packages.lock.json`) for all projects; CI restores in
  locked mode so builds fail if the dependency graph drifts from the lock files.
