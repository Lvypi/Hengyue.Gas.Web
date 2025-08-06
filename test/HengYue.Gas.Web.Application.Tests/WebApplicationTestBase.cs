using Volo.Abp.Modularity;

namespace HengYue.Gas.Web;

public abstract class WebApplicationTestBase<TStartupModule> : WebTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
