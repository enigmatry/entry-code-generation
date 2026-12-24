using System.Reflection;
using Enigmatry.Entry.CodeGeneration.Angular;
using Enigmatry.Entry.CodeGeneration.Configuration;
using Enigmatry.Entry.CodeGeneration.Configuration.Form;
using Enigmatry.Entry.CodeGeneration.Configuration.Form.Controls;
using Enigmatry.Entry.CodeGeneration.Templates.HtmlHelperExtensions.Angular;
using Enigmatry.Entry.CodeGeneration.Tests.Angular.Mocks;
using NUnit.Framework;
using Shouldly;

namespace Enigmatry.Entry.CodeGeneration.Tests.Angular;

[Category("unit")]
internal sealed class SignalsFormComponentValidatorFixture
{
    private static readonly CodeGeneratorOptions Options = new("output", Assembly.GetExecutingAssembly(), false);

    [Test]
    public void RichTextWithoutImportIsReported()
    {
        var builder = new FormComponentBuilder<FormMock>();
        builder.Component().HasName("MockEdit").BelongsToFeature("Test");
        builder.RichTextInputFormControl(x => x.Description);

        var error = SignalsFormComponentValidator.FindErrors(builder.Build(), Options).ShouldHaveSingleItem();

        error.ShouldContain("description");
        error.ShouldContain("WithImport");
    }

    [Test]
    public void CustomControlWithoutImportIsReported()
    {
        var builder = new FormComponentBuilder<FormMock>();
        builder.Component().HasName("MockEdit").BelongsToFeature("Test");
        builder.CustomFormControl(x => x.FileUpload).WithCustomControlType("entry-file-input");

        var error = SignalsFormComponentValidator.FindErrors(builder.Build(), Options).ShouldHaveSingleItem();

        error.ShouldContain("fileUpload");
        error.ShouldContain("WithImport");
    }

    [Test]
    public void EveryControlWithoutImportIsReported()
    {
        var builder = new FormComponentBuilder<FormMock>();
        builder.Component().HasName("MockEdit").BelongsToFeature("Test");
        builder.RichTextInputFormControl(x => x.Description);
        builder.CustomFormControl(x => x.FileUpload).WithCustomControlType("entry-file-input");

        var errors = SignalsFormComponentValidator.FindErrors(builder.Build(), Options);

        errors.Count.ShouldBe(2);
        errors.ShouldContain(error => error.Contains("'description'"));
        errors.ShouldContain(error => error.Contains("'fileUpload'"));
    }

    [Test]
    public void InvalidImportIsReported()
    {
        var builder = new FormComponentBuilder<FormMock>();
        builder.Component().HasName("MockEdit").BelongsToFeature("Test");
        builder.RichTextInputFormControl(x => x.Description).WithImport("class", "");

        var errors = SignalsFormComponentValidator.FindErrors(builder.Build(), Options);

        errors.Count.ShouldBe(2);
        errors.ShouldAllBe(error => error.Contains("Control 'description' on component 'MockEdit' imports 'class'"));
        errors.ShouldContain(error => error.Contains("not a valid TypeScript identifier"));
        errors.ShouldContain(error => error.Contains("empty path"));
    }

    [Test]
    public void SymbolImportedFromTwoPathsIsReported()
    {
        var builder = new FormComponentBuilder<FormMock>();
        builder.Component().HasName("MockEdit").BelongsToFeature("Test");
        builder.RichTextInputFormControl(x => x.Description).WithImport("EditorComponent", "@scope/editor");
        builder.RichTextInputFormControl(x => x.Notes).WithImport("EditorComponent", "@scope/other-editor");

        var error = SignalsFormComponentValidator.FindErrors(builder.Build(), Options).ShouldHaveSingleItem();

        error.ShouldContain("'EditorComponent'");
        error.ShouldContain("'@scope/editor'");
        error.ShouldContain("'@scope/other-editor'");
    }

    [TestCase("FormGroup", "@angular/forms")]
    [TestCase("MatButtonModule", "@angular/material/button")]
    [TestCase("sortOptions", "@enigmatry/entry-form")]
    [TestCase("IFormMock", "src/app/api/api-reference")]
    public void SymbolTheTemplateImportsFromAnotherPathIsReported(string symbol, string templatePath)
    {
        var builder = new FormComponentBuilder<FormMock>();
        builder.Component().HasName("MockEdit").BelongsToFeature("Test");
        builder.RichTextInputFormControl(x => x.Description).WithImport(symbol, "@scope/editor");

        var error = SignalsFormComponentValidator.FindErrors(builder.Build(), Options).ShouldHaveSingleItem();

        error.ShouldContain($"Symbol '{symbol}' on component 'MockEdit' is imported from more than one path");
        error.ShouldContain($"'{templatePath}'");
        error.ShouldContain("'@scope/editor'");
    }

