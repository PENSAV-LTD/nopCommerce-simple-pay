using Nop.Core;

namespace Nop.Plugin.Payments.SimplePay.Domain;
public class SimplePayResponses : BaseEntity
{
    public int Code { get; set; }
    public long TransactionId { get; set; }
    public virtual int EventId { get; set; }
    public SimplePayResponseEvents Event { get; set; }
    public string MerchantId { get; set; }
    public string OrderId { get; set; }
    public string Status { get; set; }
    public DateTime? CreatedOnUtc { get; set; }

    public virtual SimplePayResponseEvents Events { get; set; }
}
