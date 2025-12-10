using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aplicacion.DTO;

namespace Aplicacion.Interfaces
{
    public interface IGastoService
    {
        Task<List<GastoDTO>> GetAllViewModelAsync();
        Task<SaveGastoDTO> GetByIdSaveViewModelAsync(int id);

        Task AddAsync(SaveGastoDTO vm);
        Task UpdateAsync(SaveGastoDTO vm);
        Task DeleteAsync(int id);

    }
}
