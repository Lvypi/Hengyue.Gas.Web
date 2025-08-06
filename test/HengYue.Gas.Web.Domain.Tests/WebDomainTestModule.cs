using Volo.Abp.Modularity;

namespace HengYue.Gas.Web;

[DependsOn(
    typeof(WebDomainModule),
    typeof(WebTestBaseModule)
)]
public class WebDomainTestModule : AbpModule
{

}
