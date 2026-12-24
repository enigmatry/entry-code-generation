using Enigmatry.Entry.CodeGeneration.Configuration;
using Enigmatry.Entry.CodeGeneration.Rendering;

namespace Enigmatry.Entry.CodeGeneration.Tests.Angular.Mocks;

internal sealed class FailingComponentsValidator : IComponentsValidator
{
    public void Validate(CodeGeneratorOptions options, IEnumerable<IComponentModel> components) =>
        throw new InvalidOperationException("Invalid configuration");

    public IReadOnlyList<string> FindWarnings(CodeGeneratorOptions options, IComponentModel component) => [];
}
