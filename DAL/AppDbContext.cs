using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WebApplication10.Controllers;
using WebApplication10.Models;

namespace WebApplication10.DAL
{
    public class AppDbContext : IdentityDbContext<AppUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext>options) : base(options){ }
           

            public DbSet<Member> Members { get;set;}
        public DbSet<Position> Positions { get;set;}
    }
}
