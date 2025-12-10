using Aplicacion.DTO;
using Aplicacion.Interfaces;
using Aplicacion.Servicios;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Presentacion.Controllers
{
    
    public class GastoController : Controller
    {

        private readonly IGastoService _gastoService;
        private readonly ICategoriaService _categoriaService;
        private readonly IPresupuestoService _presupuestoService;
        public GastoController(IGastoService gastoService, ICategoriaService categoriaService, IPresupuestoService presupuestoService)
        {
            _gastoService = gastoService;
            _categoriaService = categoriaService;
            _presupuestoService = presupuestoService; 
        }


        public async Task<IActionResult> Index()
        {
            var listaGastos = await _gastoService.GetAllViewModelAsync();

            var presupuesto = await _presupuestoService.GetMontoAsync();

            var vm = new DashboardDTO
            {
                Gastos = listaGastos,
                PresupuestoLimite = presupuesto,
            };

            return View(vm);
        }


        public async Task<IActionResult> Create()
        {

            SaveGastoDTO vm = new SaveGastoDTO();

            vm.Categorias = await _categoriaService.GetAllViewModelAsync();

            return View(vm);
        }

        
        [HttpPost]
        //[ValidateAntiForgeryToken] 
        public async Task<IActionResult> Create(SaveGastoDTO vm)
        {
            
            if (!ModelState.IsValid)
            {
                vm.Categorias = await _categoriaService.GetAllViewModelAsync();
                return View(vm);
            }

            await _gastoService.AddAsync(vm);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(int id)
        {
            var vm = await _gastoService.GetByIdSaveViewModelAsync(id);
            if (vm.Id == 0) return NotFound();

            vm.Categorias = await _categoriaService.GetAllViewModelAsync();

            return View("Create", vm);
        }

        [HttpPost]
        //[ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(SaveGastoDTO vm)
        {
            if (!ModelState.IsValid)
            {
                vm.Categorias = await _categoriaService.GetAllViewModelAsync();
                return View("Create", vm);
            }

            await _gastoService.UpdateAsync(vm);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var vm = await _gastoService.GetByIdSaveViewModelAsync(id);
           
            return View(vm);
        }

        [HttpPost]
        //[ValidateAntiForgeryToken]
        public async Task<IActionResult> DeletePost(int id)
        {
            await _gastoService.DeleteAsync(id);
            return RedirectToAction("Index");
        }


        [HttpPost]
        public async Task<IActionResult> ActualizarPresupuesto(decimal monto)
        {
            if (monto < 0)
            {
                return RedirectToAction("Index");
            }

            await _presupuestoService.GuardarAsync(monto);
            return RedirectToAction("Index");
        }

    }
}
