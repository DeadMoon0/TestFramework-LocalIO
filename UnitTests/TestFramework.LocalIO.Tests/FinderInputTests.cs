using System.Threading.Tasks;
using TestFramework.Core.Exceptions;
using TestFramework.Core.Steps.Options;
using TestFramework.Core.Timelines;
using TestFramework.Core.Variables;
using Xunit;

namespace TestFramework.LocalIO.Tests;

/// <summary>
/// The folder finder declares the variable its folder comes from, so a find is planned with it.
/// </summary>
public sealed class FinderInputTests
{
    [Fact]
    public void AFolderFinderDeclaresItsFolder()
    {
        StepIOContract contract = new();

        new FileArtifactFolderFinder(Var.Ref<string>("drop")).DeclareIO(contract);

        StepIOEntry input = Assert.Single(contract.Inputs);
        Assert.Equal(("drop", typeof(string), true), (input.Key, input.DeclaredType, input.Required));
    }

    [Fact]
    public async Task AFolderNobodyProducesIsRefusedWhileTheRunIsPlanned()
    {
        IOContractViolationException violation = await Assert.ThrowsAsync<IOContractViolationException>(() =>
            Timeline.Create()
                .FindArtifacts("dropped", new FileArtifactFolderFinder(Var.Ref<string>("drop")))
                .Build()
                .SetupRun()
                .RunAsync(_ => { }));

        Assert.Contains("'drop'", violation.Message, System.StringComparison.Ordinal);
    }
}
