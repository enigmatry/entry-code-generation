using Enigmatry.Entry.CodeGeneration.Configuration.List;
using Enigmatry.Entry.CodeGeneration.Templates.HtmlHelperExtensions.Angular;
using Enigmatry.Entry.CodeGeneration.Tests.Angular.Mocks;
using NUnit.Framework;
using Shouldly;

namespace Enigmatry.Entry.CodeGeneration.Tests.Angular.HtmlHelperExtensions;

internal sealed class AngularSignalsListImportsHtmlHelperExtensionsFixture : CodeGenerationFixtureBase
{
    [Test]
    public void ImportPathIsEscaped()
    {
        var builder = CreateBuilder();
        builder.Column(x => x.Name).WithCustomComponent("name-cell").WithImport("NameCellComponent", @"src/app/it's\cells");

        var statements = ImportStatements(builder.Build());

        statements.ShouldBe(@"import { NameCellComponent } from 'src/app/it\'s\\cells';" + "\r\n");
    }

    private string ImportStatements(ListComponentModel model) => _htmlHelper.CustomCellComponentImportStatements(model).ToString()!;

    private static ListComponentBuilder<ListMock.Item> CreateBuilder()
    {
        var builder = new ListComponentBuilder<ListMock.Item>();
        builder.Component().HasName("MockList").BelongsToFeature("Test");
        return builder;
    }
}
