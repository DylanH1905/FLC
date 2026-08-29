# Add migrate: 
dotnet ef migrations add <MigrateName> -p BusinessObjects -s API
# Run migrate:
dotnet ef database update -p BusinessObjects -s API
# Drop data:
dotnet ef database drop -p BusinessObjects -s API

# Freelancer Job Matching System

## 1. Product introduction & scope
The project is a freelance marketplace platform that connects employers who need work done with freelancers who have the right skills and experience. The system allows users to register and sign in, create professional profiles, search job opportunities, post jobs, apply for work, manage applications, and handle payments and wallet transactions.

The product scope includes:
- User authentication and role-based access control
- Freelancer profile management and skill CV updates
- Employer job posting and application management
- Job search, filtering, and detail browsing
- Application submission and status tracking
- Wallet, deposit, withdrawal, and transaction management
- Admin dashboard for analytics and user/job management
- Finance operations for account balance adjustments

This project is implemented as a .NET Core backend with MVC/Razor client and SQL database support, following a role-based architecture for Admin, Employer, Freelancer, and Finance Manager.
