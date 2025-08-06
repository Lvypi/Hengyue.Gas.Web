using Volo.Abp.Ui.Branding;
using Volo.Abp.DependencyInjection;
using Microsoft.Extensions.Localization;
using HengYue.Gas.Web.Localization;

namespace HengYue.Gas.Web.Blazor.Client;

[Dependency(ReplaceServices = true)]
public class WebBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<WebResource> _localizer;

    public WebBrandingProvider(IStringLocalizer<WebResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}
