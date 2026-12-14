
using GestionEventiMagazzino.Data;
using GestionEventiMagazzino.Services;
using GestionEventiMagazzino.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace GestionEventiMagazzino.Controllers
{
    
    public class EventsController : Controller
    {
        private readonly ApplicationDbContext context;
        private readonly EventoService eventoService;
        private readonly IHubContext<EventiHub> hubContext;

        public EventsController(
            ApplicationDbContext context,
            EventoService eventoService,
            IHubContext<EventiHub> hubContext)
        {
            this.context = context;
            this.eventoService = eventoService;
            this.hubContext = hubContext;
        }

        // Mostra il modulo di creazione
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create()
        {
            await CaricaListeAsync();

            return View();
        }

        // Riceve i dati del modulo di creazione
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(EventoCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                // MODIFICA: ricarico anche vettori e descrizioni
                // mantenendo le selezioni effettuate dall'utente.
                await CaricaListeAsync(
                    model.Username,
                    model.Stato,
                    model.vettoreID,
                    model.descrizioneID);

                return View(model);
            }

            try
            {
                await eventoService.CreateEventoAsync(
                    username: model.Username,
                    dataEvento: model.DataEvento,
                    oraInizio: model.OraInizio,
                    oraFine: model.OraFine,

                    // MODIFICA: ora passiamo gli ID anziché i testi.
                    descrizioneID: model.descrizioneID,
                    vettoreID: model.vettoreID,

                    stato: model.Stato,
                    note: model.Note,
                    tipoMovimento: model.TipoMovimento,
                    noteVisibili: model.NoteVisibili
                );

                // Avviso tutte le dashboard collegate che gli eventi sono cambiati.
                await hubContext.Clients.All.SendAsync("AggiornaEventi");

                return RedirectToAction("Index", "Home");
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);

                // MODIFICA: ricarico entrambe le nuove liste anche in caso di errore.
                await CaricaListeAsync(
                    model.Username,
                    model.Stato,
                    model.vettoreID,
                    model.descrizioneID);

                return View(model);
            }
        }

        // MODIFICA: questo metodo ora carica vettori e descrizioni
        // direttamente dalle rispettive tabelle, non più dagli eventi.
        private async Task CaricaListeAsync(
            string? username = null,
            string? stato = null,
            int? vettoreID = null,
            int? descrizioneID = null)
        {
            var utenti = await context.Users
                .AsNoTracking()
                .Where(u => !u.isDeactivated)
                .OrderBy(u => u.username)
                .ToListAsync();

            var stati = await context.StatiEventi
                .AsNoTracking()
                .OrderBy(s => s.descrEvento)
                .ToListAsync();

            // MODIFICA: i vettori provengono dalla tabella Vettori.
            var vettori = await context.Vettori
                .AsNoTracking()
                .OrderBy(v => v.nomeVettore)
                .ToListAsync();

            // MODIFICA: le descrizioni provengono dalla tabella Descrizioni.
            var descrizioni = await context.Descrizioni
                .AsNoTracking()
                .OrderBy(d => d.descrizione)
                .ToListAsync();

            ViewBag.Utenti = new SelectList(
                utenti, "username", "username", username);

            ViewBag.Stati = new SelectList(
                stati, "statEvent", "descrEvento", stato);

            // MODIFICA: SelectList usa vettoreID come valore
            // e nomeVettore come testo visibile nel menu.
            ViewBag.Vettori = new SelectList(
                vettori, "vettoreID", "nomeVettore", vettoreID);

            // MODIFICA: SelectList usa descrizioneID come valore
            // e descrizione come testo visibile nel menu.
            ViewBag.Descrizioni = new SelectList(
                descrizioni, "descrizioneID", "descrizione", descrizioneID);
        }

        // Mostra il modulo di modifica
        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {
            var evento = await context.Events
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.eventoID == id);

            if (evento == null)
                return NotFound();

            // MODIFICA: il ViewModel riceve gli ID delle due tabelle collegate,
            // non più i vecchi testi evento e vettore.
            var model = new EventoCreateViewModel
            {
                Username = evento.username,
                DataEvento = evento.dataEvento,
                OraInizio = evento.oraInizio,
                OraFine = evento.oraFine,
                descrizioneID = evento.descrizioneID,
                vettoreID = evento.vettoreID,
                Stato = evento.stato,
                Note = evento.note,
                TipoMovimento = evento.tipoMovimento,
                NoteVisibili = evento.noteVisibili
            };

            // MODIFICA: carico le liste mantenendo selezionati
            // il vettore e la descrizione già associati all'evento.
            await CaricaListeAsync(
                model.Username,
                model.Stato,
                model.vettoreID,
                model.descrizioneID);

            return View(model);
        }

        // Riceve i dati del modulo di modifica
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize] //solo autenticati
        public async Task<IActionResult> Update(int id, EventoCreateViewModel model)
        {


            //controllo per utente NOADM
            if(!User.IsInRole("Admin"))
            {
                //verifica che lo stato esiste nella tabella statiEventi
                if(string.IsNullOrWhiteSpace(model.Stato)||
                    !await context.StatiEventi.AnyAsync(s=>s.statEvent == model.Stato))
                {
                    return BadRequest("Stato non valido");
                }
                //recupera l'evento dal DB usando l'ID ricevuto nell'URL
                var eventoUtente = await context.Events.FirstOrDefaultAsync(e => e.eventoID == id);

                if (eventoUtente == null)
                    return NotFound();

                //modifica solo lo stato
                eventoUtente.stato = model.Stato;

                await context.SaveChangesAsync();

                //aggiorno le dashboard collegate a signalR.
                await hubContext.Clients.All.SendAsync("AggiornaEventi");

                return RedirectToAction("Index", "HomeNOAUTH");

            }

            if (!ModelState.IsValid)
            {
                // MODIFICA: ricarico le liste in caso di validazione fallita.
                await CaricaListeAsync(
                    model.Username,
                    model.Stato,
                    model.vettoreID,
                    model.descrizioneID);

                return View(model);
            }

            try
            {
                await eventoService.UpdateEventoAsync(
                    eventoID: id,
                    username: model.Username,
                    dataEvento: model.DataEvento,
                    oraInizio: model.OraInizio,
                    oraFine: model.OraFine,

                    // MODIFICA: passo gli ID al servizio.
                    descrizioneID: model.descrizioneID,
                    vettoreID: model.vettoreID,

                    stato: model.Stato,
                    note: model.Note,
                    tipoMovimento: model.TipoMovimento,
                    noteVisibili: model.NoteVisibili
                );

                // Avviso tutte le dashboard collegate che gli eventi sono cambiati.
                await hubContext.Clients.All.SendAsync("AggiornaEventi");

                return RedirectToAction("Index", "Home");
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);

                // MODIFICA: ricarico entrambe le liste in caso di errore.
                await CaricaListeAsync(
                    model.Username,
                    model.Stato,
                    model.vettoreID,
                    model.descrizioneID);

                return View("Update", model);
            }
        }
    }
}
