# Medical Device Safety Recall

A web application (ASP.NET Core MVC, C#) for company ANDtr. Employees search a dataset of medical device
safety and recall notices, build risk reviews, comment on notices and share the findings with customers.
Customers can view the shared findings and add their own comments.

## Repository layout
```
README.md
docs/                                  guides, ERD, viva questions, what each member did
Medical Device Safety Recall/          solution folder
  Medical Device Safety Recall.slnx    open this in Visual Studio 2026
  Medical Device Safety Recall/        the web project (Controllers, Models, ViewModels, Views, Data, wwwroot)
```

## Technology
- C# and ASP.NET Core MVC (.NET 10), Visual Studio 2026
- Entity Framework Core (code first) with SQL Server LocalDB
- ASP.NET Core Identity for register, login and roles (Admin, Employee, Customer)
- Portal design by Nimesh (`wwwroot/css/dashboard.css`) with a **light / dark mode** button, graphical dashboards (Chart.js) and an own design for the Home page

## How to run
1. Open `Medical Device Safety Recall/Medical Device Safety Recall.slnx` in Visual Studio 2026.
2. Press **F5**. The database `MedicalDeviceSafetyRecallDB` is created automatically by C# code (`Data/SeedData.cs`)
   with the roles, demo users and the notice dataset.
3. If SQL Server LocalDB is missing: Visual Studio Installer > Modify > Individual components > "SQL Server Express LocalDB".

## Demo accounts (one login page for everybody)
| Role | Email | Password |
|------|-------|----------|
| Admin | admin@andtr.com | Admin123! |
| Employee | employee1@andtr.com | Employee123! |
| Customer | customer1@andtr.com | Customer123! |

Customers register themselves and can log in straight away. Employees cannot register; the admin creates them (Users > Create employee).

## Using your real dataset
Put your CSV in `Data/notices.csv` (same column order as the sample, first line is the header), delete the database
`MedicalDeviceSafetyRecallDB` (View > SQL Server Object Explorer) and run again.

## Team work (5 members)
| Member | User stories | Code |
|--------|--------------|------|
| Mathika Sasmith | US01 Login and Dashboard, US02 Customer Registration, US03 Search and View Notices (+ Home page, admin users) | Home, Account, Dashboard, Users, Notices |
| Sanithu Dulwan | US04 Select Notices, US05 Organise Selected Notices, US06 Add Employee Comments | ReviewItems |
| Geeth Adithya | US07 Save Findings, US08 Reopen Saved Findings, US09 Manage Notice Records | Reviews, NoticeRecords |
| Nimesh Madushanka | US10 Share Findings, US11 Access Shared Findings, US12 Restrict Customer Access (+ the portal design) | Sharing, CustomerAccess |
| Yowan Widanage | US13 View Company Comments, US14 Add Customer Comments, US15 Generate Reports | CustomerComments, Reports, _ItemComments |

More help is in the `docs` folder.
