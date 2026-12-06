using GestaoServicos.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GestaoServicos.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Cliente> Clientes => Set<Cliente>();
        public DbSet<OrdemServico> Ordens => Set<OrdemServico>();
        public DbSet<ItemOrcamento> Itens => Set<ItemOrcamento>();
    }
}
