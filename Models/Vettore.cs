using System.ComponentModel.DataAnnotations;

namespace GestionEventiMagazzino.Models
{
    public class Vettore
    {
        [Key]
        public int vettoreID { get; set; }

        [Required]
        [MaxLength(30)]
        public string nomeVettore { get; set; }
    }
}