using System.CommandLine;
using Enigmatry.Entry.CodeGeneration.Tools;
using NUnit.Framework;
using Shouldly;

namespace Enigmatry.Entry.CodeGeneration.Tests.Tools;

[Category("unit")]
internal sealed class GenerationCommandFixture
{
    [TestCase("", true)]
    [TestCase("--signals", true)]
    [TestCase("--signals true", true)]
    [TestCase("--signals false", false)]
    [TestCase("-sig false", false)]
    public async Task SignalsOptionIsBound(string signalsArguments, bool expectedSignals)
    {
        var arguments = await Bind($"-sa source.dll -dd output {signalsArguments}");

        arguments.Signals.ShouldBe(expectedSignals);
    }

    [Test]
    public async Task EveryOptionIsBoundToItsArgument()
    {
        var arguments = await Bind("-sa source.dll -dd output -c UserList -f Users -vlp src/validators -i -stc --signals false");

        arguments.ShouldBe(new GenerationArguments("source.dll", "output", "UserList", "Users", "src/validators", true, true, false));
    }

    [Test]
    public async Task OmittedOptionsGetTheirDefaults()
    {
        var arguments = await Bind("-sa source.dll -dd output");

        arguments.ShouldBe(new GenerationArguments("source.dll", "output", "", "", "src/app/shared/validators/custom-validators", false, false, true));
    }

    private static async Task<GenerationArguments> Bind(string commandLine)
    {
        GenerationArguments? boundArguments = null;
        var command = new GenerationCommand(arguments =>
        {
            boundArguments = arguments;
            return Task.FromResult(0);
        }).Create();

        var exitCode = await command.InvokeAsync(commandLine);

        exitCode.ShouldBe(0);
        return boundArguments.ShouldNotBeNull();
    }
}
