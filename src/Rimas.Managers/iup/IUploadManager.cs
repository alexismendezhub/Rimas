using Rimas.Application.ViewModels.iup;

namespace Rimas.Managers.iup
{
    public interface IUploadManager
    {
        Task<UploadDetailsVm> CreateDetails(string fullPath, string fileName, int platformId, int year, int month, string userName);
        Task<UploadDetailsVm> UpdateDetails(int year, int month, string userName);
        Task<UploadDetailsVm> GetDetails(string userName);
        Task<UploadStatusVm> GetStatus(int detailId);
        Task<List<ImportdetailVm>> GetActiveUploads();
        Task ProcessCsv(string userName, List<ColumnMappingVm> mappings);
        Task<bool> Delete(int id);
    }
}