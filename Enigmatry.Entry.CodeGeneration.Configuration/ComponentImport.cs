using System.Text.RegularExpressions;

namespace Enigmatry.Entry.CodeGeneration.Configuration;

/// <summary>
/// An Angular import (symbol + module path) that provides a component rendered by a generated
/// standalone component: a form control's element or a list column's custom cell. Used by the
/// signals templates.
/// </summary>
public class ComponentImport
{
    private static readonly Regex IdentifierPattern = new(@"^[A-Za-z_$][A-Za-z0-9_$]*\z", RegexOptions.CultureInvariant);

    public ComponentImport(string symbol, string path)
    {
        if (symbol == null || !IdentifierPattern.IsMatch(symbol))
        {
            throw new ArgumentException($"The import symbol '{symbol}' is not a valid TypeScript identifier.", nameof(symbol));
        }

        if (String.IsNullOrWhiteSpace(path))
        {
            throw new ArgumentException("The import path must not be empty.", nameof(path));
        }

        Symbol = symbol;
        Path = path;
    }

    public string Symbol { get; }
    public string Path { get; }
}
