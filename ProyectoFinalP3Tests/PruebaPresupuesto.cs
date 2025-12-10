using Aplicacion.DTO;

namespace ProyectoFinalP3Tests
{
    public class PruebaPresupuesto
    {
        [Fact]
        public void Debe_Estar_Rojo_Si_Gasto_Supera_Presupuesto()
        {
           
            var listaGastos = new List<GastoDTO>
    {
        new GastoDTO { Monto = 5000 } 
    };

            var dashboard = new DashboardDTO
            {
                Gastos = listaGastos, 
                PresupuestoLimite = 3000
            };

           
            bool esRojo = dashboard.EsAlertaRoja;

            
            Assert.True(esRojo);
        }

        [Fact]
        public void Debe_Estar_Verde_Si_Gasto_Es_Menor_Al_Presupuesto()
        {
            var listaGastos = new List<GastoDTO>
    {
        new GastoDTO { Monto = 1000 } 
    };

            var dashboard = new DashboardDTO
            {
                Gastos = listaGastos,
                PresupuestoLimite = 3000
            };

           
            bool esRojo = dashboard.EsAlertaRoja;

            
            Assert.False(esRojo);
        }
    }
}