namespace DarkKitchen.Domain.Entities;

public class Product
{
    private const string CodeErrorMessage = "Code must be between 5 and 20 characters.";
    private const string NameErrorMessage = "Name must be between 10 and 50 characters.";
    private const string DescriptionErrorMessage = "Description must be between 20 and 500 characters.";

    private string _code = null!;
    private string _name = null!;
    private string _description = null!;
    public Category Category { get; set; }
    public int Id { get; set; }
    public bool IsActive { get; set; } = true;
    public string Code
    {
        get
        {
            return _code;
        }

        set
        {
            ValidateLength(value, 5, 20, CodeErrorMessage);
            if(!System.Text.RegularExpressions.Regex.IsMatch(value, @"^[a-zA-Z0-9]+$"))
            {
                throw new ArgumentException("Code must be alphanumeric.");
            }

            _code = value;
        }
    }

    public string Name
    {
        get
        {
            return _name;
        }

        set
        {
            ValidateLength(value, 10, 50, NameErrorMessage);
            _name = value;
        }
    }

    public string Description
    {
        get
        {
            return _description;
        }

        set
        {
            ValidateLength(value, 20, 500, DescriptionErrorMessage);
            _description = value;
        }
    }

    public CommercialLine CommercialLine { get; set; }

    private void ValidateLength(string value, int min, int max, string errorMessage)
    {
        if(string.IsNullOrWhiteSpace(value) || value.Length < min || value.Length > max)
        {
            throw new ArgumentException(errorMessage);
        }
    }

    private const string PhotosCountErrorMessage = "Photos must have at least 1 and at most 3 images.";
    private const string PhotosFormatErrorMessage = "Photos must be in jpg format.";
    private List<string> _photos = null!;

    public List<string> Photos
    {
        get
        {
            return _photos;
        }

        set
        {
            ValidatePhotosCount(value);
            ValidatePhotosFormat(value);
            _photos = value;
        }
    }

    private void ValidatePhotosCount(List<string> photos)
    {
        if(photos == null || photos.Count == 0 || photos.Count > 3)
        {
            throw new ArgumentException(PhotosCountErrorMessage);
        }
    }

    private void ValidatePhotosFormat(List<string> photos)
    {
        if(photos.Any(photo => !photo.EndsWith(".jpg")))
        {
            throw new ArgumentException(PhotosFormatErrorMessage);
        }
    }

    private const string PriceErrorMessage = "Price must be greater than 0.";
    private decimal _price;

    public decimal Price
    {
        get
        {
            return _price;
        }

        set
        {
            ValidatePrice(value);
            _price = value;
        }
    }

    private void ValidatePrice(decimal price)
    {
        if(price <= 0)
        {
            throw new ArgumentException(PriceErrorMessage);
        }
    }
}
