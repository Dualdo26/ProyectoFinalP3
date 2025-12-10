using Aplicacion.DTO;
using Aplicacion.Interfaces;
using Dominio.Entidades;
using Microsoft.AspNetCore.Mvc;

namespace Presentacion.Controllers
{
    public class CategoriaController : Controller
    {
        private readonly ICategoriaService _categoriaService;
        private readonly ICategoriaRepository _categoriaRepository; 

        public CategoriaController(ICategoriaService categoriaService, ICategoriaRepository categoriaRepository)
        {
            _categoriaService = categoriaService;
            _categoriaRepository = categoriaRepository;
        }

         
        public async Task<IActionResult> Index()
        {
            var lista = await _categoriaService.GetAllViewModelAsync();
            return View(lista);
        }

        public IActionResult Create()
        {
            return View(new CategoriaDTO()); // Reusamos el VM simple
        }

        [HttpPost]
        public async Task<IActionResult> Create(CategoriaDTO vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm); 
            }

            await _categoriaService.AddAsync(vm);

            return RedirectToAction("Index");
        }

        // GET: /Categoria/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var vm = await _categoriaService.GetByIdViewModelAsync(id);
            if (vm == null) return NotFound();

            
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(CategoriaDTO vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            await _categoriaService.UpdateAsync(vm);

            return RedirectToAction("Index");
        }






        // GET: /Categoria/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var vm = await _categoriaService.GetByIdViewModelAsync(id);
            if (vm == null) return NotFound();

            return View(vm); 
        }

        // POST: /Categoria/DeletePost
        [HttpPost] 
        public async Task<IActionResult> DeletePost(int id)
        {
            await _categoriaService.DeleteAsync(id);

            return RedirectToAction("Index");
        }
    }
}
