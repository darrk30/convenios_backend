using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace wsConvenios.Entities
{
    public abstract class BaseEntity
    {
        [Column("ideEstado")]
        public int? ideEstado { get; set; }
        // [Column("fecRegistro")]
        // public DateTime fechaRegistro { get; set; }
        // [Column("fecEliminacion")]
        // public DateTime? fechaEliminacion { get; set; }
        // [Column("ideUsuarioRegistrador")]
        // public int usuarioRegistradorId { get; set; }
        // [Column("ideUsuarioEliminador")]
        // public int? usuarioEliminadorId { get; set; }
    }
}
