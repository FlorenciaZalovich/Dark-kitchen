namespace DarkKitchen.Domain.Entities;

public class Promotion
{
    private const string NameErrorMessage = "Name can not be empty.";

    private string _name = null!;
    public int Id { get; set; }
    public string Name
    {
        get
        {
            return _name;
        }

        set
        {
            if(string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException(NameErrorMessage);
            }

            _name = value;
        }
    }

    private const string DatesErrorMessage = "DateTo must be greater than DateFrom.";

    private DateTime _dateFrom;
    private DateTime _dateTo;

    public DateTime DateFrom
    {
        get { return _dateFrom; }
        set { _dateFrom = value; }
    }

    public DateTime DateTo
    {
        get
        {
            return _dateTo;
        }

        set
        {
            ValidateDateTo(value);
            _dateTo = value;
        }
    }

    private void ValidateDateTo(DateTime dateTo)
    {
        if(dateTo <= _dateFrom)
        {
            throw new ArgumentException(DatesErrorMessage);
        }
    }

    private const string DiscountPercentageErrorMessage = "Discount percentage must be between 1 and 100.";

    private int _discountPercentage;

    public int DiscountPercentage
    {
        get
        {
            return _discountPercentage;
        }

        set
        {
            ValidateDiscountPercentage(value);
            _discountPercentage = value;
        }
    }

    private void ValidateDiscountPercentage(int discountPercentage)
    {
        if(discountPercentage <= 0 || discountPercentage > 100)
        {
            throw new ArgumentException(DiscountPercentageErrorMessage);
        }
    }

    private const string ProductsErrorMessage = "Promotion must have at least one product.";

    private List<Product> _products = null!;

    public List<Product> Products
    {
        get
        {
            return _products;
        }

        set
        {
            ValidateProducts(value);
            _products = value;
        }
    }

    private void ValidateProducts(List<Product> products)
    {
        if(products == null || products.Count == 0)
        {
            throw new ArgumentException(ProductsErrorMessage);
        }
    }
}
