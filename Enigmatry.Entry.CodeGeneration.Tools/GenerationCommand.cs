using System.CommandLine;
using System.CommandLine.Invocation;

namespace Enigmatry.Entry.CodeGeneration.Tools;

internal sealed class GenerationCommand(Func<GenerationArguments, Task<int>> generate)
{
    public RootCommand Create()
    {
        var rootCommand = new RootCommand("Generates UI client feature component(s) from configuration(s)")
        {
            new Option<string>(["--source-assembly", "-sa"], "Source assembly file from which component(s) configuration(s) will be read")
            {
                IsRequired = true
            },
            new Option<string>(["--destination-directory", "-dd"], "Destination directory where angular component(s) will be generated")
            {
                IsRequired = true
            },
            new Option<string>(["--component", "-c"], "Single component to be generated"),
            new Option<string>(["--feature", "-f"], "Single feature to be generated"),
            new Option<string>(["--validators-path", "-vlp"], "Destination of custom-validators.ts file"),
            new Option<bool>(["--enable-i18n", "-i"], "Enable i18n"),
            new Option<bool>(["--standalone-components", "-stc"], "With support for standalone components"),
            // No single-char alias: "-s" would make the parser bundle "-sa"/"-stc" as "-s a"/"-s tc".
            new Option<bool>(["--signals", "-sig"], () => true, "Generate signals-based standalone components (default); --signals false generates the deprecated Formly output")
        };
        rootCommand.Handler = CommandHandler.Create(HandleAsync);
        return rootCommand;
    }

    // Parameters are bound to the options BY NAME (CommandHandler.Create), so each parameter
    // must match its option's name — e.g. "signals" for --signals, not "withSignals".
    private Task<int> HandleAsync(
        string sourceAssembly,
        string destinationDirectory,
        string component = "",
        string feature = "",
        string validatorsPath = "src/app/shared/validators/custom-validators",
        bool enableI18N = false,
        bool standaloneComponents = false,
        bool signals = true) =>
        generate(new GenerationArguments(sourceAssembly, destinationDirectory, component, feature, validatorsPath, enableI18N, standaloneComponents, signals));
}
