using Enigmatry.Entry.CodeGeneration.Angular;
using NUnit.Framework;
using Shouldly;

namespace Enigmatry.Entry.CodeGeneration.Tests.Angular;

[Category("unit")]
internal sealed class TypeScriptIdentifierFixture
{
    [TestCase("UserStatusCellComponent")]
    [TestCase("_cell$")]
    [TestCase("Cell2")]
    [TestCase("undefined")]
    public void AsciiIdentifierIsAccepted(string name) => TypeScriptIdentifier.IsValidImportBinding(name).ShouldBeTrue();

    [TestCase(null)]
    [TestCase("")]
    [TestCase(" ")]
    [TestCase("UserStatusCell Component")]
    [TestCase("1Cell")]
    [TestCase("Cell'")]
    [TestCase("Cell\n")]
    public void NameThatIsNotAnIdentifierIsRejected(string? name) => TypeScriptIdentifier.IsValidImportBinding(name).ShouldBeFalse();

    [TestCase("ÉtatCellComponent")]
    [TestCase("℘Cell")]
    [TestCase("A·B")]
    [TestCase("𝒜Cell")]
    public void NonAsciiIdentifierIsRejected(string name) => TypeScriptIdentifier.IsValidImportBinding(name).ShouldBeFalse();

    [TestCase("default")]
    [TestCase("class")]
    [TestCase("let")]
    [TestCase("interface")]
    [TestCase("await")]
    [TestCase("eval")]
    public void ReservedWordIsRejected(string name) => TypeScriptIdentifier.IsValidImportBinding(name).ShouldBeFalse();
}
