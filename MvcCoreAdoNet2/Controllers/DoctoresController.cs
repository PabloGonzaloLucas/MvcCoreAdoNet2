using Microsoft.AspNetCore.Mvc;
using MvcCoreAdoNet2.Models;
using MvcCoreAdoNet2.Repositories;

namespace MvcCoreAdoNet2.Controllers
{
    public class DoctoresController : Controller
    {
        RepositoryHospital repo;
        public IActionResult Index()
        {
            return View();
        }
        public DoctoresController()
        {
            this.repo = new RepositoryHospital();
        }
        public async Task<IActionResult> DoctoresEspecialidad()
        {
            List<Doctor> doctores =
            await this.repo.GetDoctoresAsync();
            List<string> especialidades = await this.repo.GetEspecialidadesAsync();
            ViewData["ESPECIALIDADES"] = especialidades;
            return View(doctores);
        }

        [HttpPost]
        public async Task<IActionResult> DoctoresEspecialidad(string especialidad)
        {
            List<Doctor> doctores =
            await this.repo.GetDoctoresEspecialidadAsync(especialidad);
            List<string> especialidades = await this.repo.GetEspecialidadesAsync();
            ViewData["ESPECIALIDADES"] = especialidades;
            return View(doctores);
        }


    }
}
