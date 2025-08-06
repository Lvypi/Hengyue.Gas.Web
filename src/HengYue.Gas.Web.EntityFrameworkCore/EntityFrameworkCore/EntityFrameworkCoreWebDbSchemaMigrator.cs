using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using HengYue.Gas.Web.Data;
using Volo.Abp.DependencyInjection;

namespace HengYue.Gas.Web.EntityFrameworkCore;

public class EntityFrameworkCoreWebDbSchemaMigrator
    : IWebDbSchemaMigrator, ITransientDependency
{
    private readonly IServiceProvider _serviceProvider;

    public EntityFrameworkCoreWebDbSchemaMigrator(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task MigrateAsync()
    {
        /* We intentionally resolving the WebDbContext
         * from IServiceProvider (instead of directly injecting it)
         * to properly get the connection string of the current tenant in the
         * current scope.
         */

        await _serviceProvider
            .GetRequiredService<WebDbContext>()
            .Database
            .MigrateAsync();
    }
}
