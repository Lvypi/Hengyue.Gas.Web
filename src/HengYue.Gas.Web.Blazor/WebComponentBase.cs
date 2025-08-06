using HengYue.Gas.Web.Localization;
using Volo.Abp.AspNetCore.Components;

namespace HengYue.Gas.Web.Blazor;

public abstract class WebComponentBase : AbpComponentBase
{
    protected WebComponentBase()
    {
        LocalizationResource = typeof(WebResource);
    }
}
