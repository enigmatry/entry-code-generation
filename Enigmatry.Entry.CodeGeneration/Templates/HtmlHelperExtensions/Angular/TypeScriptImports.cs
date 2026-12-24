namespace Enigmatry.Entry.CodeGeneration.Templates.HtmlHelperExtensions.Angular;

internal static class TypeScriptImports
{
    internal static IEnumerable<(string Symbol, string Path)> From(string path, params string[] symbols) =>
        symbols.Select(symbol => (symbol, path));

    internal static string ToImportStatements(this IEnumerable<(string Symbol, string Path)> imports) =>
        String.Concat(imports
            .GroupBy(import => import.Path)
            .Select(pathGroup =>
                $"import {{ {String.Join(", ", pathGroup.Select(import => import.Symbol).Distinct())} }} from '{pathGroup.Key.EscapeTsSingleQuoted()}';\r\n"));
}
