using EnterpriseGatewayPortal.Core.Domain.Models;
using EnterpriseGatewayPortal.Core.Domain.Repositories;
using EnterpriseGatewayPortal.Core.Domain.Services;
using EnterpriseGatewayPortal.Core.Domain.Services.Communication;
using Microsoft.Extensions.Logging;

namespace EnterpriseGatewayPortal.Core.Services
{
    public class ConfigurationService : IConfigurationService
    {
        private readonly ILogger<ConfigurationService> _logger;
        private readonly IUnitOfWork _unitOfWork;
        public ConfigurationService(ILogger<ConfigurationService> logger,
            IUnitOfWork unitOfWork)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
        }
        public async Task<ServiceResult> GetAllConfiguration()
        {
            try
            {
                _logger.LogInformation("Get all configurationList Called");
                var list = await _unitOfWork.Configurations.GetAll();
                if (list == null)
                {
                    _logger.LogError("list is Empty");
                    return new ServiceResult("Configuration list is Empty");
                }
                return new ServiceResult(true, "All Configuration List recieved successfully", list);
            }
            catch (Exception ex)
            {
                string errorMessage = $"Get all configurationList Error: {ex.Message}";
                _logger.LogError(ex, errorMessage);
                return new ServiceResult("All Configuration list not found");
            }
        }
        public async Task<ServiceResult> AddConfigurationAsync(Configuration model)
        {
            try
            {
                _logger.LogInformation("AddConfigurationAsync Called");

                var list = await _unitOfWork.Configurations.GetAll();

                if (list != null)
                {
                    foreach (var item in list)
                    {
                        if (item.Name == model.Name)
                        {
                            return new ServiceResult("Configuration Already exist");
                        }
                    }
                }
                try
                {
                    await _unitOfWork.Configurations.AddConfigurationAsync(model);
                    await _unitOfWork.SaveAsync();
                }
                catch (Exception ex)
                {
                    string errorMessage = $"DatabaseExceptionAddingConfiguration: {ex.Message}";
                    _logger.LogError(ex, errorMessage);
                    return new ServiceResult("Failed to add");
                }
                return new ServiceResult(true, "Configuration added successfully", null);
            }
            catch (Exception ex)
            {
                string errorMessage = $"AddConfigurationAsync Error: {ex.Message}";
                _logger.LogError(ex, errorMessage);
                return new ServiceResult("Configuration not added");
            }
        }
    }
}
