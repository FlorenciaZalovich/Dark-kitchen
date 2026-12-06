using System.Text.RegularExpressions;

namespace DarkKitchen.Domain.Entities;

public class User
{
    private string _name = string.Empty;
    private string _email = string.Empty;
    private string _password = string.Empty;
    private string _surname = string.Empty;
    private string _phone = string.Empty;

    public int Id { get; set; }

    public string Name
    {
        get => _name;
        set
        {
            if(string.IsNullOrEmpty(value))
            {
                throw new ArgumentException("Name cannot be null or empty.");
            }

            _name = value;
        }
    }

    public string Surname
    {
        get => _surname;
        set
        {
            if(string.IsNullOrWhiteSpace(value) || value.Length < 3 || value.Length > 25)
            {
                throw new ArgumentException("Surname must be between 3 and 25 characters.");
            }

            _surname = value;
        }
    }

    public string Password
    {
        get => _password;
        set
        {
            ValidatePassword(value);
            _password = value;
        }
    }

    private static void ValidatePassword(string password)
    {
        if(string.IsNullOrWhiteSpace(password))
        {
            throw new ArgumentException("Password cannot be empty.");
        }

        if(password.Length < 15 || password.Length > 25)
        {
            throw new ArgumentException("Password must be between 15 and 25 characters.");
        }

        if(!Regex.IsMatch(password, @"[A-Z]"))
        {
            throw new ArgumentException("Password must contain at least one uppercase letter.");
        }

        if(!Regex.IsMatch(password, @"[a-z]"))
        {
            throw new ArgumentException("Password must contain at least one lowercase letter.");
        }

        if(!Regex.IsMatch(password, @"[0-9]"))
        {
            throw new ArgumentException("Password must contain at least one number.");
        }

        if(!Regex.IsMatch(password, @"[^a-zA-Z0-9]"))
        {
            throw new ArgumentException("Password must contain at least one symbol.");
        }

        if(HasNumericSequence(password))
        {
            throw new ArgumentException("Password must not contain numeric sequences.");
        }
    }

    private static bool HasNumericSequence(string password)
    {
        for(var i = 0; i < password.Length - 2; i++)
        {
            if(char.IsDigit(password[i]) &&
                char.IsDigit(password[i + 1]) &&
                char.IsDigit(password[i + 2]) &&
                password[i + 1] - password[i] == 1 &&
                password[i + 2] - password[i + 1] == 1)
            {
                return true;
            }
        }

        return false;
    }

    private const string EmailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

    public string Email
    {
        get => _email;
        set
        {
            ValidateEmail(value);
            _email = value;
        }
    }

    private static void ValidateEmail(string email)
    {
        if(string.IsNullOrWhiteSpace(email) || !Regex.IsMatch(email, EmailPattern))
        {
            throw new ArgumentException("Email is not valid.");
        }
    }

    private string _countryCode = "UY";

    public string CountryCode
    {
        get => _countryCode;
        set
        {
            PhoneValidatorFactory.GetValidator(value);
            _countryCode = value;
        }
    }

    public string Phone
    {
        get => _phone;
        set
        {
            ValidatePhone(value);
            _phone = value;
        }
    }

    private void ValidatePhone(string phone)
    {
        if(string.IsNullOrWhiteSpace(phone) || !PhoneValidatorFactory.GetValidator(_countryCode).IsValid(phone))
        {
            throw new ArgumentException("Phone is not valid.");
        }
    }

    public UserRole Role { get; set; } = UserRole.Client;
}
