using Microsoft.EntityFrameworkCore;
using Entities;

namespace DAL.Contexts
{
    public class AcuerdosContext: DbContext
    {
        public AcuerdosContext(DbContextOptions<AcuerdosContext> options)
            : base(options)
        {
        }

        public DbSet<ModalidadConvenioBE> ModalidadConvenio { get; set; }
        public DbSet<OficinaOUnidadOrganicaBE> oficinas { get; set; }
        public DbSet<EstadoAcuerdoBE> estadoAcuerdo { get; set; }
        public DbSet<TipoIntegranteBE> tipoIntegrante { get; set; }
        public DbSet<IntegranteBE> integrante { get; set; }
        public DbSet<ResultadoBE> resultado { get; set; }
        //public DbSet<ActividadBE> actividad { get; set; }
        public DbSet<Actividad_X_MesBE> actividad_X_Mes { get; set; }
        public DbSet<AcuerdoBE> acuerdo { get; set; }

        public DbSet<Integrante_X_AcuerdoBE> integrante_X_Acuerdo { get; set; }
        public DbSet<InstitucionBE> institucion { get; set; }
        public DbSet<PaisBE> pais { get; set; }
        public DbSet<SectorPublicoPrivadoBE> sector { get; set; }
        public DbSet<TipoInstitucionBE> tipoInstitucion { get; set; }
        public DbSet<TipoCoordinadorExternoBE> tipoCoordinadorExterno { get; set; }
        public DbSet<PersonaBE> persona { get; set; }

        public DbSet<CoordinadorProponenteBE> coordinadorProponente { get; set; }
        public DbSet<ProponenteBE> proponente { get; set; }

        public DbSet<AporteBE> aporte { get; set; }
        public DbSet<CoordinadorExternoBE> coordinadorExterno { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AcuerdoBE>()
                .Property(b => b.fechaFin)
                .HasComputedColumnSql("dateadd(month, [vigencia_meses], [fecha_inicio])");
        }
    }
}
