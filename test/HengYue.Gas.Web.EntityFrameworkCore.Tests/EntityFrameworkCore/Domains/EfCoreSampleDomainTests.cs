using HengYue.Gas.Web.Samples;
using Xunit;

namespace HengYue.Gas.Web.EntityFrameworkCore.Domains;

[Collection(WebTestConsts.CollectionDefinitionName)]
public class EfCoreSampleDomainTests : SampleDomainTests<WebEntityFrameworkCoreTestModule>
{

}
