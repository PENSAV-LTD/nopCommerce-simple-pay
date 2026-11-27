using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Plugin.Payments.SimplePay.Models.Admin;
using Nop.Plugin.Payments.SimplePay.Services;
using Nop.Services.Security;
using Nop.Web.Framework;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Models.Extensions;
using Nop.Web.Framework.Mvc.Filters;

namespace Nop.Plugin.Payments.SimplePay.Controllers;

[Area(AreaNames.ADMIN)]
[AuthorizeAdmin]
[AutoValidateAntiforgeryToken]
public class SimplePayAdminController : BasePluginController
{
    private readonly IResponseService _responseService;

    public SimplePayAdminController(IResponseService responseService)
    {
        _responseService = responseService;
    }

    [CheckPermission(StandardPermission.Configuration.MANAGE_PAYMENT_METHODS)]
    public IActionResult PaymentRequests()
    {
        return View("~/Plugins/Payments.SimplePay/Views/Admin/Logs.cshtml", PrepareSearchModel(Translations.Admin.PAYMENT_REQUESTS, "PaymentRequestsList", SimplePayDefaults.PaymentRequestsSystemName));
    }

    [HttpPost]
    [CheckPermission(StandardPermission.Configuration.MANAGE_PAYMENT_METHODS)]
    public async Task<IActionResult> PaymentRequestsList(SimplePayLogSearchModel searchModel)
    {
        var requests = await _responseService.GetPaymentRequestsAsync(searchModel.Page - 1, searchModel.PageSize);
        var model = await new SimplePayLogListModel().PrepareToGridAsync(searchModel, requests, () =>
            requests.SelectAwait(async request => new SimplePayLogModel
            {
                Id = request.Id,
                OrderRef = request.OrderRef,
                Total = request.Total,
                Currency = request.Currency,
                CreatedOnUtc = request.CreatedOnUtc
            }));

        return Json(model);
    }

    [CheckPermission(StandardPermission.Configuration.MANAGE_PAYMENT_METHODS)]
    public IActionResult CallbackResponses()
    {
        return View("~/Plugins/Payments.SimplePay/Views/Admin/Logs.cshtml", PrepareSearchModel(Translations.Admin.CALLBACK_RESPONSES, "CallbackResponsesList", SimplePayDefaults.CallbackResponsesSystemName));
    }

    [HttpPost]
    [CheckPermission(StandardPermission.Configuration.MANAGE_PAYMENT_METHODS)]
    public Task<IActionResult> CallbackResponsesList(SimplePayLogSearchModel searchModel)
    {
        return ResponsesListAsync(searchModel, false);
    }

    [CheckPermission(StandardPermission.Configuration.MANAGE_PAYMENT_METHODS)]
    public IActionResult IpnResponses()
    {
        return View("~/Plugins/Payments.SimplePay/Views/Admin/Logs.cshtml", PrepareSearchModel(Translations.Admin.IPN_RESPONSES, "IpnResponsesList", SimplePayDefaults.IpnResponsesSystemName));
    }

    [HttpPost]
    [CheckPermission(StandardPermission.Configuration.MANAGE_PAYMENT_METHODS)]
    public Task<IActionResult> IpnResponsesList(SimplePayLogSearchModel searchModel)
    {
        return ResponsesListAsync(searchModel, true);
    }

    private async Task<IActionResult> ResponsesListAsync(SimplePayLogSearchModel searchModel, bool ipn)
    {
        var responses = await _responseService.GetResponsesAsync(ipn, searchModel.Page - 1, searchModel.PageSize);
        var model = await new SimplePayLogListModel().PrepareToGridAsync(searchModel, responses, () =>
            responses.SelectAwait(async response => new SimplePayLogModel
            {
                Id = response.Id,
                OrderRef = response.OrderId,
                Event = ipn ? "IPN" : response.Status,
                Status = response.Status,
                TransactionId = response.TransactionId,
                ResponseCode = response.Code,
                CreatedOnUtc = response.CreatedOnUtc
            }));

        return Json(model);
    }

    private static SimplePayLogSearchModel PrepareSearchModel(string titleResourceKey, string listAction, string systemName)
    {
        var model = new SimplePayLogSearchModel
        {
            TitleResourceKey = titleResourceKey,
            ListAction = listAction,
            SystemName = systemName
        };
        model.SetGridPageSize();
        return model;
    }
}
