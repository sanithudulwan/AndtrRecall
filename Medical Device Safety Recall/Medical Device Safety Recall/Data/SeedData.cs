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

            // 4. Replace unlinked AI demo notices and import the lecturer's FDA dataset.
            //    Existing notices already used in reviews are preserved to protect review history.
            await RemoveUnlinkedDemoNotices(context);
            await ImportNotices(context);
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

        // Imports the lecturer-provided FDA recall dataset from Data/notices.csv.
        // Import is repeatable: existing FDA records are detected and are not duplicated.
        private static async Task ImportNotices(AppDBContext context)
        {
            string path = Path.Combine(AppContext.BaseDirectory, "Data", "notices.csv");
            if (!File.Exists(path))
                path = Path.Combine(Directory.GetCurrentDirectory(), "Data", "notices.csv");

            if (!File.Exists(path))
                return;

            List<Notice> existingNotices = await context.Notices.AsNoTracking().ToListAsync();
            HashSet<string> existingKeys = existingNotices
                .Select(CreateNoticeKey)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            string[] lines = await File.ReadAllLinesAsync(path);
            List<Notice> newNotices = new List<Notice>();

            // First line contains the CSV column headings.
            for (int i = 1; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i]))
                    continue;

                List<string> columns = SplitCsvLine(lines[i]);
                if (columns.Count < 10 || string.IsNullOrWhiteSpace(columns[0]))
                    continue;

                Notice notice = new Notice
                {
                    ReferenceNo = columns[0].Trim(),
                    Title = columns[1].Trim(),
                    DeviceName = columns[2].Trim(),
                    Manufacturer = columns[3].Trim(),
                    NoticeType = columns[4].Trim(),
                    Severity = columns[5].Trim(),
                    Country = columns[6].Trim(),
                    Description = columns[8].Trim(),
                    ActionRequired = columns[9].Trim()
                };

                if (DateTime.TryParseExact(
                    columns[7].Trim(),
                    "yyyy-MM-dd",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None,
                    out DateTime publishedDate))
                {
                    notice.DatePublished = publishedDate;
                }

                string key = CreateNoticeKey(notice);
                if (existingKeys.Add(key))
                    newNotices.Add(notice);
            }

            if (newNotices.Count > 0)
            {
                await context.Notices.AddRangeAsync(newNotices);
                await context.SaveChangesAsync();
            }
        }

        // Remove the old AI-generated FSN demo records only when no review uses them.
        // This prevents breaking existing review records or foreign-key relationships.
        private static async Task RemoveUnlinkedDemoNotices(AppDBContext context)
        {
            List<Notice> demoNotices = await context.Notices
                .Where(n => n.ReferenceNo.StartsWith("FSN-2024-"))
                .ToListAsync();

            foreach (Notice notice in demoNotices)
            {
                bool isUsedInReview = await context.ReviewNotices
                    .AnyAsync(item => item.NoticeId == notice.Id);

                if (!isUsedInReview)
                    context.Notices.Remove(notice);
            }

            await context.SaveChangesAsync();
        }

        // A stable key prevents the same lecturer dataset row being imported on every startup.
        private static string CreateNoticeKey(Notice notice)
        {
            return string.Join("|",
                notice.ReferenceNo ?? "",
                notice.Title ?? "",
                notice.DeviceName ?? "",
                notice.Manufacturer ?? "",
                notice.DatePublished?.ToString("yyyy-MM-dd") ?? "",
                notice.Description ?? "");
        }

        // Parses comma-separated values, including commas and escaped quotes inside quoted fields.
        private static List<string> SplitCsvLine(string line)
        {
            List<string> result = new List<string>();
            System.Text.StringBuilder current = new System.Text.StringBuilder();
            bool inQuotes = false;

            for (int i = 0; i < line.Length; i++)
            {
                char ch = line[i];

                if (ch == '"')
                {
                    if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                    {
                        current.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = !inQuotes;
                    }
                }
                else if (ch == ',' && !inQuotes)
                {
                    result.Add(current.ToString().Trim());
                    current.Clear();
                }
                else
                {
                    current.Append(ch);
                }
            }

            result.Add(current.ToString().Trim());
            return result;
        }
    }
}
