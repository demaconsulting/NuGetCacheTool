// Copyright (c) DEMA Consulting
// 
// Permission is hereby granted, free of charge, to any person obtaining a copy
// of this software and associated documentation files (the "Software"), to deal
// in the Software without restriction, including without limitation the rights
// to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
// copies of the Software, and to permit persons to whom the Software is
// furnished to do so, subject to the following conditions:
// 
// The above copyright notice and this permission notice shall be included in all
// copies or substantial portions of the Software.
// 
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
// IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
// FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
// AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
// LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
// OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
// SOFTWARE.

using System.Reflection;
using DemaConsulting.NuGet.CacheTool.Cli;
using DemaConsulting.NuGet.CacheTool.SelfTest;
using DemaConsulting.NuGet.Caching;
using NuGet.Configuration;

namespace DemaConsulting.NuGet.CacheTool;

/// <summary>
///     Main program entry point for the NuGet Cache Tool.
/// </summary>
internal static class Program
{
    /// <summary>
    ///     Gets the application version string.
    /// </summary>
    /// <returns>
    ///     A non-null, non-empty version string reflecting the semantic version of the tool.
    /// </returns>
    /// <remarks>
    ///     The fallback chain is: <c>AssemblyInformationalVersionAttribute</c> (set at build time
    ///     by the CI/CD pipeline) → <c>AssemblyVersion</c> → <c>"0.0.0"</c> if neither attribute
    ///     is available. In normal builds the informational version is always populated.
    /// </remarks>
    public static string Version
    {
        get
        {
            // Get the assembly containing this program
            var assembly = typeof(Program).Assembly;

            // Try to get version from assembly attributes, fallback to AssemblyVersion, or default to 0.0.0
            return assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion
                   ?? assembly.GetName().Version?.ToString()
                   ?? "0.0.0";
        }
    }

    /// <summary>
    ///     Main entry point for the NuGet Cache Tool.
    /// </summary>
    /// <remarks>
    ///     The <c>help</c> command is answered first, by <see cref="HelpCommand"/>, before the
    ///     command-line options are parsed: <c>help</c> is a command and not an option, so
    ///     <see cref="Context.Create"/> would reject it. Its exit code is returned as is.
    ///     Expected failures (see <see cref="IsExpectedError"/>) have their messages written to stderr as
    ///     <c>Error: {message}</c>, and exit code 1 is returned without a stack trace. Any other exception
    ///     is written to stderr and then re-thrown so that the runtime can record it in event logs.
    /// </remarks>
    /// <param name="args">Command-line arguments.</param>
    /// <returns>Exit code: 0 for success, non-zero for failure.</returns>
    internal static int Main(string[] args)
    {
        try
        {
            // Answer the help command before the options are parsed
            if (HelpCommand.Default.TryRun(args, out var helpExitCode))
            {
                return helpExitCode;
            }

            // Create context from command-line arguments
            using var context = Context.Create(args);

            // Run the program logic
            Run(context);

            // Return the exit code from the context
            return context.ExitCode;
        }
        catch (Exception ex) when (IsExpectedError(ex))
        {
            // Print expected failures (bad arguments, file, configuration, or network problems) and return error code
            Console.Error.WriteLine($"Error: {ex.Message}");
            return 1;
        }
        catch (Exception ex)
        {
            // Print unexpected exceptions to stderr and re-throw to generate event logs
            Console.Error.WriteLine($"Unexpected error: {ex.Message}");
            throw;
        }
    }

    /// <summary>
    ///     Determines whether an exception is an expected failure that is reported as a plain error.
    /// </summary>
    /// <param name="ex">The exception that reached <see cref="Main"/>. Must not be null.</param>
    /// <returns>
    ///     <see langword="true"/> for argument and operation errors, file-system errors
    ///     (<see cref="IOException"/> and its subclasses, <see cref="UnauthorizedAccessException"/>), bad-data
    ///     errors (<see cref="FormatException"/>, <see cref="InvalidDataException"/>), NuGet configuration
    ///     errors (<see cref="NuGetConfigurationException"/>, such as an invalid <c>nuget.config</c> or a
    ///     relative <c>NUGET_PACKAGES</c> path), and network errors (<see cref="HttpRequestException"/>);
    ///     otherwise <see langword="false"/>.
    /// </returns>
    /// <remarks>
    ///     These failures come from what the user supplied or the environment (arguments, files,
    ///     configuration, feeds), so a one-line <c>Error:</c> message and exit code 1 serve the user better
    ///     than a stack trace and a runtime crash code. Stateless and thread-safe.
    /// </remarks>
    internal static bool IsExpectedError(Exception ex) =>
        ex is ArgumentException
            or InvalidOperationException
            or IOException
            or UnauthorizedAccessException
            or FormatException
            or InvalidDataException
            or NuGetConfigurationException
            or HttpRequestException;

