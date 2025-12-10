using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aplicacion.DTO;

namespace ProyectoFinalP3Tests
{
    public class CalculosTest
    {
        [Fact]
        public void Debe_Sumar_Correctamente_Varios_Gastos()
        {
           
            var listaGastos = new List<GastoDTO>
            {
                new GastoDTO { Monto = 100 },
                new GastoDTO { Monto = 200 },
                new GastoDTO { Monto = 50.50m }
            };

            var dashboard = new DashboardDTO
            {
                Gastos = listaGastos,
                PresupuestoLimite = 1000 
            };

            decimal totalCalculado = dashboard.TotalGastado;

            Assert.Equal(350.50m, totalCalculado);
        }

        [Fact]
        public void Debe_Ser_Cero_Si_No_Hay_Gastos()
        {
                var dashboard = new DashboardDTO
            {
                Gastos = new List<GastoDTO>() 
            };

            decimal total = dashboard.TotalGastado;

            Assert.Equal(0, total);
        }

        [Fact]
        public void Semáforo_Debe_Funcionar_Con_Lista_Real()
        {
            
            var lista = new List<GastoDTO>
            {
                new GastoDTO { Monto = 1000 },
                new GastoDTO { Monto = 500 }
            };

            var dashboard = new DashboardDTO
            {
                Gastos = lista,
                PresupuestoLimite = 1200 
            };

            
            Assert.True(dashboard.EsAlertaRoja);
        }

    }
}
