using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TecnoGasHogar.Data;
using TecnoGasHogar.Models;

namespace TecnoGasHogar.Controllers
{
    public class SolicitudesController : Controller
    {
        private readonly AppDbContext _context;

        public SolicitudesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Solicitudes  -> Pregunta 3 (Select)
        public async Task<IActionResult> Index()
        {
            var solicitudes = await _context.Solicitudes
                .OrderByDescending(s => s.FechaRegistro)
                .ToListAsync();

            return View(solicitudes);
        }

        // GET: Solicitudes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Solicitudes/Create -> Pregunta 2 (Insert)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Cliente,Telefono,Distrito,TipoServicio,Descripcion")] SolicitudServicio solicitud)
        {
            if (!ModelState.IsValid)
            {
                return View(solicitud);
            }

            solicitud.FechaRegistro = DateTime.Now;

            _context.Add(solicitud);
            await _context.SaveChangesAsync();

            TempData["Mensaje"] = "Solicitud registrada correctamente.";
            return RedirectToAction(nameof(Index));
        }
    }
}
