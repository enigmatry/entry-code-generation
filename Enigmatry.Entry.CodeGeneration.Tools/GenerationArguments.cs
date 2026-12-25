namespace Enigmatry.Entry.CodeGeneration.Tools;

internal sealed record GenerationArguments(
    string SourceAssembly,
    string DestinationDirectory,
    string Component,
    string Feature,
    string ValidatorsPath,
    bool EnableI18N,
    bool StandaloneComponents,
    bool Signals);
