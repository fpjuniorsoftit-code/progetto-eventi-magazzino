using GestionEventiMagazzino.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using GestionEventiMagazzino.Models;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
namespace GestionEventiMagazzino.Controllers
{
    public class HomeNOAUTH : Controller
    {
            private readonly ApplicationDbContext context;

            public HomeNOAUTH(ApplicationDbContext context)
            {
                this.context = context;
            }

        [Route("noLogin")] //CONSENTE ACCESSO AI NON AUTENTICATI(quando nel browser inserisco /nologin mi esce la dashboard)
            public async Task<IActionResult> Index(DateOnly? dataInizio,DateOnly? dataFine, string? stato, string? username, int page = 1, int pageSize = 20)
            {
                DateOnly oggi = DateOnly.FromDateTime(DateTime.Today);
                DateOnly ieri = oggi.AddDays(-1);
                DateOnly limite = oggi.AddDays(5);

                // Dimensione pagina sicura (almeno 1 elemento)
                int dimensionePagina = Math.Max(1, pageSize);
            // Query principale: vengono caricate anche le relazioni necessarie
            // per visualizzare descrizione, vettore, stato e operatore.
            var query = context.Events
                    .AsNoTracking()
                    .Include(e => e.statoDettaglio)
                    .Include(e => e.utente)
                    .Include(e => e.descrizioneDettaglio) // Nuova relazione Descrizione.
                    .Include(e => e.vettoreDettaglio)// Nuova relazione Vettore.
                    .AsQueryable();
            //filtro per eslcudere sempre gli eventi cancellati e mostra i conclusi che sono della giornata odierna.
            if (string.IsNullOrWhiteSpace(stato)) //la if serve a mantenere la funzionalità del filtro per stato altrimenti non si vedrebbero i chiuso-cancellato con filtro attivo
            {
                query = query.Where(e => e.stato != "CANCELLATO" && (e.stato != "CHIUSO" || e.dataEvento == DateOnly.FromDateTime(DateTime.Today)));
            }
            // Senza filtri attivi mostra la finestra standard: ieri, oggi e prossimi 5 giorni (7 giorni totali)
            if (dataInizio == null && dataFine == null && string.IsNullOrWhiteSpace(stato) && string.IsNullOrWhiteSpace(username))
                {
                    query = query.Where(e => e.dataEvento >= ieri && e.dataEvento <= limite);
                }
            // FILTRI PER DATA.
            if (dataInizio.HasValue)
                query = query.Where(e => e.dataEvento >= dataInizio.Value);

            if (dataFine.HasValue)
                query = query.Where(e => e.dataEvento <= dataFine.Value);


            //// Applica il filtro per data se impostato
            //if (dataInizio != null)
            //{
            //    query = query.Where(e => e.dataEvento == dataInizio.Value);
            //}

            // Applica il filtro per stato se impostato
            if (!string.IsNullOrWhiteSpace(stato))
                {
                    query = query.Where(e => e.stato == stato);
                }

                // Applica il filtro per operatore se impostato
                if (!string.IsNullOrWhiteSpace(username))
                {
                    query = query.Where(e => e.username == username);
                }

                // Calcola il totale degli eventi filtrati e il numero complessivo di pagine (almeno 1)
                int totaleEventi = await query.CountAsync();
                int totalPages = Math.Max(1, (int)Math.Ceiling(totaleEventi / (double)dimensionePagina));
                int paginaCorrente = Math.Clamp(page, 1, totalPages);

                // Recupera solo gli eventi della pagina richiesta con ordinamento stabile
                var eventiPagina = await query
                    .OrderBy(e => e.dataEvento)
                    .ThenBy(e => e.oraInizio)
                    .ThenBy(e => e.eventoID)
                    .Skip((paginaCorrente - 1) * dimensionePagina)
                    .Take(dimensionePagina)
                    .ToListAsync();

                // Elenco username per il modale di filtro operatore
                ViewBag.Utenti = await context.Users
                    .AsNoTracking()
                    .OrderBy(u => u.username)
                    .Select(u => u.username)
                    .ToListAsync();

                // Mantiene i filtri attivi nella vista
                //ViewBag.DataFiltro = data?.ToString("yyyy-MM-dd");
                ViewBag.DataInizio = dataInizio?.ToString("yyyy-MM-dd");
                ViewBag.DataFine = dataFine?.ToString("yyyy-MM-dd");
                ViewBag.StatoFiltro = stato;
                ViewBag.UsernameFiltro = username;

                // Passa i dati di paginazione a Index e _RigheEventi
                ViewBag.CurrentPage = paginaCorrente;
                ViewBag.TotalPages = totalPages;

                // Se la richiesta arriva via fetch/AJAX, restituisce solo le righe parziali
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return PartialView("RigheEventiNOAUTH", eventiPagina);
                }

            //// DEBUG : verifica i valori delle date ricevute dal filtro.
            //Console.WriteLine($"Data iniziale ricevuta: {dataInizio}");
            //Console.WriteLine($"Data finale ricevuta: {dataFine}");

            // Altrimenti restituisce la pagina completa della dashboard
            return View(eventiPagina);

            }
        
        }
    }


