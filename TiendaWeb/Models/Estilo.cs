using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;

namespace TiendaWeb.Models
{
    public class Estilo
    {
        [Key]
        public int id { get; set; }
        [Required(ErrorMessage = "Ingresa el nombrede del estilo.")]
        [Display(Name = "Nombre Estilo")]
        public string nombre { get; set; }
    }
}
