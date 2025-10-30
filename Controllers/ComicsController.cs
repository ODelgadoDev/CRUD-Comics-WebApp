using ComicStore.Web.Datos;
using ComicStore.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ComicStore.Web.Controllers
{
    public class ComicsController : Controller
    {
        private readonly ComicsDatos _comics;
        private readonly SeriesDatos _series;
        private readonly EditorialesDatos _editoriales;

        public ComicsController(IConfiguration config)
        {
            _comics = new ComicsDatos(config);
            _series = new SeriesDatos(config);
            _editoriales = new EditorialesDatos(config);
        }

        // LISTAR con filtros
        [HttpGet]
        public IActionResult Listar([FromQuery] ComicFiltersVM filtros)
        {
            filtros.Series = _series.Listar();
            filtros.Editoriales = _editoriales.Listar();
            filtros.Resultados = _comics.Listar(filtros);
            return View(filtros);
        }

        // GUARDAR
        [HttpGet]
        public IActionResult Guardar()
        {
            var vm = new ComicFormVM
            {
                Series = _series.Listar(),
                Editoriales = _editoriales.Listar()
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Guardar(ComicFormVM vm)
        {
            if (!ModelState.IsValid)
            {
                vm.Series = _series.Listar();
                vm.Editoriales = _editoriales.Listar();
                return View(vm);
            }

            var ok = _comics.Guardar(vm.Comic);
            return ok ? RedirectToAction(nameof(Listar)) : View(vm);
        }

        // EDITAR
        [HttpGet]
        public IActionResult Editar(int id)
        {
            var comic = _comics.Obtener(id);
            if (comic == null) return RedirectToAction(nameof(Listar));

            var vm = new ComicFormVM
            {
                Comic = comic,
                Series = _series.Listar(),
                Editoriales = _editoriales.Listar()
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Editar(int id, ComicFormVM vm)
        {
            vm.Comic.IdComic = id != 0 ? id : vm.Comic.IdComic;
            if (!ModelState.IsValid)
            {
                vm.Series = _series.Listar();
                vm.Editoriales = _editoriales.Listar();
                return View(vm);
            }

            var ok = _comics.Editar(vm.Comic);
            return ok ? RedirectToAction(nameof(Listar)) : View(vm);
        }

        // ELIMINAR
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Eliminar(int id)
        {
            _comics.Eliminar(id);
            return RedirectToAction(nameof(Listar));
        }
    }
}