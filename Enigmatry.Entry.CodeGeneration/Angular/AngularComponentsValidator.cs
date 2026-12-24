using Enigmatry.Entry.CodeGeneration.Configuration;
using Enigmatry.Entry.CodeGeneration.Configuration.Form;
using Enigmatry.Entry.CodeGeneration.Configuration.List;
using Enigmatry.Entry.CodeGeneration.Rendering;
using JetBrains.Annotations;
using Microsoft.Extensions.Logging;

namespace Enigmatry.Entry.CodeGeneration.Angular;

[UsedImplicitly]
public class AngularComponentsValidator(ILogger<AngularComponentsValidator> logger) : IComponentsValidator
{
    public void Validate(CodeGeneratorOptions options, IEnumerable<IComponentModel> components)
    {
        var signalsComponents = components.Where(component => component.UsesSignals(options)).ToList();

        foreach (var warning in signalsComponents.OfType<FormComponentModel>().SelectMany(SignalsFormComponentValidator.FindWarnings))
        {
            logger.LogWarning("{ValidationWarning}", warning);
        }

        var errors = signalsComponents.SelectMany(component => FindErrors(component, options)).ToList();
        if (errors.Count > 0)
        {
            throw new InvalidOperationException(
                $"No files were generated because of {errors.Count} configuration error(s):{Environment.NewLine}" +
                String.Join(Environment.NewLine, errors.Select(error => $" - {error}")));
        }
    }

    private static IEnumerable<string> FindErrors(IComponentModel component, CodeGeneratorOptions options) => component switch
    {
        FormComponentModel formComponent => SignalsFormComponentValidator.FindErrors(formComponent, options),
        ListComponentModel listComponent => SignalsListComponentValidator.FindErrors(listComponent, options),
        _ => []
    };
}
