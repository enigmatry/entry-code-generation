using NUnit.Framework;
using Shouldly;

namespace Enigmatry.Entry.CodeGeneration.Configuration.Tests;

[Category("unit")]
public class ComponentImportFixture
{
    [TestCase("UserStatusCellComponent")]
    [TestCase("_cell$")]
    public void IdentifierSymbolIsAccepted(string symbol)
    {
        var componentImport = new ComponentImport(symbol, "src/app/shared/user-status-cell.component");

        componentImport.Symbol.ShouldBe(symbol);
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase(" ")]
    [TestCase("UserStatusCell Component")]
    [TestCase("1Cell")]
    [TestCase("Cell'")]
    [TestCase("Cell\n")]
    public void SymbolThatIsNotAnIdentifierIsRejected(string? symbol)
    {
        var exception = Should.Throw<ArgumentException>(() => new ComponentImport(symbol!, "src/app/shared/user-status-cell.component"));

        exception.ParamName.ShouldBe("symbol");
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("  ")]
    public void EmptyPathIsRejected(string? path)
    {
        var exception = Should.Throw<ArgumentException>(() => new ComponentImport("UserStatusCellComponent", path!));

        exception.ParamName.ShouldBe("path");
    }
}
