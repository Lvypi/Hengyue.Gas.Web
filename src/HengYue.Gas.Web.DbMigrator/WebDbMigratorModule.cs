using HengYue.Gas.Web.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace HengYue.Gas.Web.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(WebEntityFrameworkCoreModule),
    typeof(WebApplicationContractsModule)
)]
public class WebDbMigratorModule : AbpModule
{
}
