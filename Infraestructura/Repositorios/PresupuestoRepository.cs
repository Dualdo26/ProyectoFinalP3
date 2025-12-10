using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aplicacion.Interfaces;
using Dominio.Entidades;
using Infraestructura.Contexto;
using Microsoft.EntityFrameworkCore;

namespace Infraestructura.Repositorios
{
    public class PresupuestoRepository : IPresupuestoRepository
    {

        private readonly P3GastosContext _context;
        public PresupuestoRepository(P3GastosContext context) => _context = context;

        public async Task<Presupuesto?> GetPresupuestoAsync()
        {
            return await _context.Set<Presupuesto>().FirstOrDefaultAsync();
        }

        public async Task UpdateAsync(decimal nuevoMonto)
        {
            var presupuesto = await GetPresupuestoAsync();
            if (presupuesto == null)
            {
                presupuesto = new Presupuesto { MontoLimite = nuevoMonto, Mes = DateTime.Now.Month, Anio = DateTime.Now.Year };
                await _context.Set<Presupuesto>().AddAsync(presupuesto);
            }
            else
            {
                presupuesto.MontoLimite = nuevoMonto;
            }
            await _context.SaveChangesAsync();
        }

    }
}
