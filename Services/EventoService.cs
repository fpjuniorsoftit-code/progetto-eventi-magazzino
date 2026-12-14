
using GestionEventiMagazzino.Data;
using GestionEventiMagazzino.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionEventiMagazzino.Services
{
    public class EventoService
    {
        private readonly ApplicationDbContext context;

        public EventoService(ApplicationDbContext context)
        {
            this.context = context;
        }

        public async Task CreateEventoAsync(
            string username,
            DateOnly dataEvento,
            TimeOnly oraInizio,
            TimeOnly oraFine,
            int descrizioneID,
            string note,
            string? noteVisibili,
            int vettoreID,
            string tipoMovimento,
            string stato)
        {
            bool utenteEsiste = await context.Users
                .AnyAsync(u => u.username == username && !u.isDeactivated);

            if (!utenteEsiste)
                throw new ArgumentException($"L'utente '{username}' non esiste oppure è disattivato.");

            bool vettoreEsiste = await context.Vettori
                .AnyAsync(v => v.vettoreID == vettoreID);

            if (!vettoreEsiste)
                throw new ArgumentException("Il vettore selezionato non esiste.");

            bool descrizioneEsiste = await context.Descrizioni
                .AnyAsync(d => d.descrizioneID == descrizioneID);

            if (!descrizioneEsiste)
                throw new ArgumentException("La descrizione selezionata non esiste.");

            if (oraFine <= oraInizio)
                throw new ArgumentException("L'ora di fine deve essere successiva all'ora di inizio.");

            var nuovoEvento = new EventoMagazzino
            {
                username = username,
                timeStamp = DateTime.Now,
                dataEvento = dataEvento,
                oraInizio = oraInizio,
                oraFine = oraFine,
                descrizioneID = descrizioneID,
                stato = stato,
                note = note,
                vettoreID = vettoreID,
                tipoMovimento = tipoMovimento,
                noteVisibili = noteVisibili
            };

            context.Events.Add(nuovoEvento);
            await context.SaveChangesAsync();
        }

        public async Task UpdateEventoAsync(
            int eventoID,
            string username,
            DateOnly dataEvento,
            TimeOnly oraInizio,
            TimeOnly oraFine,
            int descrizioneID,
            string stato,
            string note,
            int vettoreID,
            string tipoMovimento,
            string? noteVisibili)
        {
            var eventoEsistente = await context.Events
                .FirstOrDefaultAsync(e => e.eventoID == eventoID);

            if (eventoEsistente == null)
                throw new ArgumentException("Evento non trovato.");

            bool utenteEsiste = await context.Users
                .AnyAsync(u => u.username == username && !u.isDeactivated);

            if (!utenteEsiste)
                throw new ArgumentException($"L'utente '{username}' non esiste oppure è disattivato.");

            bool vettoreEsiste = await context.Vettori
                .AnyAsync(v => v.vettoreID == vettoreID);

            if (!vettoreEsiste)
                throw new ArgumentException("Il vettore selezionato non esiste.");

            bool descrizioneEsiste = await context.Descrizioni
                .AnyAsync(d => d.descrizioneID == descrizioneID);

            if (!descrizioneEsiste)
                throw new ArgumentException("La descrizione selezionata non esiste.");

            bool statoEsistente = await context.StatiEventi
                .AnyAsync(s => s.statEvent == stato);

            if (!statoEsistente)
                throw new ArgumentException("Lo stato selezionato non esiste.");

            if (oraFine <= oraInizio)
                throw new ArgumentException("L'ora di fine deve essere successiva all'ora di inizio.");

            eventoEsistente.username = username;
            eventoEsistente.dataEvento = dataEvento;
            eventoEsistente.oraInizio = oraInizio;
            eventoEsistente.oraFine = oraFine;
            eventoEsistente.descrizioneID = descrizioneID;
            eventoEsistente.stato = stato;
            eventoEsistente.note = note;
            eventoEsistente.vettoreID = vettoreID;
            eventoEsistente.tipoMovimento = tipoMovimento;
            eventoEsistente.noteVisibili = noteVisibili;

            await context.SaveChangesAsync();
        }
    }
}
