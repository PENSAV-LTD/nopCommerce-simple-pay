using Nop.Core;
using Nop.Data;
using Nop.Plugin.Payments.SimplePay.Domain;

namespace Nop.Plugin.Payments.SimplePay.Services;
public class ResponseService : IResponseService
{
    private readonly IRepository<SimplePayResponseEvents> _responseEventsRepository;
    private readonly IRepository<SimplePayResponses> _responsesRepository;
    private readonly IRepository<SimplePayPaymentRequests> _paymentRequestsRepository;

    public ResponseService(
        IRepository<SimplePayResponseEvents> responseEventsRepository,
        IRepository<SimplePayResponses> responsesRepository,
        IRepository<SimplePayPaymentRequests> paymentRequestsRepository
        )
    {
        _responseEventsRepository = responseEventsRepository;
        _responsesRepository = responsesRepository;
        _paymentRequestsRepository = paymentRequestsRepository;
    }

    public async Task InsertResponseAsync(SimplePayResponses response)
    {
        ArgumentNullException.ThrowIfNull(response);
        ArgumentNullException.ThrowIfNull(response.Events);

        response.CreatedOnUtc = DateTime.UtcNow;
        await _responseEventsRepository.InsertAsync(response.Events);
        response.EventId = response.Events.Id;
        await _responsesRepository.InsertAsync(response);
    }

    public async Task InsertPaymentRequestAsync(SimplePayPaymentRequests request)
    {
        ArgumentNullException.ThrowIfNull(request);

        request.CreatedOnUtc = DateTime.UtcNow;
        await _paymentRequestsRepository.InsertAsync(request);
    }

    public async Task<IPagedList<SimplePayPaymentRequests>> GetPaymentRequestsAsync(int pageIndex = 0, int pageSize = int.MaxValue)
    {
        var query = _paymentRequestsRepository.Table
            .OrderByDescending(request => request.CreatedOnUtc)
            .ThenByDescending(request => request.Id);

        return await query.ToPagedListAsync(pageIndex, pageSize);
    }

    public async Task<IPagedList<SimplePayResponses>> GetResponsesAsync(bool ipn, int pageIndex = 0, int pageSize = int.MaxValue)
    {
        var query = from response in _responsesRepository.Table
                    join responseEvent in _responseEventsRepository.Table on response.EventId equals responseEvent.Id
                    where ipn ? responseEvent.Name == "IPN" : responseEvent.Name != "IPN"
                    orderby response.CreatedOnUtc descending, response.Id descending
                    select response;

        return await query.ToPagedListAsync(pageIndex, pageSize);
    }
}
