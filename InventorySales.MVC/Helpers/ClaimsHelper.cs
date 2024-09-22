using Microsoft.AspNetCore.Identity;
using InventorySales.MVC.Models;
using System.Reflection;
using System.Security.Claims;

namespace InventorySales.MVC.Helpers
{
    public static class ClaimsHelper
    {
        public static void GetPermissions(this List<RoleClaimsViewModel> allPermissions, Type policy, string roleId)
        {
            FieldInfo[] fields = policy.GetFields(BindingFlags.Static | BindingFlags.Public);

            foreach (FieldInfo fi in fields)
            {
                var value = fi.GetValue(null).ToString();
                var moduleName = value.Split('.')[1]; 

                allPermissions.Add(new RoleClaimsViewModel
                {
                    Value = value,
                    Type = "Permissions",
                    Module = moduleName // Set the module name
                });
            }
        }


        public static async Task AddPermissionClaim(this RoleManager<IdentityRole> roleManager, IdentityRole role, string permission)
        {
            var allClaims = await roleManager.GetClaimsAsync(role);
            if (!allClaims.Any(a => a.Type == "Permission" && a.Value == permission))
            {
                await roleManager.AddClaimAsync(role, new Claim("Permission", permission));
            }
        }
    }
}
