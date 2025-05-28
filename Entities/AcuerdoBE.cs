using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities
{
    [Table("acuerdo", Schema = "dbo")]
    public class AcuerdoBE: BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("acuerdo_id")]
        public int id { get; set; }
        [Column("tipo_acuerdo_id")]
        public int tipoAcuerdoId { get; set; }
        [Column("modalidad_convenio_id")]
        public int? modalidadConvenioId { get; set; }
        [Column("nombre")]
        public required string nombre { get; set; }
        [Column("fecha_subscripcion")]
        public DateTime fechaSubscripcion { get; set; }
        [Column("fecha_inicio")]
        public DateTime fechaInicio { get; set; }        
        [Column("renovacion_automatica")]
        public bool renovacionAutomatica { get; set; }
        [Column("vigencia_meses")]
        public int vigenciaMeses { get; set; }
        [Column("estado_acuerdo_id")]
        public int estadoAcuerdoId { get; set; }
        [Column("ejecutor_itp_id")]
        public int? ejecutorItpId { get; set; }
        [Column("fecha_fin")]
        public DateTime fechaFin { get; }
        [Column("requiere_plan_trabajo")]
        public bool requierePlanTrabajo { get; set; }
        [Column("fecha_inicio_renovacion")]
        public DateTime? fechaInicioRenovacion { get; set; }
        [Column("fecha_fin_renovacion")]
        public DateTime? fechaFinRenovacion { get; set; }
        [Column("observacion")]
        public string? observacion { get; set; }
        [Column("objetivos")]
        public string? objetivos { get; set; }

        [Column("aporte_monetario")]
        public decimal? aporteMonetario { get; set; }
        [Column("aporte_no_monetario")]
        public decimal? aporteNoMonetario { get; set; }
    }
}
