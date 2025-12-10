using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio.Entidades
{
    public class Presupuesto 
    {

        public int Id { get; set; }
        public decimal MontoLimite { get; set; }

        public int Mes { get; set; }
        public int Anio { get; set; }

    }
}
