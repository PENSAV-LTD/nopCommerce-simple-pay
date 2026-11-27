using Nop.Plugin.Payments.SimplePay.Domain;
using Nop.Core;

namespace Nop.Plugin.Payments.SimplePay.Services;
public interface IResponseService
{
    public Task InsertResponseAsync(SimplePayResponses response);
    public Task InsertPaymentRequestAsync(SimplePayPaymentRequests request);
    public Task<IPagedList<SimplePayPaymentRequests>> GetPaymentRequestsAsync(int pageIndex = 0, int pageSize = int.MaxValue);
    public Task<IPagedList<SimplePayResponses>> GetResponsesAsync(bool ipn, int pageIndex = 0, int pageSize = int.MaxValue);

}
