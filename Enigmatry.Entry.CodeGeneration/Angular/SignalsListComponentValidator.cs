using Enigmatry.Entry.CodeGeneration.Configuration.List;
using Enigmatry.Entry.CodeGeneration.Templates.HtmlHelperExtensions.Angular;

namespace Enigmatry.Entry.CodeGeneration.Angular;

/// <summary>
/// Finds list configurations the signals templates cannot generate a valid standalone component
/// for. Only runs for the signals path; the deprecated templates rely on the feature module to
/// provide custom cell components.
/// </summary>
public static class SignalsListComponentValidator
{
    public static IReadOnlyList<string> FindErrors(ListComponentModel model, CodeGeneratorOptions options) =>
        model.Columns
            .Where(column => column.HasCustomCellComponent && column.CustomCellComponentImport == null)
            .Select(column =>
                $"Column '{column.Property}' on component '{model.ComponentInfo.Name}' renders the custom cell component " +
                $"'{column.CustomCellComponent}', but no import is configured. Add .WithImport(\"<ComponentSymbol>\", \"<module-path>\") " +
                $"to the column so the generated standalone component can import it.")
            .Concat(model.Columns
                .Where(column => column.HasCustomCellComponent && column.CustomCellComponentImport != null)
                .SelectMany(column => column.CustomCellComponentImport!.InvalidImportErrors($"Column '{column.Property}' on component '{model.ComponentInfo.Name}'")))
            .Concat(model.TemplateImports(options.ApiClientTsImportPath).SymbolConflictErrors(model.ComponentInfo.Name))
            .ToList();
}
