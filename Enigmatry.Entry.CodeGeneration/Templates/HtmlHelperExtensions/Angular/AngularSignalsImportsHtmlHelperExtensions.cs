using Enigmatry.Entry.CodeGeneration.Configuration.Form;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Enigmatry.Entry.CodeGeneration.Templates.HtmlHelperExtensions.Angular;

public static class AngularSignalsImportsHtmlHelperExtensions
{
    public static IHtmlContent ImportStatements(this IHtmlHelper htmlHelper, FormComponentModel model, string apiClientTsImportPath) =>
        htmlHelper.Raw(model.TemplateImports(apiClientTsImportPath).ToImportStatements());

    public static string AngularImportsList(this FormComponentModel model) =>
        String.Join(", ", new[] { "ReactiveFormsModule" }
            .Concat(model.MaterialImports().Select(import => import.Symbol)));
}
