using Microsoft.AspNetCore.Identity;
using SomaShare.Models;

namespace SomaShare.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        await context.Database.EnsureCreatedAsync();

        // Seed Roles
        string[] roles = { "Admin", "Seller", "Buyer" };
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        // Seed Admin user
        if (await userManager.FindByEmailAsync("admin@somashare.ac.za") == null)
        {
            var admin = new ApplicationUser
            {
                UserName = "admin@somashare.ac.za",
                Email = "admin@somashare.ac.za",
                EmailConfirmed = true,
                FirstName = "Admin",
                LastName = "Soma Afrika",
                University = "Soma Afrika University",
                Campus = "Main Campus",
                CommunityTrustScore = 5.0m
            };
            var result = await userManager.CreateAsync(admin, "Admin@1234!");
            if (result.Succeeded)
                await userManager.AddToRoleAsync(admin, "Admin");
        }

        // Seed sample Seller
        ApplicationUser? seller = await userManager.FindByEmailAsync("seller@wits.ac.za");
        if (seller == null)
        {
            seller = new ApplicationUser
            {
                UserName = "seller@wits.ac.za",
                Email = "seller@wits.ac.za",
                EmailConfirmed = true,
                FirstName = "Thabo",
                LastName = "Nkosi",
                StudentNumber = "2021001",
                University = "University of the Witwatersrand",
                Campus = "East Campus",
                CommunityTrustScore = 4.5m,
                CompletedTransactions = 3
            };
            var r = await userManager.CreateAsync(seller, "Seller@1234!");
            if (r.Succeeded)
                await userManager.AddToRoleAsync(seller, "Seller");
        }

        // Seed sample Buyer
        ApplicationUser? buyer = await userManager.FindByEmailAsync("buyer@wits.ac.za");
        if (buyer == null)
        {
            buyer = new ApplicationUser
            {
                UserName = "buyer@wits.ac.za",
                Email = "buyer@wits.ac.za",
                EmailConfirmed = true,
                FirstName = "Nomsa",
                LastName = "Dlamini",
                StudentNumber = "2022042",
                University = "University of the Witwatersrand",
                Campus = "West Campus",
                CommunityTrustScore = 4.0m
            };
            var r = await userManager.CreateAsync(buyer, "Buyer@1234!");
            if (r.Succeeded)
                await userManager.AddToRoleAsync(buyer, "Buyer");
        }

        // Seed sample listings
        if (!context.TextbookListings.Any())
        {
            context.TextbookListings.AddRange(
                new TextbookListing
                {
                    Title = "Introduction to Algorithms",
                    Author = "Cormen, Leiserson, Rivest & Stein",
                    ISBN = "9780262033848",
                    CourseCode = "COMS3008",
                    Condition = BookCondition.Good,
                    Price = 350.00m,
                    Campus = "East Campus",
                    LanguageOfInstruction = "English",
                    Description = "4th edition. Minor highlights in first 3 chapters. Otherwise great condition.",
                    SellerId = seller!.Id,
                    Status = ListingStatus.Available
                },
                new TextbookListing
                {
                    Title = "Clean Code",
                    Author = "Robert C. Martin",
                    ISBN = "9780132350884",
                    CourseCode = "COMS2001",
                    Condition = BookCondition.LikeNew,
                    Price = 280.00m,
                    Campus = "East Campus",
                    LanguageOfInstruction = "English",
                    Description = "Barely used. No marks or highlights.",
                    SellerId = seller!.Id,
                    Status = ListingStatus.Available
                },
                new TextbookListing
                {
                    Title = "Database System Concepts",
                    Author = "Silberschatz, Korth & Sudarshan",
                    ISBN = "9780078022159",
                    CourseCode = "COMS3007",
                    Condition = BookCondition.Fair,
                    Price = 200.00m,
                    Campus = "Main Campus",
                    LanguageOfInstruction = "English",
                    Description = "7th edition. Some writing in pen on a few pages.",
                    SellerId = seller!.Id,
                    Status = ListingStatus.Available
                }
            );

            // Seed WantedAd
            context.WantedAds.Add(new WantedAd
            {
                Title = "Operating System Concepts",
                Author = "Silberschatz",
                CourseCode = "COMS3006",
                MaxBudget = 300.00m,
                Campus = "West Campus",
                Description = "Need 10th edition urgently for upcoming exams.",
                BuyerId = buyer!.Id,
                Status = WantedAdStatus.Open
            });

            await context.SaveChangesAsync();
        }

        // Seed Safe Exchange Zones
        if (!context.SafeExchangeZones.Any())
        {
            context.SafeExchangeZones.AddRange(
                new SafeExchangeZone
                {
                    Name = "Library Reception",
                    Campus = "East Campus",
                    Description = "Main entrance of the university library. CCTV monitored.",
                    Address = "Library Building, Ground Floor, East Campus",
                    SecurityContactNumber = "011-000-0001"
                },
                new SafeExchangeZone
                {
                    Name = "Campus Security Office",
                    Campus = "East Campus",
                    Description = "Directly adjacent to the main security office. Safest option.",
                    Address = "Gate 1 Security Block, East Campus",
                    SecurityContactNumber = "011-000-0002"
                },
                new SafeExchangeZone
                {
                    Name = "Student Centre Food Court",
                    Campus = "West Campus",
                    Description = "Busy, well-lit public area in the student centre.",
                    Address = "Student Centre, Level 2, West Campus",
                    SecurityContactNumber = "011-000-0003"
                },
                new SafeExchangeZone
                {
                    Name = "Main Admin Building Foyer",
                    Campus = "Main Campus",
                    Description = "Ground floor foyer of the main administration building.",
                    Address = "Admin Block, Main Campus",
                    SecurityContactNumber = "011-000-0004"
                }
            );
            await context.SaveChangesAsync();
        }

        // Seed Founding Member badge for admin
        var adminUser = await userManager.FindByEmailAsync("admin@somashare.ac.za");
        if (adminUser != null && !context.UserEndorsementBadges.Any(b => b.UserId == adminUser.Id))
        {
            context.UserEndorsementBadges.Add(new UserEndorsementBadge
            {
                UserId = adminUser.Id,
                Badge = EndorsementBadge.FoundingMember,
                AwardReason = "Platform founding member"
            });
        }

        // Seed Trusted Seller badge for seller
        if (seller != null && !context.UserEndorsementBadges.Any(b => b.UserId == seller.Id))
        {
            context.UserEndorsementBadges.Add(new UserEndorsementBadge
            {
                UserId = seller.Id,
                Badge = EndorsementBadge.TrustedSeller,
                AwardReason = "Completed 3+ transactions with positive reviews"
            });
        }

        await context.SaveChangesAsync();
    }
}
