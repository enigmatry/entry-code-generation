using System.Reflection;
using NUnit.Framework;
using Shouldly;

namespace Enigmatry.Entry.CodeGeneration.Tests;

[Category("unit")]
internal sealed class CodeGeneratorOptionsFixture
{
    [Test]
    public void SignalsAreTheDefault()
    {
        var options = new CodeGeneratorOptions("output", Assembly.GetExecutingAssembly(), false);

        options.WithSignals.ShouldBeTrue();
    }
}
