using EnterpriseGatewayPortal.Core.Domain.Repositories;
using EnterpriseGatewayPortal.Core.Domain.Services;
using EnterpriseGatewayPortal.Core.Domain.Services.Communication;
using Microsoft.Extensions.Logging;

namespace EnterpriseGatewayPortal.Core.Services
{
    public class LocalPrivilegesService : ILocalPrivilegesService
    {
        private readonly ILogger<LocalPrivilegesService> _logger;
        private readonly IUnitOfWork _unitOfWork;
        public LocalPrivilegesService(ILogger<LocalPrivilegesService> logger,
            IUnitOfWork unitOfWork)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
        }

        public async Task<ServiceResult> GetAllPrivilegesListAsync()
        {
            try
            {
                _logger.LogInformation("GetAllActivePrivilegesAsync Called");
                var list = await _unitOfWork.Privileges.GetAllActivePrivilegesAsync();
                if (list == null)
                {
                    _logger.LogError("list is Empty");
                    return new ServiceResult("Privileges list is Empty");
                }
                return new ServiceResult(true, "All Privileges List recieved successfully", list);
            }
            catch (Exception ex)
            {
                string errorMessage = $"GetAllActivePrivilegesAsync Error: {ex.Message}";
                _logger.LogError(ex, errorMessage);
                return new ServiceResult("Privileges list not found");
            }
        }
    }
}
