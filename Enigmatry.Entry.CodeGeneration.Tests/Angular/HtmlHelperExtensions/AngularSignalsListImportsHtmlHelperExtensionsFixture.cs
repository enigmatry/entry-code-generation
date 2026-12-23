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

    [Test]
    public void CustomCellsSharingAPathAreImportedInOneStatement()
    {
        var builder = CreateBuilder();
        builder.Column(x => x.Name).WithCustomComponent("name-cell").WithImport("NameCellComponent", "src/app/shared/cells");
        builder.Column(x => x.Date).WithCustomComponent("date-cell").WithImport("DateCellComponent", "src/app/shared/cells");
        var model = builder.Build();

        ImportStatements(model).ShouldBe("import { NameCellComponent, DateCellComponent } from 'src/app/shared/cells';\r\n");
        model.AngularImportsList().ShouldBe("EntryTableComponent, NameCellComponent, DateCellComponent");
    }

    [Test]
    public void CustomCellsFromDifferentPathsAreImportedInSeparateStatements()
    {
        var builder = CreateBuilder();
        builder.Column(x => x.Name).WithCustomComponent("name-cell").WithImport("NameCellComponent", "src/app/shared/name-cell.component");
        builder.Column(x => x.Date).WithCustomComponent("date-cell").WithImport("DateCellComponent", "src/app/shared/date-cell.component");
        var model = builder.Build();

        ImportStatements(model).ShouldBe(
            "import { NameCellComponent } from 'src/app/shared/name-cell.component';\r\n" +
            "import { DateCellComponent } from 'src/app/shared/date-cell.component';\r\n");
        model.AngularImportsList().ShouldBe("EntryTableComponent, NameCellComponent, DateCellComponent");
    }

    [Test]
    public void CustomCellUsedByTwoColumnsIsImportedOnce()
    {
        var builder = CreateBuilder();
        builder.Column(x => x.Name).WithCustomComponent("status-cell").WithImport("StatusCellComponent", "src/app/shared/status-cell.component");
        builder.Column(x => x.Date).WithCustomComponent("status-cell").WithImport("StatusCellComponent", "src/app/shared/status-cell.component");
        var model = builder.Build();

        ImportStatements(model).ShouldBe("import { StatusCellComponent } from 'src/app/shared/status-cell.component';\r\n");
        model.AngularImportsList().ShouldBe("EntryTableComponent, StatusCellComponent");
    }

    private string ImportStatements(ListComponentModel model) => _htmlHelper.CustomCellComponentImportStatements(model).ToString()!;

    private static ListComponentBuilder<ListMock.Item> CreateBuilder()
    {
        var builder = new ListComponentBuilder<ListMock.Item>();
        builder.Component().HasName("MockList").BelongsToFeature("Test");
        return builder;
    }
}
