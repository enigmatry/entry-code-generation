namespace Enigmatry.Entry.CodeGeneration.Configuration;

/// <summary>
/// An Angular import (symbol + module path) that provides a component rendered by a generated
/// standalone component: a form control's element or a list column's custom cell. Used by the
/// signals templates, which validate it before generating any file.
/// </summary>
public class ComponentImport
{
    public ComponentImport(string symbol, string path)
    {
        Symbol = symbol;
        Path = path;
    }

    public string Symbol { get; }
    public string Path { get; }
}
