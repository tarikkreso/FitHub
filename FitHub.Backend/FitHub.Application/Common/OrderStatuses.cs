namespace FitHub.Application.Common;

/// <summary>
/// Order status values and the single business rule for which of them count as revenue.
/// Draft, Pending, Cancelled and Shipped orders represent no settled payment and must
/// never be summed into revenue figures on dashboards or reports.
/// </summary>
public static class OrderStatuses
{
    public const string Draft = "Draft";
    public const string Pending = "Pending";
    public const string Paid = "Paid";
    public const string Completed = "Completed";
    public const string Cancelled = "Cancelled";
    public const string Shipped = "Shipped";

    /// <summary>Statuses that represent an actual payment and may be counted as revenue.</summary>
    public static readonly string[] RevenueRecognized = [Paid, Completed];
}
