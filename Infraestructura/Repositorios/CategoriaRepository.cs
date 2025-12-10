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
    public class CategoriaRepository: ICategoriaRepository
    {
        private readonly P3GastosContext _context;
        public CategoriaRepository(P3GastosContext context) => _context = context;

        public async Task AddAsync(Categoria categoria)
        {
            await _context.Set<Categoria>().AddAsync(categoria);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Categoria categoria)
        {
            _context.Entry(categoria).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Categoria categoria)
        {
            _context.Set<Categoria>().Remove(categoria);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Categoria>> GetAllAsync()
        {
            return await _context.Set<Categoria>().ToListAsync();
        }

        public async Task<Categoria?> GetByIdAsync(int id)
        {
            return await _context.Set<Categoria>().FindAsync(id);
        }
    }
    
}
