using AutoMapper;
using wsConvenios.Models;
using wsConvenios.Entities;
namespace wsConvenios.Models.DTOs
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<ConvenioRequest, ConvenioEntity>();
            CreateMap<ConvenioEntity, ConvenioResponse>()
                .ForMember(dest => dest.contrapartes, opt => opt.MapFrom(src => src.contrapartes))
                .ForMember(dest => dest.oficinasProponentes, opt => opt.MapFrom(src => src.oficinasProponentes))
                .ForMember(dest => dest.archivos, opt => opt.MapFrom(src => src.archivos));


            CreateMap<ConvenioResponse, ConvenioEntity>()
                .ForMember(dest => dest.contrapartes, opt => opt.Ignore())
                .ForMember(dest => dest.oficinasProponentes, opt => opt.Ignore())
                .ForMember(dest => dest.archivos, opt => opt.Ignore());

            CreateMap<ModalidadConvenioRequest, ModalidadConvenioEntity>();
            CreateMap<ModalidadConvenioEntity, ModalidadConvenioResponse>();
            CreateMap<ModalidadConvenioResponse, ModalidadConvenioEntity>();

            CreateMap<OficinaRequest, OficinaEntity>();
            CreateMap<OficinaEntity, OficinaResponse>();
            CreateMap<OficinaResponse, OficinaEntity>();

            CreateMap<PersonaRequest, PersonaEntity>();
            CreateMap<PersonaEntity, PersonaResponse>();

            CreateMap<TipoDocumentoRequest, TipoDocumentoEntity>();
            CreateMap<TipoDocumentoEntity, TipoDocumentoResponse>();
            CreateMap<TipoDocumentoResponse, TipoDocumentoEntity>();

            CreateMap<ArchivoRequest, ArchivoEntity>();
            CreateMap<ArchivoEntity, ArchivoResponse>();
            CreateMap<ArchivoResponse, ArchivoEntity>();

            CreateMap<ResultadoRequest, ResultadoEntity>();
            CreateMap<ResultadoEntity, ResultadoResponse>();

            CreateMap<ContraparteRequest, ContraparteEntity>();
            CreateMap<ContraparteEntity, ContraparteResponse>();
            CreateMap<ContraparteResponse, ContraparteEntity>();

            CreateMap<InstitucionRequest, InstitucionEntity>();
            CreateMap<InstitucionEntity, InstitucionResponse>();
            CreateMap<InstitucionResponse, InstitucionEntity>();

            CreateMap<ContraparteCoordinadorRequest, ContraparteCoordinadorEntity>();
            CreateMap<ContraparteCoordinadorEntity, ContraparteCoordinadorResponse>();

            CreateMap<TipoCoordinadorRequest, TipoCoordinadorEntity>();
            CreateMap<TipoCoordinadorEntity, TipoCoordinadorResponse>();
            CreateMap<TipoCoordinadorResponse, TipoCoordinadorEntity>();

            CreateMap<TipoInstitucionRequest, TipoInstitucionEntity>();
            CreateMap<TipoInstitucionEntity, TipoInstitucionResponse>();
            CreateMap<TipoInstitucionResponse, TipoInstitucionEntity>();

            CreateMap<SectorInstitucionRequest, SectorInstitucionEntity>();
            CreateMap<SectorInstitucionEntity, SectorInstitucionResponse>();
            CreateMap<SectorInstitucionResponse, SectorInstitucionEntity>();

            CreateMap<TipoConvenioRequest, TipoConvenioEntity>();
            CreateMap<TipoConvenioEntity, TipoConvenioResponse>();
            CreateMap<TipoConvenioResponse, TipoConvenioEntity>();

            CreateMap<EstadoConvenioRequest, EstadoConvenioEntity>();
            CreateMap<EstadoConvenioEntity, EstadoConvenioResponse>();
            CreateMap<EstadoConvenioResponse, EstadoConvenioEntity>();

            CreateMap<PaisRequest, PaisEntity>();
            CreateMap<PaisEntity, PaisResponse>();

            CreateMap<ReporteResumenRequest, VwReporteResumenEntity>();
            CreateMap<VwReporteResumenEntity, ReporteResumenResponse>();
            
            CreateMap<VwReporteResumenEnGestionEntity, ReporteResumenEnGestionResponse>();

            CreateMap<ReporteDetalladoRequest, VwReporteDetalladoEntity>();
            CreateMap<VwReporteDetalladoEntity, ReporteDetalladoResponse>();

            CreateMap<EvaluacionAnualRequest, EvaluacionAnualEntity>();
            CreateMap<EvaluacionAnualEntity, EvaluacionAnualResponse>();

            CreateMap<EvaluacionAnualPlanTrabajoRequest, EvaluacionAnualPlanTrabajoEntity>();
            CreateMap<EvaluacionAnualPlanTrabajoEntity, EvaluacionAnualPlanTrabajoResponse>();
            
            CreateMap<OficinaProponenteRequest, OficinaProponenteEntity>();
            CreateMap<OficinaProponenteEntity, OficinaProponenteResponse>();
            CreateMap<OficinaProponenteResponse, OficinaProponenteEntity>();

            CreateMap<ExpedienteRequest, ExpedienteEntity>();
            CreateMap<ExpedienteEntity, ExpedienteResponse>();
            CreateMap<ExpedienteResponse, ExpedienteEntity>();
            CreateMap<EtapaEnGestionEntity, EtapaEnGestionResponse>();
            CreateMap<ActividadEnGestionEntity, ActividadEnGestionResponse>();
        }
    }
}