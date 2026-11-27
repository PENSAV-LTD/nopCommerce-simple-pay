using Nop.Core;
using Nop.Data;
using Nop.Plugin.Payments.SimplePay.Domain;

namespace Nop.Plugin.Payments.SimplePay.Services;
public class ResponseService : IResponseService
{
    private readonly IRepository<ResponseEvents> _responseEventsRepository;
    private readonly IRepository<Responses> _responsesRepository;
    private readonly IRepository<PaymentRequests> _paymentRequestsRepository;

    public ResponseService(
        IRepository<ResponseEvents> responseEventsRepository,
        IRepository<Responses> responsesRepository,
        IRepository<PaymentRequests> paymentRequestsRepository
        )
    {
        _responseEventsRepository = responseEventsRepository;
        _responsesRepository = responsesRepository;
        _paymentRequestsRepository = paymentRequestsRepository;
    }

    public async Task InsertResponseAsync(Responses response)
    {
        ArgumentNullException.ThrowIfNull(response);
        ArgumentNullException.ThrowIfNull(response.Events);

        response.CreatedOnUtc = DateTime.UtcNow;
        await _responseEventsRepository.InsertAsync(response.Events);
        response.EventId = response.Events.Id;
        await _responsesRepository.InsertAsync(response);
    }

    public async Task InsertPaymentRequestAsync(PaymentRequests request)
    {
        ArgumentNullException.ThrowIfNull(request);

        request.CreatedOnUtc = DateTime.UtcNow;
        await _paymentRequestsRepository.InsertAsync(request);
    }

    public async Task<IPagedList<PaymentRequests>> GetPaymentRequestsAsync(int pageIndex = 0, int pageSize = int.MaxValue)
    {
        var query = _paymentRequestsRepository.Table
            .OrderByDescending(request => request.CreatedOnUtc)
            .ThenByDescending(request => request.Id);

        return await query.ToPagedListAsync(pageIndex, pageSize);
    }

    public async Task<IPagedList<Responses>> GetResponsesAsync(bool ipn, int pageIndex = 0, int pageSize = int.MaxValue)
    {
        var query = from response in _responsesRepository.Table
                    join responseEvent in _responseEventsRepository.Table on response.EventId equals responseEvent.Id
                    where ipn ? responseEvent.Name == "IPN" : responseEvent.Name != "IPN"
                    orderby response.CreatedOnUtc descending, response.Id descending
                    select response;

        return await query.ToPagedListAsync(pageIndex, pageSize);
    }
}
