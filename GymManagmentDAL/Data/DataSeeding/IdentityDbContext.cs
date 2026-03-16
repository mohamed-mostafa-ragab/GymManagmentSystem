using GymManagmentDAL.Entites;
using Microsoft.AspNetCore.Identity;

namespace GymManagmentDAL.Data.DataSeeding
{
    public static class IdentityDbContext
    {
        public static bool SeedData(RoleManager<IdentityRole>roleManager , UserManager<ApplicationUser> userManager)
        {
            try
            {
                var HasUsers=userManager.Users.Any();
                var HasRoles = roleManager.Roles.Any();
                if (HasUsers && HasRoles) return false;
                if (!HasRoles)
                {
                    var Roles = new List<IdentityRole>()
                    {
                        new()
                        {
                            Name="SuperAdmin"
                        },
                        new() {Name="Admin"}
                    };
                    foreach (var Role in Roles)
                    {
                        if(!roleManager.RoleExistsAsync(Role.Name!).Result)
                        roleManager.CreateAsync( Role).Wait();
                    }
                }
                if (!HasUsers)
                {
                    var MainAdmin = new ApplicationUser()
                    {
                        FirstName = "Mohamed",
                        LastName = "Mostafa",
                        UserName="MohamedMostafa",
                        Email="Test@gmail.com",
                        PhoneNumber="01123456789"
                    };
                    userManager.CreateAsync(MainAdmin,"P@ssw0rd").Wait();
                    userManager.AddToRoleAsync(MainAdmin, "SuperAdmin");
                    var Admin = new ApplicationUser()
                    {
                        FirstName = "Mohamed",
                        LastName = "Mostafa2",
                        UserName = "MohamedMostafa2",
                        Email = "Test2@gmail.com",
                        PhoneNumber = "01223456789"
                    };
                    userManager.CreateAsync(Admin, "P@ssw0rd").Wait();
                    userManager.AddToRoleAsync(Admin, "Admin");
                }
                return true;
            }
            catch (Exception ex) {
                Console.WriteLine(ex);
                return false;
            }

        } 
    }
}