    [Test]
    public void AutocompleteInsideArrayItemIsReported()
    {
        var builder = new FormComponentBuilder<FormMock>();
        builder.Component().HasName("MockEdit").BelongsToFeature("Test");
        builder.ArrayFormControl(x => x.Addresses)
            .WithItemConfiguration(itemConfiguration => itemConfiguration.AutocompleteFormControl(x => x.City));

        var error = SignalsFormComponentValidator.FindErrors(builder.Build(), Options).ShouldHaveSingleItem();

        error.ShouldContain("addresses.city");
        error.ShouldContain("not supported inside array items");
    }

    [Test]
    public void NestedArrayInsideArrayItemIsReported()
    {
        var builder = new FormComponentBuilder<FormMock>();
        builder.Component().HasName("MockEdit").BelongsToFeature("Test");
        builder.ArrayFormControl(x => x.Addresses)
            .WithItemConfiguration(itemConfiguration =>
                itemConfiguration.ArrayFormControl(x => x.NestedAddresses).WithItemConfiguration(_ => { }));

        var error = SignalsFormComponentValidator.FindErrors(builder.Build(), Options).ShouldHaveSingleItem();

        error.ShouldContain("addresses");
        error.ShouldContain("Nested arrays are not supported");
    }

    [Test]
    public void CollidingSelectMemberNamesAreReported()
    {
        var builder = new FormComponentBuilder<FormCollisionMock>();
        builder.Component().HasName("MockEdit").BelongsToFeature("Test");
        builder.SelectFormControl(x => x.AddressesCountry);
        builder.ArrayFormControl(x => x.Addresses)
            .WithItemConfiguration(itemConfiguration => itemConfiguration.SelectFormControl(x => x.Country));

        var error = SignalsFormComponentValidator.FindErrors(builder.Build(), Options).ShouldHaveSingleItem();

        error.ShouldContain("addressesCountry");
        error.ShouldContain("addresses.country");
        error.ShouldContain("colliding member names");
    }

    [Test]
    public void MemberNameCollidingWithAnotherControlsSuffixedMemberIsReported()
    {
        var builder = new FormComponentBuilder<FormCollisionMock>();
        builder.Component().HasName("MockEdit").BelongsToFeature("Test");
        builder.AutocompleteFormControl(x => x.Region);
        builder.SelectFormControl(x => x.RegionFiltered);

        var error = SignalsFormComponentValidator.FindErrors(builder.Build(), Options).ShouldHaveSingleItem();

        error.ShouldContain("regionFilteredOptions");
        error.ShouldContain("region");
        error.ShouldContain("regionFiltered");
    }

    [Test]
    public void GroupingMembersAreRegisteredForCollisionChecking()
    {
        var builder = new FormComponentBuilder<FormCollisionMock>();
        builder.Component().HasName("MockEdit").BelongsToFeature("Test");
        builder.AutocompleteFormControl(x => x.Region)
            .WithOptions(options => options.WithFixedValues(new[]
            {
                new SelectOption("nl", "Netherlands", "country.nl") { Group = new I18NString("group.eu", "Europe") }
            }));
        var autocomplete = builder.Build().FormControls.OfType<AutocompleteFormControl>().Single();

        var memberNames = autocomplete.GeneratedMemberNames("").ToList();

        memberNames.ShouldContain("regionFilteredOptionGroups");
        memberNames.ShouldNotContain("regionOptionGroups");
    }

    [Test]
    public void RuleWithoutRuleValueTemplateOptionWarns()
    {
        var builder = new FormComponentBuilder<FormMock>();
        builder.Component().HasName("MockEdit").BelongsToFeature("Test");
        builder.InputFormControl(x => x.Name);
        var model = builder.Build();
        model.FormControls.Single(control => control.PropertyName == "name").ValidationRules.Add(new UnsupportedValidationRuleMock());

        var warnings = SignalsFormComponentValidator.FindWarnings(model);

        var warning = warnings.ShouldHaveSingleItem();
        warning.ShouldContain("nameCheck");
        warning.ShouldContain("MockEdit.name");
        warning.ShouldContain("ENTRY_ASYNC_VALIDATOR_RESOLVER");
    }

    [Test]
    public void MockConfigurationPassesWithoutWarnings()
    {
        var builder = new FormComponentBuilder<FormMock>();
        new FormMockConfiguration().Configure(builder);

        var warnings = SignalsFormComponentValidator.FindWarnings(builder.Build());

        warnings.ShouldBeEmpty();
    }
}
