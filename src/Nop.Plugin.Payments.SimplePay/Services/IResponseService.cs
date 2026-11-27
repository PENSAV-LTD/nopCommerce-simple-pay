using Nop.Plugin.Payments.SimplePay.Domain;
using Nop.Core;

namespace Nop.Plugin.Payments.SimplePay.Services;
public interface IResponseService
{
    public Task InsertResponseAsync(Responses response);
    public Task InsertPaymentRequestAsync(PaymentRequests request);
    public Task<IPagedList<PaymentRequests>> GetPaymentRequestsAsync(int pageIndex = 0, int pageSize = int.MaxValue);
    public Task<IPagedList<Responses>> GetResponsesAsync(bool ipn, int pageIndex = 0, int pageSize = int.MaxValue);

}
