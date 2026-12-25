using System.Reflection;
using Enigmatry.Entry.CodeGeneration.Angular;
using Enigmatry.Entry.CodeGeneration.Configuration.List;
using Enigmatry.Entry.CodeGeneration.Tests.Angular.Mocks;
using NUnit.Framework;
using Shouldly;

namespace Enigmatry.Entry.CodeGeneration.Tests.Angular;

[Category("unit")]
internal sealed class SignalsListComponentValidatorFixture
{
    private static readonly CodeGeneratorOptions Options = new("output", Assembly.GetExecutingAssembly(), false);

    [Test]
    public void EveryCustomCellComponentWithoutImportIsReported()
    {
        var builder = CreateBuilder();
        builder.Column(x => x.Name).WithCustomComponent("name-cell");
        builder.Column(x => x.Date).WithCustomComponent("date-cell");

        var errors = SignalsListComponentValidator.FindErrors(builder.Build(), Options);

        errors.Count.ShouldBe(2);
        errors[0].ShouldContain("'name'");
        errors[0].ShouldContain("name-cell");
        errors[0].ShouldContain("WithImport");
        errors[1].ShouldContain("'date'");
        errors[1].ShouldContain("date-cell");
    }

    [Test]
    public void CustomCellComponentWithImportPasses()
    {
        var builder = CreateBuilder();
        builder.Column(x => x.Name)
            .WithCustomComponent("custom-cell")
            .WithImport("CustomCellComponent", "src/app/shared/custom-cell.component");

        SignalsListComponentValidator.FindErrors(builder.Build(), Options).ShouldBeEmpty();
    }

    [TestCase("default", "src/app/shared/custom-cell.component", "must be an ASCII identifier")]
    [TestCase("Custom Cell", "src/app/shared/custom-cell.component", "must be an ASCII identifier")]
    [TestCase("ÉtatCellComponent", "src/app/shared/custom-cell.component", "must be an ASCII identifier")]
    [TestCase("CustomCellComponent", " ", "empty path")]
    public void InvalidImportIsReported(string symbol, string path, string expectedError)
    {
        var builder = CreateBuilder();
        builder.Column(x => x.Name).WithCustomComponent("custom-cell").WithImport(symbol, path);

        var error = SignalsListComponentValidator.FindErrors(builder.Build(), Options).ShouldHaveSingleItem();

        error.ShouldContain("Column 'name' on component 'MockList'");
        error.ShouldContain(expectedError);
    }

    [Test]
    public void SymbolImportedFromTwoPathsIsReported()
    {
        var builder = CreateBuilder();
        builder.Column(x => x.Name).WithCustomComponent("custom-cell").WithImport("CustomCellComponent", "src/app/shared/custom-cell.component");
        builder.Column(x => x.Date).WithCustomComponent("custom-cell").WithImport("CustomCellComponent", "src/app/other/custom-cell.component");

        var error = SignalsListComponentValidator.FindErrors(builder.Build(), Options).ShouldHaveSingleItem();

        error.ShouldContain("'CustomCellComponent'");
        error.ShouldContain("'src/app/shared/custom-cell.component'");
        error.ShouldContain("'src/app/other/custom-cell.component'");
    }

    [Test]
    public void SymbolImportedFromOnePathByTwoColumnsPasses()
    {
        var builder = CreateBuilder();
        builder.Column(x => x.Name).WithCustomComponent("custom-cell").WithImport("CustomCellComponent", "src/app/shared/custom-cell.component");
        builder.Column(x => x.Date).WithCustomComponent("custom-cell").WithImport("CustomCellComponent", "src/app/shared/custom-cell.component");

        SignalsListComponentValidator.FindErrors(builder.Build(), Options).ShouldBeEmpty();
    }

    [TestCase("EntryTableComponent", "@enigmatry/entry-components/table")]
    [TestCase("computed", "@angular/core")]
    [TestCase("ListMockItem", "src/app/api/api-reference")]
    public void SymbolTheTemplateImportsFromAnotherPathIsReported(string symbol, string templatePath)
    {
        var builder = CreateBuilder();
        builder.Column(x => x.Name).WithCustomComponent("custom-cell").WithImport(symbol, "src/app/shared/custom-cell.component");

        var error = SignalsListComponentValidator.FindErrors(builder.Build(), Options).ShouldHaveSingleItem();

        error.ShouldContain($"Symbol '{symbol}' on component 'MockList' is imported from more than one path");
        error.ShouldContain($"'{templatePath}'");
        error.ShouldContain("'src/app/shared/custom-cell.component'");
    }

    [Test]
    public void SymbolTheTemplateImportsFromTheSamePathPasses()
    {
        var builder = CreateBuilder();
        builder.Column(x => x.Name).WithCustomComponent("entry-table").WithImport("EntryTableComponent", "@enigmatry/entry-components/table");

        SignalsListComponentValidator.FindErrors(builder.Build(), Options).ShouldBeEmpty();
    }

    private static ListComponentBuilder<ListMock.Item> CreateBuilder()
    {
        var builder = new ListComponentBuilder<ListMock.Item>();
        builder.Component().HasName("MockList").BelongsToFeature("Test");
        return builder;
    }
}
