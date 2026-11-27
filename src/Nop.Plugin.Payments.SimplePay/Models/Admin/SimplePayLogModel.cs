using Nop.Web.Framework.Models;

namespace Nop.Plugin.Payments.SimplePay.Models.Admin;

public record SimplePayLogModel : BaseNopEntityModel
{
    public string OrderRef { get; set; }
    public string Event { get; set; }
    public string Status { get; set; }
    public long? TransactionId { get; set; }
    public int? ResponseCode { get; set; }
    public decimal? Total { get; set; }
    public string Currency { get; set; }
    public DateTime? CreatedOnUtc { get; set; }
}
