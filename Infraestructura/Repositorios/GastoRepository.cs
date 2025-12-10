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
    public class GastoRepository : IGastoRepository
    {
        private readonly P3GastosContext _context;

        public GastoRepository(P3GastosContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Gasto gasto)
        {
            await _context.Set<Gasto>().AddAsync(gasto);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Gasto gasto)
        {
            _context.Entry(gasto).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Gasto gasto)
        {
            _context.Set<Gasto>().Remove(gasto);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Gasto>> GetAllAsync()
        {
            
            return await _context.Set<Gasto>()
                                 .Include(g => g.Categoria)
                                 .OrderByDescending(g => g.Fecha) 
                                 .ToListAsync();
        }

        public async Task<Gasto?> GetByIdAsync(int id)
        {
            return await _context.Set<Gasto>().FindAsync(id);
        }

    }
}
