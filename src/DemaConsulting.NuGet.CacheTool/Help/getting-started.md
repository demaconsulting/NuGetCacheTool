---
title: Getting started
summary: Install the tool, cache a first package, and find the other topics.
aliases:
  - start
  - quickstart
  - examples
  - install
tags:
  - tutorial
order: 1
see-also:
  - caching
  - nuget-config
  - command-line
examples:
  - name: install-local
    kind: snippet
    language: shell
    save-as: install-local.sh
    description: Add the tool to the tool manifest of a repository.
    content: |
      dotnet new tool-manifest
      dotnet tool install --local DemaConsulting.NuGet.CacheTool
  - name: ci-steps
    kind: snippet
    language: yaml
    save-as: ci-steps.yaml
    description: GitHub Actions steps that set up .NET and cache packages with the tool.
    content: |
      - name: Check out the repository
        uses: actions/checkout@v4
      - name: Set up .NET 10
        uses: actions/setup-dotnet@v4
        with:
          dotnet-version: 10.x
      - name: Restore the local .NET tools
        run: dotnet tool restore
      - name: Cache the packages
        run: dotnet {{tool}} Newtonsoft.Json:13.0.3 NuGet.Common:6.12.1
        env:
          NUGET_PACKAGES: ${{ github.workspace }}/.offline-cache
  - name: version
    kind: command
    language: shell
    description: Print the version and exit.
    content: '{{tool}} --version'
  - name: validate
    kind: snippet
    language: shell
    save-as: validate.sh
    description: Run the built-in self-tests; needs a NuGet feed.
    content: |
      dotnet {{tool}} --validate
  - name: first-cache
    kind: snippet
    language: shell
    save-as: first-cache.sh
    description: Cache one package from nuget.org and print its folder.
    content: |
      dotnet {{tool}} Newtonsoft.Json:13.0.3
  - name: topic
    kind: command
    language: shell
    description: Print a help topic, here the list of options.
    content: '{{tool}} help command-line'
    expect: '--results'
---
{{tool}} caches NuGet packages in the global packages folder and prints the folder of each one, so a build can use
files from it. Apart from the packages, it writes only the files that options name (creating their folders) and a
`tmp-...` folder that --validate creates in the current folder and deletes.

1. Install it in your repository as a local tool (needs the .NET 10 SDK or later). A local tool runs as
   `dotnet {{tool}}`, as in every command below:

   ```shell
   dotnet new tool-manifest
   dotnet tool install --local DemaConsulting.NuGet.CacheTool
   ```

2. Check it. The first command prints the version. The second runs the built-in self-tests and exits 0 when all
   pass; it downloads a small package, so it needs nuget.org or another feed that has it (more in
   [[self-validation]]):

   ```shell
   dotnet {{tool}} --version
   dotnet {{tool}} --validate
   ```

3. Cache a package. Give each package as ID:VERSION, with an exact version. The tool downloads it from nuget.org,
   unless it is already cached, and prints its folder (more in [[caching]]):

   ```shell
   dotnet {{tool}} Newtonsoft.Json:13.0.3
   ```

   Only the packages that you name are cached, not their dependencies. The feeds, credentials, and cache folder
   come from your NuGet configuration (more in [[nuget-config]], which also shows an offline setup with a local
   feed folder).

The other topics and the command examples write commands as `{{tool}} ...`, the global form; with a local tool,
start them with `dotnet {{tool}}`. Print any topic with `{{tool}} help TOPIC`, find one with
`{{tool}} help --search WORDS`, and add --json to get any help answer as JSON.

## Install details

Skip `dotnet new tool-manifest` when .config/dotnet-tools.json already exists, and commit that file.
`dotnet tool install` and `dotnet tool restore` read the nuget.config of the repository: when it clears the sources
or maps packages away from nuget.org, install the tool from outside the repository, or map
DemaConsulting.NuGet.CacheTool to nuget.org.

In GitHub Actions, set up .NET 10 with actions/setup-dotnet, run `dotnet tool restore`, and then run
`dotnet {{tool}}` with NUGET_PACKAGES set to an absolute folder on that step only (full steps: [[#ci-steps]]; more
in [[nuget-config]]).

For one machine, install it globally and run it as {{tool}}, without the `dotnet` prefix:

```shell
dotnet tool install -g DemaConsulting.NuGet.CacheTool
```

This help describes {{tool}} {{version}}.
