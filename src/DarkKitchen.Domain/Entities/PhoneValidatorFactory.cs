namespace DarkKitchen.Domain.Entities;

public static class PhoneValidatorFactory
{
    private static readonly Dictionary<string, IPhoneValidator> Validators = new()
    {
        { "UY", new UruguayPhoneValidator() },
    };

    public static IPhoneValidator GetValidator(string countryCode)
    {
        if(!Validators.ContainsKey(countryCode))
        {
            throw new ArgumentException("Country code is not supported.");
        }

        return Validators[countryCode];
    }
}