    /// <summary>
    ///     Runs the program logic based on the provided context.
    /// </summary>
    /// <param name="context">The context containing command line arguments and program state.</param>
    /// <remarks>
    ///     Applies a four-level priority ordering: version → banner+help → banner+validate → banner+tool.
    ///     This ensures that <c>--version</c> produces clean output without a banner, and
    ///     <c>--help</c> produces banner and usage without executing tool logic, regardless of
    ///     any other flags that may be present.
    /// </remarks>
    public static void Run(Context context)
    {
        // Priority 1: Version query
        if (context.Version)
        {
            context.WriteLine(Version);
            return;
        }

        // Print application banner
        PrintBanner(context);

        // Priority 2: Help
        if (context.Help)
        {
            PrintHelp(context);
            return;
        }

        // Priority 3: Self-Validation
        if (context.Validate)
        {
            Validation.Run(context);
            return;
        }

        // Priority 4: Main tool functionality
        RunToolLogic(context);
    }

    /// <summary>
    ///     Prints the application banner.
    /// </summary>
    /// <param name="context">The context for output.</param>
    private static void PrintBanner(Context context)
    {
        context.WriteLine($"NuGet Cache Tool version {Version}");
        context.WriteLine("Copyright (c) DEMA Consulting");
        context.WriteLine("");
    }

    /// <summary>
    ///     Prints usage information, ending with a pointer to the built-in help topics.
    /// </summary>
    /// <param name="context">The context for output.</param>
    private static void PrintHelp(Context context)
    {
        context.WriteLine($"Usage: {HelpCommand.ToolName} [options]");
        context.WriteLine($"       {HelpCommand.ToolName} help [topic]");
        context.WriteLine("");
        context.WriteLine("Options:");
        context.WriteLine("  -v, --version              Display version information");
        context.WriteLine("  -?, -h, --help             Display this help message");
        context.WriteLine("  --silent                   Suppress console output");
        context.WriteLine("  --validate                 Run self-validation");
        context.WriteLine("  --results <file>           Write validation results to file (.trx or .xml)");
        context.WriteLine("  --log <file>               Write output to log file");
        context.WriteLine("  [package]:[version]        Cache the specified NuGet package");
        context.WriteLine("");
        context.WriteLine(HelpCommand.Default.Footer);
    }

    /// <summary>
    ///     Runs the main tool logic, caching all packages specified in the context.
    /// </summary>
    /// <param name="context">The context containing command line arguments and program state.</param>
    private static void RunToolLogic(Context context)
    {
        // Process each package specified on the command line
        foreach (var package in context.Packages)
        {
            // Split the package argument into package ID and version
            // Defensively validate format in case the Context invariant is ever violated.
            var colonIndex = package.IndexOf(':');
            if (colonIndex <= 0 || colonIndex >= package.Length - 1)
            {
                context.WriteError($"Error: Invalid package format '{package}'. Expected [package-name]:[version].");
                continue;
            }

            var packageId = package[..colonIndex];
            var version = package[(colonIndex + 1)..];

            try
            {
                // Ensure the package is cached and report its path.
                // GetAwaiter().GetResult() is safe here because this is a console application
                // with no synchronization context that could cause a deadlock.
                var path = NuGetCache.EnsureCachedAsync(packageId, version).GetAwaiter().GetResult();
                context.WriteLine(path);
            }
            catch (InvalidOperationException ex)
            {
                // Report the caching error and continue with remaining packages
                context.WriteError($"Error caching {package}: {ex.Message}");
            }
        }
    }
}
