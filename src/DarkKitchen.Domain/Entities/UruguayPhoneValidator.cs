using System.Text.RegularExpressions;

namespace DarkKitchen.Domain.Entities;

public class UruguayPhoneValidator : IPhoneValidator
{
    private const string Pattern = @"^\+598(9\d{7})$";

    public bool IsValid(string phone)
    {
        return Regex.IsMatch(phone, Pattern);
    }
}
