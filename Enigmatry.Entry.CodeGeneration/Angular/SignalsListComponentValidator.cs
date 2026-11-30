using Enigmatry.Entry.CodeGeneration.Configuration.List;

namespace Enigmatry.Entry.CodeGeneration.Angular;

/// <summary>
/// Guards list configurations the signals templates cannot generate a valid standalone component
/// for. Only runs for the signals path; the deprecated templates rely on the feature module to
/// provide custom cell components.
/// </summary>
public static class SignalsListComponentValidator
{
    public static void Validate(ListComponentModel model)
    {
        var columnWithoutImport = model.Columns
            .FirstOrDefault(column => column.HasCustomCellComponent && column.CustomCellComponentImport == null);

        if (columnWithoutImport != null)
        {
            throw new InvalidOperationException(
                $"Column '{columnWithoutImport.Property}' on component '{model.ComponentInfo.Name}' renders the custom cell component " +
                $"'{columnWithoutImport.CustomCellComponent}', but no import is configured. Add .WithImport(\"<ComponentSymbol>\", \"<module-path>\") " +
                $"to the column so the generated standalone component can import it.");
        }
    }
}
