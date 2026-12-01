using LibrosAPI.Data;
using LibrosAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibrosAPI.Controllers
{
    public class LibrosController:ControllerBase
    {
        private readonly ILibroService libroService;
        public LibrosController(ILibroService libroService)
        {
            this.libroService = libroService;
        }

    }
}
