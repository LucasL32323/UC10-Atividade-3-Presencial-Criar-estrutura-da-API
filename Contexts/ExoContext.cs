using ExoApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ExoApi.Contexts
{
    public class ExoContext : DbContext
    {
        public ExoContext() { }

        public ExoContext(DbContextOptions<ExoContext> options) : base(options) { }

        public DbSet<Projeto> Projetos { get; set; }  // ✔ corrigido: Model correto
        public DbSet <Usuario> usuarios { get; set;}
    }
}