using Enigmatry.Entry.CodeGeneration.Configuration;
using Enigmatry.Entry.CodeGeneration.Configuration.Form;
using Enigmatry.Entry.CodeGeneration.Configuration.Form.Controls;

namespace Enigmatry.Entry.CodeGeneration.Templates.HtmlHelperExtensions.Angular;

internal static class AngularSignalsMaterialImports
{
    internal const string EntryFormPackage = "@enigmatry/entry-form";

    internal static IReadOnlyList<(string Symbol, string Path)> MaterialImports(this FormComponentModel model)
    {
        var controls = model.AllControlsIncludingArrayItems().ToList();

        var usesMatInput = controls.Any(control => control
            is (InputControlBase and not RichTextInputFormControl)
            or AutocompleteFormControl or DatepickerFormControl or DateTimePickerFormControl);

        var imports = new List<(string Symbol, string Path)>
        {
            // The form-buttons ng-container in the view template.
            ("NgTemplateOutlet", "@angular/common")
        };

        if (model.UseReadonlyDisplay)
        {
            imports.AddRange(controls
                .Where(control => control.SupportsReadonlyDisplay() && control is not SelectControlBase)
                .Select(control => control.Formatter?.PipeSymbol())
                .Where(pipeSymbol => pipeSymbol != null)
                .Distinct()
                .Select(pipeSymbol => (pipeSymbol!, "@angular/common")));
        }

        if (controls.OfType<AutocompleteFormControl>().Any())
        {
            imports.Add(("MatAutocompleteModule", "@angular/material/autocomplete"));
        }

        // The default form action buttons always render as mat-button.
        imports.Add(("MatButtonModule", "@angular/material/button"));

        if (controls.Any(control => control is CheckboxFormControl or MultiCheckboxFormControl))
        {
            imports.Add(("MatCheckboxModule", "@angular/material/checkbox"));
        }

        if (controls.OfType<DatepickerFormControl>().Any())
        {
            imports.Add(("MatDatepickerModule", "@angular/material/datepicker"));
        }

        // Always imported: every rendered field can emit <mat-error> (DynamicRequiredError covers
        // controls without a static required rule), and checkbox/radio/multicheckbox/rich-text/custom
        // renderers emit mat-error/mat-hint without a surrounding mat-form-field.
        imports.Add(("MatFormFieldModule", "@angular/material/form-field"));

        if (usesMatInput)
        {
            imports.Add(("MatInputModule", "@angular/material/input"));
        }

        if (controls.OfType<RadioGroupFormControl>().Any())
        {
            imports.Add(("MatRadioModule", "@angular/material/radio"));
        }

        if (controls.Any(control => control is SelectFormControl or MultiSelectFormControl))
        {
            imports.Add(("MatSelectModule", "@angular/material/select"));
        }

        if (controls.OfType<TextareaFormControl>().Any(textarea => textarea.AutoResize))
        {
            imports.Add(("TextFieldModule", "@angular/cdk/text-field"));
        }

        if (controls.Any(control => control.Tooltip.Value.HasContent()))
        {
            imports.Add(("MatTooltipModule", "@angular/material/tooltip"));
        }

        if (controls.OfType<DateTimePickerFormControl>().Any())
        {
            imports.Add(("MatDatetimepickerModule", "@mat-datetimepicker/core"));
        }

        if (model.HasFormattedControls())
        {
            imports.Add(("EntryFieldFormatDirective", EntryFormPackage));
        }

        imports.AddRange(controls
            .Where(control => control.Import != null)
            .Select(control => (control.Import!.Symbol, control.Import!.Path))
            .Distinct());

        return imports;
    }
}
