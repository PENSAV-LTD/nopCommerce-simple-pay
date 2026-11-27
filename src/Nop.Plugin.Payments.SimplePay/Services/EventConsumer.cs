using Nop.Services.Plugins;
using Nop.Services.Security;
using Nop.Services.Localization;
using Nop.Web.Framework.Events;
using Nop.Web.Framework.Menu;
using Nop.Core;
using Nop.Web.Framework.Models;

namespace Nop.Plugin.Payments.SimplePay.Services;

public class EventConsumer : BaseAdminMenuCreatedEventConsumer
{
    private readonly ILocalizationService _localizationService;
    private readonly IPermissionService _permissionService;
    private readonly IWorkContext _workContext;
    private readonly IAdminMenu _adminMenu;

    protected override string PluginSystemName => SimplePayDefaults.SystemName;

    public EventConsumer(
        IAdminMenu adminMenu,
        ILocalizationService localizationService,
        IPermissionService permissionService,
        IPluginManager<IPlugin> pluginManager,
        IWorkContext workContext) : base(pluginManager)
    {
        _adminMenu = adminMenu;
        _localizationService = localizationService;
        _permissionService = permissionService;
        _workContext = workContext;
    }

    protected override async Task<bool> CheckAccessAsync()
    {
        return await _permissionService.AuthorizeAsync(StandardPermission.Configuration.MANAGE_PAYMENT_METHODS);
    }

    protected override async Task<AdminMenuItem> GetAdminMenuItemAsync(IPlugin plugin)
    {
        var language = await _workContext.GetWorkingLanguageAsync();

        return new AdminMenuItem
        {
            Visible = true,
            SystemName = plugin.PluginDescriptor.SystemName,
            Title = await _localizationService.GetLocalizedFriendlyNameAsync(plugin, language.Id),
            IconClass = "far fa-dot-circle",
            ChildNodes = new List<AdminMenuItem>
            {
                new()
                {
                    Visible = true,
                    SystemName =  SimplePayDefaults.PaymentRequestsSystemName,
                    Title = await _localizationService.GetResourceAsync(Translations.Admin.PAYMENT_REQUESTS),
                    Url = _adminMenu.GetMenuItemUrl("SimplePayAdmin", "PaymentRequests"),
                    IconClass = "far fa-circle"
                },
                new()
                {
                    Visible = true,
                    SystemName = SimplePayDefaults.CallbackResponsesSystemName,
                    Title = await _localizationService.GetResourceAsync(Translations.Admin.CALLBACK_RESPONSES),
                    Url = _adminMenu.GetMenuItemUrl("SimplePayAdmin", "CallbackResponses"),
                    IconClass = "far fa-circle"
                },
                new()
                {
                    Visible = true,
                    SystemName = SimplePayDefaults.IpnResponsesSystemName,
                    Title = await _localizationService.GetResourceAsync(Translations.Admin.IPN_RESPONSES),
                    Url = _adminMenu.GetMenuItemUrl("SimplePayAdmin", "IpnResponses"),
                    IconClass = "far fa-circle"
                }
            }
        };
    }

    /// <summary>
    /// 
    /// </summary>
    protected override MenuItemInsertType InsertType => MenuItemInsertType.TryAfterThanBefore;

    /// <summary>
    /// The system name of the menu item after with need to insert the current one
    /// </summary>
    protected override string AfterMenuSystemName => "Misc.Zettle";

    /// <summary>
    /// The system name of the menu item before with need to insert the current one
    /// </summary>
    protected override string BeforeMenuSystemName => "Local plugins";
}
