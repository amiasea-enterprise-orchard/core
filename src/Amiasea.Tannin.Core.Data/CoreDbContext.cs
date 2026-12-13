using Microsoft.EntityFrameworkCore;
using Amiasea.Tannin.Core.Data.Entity;
using Amiasea.Tannin.Common.Data;

namespace Amiasea.Tannin.Core.Data;

public class CoreDbContext(DbContextOptions<CoreDbContext> options)
		: DataDbContext(options)
{
	public DbSet<Product> Products => Set<Product>();

	public DbSet<Cart> Carts => Set<Cart>();

	public DbSet<CartItem> CartItems => Set<CartItem>();

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.HasDefaultSchema("core");

		modelBuilder.ApplyConfigurationsFromAssembly(typeof(CoreDbContext).Assembly);
	}
}