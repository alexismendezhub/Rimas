using Rimas.Application.ViewModels.iup;

namespace Rimas.Application.Services.iup
{
    public interface IPlatformsControllerService
    {
        Task<PlatformVm> Create(PlatformVm model);
        Task<PlatformMappingVm> CreateMapping(PlatformMappingVm model);
        Task<bool> Delete(int id);
        Task<bool> DeleteMapping(int id);
        Task<List<PlatformVm>> GetAll();
        Task<PlatformVm> GetById(int id);
        Task<PlatformMappingVm> GetMappingById(int id);
        Task<List<PlatformMappingVm>> GetMappings(int platformId);
        Task<PlatformVm> Update(PlatformVm model);
        Task<PlatformMappingVm> UpdateMapping(PlatformMappingVm model);
    }
}