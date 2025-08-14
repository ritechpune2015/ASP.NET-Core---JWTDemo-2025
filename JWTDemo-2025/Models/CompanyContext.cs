using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace JWTDemo_2025.Models
{
	//public class CompanyContext:DbContext
	public class CompanyContext:IdentityDbContext<User>
	{
		public CompanyContext(DbContextOptions<CompanyContext> opt):base(opt)
		{ }

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);
			modelBuilder.Entity<Product>().HasData(
				 new Product() {ProductID=1,ProductName="Mouse",MfgName="Logitech",Price=450 },
				 new Product() { ProductID = 2, ProductName = "Keyboard", MfgName = "Logitech", Price = 1250 },
				 new Product() { ProductID = 3, ProductName = "Monitor", MfgName = "LG", Price = 3450 }

				);
		}

		public DbSet<Product> Products { get; set; }
	}
}
