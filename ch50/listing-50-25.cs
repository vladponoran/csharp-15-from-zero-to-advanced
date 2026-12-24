#:package Microsoft.Extensions.Configuration.Binder@11.0.1
// Listing 50.25: all the problems at once, before the program begins to work
using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

IConfiguration configuration = new ConfigurationBuilder()
    .AddInMemoryCollection(new Dictionary<string, string?>
    {
        ["Desk:LoanDays"] = "210", ["Desk:Name"] = "", ["Desk:Opens"] = "18:00", ["Desk:Closes"] = "09:00",
    })
    .Build();

DeskSettings settings = configuration.GetSection("Desk").Get<DeskSettings>() ?? new();
ValidateOptionsResult result = new DeskSettingsValidator().Validate("Desk", settings);
if (result.Failed)
{
    Console.Error.WriteLine("The settings cannot be used:");
    foreach (string failure in result.Failures)
    {
        Console.Error.WriteLine($"  {failure}");
    }
    return 2;
}
Console.WriteLine("The desk is open.");
return 0;

public sealed record DeskSettings(
    [property: Required] string? Name = null,
    [property: Range(1, 60)] int LoanDays = 21,
    TimeOnly Opens = default, TimeOnly Closes = default) : IValidatableObject
{
    // A rule about two values
    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (Opens >= Closes)
        {
            yield return new ValidationResult($"The desk opens at {Opens:HH:mm} and closes at {Closes:HH:mm}.", [nameof(Opens), nameof(Closes)]);
        }
    }
}

[OptionsValidator]                                                            // the compiler writes the method Validate
public sealed partial class DeskSettingsValidator : IValidateOptions<DeskSettings>;
