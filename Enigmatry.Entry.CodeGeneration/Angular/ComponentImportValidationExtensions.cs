using Enigmatry.Entry.CodeGeneration.Configuration;

namespace Enigmatry.Entry.CodeGeneration.Angular;

internal static class ComponentImportValidationExtensions
{
    internal static IEnumerable<string> InvalidImportErrors(this ComponentImport componentImport, string importOwner)
    {
        if (!TypeScriptIdentifier.IsValidImportBinding(componentImport.Symbol))
        {
            yield return $"{importOwner} imports '{componentImport.Symbol}', which is not supported: the symbol must be an ASCII identifier " +
                "(letters, digits, '_' and '$', not starting with a digit) and not a reserved word. Pass the exported name of the component to .WithImport(...).";
        }

        if (String.IsNullOrWhiteSpace(componentImport.Path))
        {
            yield return $"{importOwner} imports '{componentImport.Symbol}' from an empty path. Pass the module path to .WithImport(...).";
        }
    }

    internal static IEnumerable<string> SymbolConflictErrors(this IEnumerable<(string Symbol, string Path)> templateImports, string componentName) =>
        templateImports
            .GroupBy(templateImport => templateImport.Symbol)
            .Select(symbolImports => (Symbol: symbolImports.Key, Paths: symbolImports.Select(templateImport => templateImport.Path).Distinct().ToList()))
            .Where(symbolImports => symbolImports.Paths.Count > 1)
            .Select(symbolImports =>
                $"Symbol '{symbolImports.Symbol}' on component '{componentName}' is imported from more than one path " +
                $"({String.Join(", ", symbolImports.Paths.Select(path => $"'{path}'"))}). Import each symbol from a single path, " +
                "and do not reuse a name the generated component already imports.");
}
