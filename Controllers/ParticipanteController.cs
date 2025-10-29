using Microsoft.AspNetCore.Mvc;
using RegistroComunitario.Models;
using RegistroComunitario.Repositories;

namespace RegistroComunitario.Controllers
{
    public class ParticipanteController : Controller
    {
        private readonly ParticipanteRepository _repo;

        public ParticipanteController(ParticipanteRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var lista = _repo.ObtenerTodos();
            return View(lista);
        }

        [HttpGet]
        public IActionResult Crear()
        {
            return View(new Participante());
        }

        [HttpPost]
        public IActionResult Crear(Participante participante)
        {
            if (participante.Edad < 0)
            {
                ModelState.AddModelError(nameof(participante.Edad), "La edad no puede ser negativa");
            }

            if (ModelState.IsValid)
            {
                _repo.Agregar(participante);
                return RedirectToAction("Index");
            }

            return View(participante);
        }
    }
}
