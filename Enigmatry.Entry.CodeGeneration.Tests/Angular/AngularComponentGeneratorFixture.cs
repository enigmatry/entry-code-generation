using Enigmatry.Entry.CodeGeneration.Configuration.List;
using Enigmatry.Entry.CodeGeneration.Rendering;
using Enigmatry.Entry.CodeGeneration.Tests.Angular.Mocks;
using NUnit.Framework;
using Shouldly;

namespace Enigmatry.Entry.CodeGeneration.Tests.Angular;

internal sealed class AngularComponentGeneratorFixture : CodeGenerationFixtureBase
{
    [Test]
    public async Task DeprecatedListWithCustomCellWithoutImportGenerates()
    {
        var generator = GetService<IComponentGenerator>();

        await generator.GenerateAsync(_options, "output", CreateListWithCustomCellWithoutImport(withSignals: false));

        ((InMemoryTemplateWriter)GetService<ITemplateWriter>()).FilesToWrite.ShouldNotBeEmpty();
    }

    [Test]
    public async Task SignalsListWithCustomCellWithoutImportThrows()
    {
        var generator = GetService<IComponentGenerator>();

        var exception = await Should.ThrowAsync<InvalidOperationException>(
            () => generator.GenerateAsync(_options, "output", CreateListWithCustomCellWithoutImport(withSignals: true)));

        exception.Message.ShouldContain("WithImport");
    }

    private static ListComponentModel CreateListWithCustomCellWithoutImport(bool withSignals)
    {
        var builder = new ListComponentBuilder<ListMock.Item>().WithSignals(withSignals);
        builder.Component().HasName("MockList").BelongsToFeature("Test");
        builder.Column(x => x.Name).WithCustomComponent("custom-cell");
        return builder.Build();
    }
}
