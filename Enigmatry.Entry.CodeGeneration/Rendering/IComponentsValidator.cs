using Enigmatry.Entry.CodeGeneration.Configuration;

namespace Enigmatry.Entry.CodeGeneration.Rendering;

public interface IComponentsValidator
{
    void Validate(CodeGeneratorOptions options, IEnumerable<IComponentModel> components);
}
