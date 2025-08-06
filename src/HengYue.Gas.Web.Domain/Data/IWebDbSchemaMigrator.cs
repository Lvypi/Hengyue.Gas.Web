using System.Threading.Tasks;

namespace HengYue.Gas.Web.Data;

public interface IWebDbSchemaMigrator
{
    Task MigrateAsync();
}
