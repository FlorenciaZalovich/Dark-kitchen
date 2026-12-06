using DomainUser = DarkKitchen.Domain.Entities.User;

namespace DarkKitchen.Api.Models.Orders;

public class SalesReportResponse
{
    public List<SalesPeriodResponse> Periods { get; set; } = [];
    public decimal GeneralTotal { get; set; }

    public static SalesReportResponse FromDomain(
        IEnumerable<(DateTime Date, int ClientId, decimal Total)> sales,
        Func<int, DomainUser?> getUser)
    {
        var periods = sales
            .GroupBy(s => new { s.Date.Year, s.Date.Month })
            .Select(g => new SalesPeriodResponse
            {
                Period = $"{g.Key.Year}-{g.Key.Month:D2}",
                Clients = g.Select(s =>
                {
                    DomainUser? user = null;
                    try
                    {
                        user = getUser(s.ClientId);
                    }
                    catch
                    {
                    }

                    return new SalesClientResponse
                    {
                        ClientName = user != null ? $"{user.Name} {user.Surname}" : $"Client {s.ClientId}",
                        Total = s.Total
                    };
                }).ToList(),
                PeriodTotal = g.Sum(s => s.Total)
            }).ToList();

        return new SalesReportResponse
        {
            Periods = periods,
            GeneralTotal = sales.Sum(s => s.Total)
        };
    }
}

public class SalesPeriodResponse
{
    public string Period { get; set; } = string.Empty;
    public List<SalesClientResponse> Clients { get; set; } = [];
    public decimal PeriodTotal { get; set; }
}

public class SalesClientResponse
{
    public string ClientName { get; set; } = string.Empty;
    public decimal Total { get; set; }
}
