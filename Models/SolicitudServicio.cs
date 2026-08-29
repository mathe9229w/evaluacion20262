using System.ComponentModel.DataAnnotations;

namespace TecnoGasHogar.Models
{
    /// <summary>
/// Representa una solicitud de servicio técnico registrada por un cliente de TecnoGas Hogar.
/// Persistida en SQLite mediante Entity Framework Core.
/// </summary>
public class SolicitudServicio

    public class SolicitudServicio
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del cliente es obligatorio.")]
        [Display(Name = "Cliente")]
        [StringLength(100)]
        public string Cliente { get; set; }

        [Required(ErrorMessage = "El teléfono es obligatorio.")]
        [Display(Name = "Teléfono")]
        [StringLength(20)]
        public string Telefono { get; set; }

        [Required(ErrorMessage = "El distrito es obligatorio.")]
        [Display(Name = "Distrito")]
        [StringLength(100)]
        public string Distrito { get; set; }

        [Required(ErrorMessage = "El tipo de servicio es obligatorio.")]
        [Display(Name = "Tipo de servicio")]
        public string TipoServicio { get; set; } // Instalación, Mantenimiento, Revisión, Fuga

        [Display(Name = "Descripción")]
        [StringLength(500)]
        public string Descripcion { get; set; }

        [Display(Name = "Fecha de registro")]
        public DateTime FechaRegistro { get; set; } = DateTime.Now;
    }
}
