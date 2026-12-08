using Enigmatry.Entry.CodeGeneration.Configuration;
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
        var generator = GetService<IModuleGenerator>();

        await generator.GenerateAsync(_options, new FeatureModule("Test", [CreateList(componentWithSignals)]));

        ((InMemoryTemplateWriter)GetService<ITemplateWriter>()).FilesToWrite
            .Any(file => file.Path.EndsWith("-generated.module.ts", StringComparison.Ordinal))
            .ShouldBe(moduleGenerated);
    }

    private static ListComponentModel CreateList(bool? withSignals)
    {
        var builder = new ListComponentBuilder<ListMock.Item>();
        if (withSignals.HasValue)
        {
            builder.WithSignals(withSignals.Value);
        }

        builder.Component().HasName("MockList").BelongsToFeature("Test");
        builder.Column(x => x.Name);
        return builder.Build();
    }
}
