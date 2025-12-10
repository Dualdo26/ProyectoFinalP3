using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dominio.Entidades;
using Microsoft.EntityFrameworkCore;

namespace Infraestructura.Contexto
{
    public class P3GastosContext : DbContext
    {
        public P3GastosContext(DbContextOptions<P3GastosContext> db) : base(db)
        {

        }

        public DbSet<Gasto> Gasto { get; set; }
        public DbSet<Categoria> Categoria { get; set; }
        public DbSet<Presupuesto> Presupuesto { get; set; }

    }
}
