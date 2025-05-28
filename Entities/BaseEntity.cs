using System.ComponentModel.DataAnnotations.Schema;

namespace Entities
{
    public abstract class BaseEntity
    {
        [Column("valido")]
        public bool valido { get; set; }
        [Column("fecha_registro")]
        public DateTime fechaRegistro { get; set; }
        [Column("fecha_eliminacion")]
        public DateTime? fechaEliminacion { get; set; }
        [Column("usuario_registrador_id")]
        public int usuarioRegistradorId { get; set; }
        [Column("usuario_eliminador_id")]
        public int? usuarioEliminadorId { get; set; }
    }
}
