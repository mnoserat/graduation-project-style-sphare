using StyleSphere.DataAcess.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using StyleSphere.Utility;
using StyleSphere.Models;

namespace StyleSphere.DataAccess.DbInitializer
{
    public class DbInitializer : IDbInitializer
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ApplicationDbContext _db;

        public DbInitializer(
            UserManager<IdentityUser> userManager,
            RoleManager<IdentityRole> roleManager,
            ApplicationDbContext db)
        {
            _roleManager = roleManager;
            _userManager = userManager;
            _db = db;
        }

        public void Initialize()
        {
            // Apply pending migrations
            try
            {
                if (_db.Database.GetPendingMigrations().Count() > 0)
                {
                    _db.Database.Migrate();
                }
            }
            catch (Exception ex)
            {
                // Handle exceptions (logging can be added here)
            }

            // Create roles if they do not exist
            if (!_roleManager.RoleExistsAsync(SD.Role_Customer).GetAwaiter().GetResult())
            {
                _roleManager.CreateAsync(new IdentityRole(SD.Role_Customer)).GetAwaiter().GetResult();
                _roleManager.CreateAsync(new IdentityRole(SD.Role_Employee)).GetAwaiter().GetResult();
                _roleManager.CreateAsync(new IdentityRole(SD.Role_Admin)).GetAwaiter().GetResult();
                _roleManager.CreateAsync(new IdentityRole(SD.Role_Company)).GetAwaiter().GetResult();

                // Create Admin User
                _userManager.CreateAsync(new ApplicationUser
                {
                    UserName = "Admin2@SVU.com",
                    Email = "Admin2@SVU.com",
                    Name = "Mohammad",
                    PhoneNumber = "09896465321",
                    StreetAddress = "014786",
                    State = "IL",
                    PostalCode = "23422",
                    City = "Damascuse"
                }, "Admin123456*").GetAwaiter().GetResult();

                ApplicationUser adminUser = _db.ApplicationUsers.FirstOrDefault(u => u.Email == "Admin2@SVU.com");
                _userManager.AddToRoleAsync(adminUser, SD.Role_Admin).GetAwaiter().GetResult();

                // Create Employee User
                _userManager.CreateAsync(new ApplicationUser
                {
                    UserName = "Employee1@SVU.com",
                    Email = "Employee1@SVU.com",
                    Name = "Ahmad",
                    PhoneNumber = "09891234567",
                    StreetAddress = "123 Main St",
                    State = "IL",
                    PostalCode = "12345",
                    City = "Aleppo"
                }, "Employee123*").GetAwaiter().GetResult();

                ApplicationUser employeeUser = _db.ApplicationUsers.FirstOrDefault(u => u.Email == "Employee1@SVU.com");
                _userManager.AddToRoleAsync(employeeUser, SD.Role_Employee).GetAwaiter().GetResult();

                // Create Company User
                _userManager.CreateAsync(new ApplicationUser
                {
                    UserName = "Company1@SVU.com",
                    Email = "Company1@SVU.com",
                    Name = "TechCorp",
                    PhoneNumber = "09899887766",
                    StreetAddress = "456 Business Ave",
                    State = "IL",
                    PostalCode = "67890",
                    City = "Homs"
                }, "Company123*").GetAwaiter().GetResult();

                ApplicationUser companyUser = _db.ApplicationUsers.FirstOrDefault(u => u.Email == "Company1@SVU.com");
                _userManager.AddToRoleAsync(companyUser, SD.Role_Company).GetAwaiter().GetResult();

                // Create Customer User
                _userManager.CreateAsync(new ApplicationUser
                {
                    UserName = "Customer1@SVU.com",
                    Email = "Customer1@SVU.com",
                    Name = "Sara",
                    PhoneNumber = "09891122334",
                    StreetAddress = "789 Residential St",
                    State = "IL",
                    PostalCode = "34567",
                    City = "Latakia"
                }, "Customer123*").GetAwaiter().GetResult();

                ApplicationUser customerUser = _db.ApplicationUsers.FirstOrDefault(u => u.Email == "Customer1@SVU.com");
                _userManager.AddToRoleAsync(customerUser, SD.Role_Customer).GetAwaiter().GetResult();
            }

            return;
        }
    }
}