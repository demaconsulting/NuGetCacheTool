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

using System.Diagnostics;

namespace DemaConsulting.NuGet.CacheTool.Tests;

/// <summary>
///     Program runner class for integration testing.
/// </summary>
internal static class Runner
{
    /// <summary>
    ///     Runs the specified program and captures its output.
    /// </summary>
    /// <param name="output">Program output (stdout and stderr combined).</param>
    /// <param name="program">Program name or path.</param>
    /// <param name="arguments">Program arguments.</param>
    /// <returns>Program exit code.</returns>
    /// <exception cref="InvalidOperationException">Thrown when process fails to start.</exception>
    public static int Run(out string output, string program, params string[] arguments) =>
        RunInDirectory(out output, null, null, program, arguments);

    /// <summary>
    ///     Runs the specified program in a working directory and captures its output.
    /// </summary>
    /// <param name="output">Program output (stdout and stderr combined).</param>
    /// <param name="workingDirectory">Working directory for the process, or null for the current directory.</param>
    /// <param name="environment">
    ///     Environment variables to set for the process, where a null value removes the variable, or null to keep
    ///     the inherited environment.
    /// </param>
    /// <param name="program">Program name or path.</param>
    /// <param name="arguments">Program arguments.</param>
    /// <returns>Program exit code.</returns>
    /// <exception cref="InvalidOperationException">Thrown when process fails to start.</exception>
    public static int RunInDirectory(
        out string output,
        string? workingDirectory,
        IReadOnlyDictionary<string, string?>? environment,
        string program,
        params string[] arguments)
    {
        // Construct the start information
        var startInfo = new ProcessStartInfo(program)
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        // Set the working directory if one was provided
        if (workingDirectory != null)
        {
            startInfo.WorkingDirectory = workingDirectory;
        }

        // Apply the environment overrides; a null value removes the variable from the process
        if (environment != null)
        {
            foreach (var (name, value) in environment)
            {
                if (value == null)
                {
                    startInfo.Environment.Remove(name);
                }
                else
                {
                    startInfo.Environment[name] = value;
                }
            }
        }

        // Add the arguments
        foreach (var argument in arguments)
        {
            startInfo.ArgumentList.Add(argument);
        }

        // Start the process
        using var process = Process.Start(startInfo) ??
                            throw new InvalidOperationException("Failed to start process");

        // Read output asynchronously to avoid buffer overflow
        var outputTask = process.StandardOutput.ReadToEndAsync();
        var errorTask = process.StandardError.ReadToEndAsync();

        // Wait for the process to exit
        process.WaitForExit();

        // Combine stdout and stderr, save the output and return the exit code
        var stdout = outputTask.GetAwaiter().GetResult();
        var stderr = errorTask.GetAwaiter().GetResult();
        output = stdout + stderr;
        return process.ExitCode;
    }

    /// <summary>
    ///     Extracts the topic table of a help index: the text between the header line and the next blank
    ///     line, so that ids that appear elsewhere in the output (card content, see-also links) are not
    ///     mistaken for index rows.
    /// </summary>
    /// <param name="output">Output of the help verb.</param>
    /// <param name="header">The header line that starts the topic table.</param>
    /// <returns>The lines of the topic table, joined with line feeds.</returns>
    public static string HelpIndexSection(string output, string header)
    {
        // Split into lines, accepting either line ending
        var lines = output.Split('\n').Select(line => line.TrimEnd('\r')).ToList();

        // Find the header line; the table is empty when the header is missing
        var start = lines.FindIndex(line => line.Trim() == header);
        if (start < 0)
        {
            return string.Empty;
        }

        // Take the lines after the header up to the next blank line
        var section = lines.Skip(start + 1).TakeWhile(line => line.Trim().Length > 0);
        return string.Join('\n', section);
    }
}
