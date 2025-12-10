using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio.Entidades
{
    public class Gasto 
    {

        public int Id { get; set; }
        public decimal Monto { get; set; }
        public string Descripcion { get; set; }
        public DateTime Fecha { get; set; }

        // FK
        public int CategoriaId { get; set; }

        // Propiedad de Navegación (Para acceder a los datos de la categoría desde el gasto)
        public Categoria Categoria { get; set; }
    }
}
