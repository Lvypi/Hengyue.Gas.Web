using HengYue.Gas.Web.Books;
using Xunit;

namespace HengYue.Gas.Web.EntityFrameworkCore.Applications.Books;

[Collection(WebTestConsts.CollectionDefinitionName)]
public class EfCoreBookAppService_Tests : BookAppService_Tests<WebEntityFrameworkCoreTestModule>
{

}