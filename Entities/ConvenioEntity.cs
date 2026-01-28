using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace wsConvenios.Entities
{
    [Table("TMC_CONVENIO")]
    public class ConvenioEntity : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ideConvenio")]
        public int ideConvenio { get; set; }

        [Column("ideModalidadConvenio")]
        public int? ideModalidadConvenio { get; set; }
        [ForeignKey("ideModalidadConvenio")]
        public virtual ModalidadConvenioEntity? modalidadConvenio { get; set; }

        [Column("ideTipoConvenio")]
        public int? ideTipoConvenio { get; set; }
        [ForeignKey("ideTipoConvenio")]
        public virtual TipoConvenioEntity? tipoConvenio { get; set; }

        [Column("txtConvenio")]
        [StringLength(255)]
        public string? txtConvenio { get; set; }

        [Column("txtObjetivoConvenio")]
        //[StringLength(255)]
        public string? txtObjetivoConvenio { get; set; }

        [Column("fecSuscripcion")]
        public DateTime? fecSuscripcion { get; set; }

        [Column("fecInicio")]
        public DateTime? fecInicio { get; set; }

        [Column("fecFinalizacion")]
        public DateTime? fecFinalizacion { get; set; }

        [Column("bitPlanTrabajo")]
        public bool? bitPlanTrabajo { get; set; }

        [Column("bitRenovacion")]
        public bool? bitRenovacion { get; set; }

        [Column("fecInicioRenovacion")]
        public DateTime? fecInicioRenovacion { get; set; }

        [Column("fecFinRenovacion")]
        public DateTime? fecFinRenovacion { get; set; }

        [Column("txtObservacion")]
        public string? txtObservacion { get; set; }

        // [Column("ideOficinaProponente")]
        // public int? ideOficinaProponente { get; set; }

        // [Column("numAporteMonetario", TypeName = "decimal(18,2)")]
        // public decimal? numAporteMonetario { get; set; }

        // [Column("numAporteNoMonetario", TypeName = "decimal(18,2)")]
        // public decimal? numAporteNoMonetario { get; set; }
        [Column("numCostoTotalMonetario", TypeName = "decimal(18,2)")]
        public decimal? numCostoTotalMonetario { get; set; }

        // [Column("ideOrganoEjecutor")]
        // public int? ideOrganoEjecutor { get; set; }
        // [ForeignKey("ideOrganoEjecutor")]
        // public virtual OficinaEntity? organoEjecutor { get; set; }

        // [Column("ideCoordinadorTitular")]
        // public int? ideCoordinadorTitular { get; set; }

        // [Column("ideCoordinadorAlterno")]
        // public int? ideCoordinadorAlterno { get; set; }

        [Column("txtObjetivoGeneralPlanTrabajo")]
        public string? txtObjetivoGeneralPlanTrabajo { get; set; }

        [Column("fecCulminacionPlanTrabajo")]
        public DateTime? fecCulminacionPlanTrabajo { get; set; }

        [Column("txtArchivoBaseLegal")]
        [StringLength(255)]
        public string? txtArchivoBaseLegal { get; set; }

        [Column("txtArchivoBaseLegalRuta")]
        [StringLength(255)]
        public string? txtArchivoBaseLegalRuta { get; set; }

        [Column("ideEstadoConvenio")]
        public int? ideEstadoConvenio { get; set; }
        [ForeignKey("ideEstadoConvenio")]
        public virtual EstadoConvenioEntity? estadoConvenio { get; set; }
        [Column("ideEstadoTrazabilidad")]
        public int? ideEstadoTrazabilidad { get; set; }
        [Column("uuid")]
        public Guid? uuid { get; set; }
        [Column("ideEtapaEnGestion")]
        public int? ideEtapaEnGestion { get; set; }
        [Column("ideActividadEnGestion")]
        public int? ideActividadEnGestion { get; set; }
        [Column("ideResponsableOPPM")]
        public int? ideResponsableOPPM { get; set; }

        public virtual ICollection<ContraparteEntity>? contrapartes { get; set; }
        public virtual ICollection<OficinaProponenteEntity>? oficinasProponentes { get; set; }
        public virtual ICollection<ArchivoEntity>? archivos { get; set; }
        public virtual ICollection<EvaluacionAnualEntity>? evaluacionesAnuales { get; set; }
        public virtual ICollection<EvaluacionAnualPlanTrabajoEntity>? evaluacionesAnualesPlanTrabajo { get; set; }

        [NotMapped]
        public virtual string diasTranscurridos { get; set; }
        public virtual ICollection<ExpedienteEntity>? expedientes { get; set; }
    }
}
