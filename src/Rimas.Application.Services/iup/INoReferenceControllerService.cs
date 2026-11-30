using Rimas.Application.ViewModels.iup;

namespace Rimas.Application.Services.iup
{
    public interface INoReferenceControllerService
    {
        Task<List<NoReferenceVm>> GetAll();
    }
}