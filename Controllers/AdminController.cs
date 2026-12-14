
using GestionEventiMagazzino.Data;
using GestionEventiMagazzino.Models;
using GestionEventiMagazzino.Services;
using GestionEventiMagazzino.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionEventiMagazzino.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly UserService userService;
        private readonly ApplicationDbContext context;

        public AdminController(UserService userService, ApplicationDbContext context)
        {
            this.userService = userService;
            this.context = context; // DbContext utilizzato per salvare vettori e descrizioni.
        }

        public async Task<IActionResult> Index()
        {
            var usernames = await userService.GetUsernamesAsync();
            return View(usernames);
        }

        // GET: mostra il mini form per inserire nuovi vettori e descrizioni.
        [HttpGet] 
        public IActionResult CreateVet_Des()
        {
            return View();
        }

        // POST: riceve i dati inseriti nel mini form.
        [HttpPost] 
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateVet_Des(CreateVet_DesViewModel model)
        {
           
            //VERIFICA CHE ALMENO UNO DEI DUE CAMPI SIA STATO COMPILATO
            bool vettoreInserito = !string.IsNullOrWhiteSpace(model.NomeVettore);
            bool descrizioneInserita = !string.IsNullOrWhiteSpace(model.Descrizione);


            if (!vettoreInserito && !descrizioneInserita)
            {
                ModelState.AddModelError("", "Inserisci almeno un vettore o una descrizione.");
            }

            // Se i dati non sono validi, restituisce il form con gli errori.
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Crea il nuovo vettore solo se il relativo campo è compilato.
            if (vettoreInserito)
            {
                context.Vettori.Add(new Vettore
                {
                    nomeVettore = model.NomeVettore!.Trim()
                });
            }

            // Crea la nuova descrizione solo se il relativo campo è compilato.
            if (descrizioneInserita)
            {
                context.Descrizioni.Add(new Descrizione
                {
                    descrizione = model.Descrizione!.Trim()
                });
            }

            // Salva insieme tutte le modifiche nel database.
            await context.SaveChangesAsync();

            TempData["MessaggioSuccesso"] = "Inserimento completato correttamente.";

            return RedirectToAction(nameof(CreateVet_Des));
        }
    }
}
