using DAL.Contexts;
using DTO.Request;
using DTO.Response;
using Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface IModalidadConvenioDA
    {
        Task<int> getNumberOfModalidadesConvenio(AcuerdosContext acuerdosContext);
        Task<ModalidadConvenioBE?> getModalidadConvenioById(AcuerdosContext acuerdosContext, int modalidadConvenioId);
        Task<ModalidadConvenioBE?> getModalidadConvenioByNombre(AcuerdosContext acuerdosContext, string nombre);
        Task<List<ModalidadConvenioBE>> getAllModalidadesConvenio(AcuerdosContext acuerdosContext);
        Task<List<ModalidadConvenioBE>> getListaModalidadesConvenio(AcuerdosContext acuerdosContext, int numberRecordsToSkip, int sizeToTake);
        Task<ModalidadConvenioBE> guardarNuevaModalidadConvenio(AcuerdosContext acuerdosContext, ModalidadConvenioBE modalidadConvenio);
        Task<ModalidadConvenioBE> actualizarModalidadConvenio(AcuerdosContext acuerdosContext, ModalidadConvenioBE modalidadConvenio);
    }
}
