using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aplicacion.Interfaces;

namespace Aplicacion.Servicios
{
    public class PresupuestoService : IPresupuestoService
    {
        private readonly IPresupuestoRepository _repo;
        public PresupuestoService(IPresupuestoRepository repo) => _repo = repo;

        public async Task<decimal> GetMontoAsync()
        {
            var p = await _repo.GetPresupuestoAsync();
            return p != null ? p.MontoLimite : 0; // Si no hay, devuelve 0
        }

        public async Task GuardarAsync(decimal monto)
        {
            await _repo.UpdateAsync(monto);
        }
    }
}
