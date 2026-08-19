using Microsoft.EntityFrameworkCore;
using UserManagementMVC.Models;

namespace UserManagementMVC.Data;

// INHERITS DbContext becomes ": DbContext"
public class ApplicationDbContext : DbContext
{
    // The CONSTRUCTOR that accepts and passes settings
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // The PROPERTY Users AS DatabaseSet
    public DbSet<User> Users { get; set; }

    public User? GetUserByEmail(string email)
    {
        return Users.FromSqlInterpolated($"SELECT * FROM \"Users\" WHERE \"Email\" = {email}").FirstOrDefault();
    }

    public int RegisterUser(string userName, string userEmail, string userPassword)
    {
        return Database.ExecuteSqlInterpolated($"INSERT INTO \"Users\" (\"Name\", \"Email\", \"PasswordHash\") VALUES ({userName}, {userEmail}, {userPassword})");
    }
}