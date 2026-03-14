using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using wsConvenios.Entities;

namespace wsConvenios.Context
{
    //public partial class ApplicationDbContext : DbContext cambios  de prueba
    public partial class ApplicationDbContext : IdentityDbContext
    {


        //preuba de cambios
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }

        /*Tablas de sesión*/
        
        
        public DbSet<ArchivoEntity> ArchivoEntity { get; set; }
        public DbSet<ContraparteCoordinadorEntity> ContraparteCoordinadorEntity { get; set; }
        public DbSet<ContraparteEntity> ContraparteEntity { get; set; }
        public DbSet<ConvenioEntity> ConvenioEntity { get; set; }
        public DbSet<InstitucionEntity> InstitucionEntity { get; set; }
        public DbSet<ModalidadConvenioEntity> ModalidadConvenioEntity { get; set; }
        public DbSet<EstadoConvenioEntity> EstadoConvenioEntity { get; set; }
        public DbSet<OficinaEntity> OficinaEntity { get; set; }
        public DbSet<PaisEntity> PaisEntity { get; set; }
        public DbSet<PersonaEntity> PersonaEntity { get; set; }
        public DbSet<ResultadoEntity> ResultadoEntity { get; set; }
        public DbSet<TipoCoordinadorEntity> TipoCoordinadorEntity { get; set; }
        public DbSet<TipoInstitucionEntity> TipoInstitucionEntity { get; set; }
        public DbSet<SectorInstitucionEntity> SectorInstitucionEntity { get; set; }
        public DbSet<TipoConvenioEntity> TipoConvenioEntity { get; set; }
        public DbSet<TipoDocumentoEntity> TipoDocumentoEntity { get; set; }
        public DbSet<EvaluacionAnualEntity> EvaluacionAnualEntity { get; set; }
        public DbSet<EvaluacionAnualPlanTrabajoEntity> EvaluacionAnualPlanTrabajoEntity { get; set; }
        public DbSet<OficinaProponenteEntity> OficinaProponenteEntity { get; set; }
        public DbSet<NotificacionEntity> NotificacionEntity { get; set; }
        public DbSet<VwReporteResumenEntity> VwReporteResumenEntity { get; set; }
        public DbSet<VwReporteResumenEnGestionEntity> VwReporteResumenEnGestionEntity { get; set; }
        public DbSet<VwReporteDetalladoEntity> VwReporteDetalladoEntity { get; set; }
        public DbSet<ExpedienteEntity> ExpedienteEntity { get; set; }
        public DbSet<EtapaEnGestionEntity> EtapaEnGestionEntity { get; set; }
        public DbSet<ActividadEnGestionEntity> ActividadEnGestionEntity { get; set; }
        public DbSet<EtapaEnGestionVsActividadEnGestionEntity> EtapaEnGestionVsActividadEnGestionEntity { get; set; }        
    }
}
