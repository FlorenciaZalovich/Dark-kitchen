using DarkKitchen.Domain.Entities;

namespace DarkKitchen.Domain.Test;

[TestClass]
public class UserTest
{
    [TestMethod]
    public void User_WithValidData_CreatesSuccessfully()
    {
        var user = new User
        {
            Name = "Ana García",
            Email = "ana@example.com",
            Password = "Segura@Pass1xyz!",
            Role = UserRole.Client,
        };

        Assert.AreEqual("Ana García", user.Name);
        Assert.AreEqual("ana@example.com", user.Email);
        Assert.AreEqual(UserRole.Client, user.Role);
    }

    [TestMethod]
    public void User_WithEmptyName_ThrowsArgumentException()
    {
        Assert.ThrowsException<ArgumentException>(() =>
        {
            var user = new User { Name = string.Empty };
        });
    }

    [TestMethod]
    public void User_WithNullName_ThrowsArgumentException()
    {
        Assert.ThrowsException<ArgumentException>(() =>
        {
            var user = new User { Name = null! };
        });
    }

    [TestMethod]
    public void User_WithEmailWithoutDomain_ThrowsArgumentException()
    {
        Assert.ThrowsException<ArgumentException>(() =>
            new User { Email = "user@" });
    }

    [TestMethod]
    public void User_WithEmailOnlyAtSign_ThrowsArgumentException()
    {
        Assert.ThrowsException<ArgumentException>(() =>
            new User { Email = "@" });
    }

    [TestMethod]
    public void User_WithEmailNoDot_ThrowsArgumentException()
    {
        Assert.ThrowsException<ArgumentException>(() =>
            new User { Email = "user@domaincom" });
    }

    [TestMethod]
    public void User_WithValidEmail_SetsEmail()
    {
        var user = new User { Email = "user@example.com" };
        Assert.AreEqual("user@example.com", user.Email);
    }

    [TestMethod]
    public void User_WithPasswordTooShort_ThrowsArgumentException()
    {
        Assert.ThrowsException<ArgumentException>(() =>
            new User { Password = "Short1!" });
    }

    [TestMethod]
    public void User_WithPasswordTooLong_ThrowsArgumentException()
    {
        Assert.ThrowsException<ArgumentException>(() =>
            new User { Password = "Segura@Pass1xyz!ExtraLong99" });
    }

    [TestMethod]
    public void User_WithPasswordNoUppercase_ThrowsArgumentException()
    {
        Assert.ThrowsException<ArgumentException>(() =>
            new User { Password = "segura@pass1xyz!" });
    }

    [TestMethod]
    public void User_WithPasswordNoLowercase_ThrowsArgumentException()
    {
        Assert.ThrowsException<ArgumentException>(() =>
            new User { Password = "SEGURA@PASS1XYZ!" });
    }

    [TestMethod]
    public void User_WithPasswordNoNumber_ThrowsArgumentException()
    {
        Assert.ThrowsException<ArgumentException>(() =>
            new User { Password = "Segura@Passxyzabc!" });
    }

    [TestMethod]
    public void User_WithPasswordNoSymbol_ThrowsArgumentException()
    {
        Assert.ThrowsException<ArgumentException>(() =>
            new User { Password = "SeguraPass1xyzabc" });
    }

    [TestMethod]
    public void User_WithPasswordNumericSequence_ThrowsArgumentException()
    {
        Assert.ThrowsException<ArgumentException>(() =>
            new User { Password = "Segura@Pass123xyz" });
    }

    [TestMethod]
    public void User_WithValidPassword_SetsPassword()
    {
        var user = new User { Password = "Segura@Pass1xyz!" };
        Assert.AreEqual("Segura@Pass1xyz!", user.Password);
    }

    [TestMethod]
    public void User_DefaultRole_IsClient()
    {
        var user = new User();

        Assert.AreEqual(UserRole.Client, user.Role);
    }

    [TestMethod]
    public void User_WithValidSurname_SetsSurname()
    {
        var user = new User { Surname = "García" };
        Assert.AreEqual("García", user.Surname);
    }

    [TestMethod]
    public void User_WithSurnameTooShort_ThrowsArgumentException()
    {
        Assert.ThrowsException<ArgumentException>(() =>
            new User { Surname = "Ab" });
    }

    [TestMethod]
    public void User_WithSurnameTooLong_ThrowsArgumentException()
    {
        Assert.ThrowsException<ArgumentException>(() =>
            new User { Surname = new string('A', 26) });
    }

    [TestMethod]
    public void User_WithEmptySurname_ThrowsArgumentException()
    {
        Assert.ThrowsException<ArgumentException>(() =>
            new User { Surname = string.Empty });
    }

    [TestMethod]
    public void User_WithValidUruguayanPhone_SetsPhone()
    {
        var user = new User { CountryCode = "UY", Phone = "+59891234567" };
        Assert.AreEqual("+59891234567", user.Phone);
    }

    [TestMethod]
    public void User_WithInvalidUruguayanPhone_ThrowsArgumentException()
    {
        Assert.ThrowsException<ArgumentException>(() =>
            new User { CountryCode = "UY", Phone = "+59821234567" });
    }

    [TestMethod]
    public void User_WithUnsupportedCountry_ThrowsArgumentException()
    {
        Assert.ThrowsException<ArgumentException>(() =>
            new User { CountryCode = "XX" });
    }

    [TestMethod]
    public void User_DefaultCountryCode_IsUY()
    {
        var user = new User();
        Assert.AreEqual("UY", user.CountryCode);
    }
}
