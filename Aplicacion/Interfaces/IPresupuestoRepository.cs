using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dominio.Entidades;

namespace Aplicacion.Interfaces
{
    public interface IPresupuestoRepository
    {
        Task<Presupuesto?> GetPresupuestoAsync(); // Obtiene el único presupuesto
        Task UpdateAsync(decimal nuevoMonto);
    }
}
