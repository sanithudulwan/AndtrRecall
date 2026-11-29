using Medical_Device_Safety_Recall.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Medical_Device_Safety_Recall.Data
{
    // Runs once when the application starts.
    // It creates the database, the roles, some demo users and loads the notice dataset.
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider services)
        {
            AppDBContext context = services.GetRequiredService<AppDBContext>();
            RoleManager<IdentityRole> roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            UserManager<ApplicationUser> userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

            // 1. Create the database and all tables from our C# model classes.
            //    If the Migrations folder exists (Add-Migration was run) we use it, otherwise EnsureCreated() builds the tables.
            if (context.Database.GetMigrations().Any())
            {
                context.Database.Migrate();
            }
            else
            {
                context.Database.EnsureCreated();
            }

            // 2. Create the three roles
            string[] roles = { "Admin", "Employee", "Customer" };
            foreach (string role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // 3. Create demo users (only if they do not exist yet)
            await CreateUser(userManager, "admin@andtr.com", "System Admin", "ANDtr", "Admin123!", "Admin");
            await CreateUser(userManager, "employee1@andtr.com", "Alex Employee", "ANDtr", "Employee123!", "Employee");
            await CreateUser(userManager, "employee2@andtr.com", "Sam Employee", "ANDtr", "Employee123!", "Employee");
            await CreateUser(userManager, "customer1@andtr.com", "Casey Customer", "HospitalCo", "Customer123!", "Customer");
            await CreateUser(userManager, "customer2@andtr.com", "Jordan Customer", "ClinicCare", "Customer123!", "Customer");

            // 4. Load the notices from the CSV file (only when the Notices table is empty)
            if (!context.Notices.Any())
            {
                LoadNotices(context);
            }
        }

        private static async Task CreateUser(UserManager<ApplicationUser> userManager, string email,
            string fullName, string company, string password, string role)
        {
            if (await userManager.FindByEmailAsync(email) != null)
            {
                return;   // already exists
            }

            ApplicationUser user = new ApplicationUser();
            user.UserName = email;
            user.Email = email;
            user.EmailConfirmed = true;
            user.FullName = fullName;
            user.Company = company;

            IdentityResult result = await userManager.CreateAsync(user, password);
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(user, role);
            }
        }

        // Reads Data/notices.csv. Column order must be:
        // ReferenceNo, Title, DeviceName, Manufacturer, NoticeType, Severity, Country,
        // DatePublished, Description, ActionRequired
        // (If your real dataset has a different column order, change the numbers below.)
        private static void LoadNotices(AppDBContext context)
        {
            string path = Path.Combine(AppContext.BaseDirectory, "Data", "notices.csv");
            if (!File.Exists(path))
                path = Path.Combine(Directory.GetCurrentDirectory(), "Data", "notices.csv");
            if (!File.Exists(path))
            {
                // Dataset is optional for startup; the application remains usable with an empty notice table.
                return;
            }

            string[] lines = File.ReadAllLines(path);

            // Start at 1 to skip the header line
            for (int i = 1; i < lines.Length; i++)
            {
                List<string> c = SplitCsvLine(lines[i]);
                if (c.Count < 10)
                {
                    continue;   // skip broken lines
                }

                Notice notice = new Notice();
                notice.ReferenceNo = c[0];
                notice.Title = c[1];
                notice.DeviceName = c[2];
                notice.Manufacturer = c[3];
                notice.NoticeType = c[4];
                notice.Severity = c[5];
                notice.Country = c[6];
                notice.Description = c[8];
                notice.ActionRequired = c[9];

                DateTime date;
                if (DateTime.TryParse(c[7], out date))
                {
                    notice.DatePublished = date;
                }

                context.Notices.Add(notice);
            }

            context.SaveChanges();
        }

        // Splits one CSV line into columns. Commas inside "quotes" are kept in the text.
        private static List<string> SplitCsvLine(string line)
        {
            List<string> result = new List<string>();
            string current = "";
            bool inQuotes = false;

            foreach (char ch in line)
            {
                if (ch == '"')
                {
                    inQuotes = !inQuotes;
                }
                else if (ch == ',' && !inQuotes)
                {
                    result.Add(current.Trim());
                    current = "";
                }
                else
                {
                    current += ch;
                }
            }
            result.Add(current.Trim());
            return result;
        }
    }
}
