using _2Bright.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace _2Bright.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var dbContext = services.GetRequiredService<ApplicationDbContext>();
        var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

        await dbContext.Database.MigrateAsync();

        if (await dbContext.Users.AnyAsync()
            || await dbContext.Skills.AnyAsync()
            || await dbContext.Projects.AnyAsync())
        {
            return;
        }

        var skillNames = new[]
        {
            "Marketing",
            "Business plan",
            "Graphic design",
            "UX design",
            "Web development",
            "Mobile development",
            "Data analysis",
            "Financial planning",
            "Legal advice",
            "Social media",
            "Photography & video",
            "Copywriting"
        };
        var skills = skillNames.Select(name => new Skill { Name = name }).ToList();
        dbContext.Skills.AddRange(skills);
        await dbContext.SaveChangesAsync();

        var firstStudent = new IdentityUser
        {
            UserName = "maya.student@skillpledge.test",
            Email = "maya.student@skillpledge.test",
            EmailConfirmed = true
        };
        var secondStudent = new IdentityUser
        {
            UserName = "leo.student@skillpledge.test",
            Email = "leo.student@skillpledge.test",
            EmailConfirmed = true
        };

        await CreateUserAsync(userManager, firstStudent);
        await CreateUserAsync(userManager, secondStudent);

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var projects = new List<Project>
        {
            new()
            {
                Title = "Campus Garden: From Lab to Lunch",
                Description = "A team of environmental science students is turning an unused campus plot into a teaching garden. We need help planning the budget, measuring soil health, and sharing the harvest with the student community.",
                Deadline = today.AddDays(75),
                Owner = firstStudent,
                SkillsNeeded = [FindSkill(skills, "Data analysis"), FindSkill(skills, "Social media")]
            },
            new()
            {
                Title = "Peer-to-Peer Language Exchange",
                Description = "Linguistics students are building a welcoming weekly language exchange for international students. We need a clear launch plan, friendly visual identity, and simple materials that help newcomers join in.",
                Deadline = today.AddDays(60),
                Owner = secondStudent,
                SkillsNeeded = [FindSkill(skills, "Marketing"), FindSkill(skills, "Graphic design")]
            },
            new()
            {
                Title = "Accessible Campus Map",
                Description = "Computer science and accessibility students are creating a mobile-friendly map of step-free routes, quiet spaces, and accessible entrances. Students can help us research user needs and build a useful first version.",
                Deadline = today.AddDays(90),
                Status = ProjectStatus.InProgress,
                Owner = firstStudent,
                SkillsNeeded = [FindSkill(skills, "UX design"), FindSkill(skills, "Mobile development")]
            },
            new()
            {
                Title = "Student Food-Waste Exchange",
                Description = "Business and sustainability students want to connect campus kitchens with student groups to share surplus food safely. We need practical financial planning, clear guidance, and a way to reach volunteers.",
                Deadline = today.AddDays(45),
                Owner = secondStudent,
                SkillsNeeded = [FindSkill(skills, "Business plan"), FindSkill(skills, "Copywriting")]
            }
        };
        dbContext.Projects.AddRange(projects);
        dbContext.Pledges.AddRange(
            new Pledge
            {
                Project = projects[0],
                User = secondStudent,
                Skill = FindSkill(skills, "Data analysis"),
                Hours = 8,
                Message = "I can help survey students and summarize the soil and participation data."
            },
            new Pledge
            {
                Project = projects[2],
                User = secondStudent,
                Skill = FindSkill(skills, "UX design"),
                Hours = 12,
                Message = "I can run a short accessibility-focused usability review with students."
            });

        await dbContext.SaveChangesAsync();
    }

    private static Skill FindSkill(IEnumerable<Skill> skills, string name) =>
        skills.Single(skill => skill.Name == name);

    private static async Task CreateUserAsync(
        UserManager<IdentityUser> userManager,
        IdentityUser user)
    {
        var result = await userManager.CreateAsync(user);
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                $"Could not create demo user '{user.UserName}': {string.Join("; ", result.Errors.Select(error => error.Description))}");
        }
    }
}
