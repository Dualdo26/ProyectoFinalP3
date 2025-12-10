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
    public class GastoService : IGastoService
    {

    
        private readonly IGastoRepository _gastoRepository;

        public GastoService(IGastoRepository gastoRepository)
        {
            _gastoRepository = gastoRepository;
        }

        public async Task<List<GastoDTO>> GetAllViewModelAsync()
        {
            var listaGastos = await _gastoRepository.GetAllAsync();

            
            return listaGastos.Select(g => new GastoDTO
            {
                Id = g.Id,
                Descripcion = g.Descripcion,
                Monto = g.Monto,
                Fecha = g.Fecha,
                CategoriaNombre = g.Categoria.Nombre 
            }).ToList();
        }

        public async Task AddAsync(SaveGastoDTO vm)
        {
            if (vm.Monto > 100000)
            {
            }

            Gasto gasto = new Gasto
            {
                Descripcion = vm.Descripcion,
                Monto = vm.Monto,
                CategoriaId = vm.CategoriaId,
                Fecha = DateTime.Now 
            };

            await _gastoRepository.AddAsync(gasto);
        }

        public async Task UpdateAsync(SaveGastoDTO vm)
        {
            var gasto = await _gastoRepository.GetByIdAsync(vm.Id);

            gasto.Descripcion = vm.Descripcion;
            gasto.Monto = vm.Monto;
            gasto.CategoriaId = vm.CategoriaId;

            await _gastoRepository.UpdateAsync(gasto);
        }

        public async Task DeleteAsync(int id)
        {
            var gasto = await _gastoRepository.GetByIdAsync(id);
            if (gasto != null)
            {
                await _gastoRepository.DeleteAsync(gasto);
            }
        }

        public async Task<SaveGastoDTO> GetByIdSaveViewModelAsync(int id)
        {
            var gasto = await _gastoRepository.GetByIdAsync(id);

            return new SaveGastoDTO
            {
                Id = gasto.Id,
                Descripcion = gasto.Descripcion,
                Monto = gasto.Monto,
                CategoriaId = gasto.CategoriaId
            };
        }
    }
}
