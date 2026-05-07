using LibraryMS.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<LibraryDbContext>(options =>
    options.UseSqlite("Data Source=library.db"));

builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<LibraryDbContext>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

// Seed roles and admin user
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

    // Create roles
    foreach (var role in new[] { "Admin", "User" })
        if (!await roleManager.RoleExistsAsync(role))
            await roleManager.CreateAsync(new IdentityRole(role));

    // Create default admin
    const string adminEmail = "admin@library.com";
    const string adminPassword = "admin123";
    if (await userManager.FindByEmailAsync(adminEmail) == null)
    {
        var admin = new IdentityUser { UserName = adminEmail, Email = adminEmail, EmailConfirmed = true };
        await userManager.CreateAsync(admin, adminPassword);
        await userManager.AddToRoleAsync(admin, "Admin");
    }
}

// Seed books
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<LibraryDbContext>();
    db.Database.EnsureCreated();

    if (!db.Books.Any())
    {
        db.Books.AddRange(
            new LibraryMS.Models.Book { Title = "Clean Code", Author = "Robert C. Martin", ISBN = "9780132350884", Quantity = 3, Available = 3 },
            new LibraryMS.Models.Book { Title = "The Pragmatic Programmer", Author = "Andrew Hunt", ISBN = "9780201616224", Quantity = 2, Available = 2 },
            new LibraryMS.Models.Book { Title = "Design Patterns", Author = "Gang of Four", ISBN = "9780201633610", Quantity = 4, Available = 4 },
            new LibraryMS.Models.Book { Title = "Introduction to Algorithms", Author = "Thomas H. Cormen", ISBN = "9780262033848", Quantity = 2, Available = 2 },
            new LibraryMS.Models.Book { Title = "The C Programming Language", Author = "Brian Kernighan", ISBN = "9780131103627", Quantity = 3, Available = 3 },
            new LibraryMS.Models.Book { Title = "Code Complete", Author = "Steve McConnell", ISBN = "9780735619678", Quantity = 2, Available = 2 },
            new LibraryMS.Models.Book { Title = "Refactoring", Author = "Martin Fowler", ISBN = "9780201485677", Quantity = 3, Available = 3 },
            new LibraryMS.Models.Book { Title = "The Mythical Man-Month", Author = "Frederick Brooks", ISBN = "9780201835953", Quantity = 2, Available = 2 },
            new LibraryMS.Models.Book { Title = "Structure and Interpretation", Author = "Harold Abelson", ISBN = "9780262510875", Quantity = 1, Available = 1 },
            new LibraryMS.Models.Book { Title = "Compilers: Principles", Author = "Alfred Aho", ISBN = "9780321486813", Quantity = 2, Available = 2 },
            new LibraryMS.Models.Book { Title = "The Art of Computer Programming", Author = "Donald Knuth", ISBN = "9780201896831", Quantity = 1, Available = 1 },
            new LibraryMS.Models.Book { Title = "Head First Design Patterns", Author = "Eric Freeman", ISBN = "9780596007126", Quantity = 3, Available = 3 },
            new LibraryMS.Models.Book { Title = "Working Effectively with Legacy Code", Author = "Michael Feathers", ISBN = "9780131177055", Quantity = 2, Available = 2 },
            new LibraryMS.Models.Book { Title = "Domain Driven Design", Author = "Eric Evans", ISBN = "9780321125217", Quantity = 2, Available = 2 },
            new LibraryMS.Models.Book { Title = "The Clean Coder", Author = "Robert C. Martin", ISBN = "9780137081073", Quantity = 3, Available = 3 },
            new LibraryMS.Models.Book { Title = "Continuous Delivery", Author = "Jez Humble", ISBN = "9780321601919", Quantity = 2, Available = 2 },
            new LibraryMS.Models.Book { Title = "Test Driven Development", Author = "Kent Beck", ISBN = "9780321146533", Quantity = 3, Available = 3 },
            new LibraryMS.Models.Book { Title = "Growing Object-Oriented Software", Author = "Steve Freeman", ISBN = "9780321503626", Quantity = 2, Available = 2 },
            new LibraryMS.Models.Book { Title = "Patterns of Enterprise Application", Author = "Martin Fowler", ISBN = "9780321127426", Quantity = 2, Available = 2 },
            new LibraryMS.Models.Book { Title = "The Phoenix Project", Author = "Gene Kim", ISBN = "9780988262508", Quantity = 4, Available = 4 }
        );
        db.SaveChanges();
    }
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();