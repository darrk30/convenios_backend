namespace wsConvenios.Help
{
    public struct RolesConvenios
    {
        public const string ADMINISTRADOR = "CONVENIOS_ROL_ADMINISTRADOR";
        public const string COORDINADOR = "CONVENIOS_ROL_COORDINADOR";
        public const string SUPERVISOR = "CONVENIOS_ROL_SUPERVISOR";
    }

    public struct EstadosConvenios
    {
        public const int FINALIZADO = 1;
        public const int NOESPECIFICA = 2;
        public const int VIGENTE = 3;
        public const int ENGESTION = 4;
        public const int CANCELADO = 5;
    }
}
