using Enigmatry.Entry.CodeGeneration.Angular;
using Enigmatry.Entry.CodeGeneration.Configuration.List;
using Enigmatry.Entry.CodeGeneration.Tests.Angular.Mocks;
using NUnit.Framework;
using Shouldly;

namespace Enigmatry.Entry.CodeGeneration.Tests.Angular;

[Category("unit")]
internal sealed class SignalsListComponentValidatorFixture
{
    [Test]
    public void EveryCustomCellComponentWithoutImportIsReported()
    {
        var builder = CreateBuilder();
        builder.Column(x => x.Name).WithCustomComponent("name-cell");
        builder.Column(x => x.Date).WithCustomComponent("date-cell");

        var errors = SignalsListComponentValidator.FindErrors(builder.Build());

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

        SignalsListComponentValidator.FindErrors(builder.Build()).ShouldBeEmpty();
    }

    [TestCase("default", "src/app/shared/custom-cell.component", "not a valid TypeScript identifier")]
    [TestCase("Custom Cell", "src/app/shared/custom-cell.component", "not a valid TypeScript identifier")]
    [TestCase("CustomCellComponent", " ", "empty path")]
    public void InvalidImportIsReported(string symbol, string path, string expectedError)
    {
        var builder = CreateBuilder();
        builder.Column(x => x.Name).WithCustomComponent("custom-cell").WithImport(symbol, path);

        var error = SignalsListComponentValidator.FindErrors(builder.Build()).ShouldHaveSingleItem();

        error.ShouldContain("Column 'name' on component 'MockList'");
        error.ShouldContain(expectedError);
    }

    [Test]
    public void SymbolImportedFromTwoPathsIsReported()
    {
        var builder = CreateBuilder();
        builder.Column(x => x.Name).WithCustomComponent("custom-cell").WithImport("CustomCellComponent", "src/app/shared/custom-cell.component");
        builder.Column(x => x.Date).WithCustomComponent("custom-cell").WithImport("CustomCellComponent", "src/app/other/custom-cell.component");

        var error = SignalsListComponentValidator.FindErrors(builder.Build()).ShouldHaveSingleItem();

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

        SignalsListComponentValidator.FindErrors(builder.Build()).ShouldBeEmpty();
    }

    private static ListComponentBuilder<ListMock.Item> CreateBuilder()
    {
        var builder = new ListComponentBuilder<ListMock.Item>();
        builder.Component().HasName("MockList").BelongsToFeature("Test");
        return builder;
    }
}
