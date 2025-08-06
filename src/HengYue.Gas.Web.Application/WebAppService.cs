using HengYue.Gas.Web.Localization;
using Volo.Abp.Application.Services;

namespace HengYue.Gas.Web;

/* Inherit your application services from this class.
 */
public abstract class WebAppService : ApplicationService
{
    protected WebAppService()
    {
        LocalizationResource = typeof(WebResource);
    }
}
