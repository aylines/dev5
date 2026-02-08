using Microsoft.EntityFrameworkCore;
using WebApiF.Model;

namespace WebApiF.Data
{
    public class MydbContext : DbContext
    {
        public MydbContext(DbContextOptions<MydbContext> options) : base(options)
        {


        }
        public DbSet<User> Utilisateurs { get; set; }
        public DbSet<Produit> Produits { get; set; }

    }
}
