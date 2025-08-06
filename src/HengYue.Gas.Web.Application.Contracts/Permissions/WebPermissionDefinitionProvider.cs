using HengYue.Gas.Web.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;
using Volo.Abp.MultiTenancy;

namespace HengYue.Gas.Web.Permissions;

public class WebPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(WebPermissions.GroupName);

        var booksPermission = myGroup.AddPermission(WebPermissions.Books.Default, L("Permission:Books"));
        booksPermission.AddChild(WebPermissions.Books.Create, L("Permission:Books.Create"));
        booksPermission.AddChild(WebPermissions.Books.Edit, L("Permission:Books.Edit"));
        booksPermission.AddChild(WebPermissions.Books.Delete, L("Permission:Books.Delete"));
        //Define your own permissions here. Example:
        //myGroup.AddPermission(WebPermissions.MyPermission1, L("Permission:MyPermission1"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<WebResource>(name);
    }
}
