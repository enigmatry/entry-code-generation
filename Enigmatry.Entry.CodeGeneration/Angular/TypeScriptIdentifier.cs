using System.Text.RegularExpressions;

namespace Enigmatry.Entry.CodeGeneration.Angular;

internal static class TypeScriptIdentifier
{
    private static readonly Regex IdentifierPattern = new(
        @"^[\p{L}\p{Nl}_$][\p{L}\p{Nl}\p{Mn}\p{Mc}\p{Nd}\p{Pc}$\u200C\u200D]*\z", RegexOptions.CultureInvariant);

    private static readonly HashSet<string> ReservedWords = new(StringComparer.Ordinal)
    {
        "break", "case", "catch", "class", "const", "continue", "debugger", "default", "delete", "do", "else", "enum",
        "export", "extends", "false", "finally", "for", "function", "if", "import", "in", "instanceof", "new", "null",
        "return", "super", "switch", "this", "throw", "true", "try", "typeof", "var", "void", "while", "with",
        "implements", "interface", "let", "package", "private", "protected", "public", "static", "yield",
        "await", "arguments", "eval"
    };

    internal static bool IsValidImportBinding(string? name) =>
        name != null && IdentifierPattern.IsMatch(name) && !ReservedWords.Contains(name);
}
