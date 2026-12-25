using Enigmatry.Entry.CodeGeneration.Configuration.Form;
using Enigmatry.Entry.CodeGeneration.Configuration.Formatters;
using Enigmatry.Entry.CodeGeneration.Templates.HtmlHelperExtensions.Angular;
using Enigmatry.Entry.CodeGeneration.Tests.Angular.Mocks;
using NUnit.Framework;
using Shouldly;

namespace Enigmatry.Entry.CodeGeneration.Tests.Angular.HtmlHelperExtensions;

internal sealed class AngularSignalsImportsHtmlHelperExtensionsFixture : CodeGenerationFixtureBase
{
    [Test]
    public void SymbolsFromEntryFormPackageAreMergedIntoItsStatement()
    {
        var builder = CreateBuilder();
        builder.InputFormControl(x => x.Name).WithImport("EntryNameComponent", "@enigmatry/entry-form");
        builder.InputFormControl(x => x.Description).WithImport("EntryOtherComponent", "@enigmatry/entry-other");

        var statements = ImportStatements(builder.Build());

        statements.Split("\r\n")
            .Where(statement => statement.EndsWith("from '@enigmatry/entry-form';"))
            .ShouldHaveSingleItem()
            .ShouldContain(", EntryNameComponent }");
        statements.ShouldContain("import { EntryOtherComponent } from '@enigmatry/entry-other';");
    }

    [Test]
    public void FormatDirectiveImportedByTheTemplateIsImportedOnce()
    {
        var builder = CreateBuilder();
        builder.InputFormControl(x => x.Money)
            .WithFormat(new CurrencyPropertyFormatter())
            .WithImport("EntryFieldFormatDirective", "@enigmatry/entry-form");

        var statements = ImportStatements(builder.Build());

        statements.ShouldContain("sortOptions, EntryFieldFormatDirective } from '@enigmatry/entry-form';");
        statements.Split("EntryFieldFormatDirective").Length.ShouldBe(2);
    }

    [Test]
    public void ImportPathIsEscaped()
    {
        var builder = CreateBuilder();
        builder.CustomFormControl(x => x.FileUpload)
            .WithCustomControlType("entry-file-input")
            .WithImport("EntryFileInputComponent", @"@scope/it's\file-input");

        var statements = ImportStatements(builder.Build());

        statements.ShouldContain(@"import { EntryFileInputComponent } from '@scope/it\'s\\file-input';");
    }

    private string ImportStatements(FormComponentModel model) => _htmlHelper.ImportStatements(model, _options.ApiClientTsImportPath).ToString()!;

    private static FormComponentBuilder<FormMock> CreateBuilder()
    {
        var builder = new FormComponentBuilder<FormMock>();
        builder.Component().HasName("MockEdit").BelongsToFeature("Test");
        return builder;
    }
}
