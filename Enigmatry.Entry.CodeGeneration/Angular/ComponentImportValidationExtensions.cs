using Enigmatry.Entry.CodeGeneration.Configuration;

namespace Enigmatry.Entry.CodeGeneration.Angular;

internal static class ComponentImportValidationExtensions
{
    internal static IEnumerable<string> SymbolConflictErrors(this IEnumerable<ComponentImport> componentImports, string componentName) =>
        componentImports
            .GroupBy(componentImport => componentImport.Symbol)
            .Select(symbolImports => (Symbol: symbolImports.Key, Paths: symbolImports.Select(componentImport => componentImport.Path).Distinct().ToList()))
            .Where(symbolImports => symbolImports.Paths.Count > 1)
            .Select(symbolImports =>
                $"Symbol '{symbolImports.Symbol}' on component '{componentName}' is imported from more than one path " +
                $"({String.Join(", ", symbolImports.Paths.Select(path => $"'{path}'"))}). Import each symbol from a single path.");
}
