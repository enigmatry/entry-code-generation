using System.Text.RegularExpressions;
using Enigmatry.Entry.CodeGeneration.Angular;
using Enigmatry.Entry.CodeGeneration.Configuration.Form;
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

    [Test]
    public async Task InvalidSignalsComponentGeneratedDirectlyWritesNoFile()
    {
        var generator = GetService<IComponentGenerator>();

        await Should.ThrowAsync<InvalidOperationException>(() =>
            generator.GenerateAsync(_options, "output", CreateListWithCustomCellWithoutImport(withSignals: true)));

        GeneratedFiles().ShouldBeEmpty();
    }

    [Test]
    public async Task NonAsciiImportSymbolIsRejectedBeforeRendering()
    {
        var builder = new ListComponentBuilder<ListMock.Item>().WithSignals(true);
        builder.Component().HasName("MockList").BelongsToFeature("Test");
        builder.Column(x => x.Name).WithCustomComponent("etat-cell").WithImport("ÉtatCellComponent", "src/app/shared/cells");

        var exception = await Should.ThrowAsync<InvalidOperationException>(() =>
            GetService<IComponentGenerator>().GenerateAsync(_options, "output", builder.Build()));

        exception.Message.ShouldContain("'ÉtatCellComponent'");
        exception.Message.ShouldContain("must be an ASCII identifier");
        GeneratedFiles().ShouldBeEmpty();
    }

    [Test]
    public async Task WarningsOfASignalsFormAreLogged()
    {
        var logger = new RecordingLogger<AngularComponentGenerator>();
        var generator = new AngularComponentGenerator(GetService<ITemplateRenderer>(), GetService<AngularSettings>(), GetService<IComponentsValidator>(), logger);
        var builder = new FormComponentBuilder<FormMock>();
        builder.Component().HasName("MockEdit").BelongsToFeature("Test");
        builder.InputFormControl(x => x.Name);
        var model = builder.Build();
        model.FormControls.Single(control => control.PropertyName == "name").ValidationRules.Add(new UnsupportedValidationRuleMock());

        await generator.GenerateAsync(_options, "output", model);

        logger.Warnings.ShouldHaveSingleItem().ShouldContain("nameCheck");
    }

    [Test]
    public async Task CustomCellTemplatesOfASignalsListDoNotCollideWithItsMembers()
    {
        var builder = new ListComponentBuilder<TableSlotNamedItem>().WithSignals(true);
        builder.Component().HasName("SlotNamedList").BelongsToFeature("Test");
        builder.Column(x => x.Header).WithCustomComponent("header-cell").WithImport("HeaderCellComponent", "src/app/shared/cells");
        builder.Column(x => x.Cell).WithCustomComponent("cell-cell").WithImport("CellCellComponent", "src/app/shared/cells");
        builder.Column(x => x.NoResult).WithCustomComponent("no-result-cell").WithImport("NoResultCellComponent", "src/app/shared/cells");

        await GetService<IComponentGenerator>().GenerateAsync(_options, "output", builder.Build());

        var component = GeneratedFiles().Single(file => file.Path.EndsWith(".component.ts")).Contents;
        var memberNames = Regex.Matches(component, @"^\s*(?:private |protected )?readonly (?<name>\w+) =", RegexOptions.Multiline)
            .Select(match => match.Groups["name"].Value)
            .ToList();
        memberNames.ShouldContain("headerTemplate");
        memberNames.ShouldBeUnique();
        memberNames.ShouldContain("headerCellTemplate");
        memberNames.ShouldContain("cellCellTemplate");
        memberNames.ShouldContain("noResultCellTemplate");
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
