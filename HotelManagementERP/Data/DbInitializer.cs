using HotelManagementERP.Constants;
using HotelManagementERP.Models.Identity;
using HotelManagementERP.Models.Room;
using Microsoft.AspNetCore.Identity;

namespace HotelManagementERP.Data
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        ApplicationDbContext context)
        {
            // ROLES


            if (!await roleManager.RoleExistsAsync(Roles.SuperAdmin))
            {
                await roleManager.CreateAsync(
                    new IdentityRole(Roles.SuperAdmin));
            }

            if (!await roleManager.RoleExistsAsync(Roles.Manager))
            {
                await roleManager.CreateAsync(
                    new IdentityRole(Roles.Manager));
            }

            if (!await roleManager.RoleExistsAsync(Roles.Receptionist))
            {
                await roleManager.CreateAsync(
                    new IdentityRole(Roles.Receptionist));
            }

            if (!await roleManager.RoleExistsAsync(Roles.Housekeeping))
            {
                await roleManager.CreateAsync(
                    new IdentityRole(Roles.Housekeeping));
            }

            if (!await roleManager.RoleExistsAsync(Roles.Guest))
            {
                await roleManager.CreateAsync(
                    new IdentityRole(Roles.Guest));
            }

            // SUPER ADMIN


            var superAdmin =
                await userManager.FindByEmailAsync(
                    "superadmin@gmail.com");

            if (superAdmin == null)
            {
                superAdmin = new ApplicationUser
                {
                    UserName = "superadmin123",
                    Email = "superadmin@gmail.com",
                    EmailConfirmed = true,

                    EmployeeNo = "ADM-001",
                    FirstName = "System",
                    LastName = "Administrator",

                    IsActive = true,
                    IsOnDuty = false,

                    LastLogin = null,
                    LastLogout = null,

                    CreatedDate = DateTime.Now,
                    CreatedBy = "System"
                };

                var result =
                    await userManager.CreateAsync(
                        superAdmin,
                        "Superadmin@123");

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(
                        superAdmin,
                        Roles.SuperAdmin);
                }
            }


            // MANAGER

            var manager =
                await userManager.FindByEmailAsync(
                    "manager@gmail.com");

            if (manager == null)
            {
                manager = new ApplicationUser
                {
                    UserName = "manager123",
                    Email = "manager@gmail.com",
                    EmailConfirmed = true,

                    EmployeeNo = "MGR-001",
                    FirstName = "Hotel",
                    LastName = "Manager",

                    IsActive = true,
                    IsOnDuty = false,

                    LastLogin = null,
                    LastLogout = null,

                    CreatedDate = DateTime.Now,
                    CreatedBy = "System"
                };

                var result =
                    await userManager.CreateAsync(
                        manager,
                        "Manager@123");

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(
                        manager,
                        Roles.Manager);
                }
            }

            //receptionist
            var receptionist1 = await userManager.FindByEmailAsync("receptionist1@gmail.com");

            if (receptionist1 == null)
            {
                receptionist1 = new ApplicationUser
                {
                    UserName = "receptionist1",
                    Email = "receptionist1@gmail.com",
                    EmailConfirmed = true,

                    EmployeeNo = "REC-001",
                    FirstName = "Maria",
                    LastName = "Santos",

                    IsActive = true,
                    IsOnDuty = false,

                    LastLogin = null,
                    LastLogout = null,

                    CreatedDate = DateTime.Now,
                    CreatedBy = "System"
                };

                var result = await userManager.CreateAsync(
                    receptionist1,
                    "Receptionist@123");

                if (result.Succeeded)
                    await userManager.AddToRoleAsync(receptionist1, Roles.Receptionist);
            }
            //receptionist2
            var receptionist2 = await userManager.FindByEmailAsync("receptionist2@gmail.com");

            if (receptionist2 == null)
            {
                receptionist2 = new ApplicationUser
                {
                    UserName = "receptionist2",
                    Email = "receptionist2@gmail.com",
                    EmailConfirmed = true,

                    EmployeeNo = "REC-002",
                    FirstName = "John",
                    LastName = "Dela Cruz",

                    IsActive = true,
                    IsOnDuty = false,

                    LastLogin = null,
                    LastLogout = null,

                    CreatedDate = DateTime.Now,
                    CreatedBy = "System"
                };

                var result = await userManager.CreateAsync(
                    receptionist2,
                    "Receptionist@123");

                if (result.Succeeded)
                    await userManager.AddToRoleAsync(receptionist2, Roles.Receptionist);
            }

            //housekeeper1
            var housekeeping1 = await userManager.FindByEmailAsync("housekeeping1@gmail.com");

            if (housekeeping1 == null)
            {
                housekeeping1 = new ApplicationUser
                {
                    UserName = "housekeeping1",
                    Email = "housekeeping1@gmail.com",
                    EmailConfirmed = true,

                    EmployeeNo = "HK-001",
                    FirstName = "Pedro",
                    LastName = "Reyes",

                    IsActive = true,
                    IsOnDuty = false,

                    LastLogin = null,
                    LastLogout = null,

                    CreatedDate = DateTime.Now,
                    CreatedBy = "System"
                };

                var result = await userManager.CreateAsync(
                    housekeeping1,
                    "Housekeeping@123");

                if (result.Succeeded)
                    await userManager.AddToRoleAsync(housekeeping1, Roles.Housekeeping);
            }

            //housekeeper2
            var housekeeping2 = await userManager.FindByEmailAsync("housekeeping2@gmail.com");

            if (housekeeping2 == null)
            {
                housekeeping2 = new ApplicationUser
                {
                    UserName = "housekeeping2",
                    Email = "housekeeping2@gmail.com",
                    EmailConfirmed = true,

                    EmployeeNo = "HK-002",
                    FirstName = "Ana",
                    LastName = "Garcia",

                    IsActive = true,
                    IsOnDuty = false,

                    LastLogin = null,
                    LastLogout = null,

                    CreatedDate = DateTime.Now,
                    CreatedBy = "System"
                };

                var result = await userManager.CreateAsync(
                    housekeeping2,
                    "Housekeeping@123");

                if (result.Succeeded)
                    await userManager.AddToRoleAsync(housekeeping2, Roles.Housekeeping);
            }


            // ROOM TYPES

            if (!context.RoomTypes.Any())
            {
                context.RoomTypes.AddRange(

                    new RoomType
                    {
                        Name = "Standard Room",
                        Description = "Basic room accommodation",
                        MaxAdults = 2,
                        MaxChildren = 1,
                        BaseRate = 2000,
                        BedType = "Queen Bed",
                        RoomSize = 25,
                        ViewType = "City View",
                        CreatedDate = DateTime.Now
                    },

                    new RoomType
                    {
                        Name = "Deluxe Room",
                        Description = "Deluxe accommodation",
                        MaxAdults = 2,
                        MaxChildren = 2,
                        BaseRate = 2800,
                        BedType = "King Bed",
                        RoomSize = 35,
                        ViewType = "Pool View",
                        CreatedDate = DateTime.Now
                    },

                    new RoomType
                    {
                        Name = "Family Room",
                        Description = "Family accommodation",
                        MaxAdults = 4,
                        MaxChildren = 2,
                        BaseRate = 4000,
                        BedType = "Two Queen Beds",
                        RoomSize = 45,
                        ViewType = "Garden View",
                        CreatedDate = DateTime.Now
                    },

                    new RoomType
                    {
                        Name = "Suite Room",
                        Description = "Luxury suite accommodation",
                        MaxAdults = 2,
                        MaxChildren = 2,
                        BaseRate = 5000,
                        BedType = "King Bed",
                        RoomSize = 60,
                        ViewType = "Sea View",
                        CreatedDate = DateTime.Now
                    }
                );

                await context.SaveChangesAsync();
            }
        }
    }
}