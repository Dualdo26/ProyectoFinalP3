using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aplicacion.DTO;

namespace Aplicacion.Interfaces
{
    public interface ICategoriaService
    {
        Task<List<CategoriaDTO>> GetAllViewModelAsync();
        Task<CategoriaDTO> GetByIdViewModelAsync(int id);
        Task AddAsync(CategoriaDTO vm);
        Task UpdateAsync(CategoriaDTO vm);
        Task DeleteAsync(int id);
    }
}
