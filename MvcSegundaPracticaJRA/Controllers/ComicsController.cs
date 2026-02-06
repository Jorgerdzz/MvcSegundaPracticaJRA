using Microsoft.AspNetCore.Mvc;
using MvcSegundaPracticaJRA.Models;
using MvcSegundaPracticaJRA.Repositories;
using System.Threading.Tasks;

namespace MvcSegundaPracticaJRA.Controllers
{
    public class ComicsController : Controller
    {
        private RepositoryComic repo;

        public ComicsController()
        {
            this.repo = new RepositoryComic();
        }

        public IActionResult Index()
        {
            List<Comic> comics = this.repo.GetComics();
            return View(comics);
        }

        public IActionResult Details(int id)
        {
            Comic comic = this.repo.FindComicById(id);
            return View(comic);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(string nombre, string imagen, string descripcion)
        {
            await this.repo.CreateComic(nombre, imagen, descripcion);
            return RedirectToAction("Index");
        }

    }
}
