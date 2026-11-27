using Nop.Core;

namespace Nop.Plugin.Payments.SimplePay.Domain;

public class SimplePayPaymentRequests : BaseEntity
{
    public string OrderRef { get; set; }
    public string Currency { get; set; }
    public decimal Total { get; set; }
    public DateTime CreatedOnUtc { get; set; }
}
