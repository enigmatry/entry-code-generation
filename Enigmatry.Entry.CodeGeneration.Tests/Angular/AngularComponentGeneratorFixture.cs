using Enigmatry.Entry.CodeGeneration.Configuration.List;
using Enigmatry.Entry.CodeGeneration.Rendering;
using Enigmatry.Entry.CodeGeneration.Tests.Angular.Mocks;
using Microsoft.Extensions.Logging.Abstractions;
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

        GeneratedFiles().ShouldNotBeEmpty();
    }

    [Test]
    public async Task NoFileIsWrittenWhenValidationFails()
    {
        var codeGenerator = new CodeGenerator(GetService<IModuleGenerator>(), new FailingComponentsValidator(), _options, NullLogger<CodeGenerator>.Instance);

        await Should.ThrowAsync<InvalidOperationException>(codeGenerator.Generate);

        GeneratedFiles().ShouldBeEmpty();
    }

    private List<(string Path, string Contents)> GeneratedFiles() => ((InMemoryTemplateWriter)GetService<ITemplateWriter>()).FilesToWrite;

    private static ListComponentModel CreateListWithCustomCellWithoutImport(bool withSignals)
    {
        var builder = new ListComponentBuilder<ListMock.Item>().WithSignals(withSignals);
        builder.Component().HasName("MockList").BelongsToFeature("Test");
        builder.Column(x => x.Name).WithCustomComponent("custom-cell");
        return builder.Build();
    }
}
