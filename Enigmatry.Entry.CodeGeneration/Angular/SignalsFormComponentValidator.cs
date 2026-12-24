using Enigmatry.Entry.CodeGeneration.Configuration.Form;
using Enigmatry.Entry.CodeGeneration.Configuration.Form.Controls;
using Enigmatry.Entry.CodeGeneration.Configuration.Form.Controls.Array;
using Enigmatry.Entry.CodeGeneration.Templates.HtmlHelperExtensions.Angular;
using Enigmatry.Entry.CodeGeneration.Validation.ValidationRules;

namespace Enigmatry.Entry.CodeGeneration.Angular;

/// <summary>
/// Finds combinations the signals templates cannot generate valid standalone components for,
/// and warnings for configurations that silently lose behavior. Only runs for the signals path;
/// the deprecated Formly templates resolve these at runtime.
/// </summary>
public static class SignalsFormComponentValidator
{
    public static IReadOnlyList<string> FindErrors(FormComponentModel model) =>
        ArrayControlErrors(model)
            .Concat(CustomElementImportErrors(model))
            .Concat(model.AllControlsIncludingArrayItems()
                .Where(control => control.Import != null)
                .SelectMany(control => control.Import!.InvalidImportErrors($"Control '{control.PropertyName}' on component '{model.ComponentInfo.Name}'")))
            .Concat(model.AllControlsIncludingArrayItems()
                .Where(control => control.Import != null)
                .Select(control => control.Import!)
                .SymbolConflictErrors(model.ComponentInfo.Name))
            .Concat(GeneratedMemberNameErrors(model))
            .ToList();

    // A rule that is not 'required' and carries no exact "RuleName: value" template option cannot
    // be turned into a generation-time Angular validator; surface that instead of dropping it silently.
    public static IReadOnlyList<string> FindWarnings(FormComponentModel model) =>
        model.AllControlsIncludingArrayItems()
            .SelectMany(control => control.ValidationRules
                .Where(validationRule => !validationRule.TranslatesToAngularValidator())
                .Select(validationRule =>
                    $"Validation rule '{validationRule.GetRuleName()}' on '{model.ComponentInfo.Name}.{control.PropertyName}' has no " +
                    $"'{validationRule.GetRuleName()}: <value>' template option, so no Angular validator is generated for it. Its error message " +
                    $"only shows if a validator producing that error key is attached at runtime " +
                    $"(e.g. .WithValidators(\"{validationRule.GetRuleName()}\") resolved through ENTRY_ASYNC_VALIDATOR_RESOLVER)."))
            .ToList();

    private static IEnumerable<string> ArrayControlErrors(FormComponentModel model)
    {
        foreach (var array in model.FlatFormControls().OfType<ArrayFormControl>())
        {
            var children = ((FormControlGroup)array.FormControlGroup).FormControls;
            if (children.AllControlsIncludingArrayItems().OfType<ArrayFormControl>().Any())
            {
                yield return $"Array control '{array.PropertyName}' on component '{model.ComponentInfo.Name}' contains a nested array control. " +
                    $"Nested arrays are not supported by the signals templates (item factories and declarations only descend one level).";
            }

            foreach (var autocomplete in children.FlatFormControls().OfType<AutocompleteFormControl>())
            {
                yield return $"Autocomplete controls are not supported inside array items (per-row filtering state cannot be generated). " +
                    $"Property '{array.PropertyName}.{autocomplete.PropertyName}' on component '{model.ComponentInfo.Name}'.";
            }
        }
    }

    private static IEnumerable<string> CustomElementImportErrors(FormComponentModel model) =>
        model.AllControlsIncludingArrayItems()
            .Where(control => (control is RichTextInputFormControl or CustomFormControl) && control.Import == null)
            .Select(control =>
                $"Control '{control.PropertyName}' on component '{model.ComponentInfo.Name}' renders a custom element, " +
                $"but no import is configured. Add .WithImport(\"<ComponentSymbol>\", \"<npm-package>\") to the control " +
                $"so the generated standalone component can import the element.");

    /// <summary>
    /// Finds controls whose generated component members would have the same name — for
    /// example a root select named like an array child select ('addressesCountry' next to
    /// 'addresses[].country'), or a control whose name equals another's name plus a generated
    /// suffix ('regionFiltered' next to the autocomplete 'region', both yielding
    /// regionFilteredOptions). Every emitted member name is registered, because comparing name
    /// prefixes cannot catch the second shape.
    /// </summary>
    private static IEnumerable<string> GeneratedMemberNameErrors(FormComponentModel model)
    {
        var memberOwners = new Dictionary<string, string>(StringComparer.Ordinal);
        var collisions = new List<(string FirstOwner, string SecondOwner, string MemberName)>();

        void Register(string memberName, string propertyPath)
        {
            if (!memberOwners.TryAdd(memberName, propertyPath))
            {
                collisions.Add((memberOwners[memberName], propertyPath, memberName));
            }
        }

        foreach (var entry in model.SelectControlsWithMemberPrefixes())
        {
            var propertyPath = entry.MemberNamePrefix.Length == 0
                ? entry.Select.PropertyName
                : $"{entry.MemberNamePrefix}.{entry.Select.PropertyName}";

            foreach (var memberName in entry.Select.GeneratedMemberNames(entry.MemberNamePrefix))
            {
                Register(memberName, propertyPath);
            }
        }

        foreach (var array in model.FlatFormControls().OfType<ArrayFormControl>())
        {
            foreach (var memberName in array.GeneratedMemberNames())
            {
                Register(memberName, array.PropertyName);
            }
        }

        return collisions
            .GroupBy(collision => (collision.FirstOwner, collision.SecondOwner))
            .Select(owners =>
                $"Controls '{owners.Key.FirstOwner}' and '{owners.Key.SecondOwner}' on component '{model.ComponentInfo.Name}' " +
                $"generate colliding member names ({String.Join(", ", owners.Select(collision => $"'{collision.MemberName}'"))}). " +
                $"Rename one of the properties.");
    }
}
