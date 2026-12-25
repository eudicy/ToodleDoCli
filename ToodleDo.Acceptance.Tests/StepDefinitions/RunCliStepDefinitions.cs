using System.Diagnostics;

namespace ToodleDo.Acceptance.Tests.StepDefinitions;

[Binding]
public sealed class RunCliStepDefinitions
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(30);

    private int _exitCode = -1;

    [When("the user runs the CLI")]
    public async Task WhenTheUserRunsTheCli()
    {
        var executable = OperatingSystem.IsWindows() ? "toodledocli.exe" : "toodledocli";
        // CI sets TOODLEDOCLI_PATH to run the scenarios against the Native AOT
        // binary, which can fail where the build output next to the tests works.
        var path = Environment.GetEnvironmentVariable("TOODLEDOCLI_PATH")
            ?? Path.Combine(AppContext.BaseDirectory, executable);

        using var process = Process.Start(path);
        using var cancellation = new CancellationTokenSource(Timeout);
        try
        {
            await process.WaitForExitAsync(cancellation.Token);
        }
        catch (OperationCanceledException)
        {
            process.Kill(entireProcessTree: true);
            throw;
        }

        _exitCode = process.ExitCode;
    }

    [Then("the exit code is {int}")]
    public void ThenTheExitCodeIs(int expected)
    {
        Assert.Equal(expected, _exitCode);
    }
}
