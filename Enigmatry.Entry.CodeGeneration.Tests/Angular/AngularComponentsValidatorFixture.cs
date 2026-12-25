using System.Reflection;
using Enigmatry.Entry.CodeGeneration.Angular;
using Enigmatry.Entry.CodeGeneration.Configuration.Form;
using Enigmatry.Entry.CodeGeneration.Configuration.List;
using Enigmatry.Entry.CodeGeneration.Tests.Angular.Mocks;
using NUnit.Framework;
using Shouldly;

namespace Enigmatry.Entry.CodeGeneration.Tests.Angular;

[Category("unit")]
internal sealed class AngularComponentsValidatorFixture
{
    private readonly AngularComponentsValidator _validator = new(CreateOptions(withSignals: true));

    [Test]
    public void ErrorsOfEveryComponentAreReportedTogether()
    {
        var options = CreateOptions(withSignals: true);
        var components = new[] { CreateListWithCustomCellWithoutImport("UserList", null), CreateListWithCustomCellWithoutImport("OrderList", null) };

        var exception = Should.Throw<InvalidOperationException>(() => _validator.Validate(options, components));

        exception.Message.ShouldContain("2 configuration error(s)");
        exception.Message.ShouldContain("'UserList'");
        exception.Message.ShouldContain("'OrderList'");
    }

    [TestCase(true, false)]
    [TestCase(false, null)]
    public void ComponentsOnFormlyTemplatesAreNotValidated(bool optionsWithSignals, bool? componentWithSignals)
    {
        var options = CreateOptions(optionsWithSignals);
        var components = new[] { CreateListWithCustomCellWithoutImport("UserList", componentWithSignals) };

        Should.NotThrow(() => _validator.Validate(options, components));
    }

    [Test]
    public void InvalidImportOfAComponentOnFormlyTemplatesIsNotReported()
    {
        var builder = new ListComponentBuilder<ListMock.Item>().WithSignals(false);
        builder.Component().HasName("UserList").BelongsToFeature("Test");
        builder.Column(x => x.Name).WithCustomComponent("custom-cell").WithImport("default", "");

        Should.NotThrow(() => _validator.Validate(CreateOptions(withSignals: true), [builder.Build()]));
    }

    [Test]
    public void ImportPathsAreCheckedAgainstTheOptionsTheTemplatesRenderWith()
    {
        var builder = new ListComponentBuilder<ListMock.Item>().WithSignals(true);
        builder.Component().HasName("UserList").BelongsToFeature("Test");
        builder.Column(x => x.Name).WithCustomComponent("custom-cell").WithImport("ListMockItem", "src/app/other-api");
        var callerOptions = CreateOptions(withSignals: true);
        callerOptions.ApiClientTsImportPath = "src/app/other-api";

        var exception = Should.Throw<InvalidOperationException>(() => _validator.Validate(callerOptions, [builder.Build()]));

        exception.Message.ShouldContain("Symbol 'ListMockItem' on component 'UserList' is imported from more than one path");
        exception.Message.ShouldContain("'src/app/api/api-reference'");
    }

    [TestCase(true, 1)]
    [TestCase(false, 0)]
    public void WarningsAreFoundOnlyForFormsOnSignalsTemplates(bool withSignals, int expectedWarningCount)
    {
        var builder = new FormComponentBuilder<FormMock>();
        builder.Component().HasName("MockEdit").BelongsToFeature("Test");
        builder.InputFormControl(x => x.Name);
        var model = builder.Build();
        model.FormControls.Single(control => control.PropertyName == "name").ValidationRules.Add(new UnsupportedValidationRuleMock());

        _validator.FindWarnings(CreateOptions(withSignals), model).Count.ShouldBe(expectedWarningCount);
    }

    private static CodeGeneratorOptions CreateOptions(bool withSignals) =>
        new("output", Assembly.GetExecutingAssembly(), false) { WithSignals = withSignals };

    private static ListComponentModel CreateListWithCustomCellWithoutImport(string name, bool? withSignals)
    {
        var builder = new ListComponentBuilder<ListMock.Item>();
        if (withSignals.HasValue)
        {
            builder.WithSignals(withSignals.Value);
        }

        builder.Component().HasName(name).BelongsToFeature("Test");
        builder.Column(x => x.Name).WithCustomComponent("custom-cell");
        return builder.Build();
    }
}
