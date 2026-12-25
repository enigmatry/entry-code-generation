using Enigmatry.Entry.CodeGeneration.Configuration;
using Enigmatry.Entry.CodeGeneration.Configuration.Form;
using Enigmatry.Entry.CodeGeneration.Configuration.List;
using Enigmatry.Entry.CodeGeneration.Rendering;
using JetBrains.Annotations;

namespace Enigmatry.Entry.CodeGeneration.Angular;

[UsedImplicitly]
public class AngularComponentsValidator(CodeGeneratorOptions renderingOptions) : IComponentsValidator
{
    public void Validate(CodeGeneratorOptions options, IEnumerable<IComponentModel> components)
    {
        var errors = components
            .Where(component => component.UsesSignals(options))
            .SelectMany(component => FindErrors(component, renderingOptions))
            .ToList();

        if (errors.Count > 0)
        {
            throw new InvalidOperationException(
                $"No files were generated because of {errors.Count} configuration error(s):{Environment.NewLine}" +
                String.Join(Environment.NewLine, errors.Select(error => $" - {error}")));
        }
    }

    public IReadOnlyList<string> FindWarnings(CodeGeneratorOptions options, IComponentModel component) =>
        component is FormComponentModel formComponent && component.UsesSignals(options)
            ? SignalsFormComponentValidator.FindWarnings(formComponent)
            : [];

    private static IEnumerable<string> FindErrors(IComponentModel component, CodeGeneratorOptions options) => component switch
    {
        FormComponentModel formComponent => SignalsFormComponentValidator.FindErrors(formComponent, options),
        ListComponentModel listComponent => SignalsListComponentValidator.FindErrors(listComponent, options),
        _ => []
    };
}
