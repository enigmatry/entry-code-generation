using Enigmatry.Entry.CodeGeneration.Configuration.Form;

namespace Enigmatry.Entry.CodeGeneration.Templates.HtmlHelperExtensions.Angular;

internal static class AngularSignalsFormTemplateImports
{
    internal static IReadOnlyList<(string Symbol, string Path)> TemplateImports(this FormComponentModel model, string apiClientTsImportPath)
    {
        var hasDynamicSelects = model.HasDynamicSelectControls();
        var materialImports = model.MaterialImports();

        return TypeScriptImports.From("@angular/core",
                "ChangeDetectionStrategy", "Component", "computed", "effect", "inject", "input", "LOCALE_ID", "model", "output", "signal", "TemplateRef")
            .Concat(hasDynamicSelects
                ? TypeScriptImports.From("@angular/core/rxjs-interop", "toObservable", "toSignal")
                : TypeScriptImports.From("@angular/core/rxjs-interop", "toSignal"))
            .Concat(model.HasControlValueHelperMethods() ? TypeScriptImports.From("@angular/forms", "AbstractControl") : [])
            .Concat(TypeScriptImports.From("@angular/forms", "FormArray", "FormControl", "FormGroup", "ReactiveFormsModule", "Validators"))
            .Concat(materialImports.Where(import => import.Path != AngularSignalsMaterialImports.EntryFormPackage))
            .Concat(TypeScriptImports.From(apiClientTsImportPath, $"I{model.ComponentInfo.ModelType}"))
            .Concat(TypeScriptImports.From(AngularSignalsMaterialImports.EntryFormPackage,
                "IFieldExpressionDictionary", "IFieldPropertyExpressionDictionary", "SelectConfiguration", "sortOptions"))
            .Concat(model.HasAnyAsyncValidators() ? TypeScriptImports.From(AngularSignalsMaterialImports.EntryFormPackage, "ENTRY_ASYNC_VALIDATOR_RESOLVER") : [])
            .Concat(materialImports.Where(import => import.Path == AngularSignalsMaterialImports.EntryFormPackage))
            .Concat(hasDynamicSelects ? TypeScriptImports.From("rxjs", "Observable", "of", "switchMap") : [])
            .ToList();
    }
}
