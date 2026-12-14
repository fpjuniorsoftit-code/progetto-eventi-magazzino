using System.ComponentModel.DataAnnotations;

namespace GestionEventiMagazzino.Models
{
    public class Descrizione
    {
        [Key]
        public int descrizioneID { get; set; }

        [Required]
        [MaxLength(255)]
        public string descrizione { get; set; }
    }
}