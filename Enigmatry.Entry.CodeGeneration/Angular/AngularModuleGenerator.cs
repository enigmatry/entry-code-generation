using Enigmatry.Entry.CodeGeneration.Configuration;
using Enigmatry.Entry.CodeGeneration.Rendering;
using Humanizer;
using JetBrains.Annotations;
using Microsoft.Extensions.Logging;

namespace Enigmatry.Entry.CodeGeneration.Angular;

[UsedImplicitly]
public class AngularModuleGenerator(IComponentGenerator componentGenerator, ITemplateRenderer templateRenderer,
    AngularSettings angularSettings, IComponentsValidator componentsValidator, ILogger<AngularModuleGenerator> logger) : IModuleGenerator
{
    private const string MigrationGuideUrl = "https://github.com/enigmatry/entry-code-generation/blob/master/MIGRATION.md";

    public async Task GenerateAsync(CodeGeneratorOptions options, IFeatureModule module)
    {
        componentsValidator.Validate(options, module.Components);

        var directory = Path.Combine(options.OutputDirectory, module.Name.Kebaberize(), "generated");

        logger.LogInformation("Generating {ModuleName} feature module", module.Name);

        foreach (var component in module.Components)
        {
            logger.LogInformation(" Generating {ComponentName} component", component.ComponentInfo.Name);
            await componentGenerator.GenerateAsync(options, directory, component);
        }

        var formlyComponents = module.Components.Where(component => !component.UsesSignals(options)).ToList();
        if (formlyComponents.Count == 0)
        {
            WarnAboutLeftoverModuleFiles(options, module, directory);
            return;
        }

        logger.LogWarning("Feature {ModuleName} still generates {ComponentNames} through the deprecated Formly templates, which codegen 23 removes. See {MigrationGuideUrl}",
            module.Name, String.Join(", ", formlyComponents.Select(component => component.ComponentInfo.Name)), MigrationGuideUrl);

        var formlyModule = new FeatureModule(module.Name, formlyComponents, module.Imports);
        foreach (var (templateInfo, filePath) in ModuleFiles(module, directory))
        {
            await templateRenderer.RenderAndSaveToFileAsync(templateInfo.TemplatePath, formlyModule, filePath);

            logger.LogInformation("  {FileName} generated", Path.GetFileName(filePath));
        }
    }

    private void WarnAboutLeftoverModuleFiles(CodeGeneratorOptions options, IFeatureModule module, string directory)
    {
        if (options.Component.HasContent())
        {
            return;
        }

        foreach (var (_, filePath) in ModuleFiles(module, directory).Where(moduleFile => File.Exists(moduleFile.FilePath)))
        {
            logger.LogWarning("{FilePath} is no longer generated because every component of feature {ModuleName} uses the signals output. " +
                "Delete it and import the components directly.", filePath, module.Name);
        }
    }

    private IEnumerable<(TemplateInfo TemplateInfo, string FilePath)> ModuleFiles(IFeatureModule module, string directory) =>
        angularSettings.GetModuleTemplates()
            .Select(templateInfo => (templateInfo, Path.Combine(directory, templateInfo.FileNamingPattern.FormatWith(module.Name.Kebaberize()))));
}
