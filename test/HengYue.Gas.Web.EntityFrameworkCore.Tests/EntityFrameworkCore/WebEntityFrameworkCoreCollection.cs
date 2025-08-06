using Xunit;

namespace HengYue.Gas.Web.EntityFrameworkCore;

[CollectionDefinition(WebTestConsts.CollectionDefinitionName)]
public class WebEntityFrameworkCoreCollection : ICollectionFixture<WebEntityFrameworkCoreFixture>
{

}
