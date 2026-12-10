using Enigmatry.Entry.CodeGeneration.Angular;
using Enigmatry.Entry.CodeGeneration.Configuration;
using Enigmatry.Entry.CodeGeneration.Configuration.Builder;
using Enigmatry.Entry.CodeGeneration.Configuration.List;
using Enigmatry.Entry.CodeGeneration.Rendering;
using Enigmatry.Entry.CodeGeneration.Tests.Angular.Mocks;
using NUnit.Framework;
using Shouldly;

namespace Enigmatry.Entry.CodeGeneration.Tests.Angular;

internal sealed class AngularModuleGeneratorFixture : CodeGenerationFixtureBase
{
    [TestCase(true, null, false)]
    [TestCase(true, false, true)]
    [TestCase(false, null, true)]
    [TestCase(false, true, false)]
    public async Task ModuleIsGeneratedOnlyWhenAComponentUsesFormlyTemplates(bool optionsWithSignals, bool? componentWithSignals, bool moduleGenerated)
    {
        _options.WithSignals = optionsWithSignals;

        await GenerateFeature(CreateList("MockList", componentWithSignals));

        GeneratedFiles().Any(IsModuleFile).ShouldBe(moduleGenerated);
    }

    [Test]
    public async Task ModuleOfAMixedFeatureDeclaresOnlyItsFormlyComponents()
    {
        var signalsList = CreateList("SignalsList", true);
        var formlyList = CreateList("FormlyList", false);

        await GenerateFeature(signalsList, formlyList);

        var module = GeneratedModule();
        module.ShouldContain(formlyList.AngularComponentName());
        module.ShouldNotContain(signalsList.AngularComponentName());
    }

    [Test]
    public async Task ModuleOfAMixedFeatureKeepsTheModulesRequiredByItsSignalsComponents()
    {
        var signalsList = CreateList("SignalsList", true, component => component.Feature().RequiresModules("ReportsSharedModule", "src/app/reports/reports-shared.module"));
        var formlyList = CreateList("FormlyList", false);

        await GenerateFeature(signalsList, formlyList);

        GeneratedModule().ShouldContain("ReportsSharedModule");
    }

    private Task GenerateFeature(params IComponentModel[] components) =>
        GetService<IModuleGenerator>().GenerateAsync(_options, new FeatureModule("Test", components));

    private List<(string Path, string Contents)> GeneratedFiles() => ((InMemoryTemplateWriter)GetService<ITemplateWriter>()).FilesToWrite;

    private string GeneratedModule() => GeneratedFiles().Single(IsModuleFile).Contents;

    private static bool IsModuleFile((string Path, string Contents) file) => file.Path.EndsWith("-generated.module.ts", StringComparison.Ordinal);

    private static ListComponentModel CreateList(string name, bool? withSignals, Action<ComponentInfoBuilder>? configureComponent = null)
    {
        var builder = new ListComponentBuilder<ListMock.Item>();
        if (withSignals.HasValue)
        {
            builder.WithSignals(withSignals.Value);
        }

        var component = builder.Component().HasName(name).BelongsToFeature("Test");
        configureComponent?.Invoke(component);
        builder.Column(x => x.Name);
        return builder.Build();
    }
}
