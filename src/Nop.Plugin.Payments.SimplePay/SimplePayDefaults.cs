using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nop.Plugin.Payments.SimplePay;
public class SimplePayDefaults
{
    /// <summary>
    /// Gets the plugin system name
    /// </summary>
    public static string SystemName => "Payments.SimplePay";
    public static string PaymentRequestsSystemName => "Payments.SimplePay.PaymentRequests";
    public static string CallbackResponsesSystemName => "Payments.SimplePay.CallbackResponses";
    public static string IpnResponsesSystemName => "Payments.SimplePay.IpnResponses";

    public static string ConfigurationRouteName => "Plugin.Payments.SimplePay.Configure";
}
