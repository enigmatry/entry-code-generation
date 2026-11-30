namespace Enigmatry.Entry.CodeGeneration.Configuration;

/// <summary>
/// An Angular import (symbol + module path) that provides a component rendered by a generated
/// standalone component, added to its imports. Used by the signals templates.
/// </summary>
public class ComponentImport(string symbol, string path)
{
    public string Symbol { get; } = symbol;
    public string Path { get; } = path;
}
