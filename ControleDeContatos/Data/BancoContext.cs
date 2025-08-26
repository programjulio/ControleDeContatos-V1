using ControleDeContatos.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


namespace ControleDeContatos.Data
{
    public class BancoContext : DbContext
    {
        public BancoContext(DbContextOptions<BancoContext> options) : base(options)
        {
        }
        
        public DbSet<ContatoModel> ContatoModels { get; set; } = null!;
        public DbSet<EntregadorModel> Entregadores { get; set; } = null!;
        public DbSet<MotoModel> Motos { get; set; } = null!;
    }
}
