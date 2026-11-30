using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Rimas.Application.ViewModels.iup;
using Rimas.Persistence.Entities.iup;
using Rimas.Persistence.UoW;

namespace Rimas.Application.Services.iup
{
    public partial class PlatformsControllerService : IPlatformsControllerService
    {
        IiUpUnitOfWork _uploaderUnitOfWork;
        IiUpRepository<Platform, int> _platformRepo;
        IiUpRepository<Platformmapping, int> _platformMappingRepo;
        private readonly ILogger<PlatformsControllerService> _logger;

        IiUpRepository<Importdetail, int> _importDetailRepo;
        IiUpRepository<Importsession, int> _importSessionRepo;

        public PlatformsControllerService(IiUpUnitOfWork uploaderUnitOfWork
            , ILogger<PlatformsControllerService> logger)
        {
            _uploaderUnitOfWork = uploaderUnitOfWork;
            _platformRepo = _uploaderUnitOfWork.Repository<Platform, int>();
            _platformMappingRepo = _uploaderUnitOfWork.Repository<Platformmapping, int>();
            _importDetailRepo = _uploaderUnitOfWork.Repository<Importdetail, int>();
            _importSessionRepo = _uploaderUnitOfWork.Repository<Importsession, int>();

            _logger = logger;
        }

        public async Task<List<PlatformVm>> GetAll()
        {
            try
            {
                return await _platformRepo.Get()
                    .Select(p => p.Cast<PlatformVm>())
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }

            return null;
        }

        public async Task<PlatformVm> GetById(int id)
        {
            try
            {
                var r = await _platformRepo.GetById(id);

                return r.Cast<PlatformVm>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }

            return null;
        }

        public async Task<PlatformVm> Create(PlatformVm model)
        {
            try
            {
                var obj = model.Cast<Platform>();

                _platformRepo.Insert(obj);
                _platformRepo.Save();

                return obj.Cast<PlatformVm>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }

            return null;
        }

        public async Task<PlatformVm> Update(PlatformVm model)
        {
            try
            {
                var obj = model.Cast<Platform>();

                _platformRepo.Update(obj);
                _platformRepo.Save();

                return obj.Cast<PlatformVm>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }

            return null;
        }

        public async Task<bool> Delete(int id)
        {
            try
            {
                if (_importDetailRepo.Get().Any(p => p.PlatformId == id) || _importSessionRepo.Get().Any(p => p.PlatformId == id)) { 
                    return false;
                }

                var obj = await _platformRepo.GetById(id);

                _platformRepo.Delete(obj);
                _platformRepo.Save();

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }

            return false;
        }

        public async Task<List<PlatformMappingVm>> GetMappings(int platformId)
        {
            try
            {
                return await _platformMappingRepo.Get()
                    .Where(p => p.PlatformId == platformId)
                    .Select(p => p.Cast<PlatformMappingVm>())
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }

            return null;
        }

        public async Task<PlatformMappingVm> GetMappingById(int id)
        {
            try
            {
                var r = await _platformMappingRepo.GetById(id);

                return r.Cast<PlatformMappingVm>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }

            return null;
        }

        public async Task<PlatformMappingVm> CreateMapping(PlatformMappingVm model)
        {
            try
            {
                var obj = model.Cast<Platformmapping>();

                _platformMappingRepo.Insert(obj);
                _platformMappingRepo.Save();

                return obj.Cast<PlatformMappingVm>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }

            return null;
        }

        public async Task<PlatformMappingVm> UpdateMapping(PlatformMappingVm model)
        {
            try
            {
                var obj = model.Cast<Platformmapping>();

                _platformMappingRepo.Update(obj);
                _platformMappingRepo.Save();

                return obj.Cast<PlatformMappingVm>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }

            return null;
        }

        public async Task<bool> DeleteMapping(int id)
        {
            try
            {
                var obj = await _platformMappingRepo.GetById(id);

                _platformMappingRepo.Delete(obj);
                _platformMappingRepo.Save();

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }

            return false;
        }
    }
}
