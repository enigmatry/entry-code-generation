using Enigmatry.Entry.CodeGeneration.Configuration;
using Enigmatry.Entry.CodeGeneration.Configuration.List;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Enigmatry.Entry.CodeGeneration.Templates.HtmlHelperExtensions.Angular;

public static class AngularSignalsListImportsHtmlHelperExtensions
{
    public static IHtmlContent CustomCellComponentImportStatements(this IHtmlHelper htmlHelper, ListComponentModel model) =>
        htmlHelper.Raw(String.Concat(model.CustomCellComponentImports()
            .GroupBy(import => import.Path)
            .Select(pathGroup => $"import {{ {String.Join(", ", pathGroup.Select(import => import.Symbol).Distinct())} }} from '{pathGroup.Key.EscapeTsSingleQuoted()}';\r\n")));

    public static string AngularImportsList(this ListComponentModel model) =>
        String.Join(", ", new[] { "EntryTableComponent" }
            .Concat(model.CustomCellComponentImports().Select(import => import.Symbol))
            .Distinct());

    internal static IEnumerable<ComponentImport> CustomCellComponentImports(this ListComponentModel model) =>
        model.Columns
            .Where(column => column.HasCustomCellComponent && column.CustomCellComponentImport != null)
            .Select(column => column.CustomCellComponentImport!);
}
