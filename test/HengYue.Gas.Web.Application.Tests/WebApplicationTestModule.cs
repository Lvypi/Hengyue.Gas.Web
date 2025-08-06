using Volo.Abp.Modularity;

namespace HengYue.Gas.Web;

[DependsOn(
    typeof(WebApplicationModule),
    typeof(WebDomainTestModule)
)]
public class WebApplicationTestModule : AbpModule
{

}
