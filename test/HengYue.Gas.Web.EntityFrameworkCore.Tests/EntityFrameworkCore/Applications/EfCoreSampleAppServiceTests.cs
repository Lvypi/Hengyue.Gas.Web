using HengYue.Gas.Web.Samples;
using Xunit;

namespace HengYue.Gas.Web.EntityFrameworkCore.Applications;

[Collection(WebTestConsts.CollectionDefinitionName)]
public class EfCoreSampleAppServiceTests : SampleAppServiceTests<WebEntityFrameworkCoreTestModule>
{

}
