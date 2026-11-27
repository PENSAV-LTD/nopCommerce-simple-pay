using System.Text;
using System.Text.Json;
using Nop.Plugin.Payments.SimplePay.Messages.Validators;
using Nop.Plugin.Payments.SimplePay.Models.Requests;
using Nop.Plugin.Payments.SimplePay.Models.Responses;
using Nop.Plugin.Payments.SimplePay.Settings;
using Microsoft.Extensions.DependencyInjection;
using Nop.Plugin.Payments.SimplePay.Exceptions;
using System.Text.Json.Serialization.Metadata;
using Nop.Plugin.Payments.SimplePay.Domain;
using Nop.Plugin.Payments.SimplePay.Services;

namespace Nop.Plugin.Payments.SimplePay.Processes;
public class SimplePayStart
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ISimplePayUrlsProvider _sandboxUrlProvider;
    private readonly ISimplePayUrlsProvider _productionUrlProvider;
    private readonly IMessageToSendValidator _messageToSendValidator;
    private readonly SimplePaySettings _simplePaySettings;
    private readonly IResponseService _responseService;
    private readonly JsonSerializerOptions _options;

    public SimplePayStart(
        IHttpClientFactory httpClientFactory,
        [FromKeyedServices("SANDBOX")] ISimplePayUrlsProvider sandboxUrlProvider,
        [FromKeyedServices("PRODUCTION")] ISimplePayUrlsProvider productionUrlProvider,
        IMessageToSendValidator messageToSendValidator,
        SimplePaySettings simplePaySettings,
        IResponseService responseService
        )
    {
        _httpClientFactory = httpClientFactory;
        _sandboxUrlProvider = sandboxUrlProvider;
        _productionUrlProvider = productionUrlProvider;
        _messageToSendValidator = messageToSendValidator;
        _simplePaySettings = simplePaySettings;
        _responseService = responseService;
        _options = new JsonSerializerOptions
        {
            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
        };
    }

    public async Task<StartResponse> Send(StartRequest request)
    {
        var simplePayUrlProvider = GetSimplePayUrlProvider();
        var message = JsonSerializer.Serialize(request, _options);
        await _responseService.InsertPaymentRequestAsync(new SimplePayPaymentRequests
        {
            OrderRef = request.OrderRef,
            Currency = request.Currency,
            Total = request.Total
        });
        using StringContent content = new(message, Encoding.UTF8, "application/json");
        content.Headers.Add("Signature", _messageToSendValidator.CalculateSignature(_simplePaySettings.MerchantKey, message));

        var client = _httpClientFactory.CreateClient();
        using HttpResponseMessage response = await client.PostAsync(simplePayUrlProvider.StartUrl, content);
        response.EnsureSuccessStatusCode();
        var responseContent = await response.Content.ReadAsStringAsync();
        if (responseContent.Contains("errorCodes"))
        {
            var errorResponse = JsonSerializer.Deserialize<ErrorResponse>(responseContent);
            throw new SimplePayError(errorResponse.ErrorCodes);
        }
        response.Headers.TryGetValues("signature", out var signatureValues);
        var responseSignature = _messageToSendValidator.CalculateSignature(
            _simplePaySettings.MerchantKey,
            responseContent);
        if (signatureValues == null
            || signatureValues.Count() == 0
            || signatureValues.First() != responseSignature)
        {
            throw new InvalidOperationException("Response signature header is missing or invalid.");
        }
        return JsonSerializer.Deserialize<StartResponse>(responseContent);
    }

    private ISimplePayUrlsProvider GetSimplePayUrlProvider()
    {
        return _simplePaySettings.UseSandbox ? 
            _sandboxUrlProvider :
            _productionUrlProvider;
    }
}
