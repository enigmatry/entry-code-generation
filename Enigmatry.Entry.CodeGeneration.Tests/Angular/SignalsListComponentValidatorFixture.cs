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
    public void CustomCellComponentWithoutImportThrows()
    {
        var builder = CreateBuilder();
        builder.Column(x => x.Name).WithCustomComponent("custom-cell");

        var exception = Should.Throw<InvalidOperationException>(() => SignalsListComponentValidator.Validate(builder.Build()));

        exception.Message.ShouldContain("name");
        exception.Message.ShouldContain("custom-cell");
        exception.Message.ShouldContain("WithImport");
    }

    [Test]
    public void CustomCellComponentWithImportPasses()
    {
        var builder = CreateBuilder();
        builder.Column(x => x.Name)
            .WithCustomComponent("custom-cell")
            .WithImport("CustomCellComponent", "src/app/shared/custom-cell.component");

        Should.NotThrow(() => SignalsListComponentValidator.Validate(builder.Build()));
    }

    private static ListComponentBuilder<ListMock.Item> CreateBuilder()
    {
        var builder = new ListComponentBuilder<ListMock.Item>();
        builder.Component().HasName("MockList").BelongsToFeature("Test");
        return builder;
    }
}
