
using System.ComponentModel.DataAnnotations;

namespace GestionEventiMagazzino.ViewModels
{
    public class EventoCreateViewModel
    {
        [Required(ErrorMessage = "Seleziona un assegnatario!")]
        [Display(Name = "Assegnatario")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Inserisci la data dell'evento!")]
        [Display(Name = "Data evento")]
        public DateOnly DataEvento { get; set; }

        [Required(ErrorMessage = "Inserisci l'ora di inizio.")]
        [Display(Name = "Ora inizio")]
        public TimeOnly OraInizio { get; set; }

        [Required(ErrorMessage = "Inserisci l'ora di fine.")]
        [Display(Name = "Ora fine")]
        public TimeOnly OraFine { get; set; }

        // MODIFICA: Range impedisce di inviare 0 come ID descrizione.
        [Required(ErrorMessage = "Seleziona una descrizione.")]
        [Range(1, int.MaxValue, ErrorMessage = "Seleziona una descrizione valida.")]
        [Display(Name = "Descrizione evento")]
        public int descrizioneID { get; set; }

        [Display(Name = "Note dashboard")]
        public string? NoteVisibili { get; set; }

        [MaxLength(255, ErrorMessage = "La nota non può superare i 255 caratteri!")]
        public string? Note { get; set; }

        [Required(ErrorMessage = "Seleziona uno stato.")]
        [Display(Name = "Stato")]
        public string Stato { get; set; } = string.Empty;

        [Required(ErrorMessage = "Seleziona un tipo di movimento.")]
        [Display(Name = "Tipo di movimento")]
        public string TipoMovimento { get; set; } = string.Empty;

        // MODIFICA: Range impedisce di inviare 0 come ID vettore.
        [Required(ErrorMessage = "Seleziona un vettore.")]
        [Range(1, int.MaxValue, ErrorMessage = "Seleziona un vettore valido.")]
        [Display(Name = "Vettore")]
        public int vettoreID { get; set; }
    }
}
