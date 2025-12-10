using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplicacion.DTO
{
    public class SaveGastoDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Debe poner un monto")]
        [Range(0.01, 999999999, ErrorMessage = "El monto debe ser mayor a 0")]
        public decimal Monto { get; set; }

        [Required(ErrorMessage = "Debe poner una descripción")]
        public string Descripcion { get; set; }

        [Required(ErrorMessage = "Seleccione una categoría")]
        public int CategoriaId { get; set; }

        public List<CategoriaDTO>? Categorias { get; set; }
    }
}
