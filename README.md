# TextBook Bazaar — Soma Afrika Platform
### WEBB262 SS2 Implementation

**Developed by:** Koketso Mabusela & Zamangwane Silwana  
**Module:** WEBB262 — Web Application Development  
**Year:** 2026

---

## Project Overview

TextBook Bazaar is a peer-to-peer textbook exchange marketplace built for South African university students. It allows students to buy, sell, and exchange second-hand textbooks in a trusted, safe campus environment.

---

## Technology Stack

| Layer | Technology |
|-------|-----------|
| Frontend | Blazor Server (.NET 8) |
| Backend | ASP.NET Core 8, C# |
| ORM | Entity Framework Core 8 (Code-First) |
| Database | SQL Server (LocalDB for development) |
| Auth | ASP.NET Core Identity |
| UI | Bootstrap 5 + custom CSS |
| IDE | Visual Studio 2022 |

---

## Getting Started

### Prerequisites
- Visual Studio 2022 (v17.8+)
- .NET 8 SDK
- SQL Server LocalDB (included with VS)

### Setup Steps

1. **Clone / open** the solution in Visual Studio 2022.

2. **Restore NuGet packages:**
   ```
   Tools → NuGet Package Manager → Restore All Packages
   ```

3. **Run EF Core migrations** (Package Manager Console):
   ```powershell
   Add-Migration InitialCreate
   Update-Database
   ```

4. **Run the project:**  
   Press `F5` or `Ctrl+F5`. The database seeds automatically on first run.

5. **Login with demo accounts:**

   | Role | Email | Password |
   |------|-------|----------|
   | Admin | admin@somashare.ac.za | Admin@1234! |
   | Seller | seller@wits.ac.za | Seller@1234! |
   | Buyer | buyer@wits.ac.za | Buyer@1234! |

---

## Architecture

The system follows a **Layered Architecture** (UI → Service → Data):

```
┌─────────────────────────────────────┐
│     Presentation (Blazor Pages)     │
├─────────────────────────────────────┤
│     Service Layer (Business Logic)  │
│  IListingService | IOfferService    │
│  ITransactionService | IReviewService│
│  IAdminService | IFlagService       │
│  IBadgeService | IDashboardService  │
├─────────────────────────────────────┤
│  Data Access Layer (EF Core + LINQ) │
├─────────────────────────────────────┤
│  Database (SQL Server)              │
└─────────────────────────────────────┘
```

---

## Database Schema (3NF)

### Tables

| Table | Purpose |
|-------|---------|
| AspNetUsers (ApplicationUser) | Student accounts with trust score & badges |
| TextbookListings | Book listings with ISBN, condition, price, campus, language |
| WantedAds | Buyer requests for specific books |
| Offers | Bids made on listings |
| Transactions | Confirmed deals with meetup info |
| Reviews | Post-transaction ratings (1–5 stars) |
| UserSavedListings | Many-to-Many: users saving listings |
| FlaggedContents | Community reports for admin review |
| SafeExchangeZones | Admin-curated campus meetup locations |
| UserEndorsementBadges | Earned badges (TrustedSeller, CommunityContributor…) |

### Key Relationships
- User → Listings (1:N)
- User → WantedAds (1:N)
- User → Offers as Buyer (1:N)
- Listing → Offers (1:N)
- Offer → Transaction (1:1)
- Transaction → Review (1:1)
- **User ↔ Listing via UserSavedListings (M:N)** ← required many-to-many
- Transaction → SafeExchangeZone (N:1)

---

## Features Implemented

### Section 3.1 — User Management
- ✅ Registration with university email validation (.ac.za / .edu)
- ✅ Hashed passwords via ASP.NET Core Identity (BCrypt)
- ✅ Login / Logout
- ✅ Roles: Buyer, Seller, Admin
- ✅ Profile (FirstName, LastName, University, Campus, StudentNumber)
- ✅ Language preference stored per user (English / isiZulu)

### Section 3.2 — Core CRUD
- ✅ Textbook listings (Title, Author, ISBN, CourseCode, Condition, Price, Campus, ImageUrl, Language of Instruction)
- ✅ Wanted Ads with budget and campus
- ✅ Offer/bidding with accept/reject (auto-rejects others on acceptance)
- ✅ Transactions (created on offer acceptance)
- ✅ Reviews (1–5 stars + comment, unlocked after transaction completes)

### Section 3.3 — Search & Dashboard
- ✅ LINQ-powered full-text search (title, author, ISBN, course code)
- ✅ Filters: price range, condition, campus
- ✅ Sort: newest, price ascending/descending
- ✅ Pagination
- ✅ Dashboard: My Listings, My Offers, My Transactions, My Reviews tabs
- ✅ Dashboard stat cards (active listings, pending offers, transactions, avg rating)

### Section 3.4 — UI & Validation
- ✅ Bootstrap 5 responsive layout
- ✅ DataAnnotationsValidator on all forms
- ✅ ValidationMessage per field
- ✅ Loading spinners, toasts, modals

### Section 4 — Database Design
- ✅ Fully normalised (3NF)
- ✅ Proper PKs, FKs, and indexes
- ✅ Many-to-Many: UserSavedListings
- ✅ EF Core Code-First with ApplicationDbContext
- ✅ DbInitializer seeds roles, users, listings, safe zones, badges

### Section 5 — Architecture & Business Logic
- ✅ Layered architecture (UI → Service → Data)
- ✅ Interfaces + DI for all services
- ✅ async/await throughout
- ✅ Business rules in service layer (e.g. no self-offers, no duplicate pending offers, auto-reject on accept)

### Section 6 — Africanisation
- ✅ **Community Trust Score** — weighted average of ratings + transaction count, displayed on every listing and seller profile
- ✅ **Endorsement Badges** — TrustedSeller, CommunityContributor, FoundingMember, TopRated (auto-awarded)
- ✅ **Multilingual** — English ↔ isiZulu toggle in navbar (LocalisationService, scoped per session)
- ✅ **Language of Instruction** field on each listing (helps students find books in their course language)
- ✅ **Cash on Meetup** — default payment method, no payment gateway required
- ✅ **Safe Exchange Zones** — admin-curated campus locations with security contact numbers
- ✅ **Community Reporting** — flag listings or users → admin review queue within 24 hours

### Section 7 — GitHub & Professional Practice
- Public repository with meaningful commit history
- Feature branches used during development
- README with setup instructions, screenshots, and ER diagram

### Section 8 — Documentation
- Problem statement aligned with SS1 (Section A)
- All SS1 requirements implemented

---

## AI Tool Usage
*Screenshots of AI tool assistance included in the submission ZIP as per assignment requirements.*

---

## Screenshots
*(Add screenshots of: Home page, Browse/Search, Listing Detail, Dashboard, Admin Panel, Register, Safe Zones page)*
