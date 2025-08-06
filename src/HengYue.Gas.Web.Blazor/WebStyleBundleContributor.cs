using Volo.Abp.AspNetCore.Mvc.UI.Bundling;

namespace HengYue.Gas.Web.Blazor;

public class WebStyleBundleContributor : BundleContributor
{
    public override void ConfigureBundle(BundleConfigurationContext context)
    {
        context.Files.Add(new BundleFile("main.css", true));
    }
}
