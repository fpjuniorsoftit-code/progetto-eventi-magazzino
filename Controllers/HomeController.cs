
using GestionEventiMagazzino.Data;
using GestionEventiMagazzino.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionEventiMagazzino.Controllers
{
    [Authorize] // Solo gli utenti autenticati possono accedere alla dashboard.
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext context;

        public HomeController(ApplicationDbContext context)
        {
            this.context = context;
        }

        public async Task<IActionResult> Index(
            DateOnly? dataInizio,
            DateOnly? dataFine,
            string? stato,
            string? username,
            string? vettore,
            int page = 1,
            int pageSize = 20)
        {
            // Impedisce che la dimensione della pagina sia inferiore a 1.
            int dimensionePagina = Math.Max(1, pageSize);

            // Query principale: vengono caricate anche le relazioni necessarie
            // per visualizzare descrizione, vettore, stato e operatore.
            var query = context.Events
                .AsNoTracking()
                .Include(e => e.statoDettaglio)
                .Include(e => e.utente)
                .Include(e => e.descrizioneDettaglio) //  Descrizione.
                .Include(e => e.vettoreDettaglio)     // Vettore.
                .AsQueryable();

            //filtro per eslcudere sempre gli eventi cancellati e mostra i conclusi che sono della giornata odierna.
            if (string.IsNullOrWhiteSpace(stato)) //la if serve a mantenere la funzionalità del filtro per stato altrimenti non si vedrebbero i chiuso-cancellato con filtro attivo
            {
                query = query.Where(e => e.stato != "CANCELLATO" && ( e.stato != "CHIUSO" || e.dataEvento == DateOnly.FromDateTime(DateTime.Today)));
            }
            // FILTRI PER DATA.
            if (dataInizio.HasValue)
                query = query.Where(e => e.dataEvento >= dataInizio.Value);

            if (dataFine.HasValue)
                query = query.Where(e => e.dataEvento <= dataFine.Value);

            // FILTRO PER STATO.
            if (!string.IsNullOrWhiteSpace(stato))
                query = query.Where(e => e.stato == stato);

            // FILTRO PER OPERATORE.
            if (!string.IsNullOrWhiteSpace(username))
                query = query.Where(e => e.username == username);

            // Non viene applicato alcun intervallo temporale predefinito:
            // la dashboard normale mostra tutti gli eventi, salvo filtri scelti.

            // Calcola il numero totale di eventi e delle pagine.
            int totaleEventi = await query.CountAsync();

            int totalPages = Math.Max(
                1,
                (int)Math.Ceiling(totaleEventi / (double)dimensionePagina));

            // Mantiene la pagina richiesta entro i limiti disponibili.
            int paginaCorrente = Math.Clamp(page, 1, totalPages);

            // Recupera gli eventi della pagina, con ordinamento stabile.
            var eventiPagina = await query
                .OrderBy(e => e.dataEvento)
                .ThenBy(e => e.oraInizio)
                .ThenBy(e => e.eventoID)
                .Skip((paginaCorrente - 1) * dimensionePagina)
                .Take(dimensionePagina)
                .ToListAsync();


            // Carica gli operatori disponibili per il filtro della dashboard.
            ViewBag.Utenti = await context.Users
                .AsNoTracking()
                .OrderBy(u => u.username)
                .Select(u => u.username)
                .ToListAsync();

            // Mantiene i filtri selezionati nella vista.
            ViewBag.DataInizio = dataInizio?.ToString("yyyy-MM-dd");
            ViewBag.DataFine = dataFine?.ToString("yyyy-MM-dd");
            ViewBag.StatoFiltro = stato;
            ViewBag.UsernameFiltro = username;

            // Passa alla vista i dati necessari per la paginazione.
            ViewBag.CurrentPage = paginaCorrente;
            ViewBag.TotalPages = totalPages;

            // Le richieste AJAX ricevono soltanto le righe aggiornate.
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("_RigheEventi", eventiPagina);
            }

            // Le richieste normali ricevono la dashboard completa.
            return View(eventiPagina);
        }
    }
}
