using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema; // Necesario si usas Entity Framework Core

namespace safb_api.Models
{
    
    public class Vehiculo
    {
        // [Key] indica que esta propiedad es la clave primaria de la tabla.
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)] // Opcional: si manejas la inserción manual del ID
        public int Id { get; set; }

        // [Required] indica que este campo es obligatorio (NOT NULL).
        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(255)]
        public string Description { get; set; }

        [StringLength(50)]
        public string State { get; set; }

        [StringLength(500)]
        public string Imagen { get; set; }

        // Tipo de dato para almacenar fechas.
        public DateTime Fecha { get; set; }
    }
}
