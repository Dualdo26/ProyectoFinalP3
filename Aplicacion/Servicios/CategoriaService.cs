using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aplicacion.DTO;
using Aplicacion.Interfaces;
using Dominio.Entidades;

namespace Aplicacion.Servicios
{
    public class CategoriaService : ICategoriaService
    {
        private readonly ICategoriaRepository _repository;
        public CategoriaService(ICategoriaRepository repository) => _repository = repository;

        public async Task<List<CategoriaDTO>> GetAllViewModelAsync()
        {
            var lista = await _repository.GetAllAsync();
            return lista.Select(c => new CategoriaDTO
            {
                Id = c.Id,
                Nombre = c.Nombre,
                Descripcion = c.Descripcion
            }).ToList();
        }

        public async Task<CategoriaDTO> GetByIdViewModelAsync(int id)
        {
            var categoria = await _repository.GetByIdAsync(id);
            // Mapeo manual simple
            return new CategoriaDTO
            {
                Id = categoria.Id,
                Nombre = categoria.Nombre,
                Descripcion = categoria.Descripcion
            };
        }

        public async Task AddAsync(CategoriaDTO vm)
        {
            Categoria categoria = new Categoria
            {
                Nombre = vm.Nombre,
                Descripcion = vm.Descripcion
            };
            await _repository.AddAsync(categoria);
        }

        public async Task UpdateAsync(CategoriaDTO vm)
        {
            var categoria = await _repository.GetByIdAsync(vm.Id);
            if (categoria != null)
            {
                categoria.Nombre = vm.Nombre;
                categoria.Descripcion = vm.Descripcion;
                await _repository.UpdateAsync(categoria);
            }
        }

        public async Task DeleteAsync(int id)
        {
            var categoria = await _repository.GetByIdAsync(id);
            if (categoria != null)
            {
                await _repository.DeleteAsync(categoria);
            }

        }
    }
}
