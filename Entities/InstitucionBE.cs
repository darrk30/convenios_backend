using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Entities
{
    [Table("institucion", Schema = "dbo")]
    public class InstitucionBE: BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("institucion_id")]
        public int id { get; set; }
        [Column("nombre")]
        public required string nombre { get; set; }
        [Column("pais_id")]
        public int paisId { get; set; }
        [Column("tipo_institucion_id")]
        public int tipoInstitucionId { get; set; }
        [Column("sector_publico_privado_id")]
        public int sectorPublicPrivadoId { get; set; }
        [Column("integrante_id")]
        public int integranteId { get; set; }
        [Column("telefono")]
        public string? telefono { get; set; }
        [Column("correo")]
        public string? correo { get; set; }
        [Column("domicilio_fiscal")]
        public string? domicioFiscal { get; set; }
    }
}
