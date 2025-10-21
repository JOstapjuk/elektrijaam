using elektrijaam.Models;
using Microsoft.EntityFrameworkCore;

namespace elektrijaam.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<Seade> Seadmed { get; set; }
        public DbSet<Tarbija> Tarbijad { get; set; }
        public DbSet<Kontaktandmed> Kontaktandmed { get; set; }
        public DbSet<Asukoht> Asukohad { get; set; }
        public DbSet<Arve> Arved { get; set; }
        public DbSet<Maksestaatus> Maksestaatused { get; set; }
    }
}
