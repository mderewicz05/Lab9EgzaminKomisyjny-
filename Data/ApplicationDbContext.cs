using Lab9EgzaminKomisyjny.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab9EgzaminKomisyjny.Data
{
	public class ApplicationDbContext : DbContext
	{
		public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
			: base(options)
		{
		}

		public DbSet<WniosekEgzaminKomisyjny> WnioskiEgzaminKomisyjny { get; set; }
	}
}