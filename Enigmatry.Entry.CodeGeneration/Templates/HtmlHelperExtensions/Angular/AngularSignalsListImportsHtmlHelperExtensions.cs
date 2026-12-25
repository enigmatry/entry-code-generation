using Enigmatry.Entry.CodeGeneration.Configuration;
using Enigmatry.Entry.CodeGeneration.Configuration.List;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Enigmatry.Entry.CodeGeneration.Templates.HtmlHelperExtensions.Angular;

public static class AngularSignalsListImportsHtmlHelperExtensions
{
    public static IHtmlContent ImportStatements(this IHtmlHelper htmlHelper, ListComponentModel model, string apiClientTsImportPath) =>
        htmlHelper.Raw(model.TemplateImports(apiClientTsImportPath).ToImportStatements());

    public static string AngularImportsList(this ListComponentModel model) =>
        String.Join(", ", new[] { "EntryTableComponent" }
            .Concat(model.CustomCellComponentImports().Select(import => import.Symbol))
            .Distinct());

    internal static IReadOnlyList<(string Symbol, string Path)> TemplateImports(this ListComponentModel model, string apiClientTsImportPath) =>
        TypeScriptImports.From("@angular/core",
                "ChangeDetectionStrategy", "Component", "computed", "effect", "inject", "input", "output", "TemplateRef", "viewChild")
            .Concat(TypeScriptImports.From("@enigmatry/entry-components/table",
                "ENTRY_TABLE_CONFIGURATION", "EntryTableComponent", "PagedData", "SortDirection", "CellTemplate", "ContextMenuItem",
                "RowContextMenuFormatter", "RowClassFormatter", "RowSelectionFormatter", "ColumnDefinition", "PageEvent", "SortEvent"))
            .Concat(model.CustomCellComponentImports().Select(import => (import.Symbol, import.Path)))
            .Concat(TypeScriptImports.From(apiClientTsImportPath, model.ComponentInfo.ModelType))
            .ToList();

    internal static IEnumerable<ComponentImport> CustomCellComponentImports(this ListComponentModel model) =>
        model.Columns
            .Where(column => column.HasCustomCellComponent && column.CustomCellComponentImport != null)
            .Select(column => column.CustomCellComponentImport!);
}
