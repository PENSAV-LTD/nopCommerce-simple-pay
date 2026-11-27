namespace Nop.Plugin.Payments.SimplePay.Translations;

public class Admin
{
    public const string PAYMENT_REQUESTS = "Plugins.Payments.SimplePay.PaymentRequests";
    public const string CALLBACK_RESPONSES = "Plugins.Payments.SimplePay.CallbackResponses";
    public const string IPN_RESPONSES = "Plugins.Payments.SimplePay.IpnResponses";
    public const string ORDER_REFERENCE = "Plugins.Payments.SimplePay.OrderReference";
    public const string EVENT = "Plugins.Payments.SimplePay.Event";
    public const string STATUS = "Plugins.Payments.SimplePay.Status";
    public const string TRANSACTION_ID = "Plugins.Payments.SimplePay.TransactionId";
    public const string RESPONSE_CODE = "Plugins.Payments.SimplePay.ResponseCode";
    public const string TOTAL = "Plugins.Payments.SimplePay.Total";
    public const string CURRENCY = "Plugins.Payments.SimplePay.Currency";
    public const string CREATED_ON_UTC = "Plugins.Payments.SimplePay.CreatedOnUtc";

    public static readonly IDictionary<string, string> EnglishTranslation = new Dictionary<string, string>
    {
        { PAYMENT_REQUESTS, "Payment requests" },
        { CALLBACK_RESPONSES, "Callback responses" },
        { IPN_RESPONSES, "IPN responses" },
        { ORDER_REFERENCE, "Order reference" },
        { EVENT, "Event" },
        { STATUS, "Status" },
        { TRANSACTION_ID, "Transaction ID" },
        { RESPONSE_CODE, "Response code" },
        { TOTAL, "Total" },
        { CURRENCY, "Currency" },
        { CREATED_ON_UTC, "Created on (UTC)" }
    };

    public static readonly IDictionary<string, string> HungarianTranslation = new Dictionary<string, string>
    {
        { PAYMENT_REQUESTS, "Fizetési kérések" },
        { CALLBACK_RESPONSES, "Visszahívási válaszok" },
        { IPN_RESPONSES, "IPN válaszok" },
        { ORDER_REFERENCE, "Rendelési azonosító" },
        { EVENT, "Esemény" },
        { STATUS, "Állapot" },
        { TRANSACTION_ID, "Tranzakcióazonosító" },
        { RESPONSE_CODE, "Válaszkód" },
        { TOTAL, "Összeg" },
        { CURRENCY, "Pénznem" },
        { CREATED_ON_UTC, "Létrehozás ideje (UTC)" }
    };
}
