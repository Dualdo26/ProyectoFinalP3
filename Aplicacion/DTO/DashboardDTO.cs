using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplicacion.DTO
{
    public class DashboardDTO
    {

        public List<GastoDTO> Gastos { get; set; } = new List<GastoDTO>();
        public decimal PresupuestoLimite { get; set; }

        public decimal TotalGastado => Gastos.Sum(g => g.Monto);

        public bool EsAlertaRoja => TotalGastado > PresupuestoLimite;

        public List<string> EtiquetasGrafico { get; set; } = new List<string>();
        public List<decimal> ValoresGrafico { get; set; } = new List<decimal>();

    }
}
