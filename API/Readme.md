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

## 2. Product actors and completed use cases
The main completed use cases in the project are aligned with the implemented controllers and role permissions.

### 2.1 Guest user
```mermaid
flowchart LR
    G[Guest]
    U1[Register account]
    U2[Login]
    U3[View homepage]
    U4[Browse jobs]
    U5[View job details]

    G --> U1
    G --> U2
    G --> U3
    G --> U4
    G --> U5
```

### 2.2 Freelancer
```mermaid
flowchart LR
    F[Freelancer]
    F1[Register / Login]
    F2[Manage profile]
    F3[Update CV and skills]
    F4[Search jobs]
    F5[Apply for job]
    F6[Track application status]
    F7[Receive notifications]
    F8[Manage wallet]

    F --> F1
    F --> F2
    F --> F3
    F --> F4
    F --> F5
    F --> F6
    F --> F7
    F --> F8
```

### 2.3 Employer
```mermaid
flowchart LR
    E[Employer]
    E1[Register / Login]
    E2[Manage employer profile]
    E3[Post new job]
    E4[Upload job image]
    E5[Edit / delete job]
    E6[View applicants]
    E7[Accept or reject applications]
    E8[Manage wallet and payments]

    E --> E1
    E --> E2
    E --> E3
    E --> E4
    E --> E5
    E --> E6
    E --> E7
    E --> E8
```

### 2.4 Admin
```mermaid
flowchart LR
    A[Admin]
    A1[Manage users]
    A2[Manage roles]
    A3[Manage categories]
    A4[Manage skills]
    A5[Manage jobs]
    A6[Monitor reports]
    A7[Access dashboard statistics]
    A8[Review platform performance]

    A --> A1
    A --> A2
    A --> A3
    A --> A4
    A --> A5
    A --> A6
    A --> A7
    A --> A8
```

### 2.5 Finance Manager
```mermaid
flowchart LR
    FM[Finance Manager]
    FM1[View wallet list]
    FM2[Deposit balance]
    FM3[Withdraw balance]
    FM4[Track transactions]
    FM5[Monitor platform finance]

    FM --> FM1
    FM --> FM2
    FM --> FM3
    FM --> FM4
    FM --> FM5
```

## 3. Project team members
The project team is organized by functional roles rather than individual names in the current repository documentation.

| Role | Responsibility |
|---|---|
| Project owner / team lead | Product direction, prioritization, scope control |
| Backend developer | API design, authentication, business logic, database integration |
| Frontend developer | Razor Views, UI flows, user dashboard and pages |
| Database / data model engineer | Schema design, migrations, ERD consistency |
| QA / tester | Functional testing, bug validation, acceptance checks |
| Project manager / coordinator | Task tracking, meeting follow-up, progress review |

## 4. How the team manages the project
The team follows a structured Agile-style workflow:
- Requirements are analyzed and converted into user stories and use cases
- Tasks are split by feature area such as authentication, jobs, applications, payments, and admin management
- Work is organized by sprints with priority given to core flows such as Post Job and Apply Job
- Code is developed in feature branches and reviewed before merging
- The project uses GitHub and pull-request-based collaboration for version control and coordination
- Weekly review meetings are used to check progress, remove blockers, and confirm the next work items

## 5. Project communication
The project communication process includes:
- Weekly team meetings to review progress and adjust scope
- Task assignment according to team roles and responsibilities
- Team discussion for requirements clarification and design decisions
- Deadline tracking for each sprint and feature milestone
- Meeting minutes and follow-up actions recorded for implementation continuity

Typical communication includes:
- Requirements clarification
- Task assignment and responsibility ownership
- UI and database design discussion
- API contract review and integration confirmation
- Bug and issue resolution discussion

## 6. Issue tracking and requirement management
The project tracks work using a standard issue-based workflow:
- Requirements are captured as user stories and acceptance criteria
- Tasks are broken into implementation items for backend, frontend, database, and testing
- Bugs and defects are logged and assigned to the responsible team member
- Questions and design decisions are recorded in a Q&A/meeting log
- Progress is monitored through issue status updates such as To Do, In Progress, Review, and Done

Recommended tracking structure:
- Requirements: business goals, functional requirements, user stories
- Tasks: implementation items and sprint assignments
- Q&A: clarifications, design questions, decisions
- Bugs: defects found during testing or production use

## 7. Summary
This project focuses on building a reliable freelance marketplace where employers can post work and freelancers can find opportunities, apply, and manage their work lifecycle. The implemented use cases cover the key product flows for Guest, Freelancer, Employer, Admin, and Finance Manager, making the platform functional, role-based, and ready for further expansion.

Provide use case diagrams for the use cases that you have completed in the project. 
You can provide in one or multiple diagrams here (preferred to have one diagram for each product actor)

Provide brief information about:
Product introduction & scope
Project team members
How does team manage project?
Project communication: meeting, task assignment,..
Project issue tracking: requirements, tasks, Q&A,…
