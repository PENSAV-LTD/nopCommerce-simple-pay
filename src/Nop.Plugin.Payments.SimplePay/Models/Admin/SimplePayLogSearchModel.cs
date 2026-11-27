using Nop.Web.Framework.Models;

namespace Nop.Plugin.Payments.SimplePay.Models.Admin;

public record SimplePayLogSearchModel : BaseSearchModel
{
    public string SystemName { get; set; }
    public string TitleResourceKey { get; set; }
    public string ListAction { get; set; }
}
