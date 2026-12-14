using System.ComponentModel.DataAnnotations;

namespace GestionEventiMagazzino.ViewModels
{
    public class CreateVet_DesViewModel
    {
        // Campo facoltativo: permette di inserire un nuovo vettore.
        [MaxLength(30, ErrorMessage = "Il nome del vettore non può superare 30 caratteri.")]
        [Display(Name = "Nuovo vettore")]
        public string? NomeVettore { get; set; }

        // Campo facoltativo: permette di inserire una nuova descrizione.
        [MaxLength(255, ErrorMessage = "La descrizione non può superare 255 caratteri.")]
        [Display(Name = "Nuova descrizione")]
        public string? Descrizione { get; set; }
    }
}