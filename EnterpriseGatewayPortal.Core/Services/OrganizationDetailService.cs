using EnterpriseGatewayPortal.Core.Domain.Models;
using EnterpriseGatewayPortal.Core.Domain.Repositories;
using EnterpriseGatewayPortal.Core.Domain.Services;
using EnterpriseGatewayPortal.Core.Domain.Services.Communication;
using EnterpriseGatewayPortal.Core.DTOs;
using Microsoft.Extensions.Logging;

namespace EnterpriseGatewayPortal.Core.Services
{
    public class OrganizationDetailService : IOrganizationDetailService
    {
        private readonly ILogger<OrganizationDetailService> _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly string orgNotFound = "Organization detail not found";
        private readonly string orgNotUpdated = "Organization detail not updated";
        private readonly string orgNotDeleted = "Organization detail not deleted";

        public OrganizationDetailService(ILogger<OrganizationDetailService> logger, IUnitOfWork unitOfWork)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
        }

        public async Task<ServiceResult> GetAllOrganizationDetailListAsync()
        {
            try
            {
                _logger.LogInformation("GetAllOrganizationDetailList Called");
                var list = await _unitOfWork.OrganizationDetail.GetAllOrganizationDetailAsync();
                if (list == null)
                {
                    _logger.LogError("list is Empty");
                    return new ServiceResult("Organization detail list is Empty");
                }
                return new ServiceResult(true, "All Organization detail List recieved successfully", list);
            }
            catch (Exception ex)
            {
                string errorMessage = $"GetAllOrganizationDetailList Error: {ex.Message}";
                _logger.LogError(ex, errorMessage);
                return new ServiceResult("Organization detail list not found");
            }
        }

        public async Task<ServiceResult> GetOrganizationDetailByIdAsync(int id)
        {
            try
            {
                _logger.LogInformation("GetOrganizationDetailByIdAsync Called");
                var organization = await _unitOfWork.OrganizationDetail.GetOrganizationDetailByIdAsync(id);
                if (organization == null)
                {
                    _logger.LogError(orgNotFound);
                    return new ServiceResult(orgNotFound);
                }
                return new ServiceResult(true, "Organization detail recieved successfully", organization);
            }
            catch (Exception ex)
            {
                string errorMessage = $"GetOrganizationDetailByIdAsync Error: {ex.Message}";
                _logger.LogError(ex, errorMessage);
                return new ServiceResult(orgNotFound);
            }
        }

        public async Task<ServiceResult> GetOrganizationDetailByUIdAsync(string uid)
        {
            try
            {
                _logger.LogInformation("GetOrganizationDetailByUIdAsync Called");
                var organization = await _unitOfWork.OrganizationDetail.GetOrganizationDetailByUIDAsync(uid);
                if (organization == null)
                {
                    _logger.LogError(orgNotFound);
                    return new ServiceResult(orgNotFound);
                }
                return new ServiceResult(true, "Organization detail recieved successfully", organization);
            }
            catch (Exception ex)
            {
                string errorMessage = $"GetOrganizationDetailByUIdAsync Error: {ex.Message}";
                _logger.LogError(ex, errorMessage);
                return new ServiceResult(orgNotFound);
            }
        }

        public async Task<ServiceResult> AddOrganizationDetailAsync(OrganizationDetail model)
        {
            try
            {
                _logger.LogInformation("AddOrganizationDetailAsync Called");

                var isOrganizationDetailNameExist = await _unitOfWork.OrganizationDetail.IsOrganizationDetailExistsWithUIDAsync(model.OrganizationUid);
                if (isOrganizationDetailNameExist)
                {
                    _logger.LogError("Organization detail Already Exists");
                    return new ServiceResult("Organization detail Already Exists");
                }

                var organization = await _unitOfWork.OrganizationDetail.AddOrganizationDetailAsync(model);
                if (organization == null)
                {
                    _logger.LogError("OrganizationDetail not added");
                    return new ServiceResult("Organization detail not added");
                }
                return new ServiceResult(true, "Organization detail added successfully", organization);
            }
            catch (Exception ex)
            {
                string errorMessage = $"AddOrganizationDetailAsync Error: {ex.Message}";
                _logger.LogError(ex, errorMessage);
                return new ServiceResult("Organization detail not added");
            }
        }

        public async Task<ServiceResult> UpdateOrganizationDetailAsync(OrganizationDetail model)
        {
            try
            {
                _logger.LogInformation("UpdateOrganizationDetailAsync Called");

                var organization = await _unitOfWork.OrganizationDetail.UpdateOrganizationDetail(model);
                if (organization == null)
                {
                    _logger.LogError(orgNotUpdated);
                    return new ServiceResult(orgNotUpdated);
                }
                return new ServiceResult(true, "Organization detail updated successfully", organization);
            }
            catch (Exception ex)
            {
                string errorMessage = $"UpdateOrganizationDetailAsync Error: {ex.Message}";
                _logger.LogError(ex, errorMessage);
                return new ServiceResult(orgNotUpdated);
            }
        }

        public async Task<ServiceResult> UpdateESealImageAsync(ESealImageUpdateDTO model)
        {
            try
            {
                _logger.LogInformation("UpdateESealImageAsync Called");
                if (string.IsNullOrWhiteSpace(model.orgUid))
                {
                    return new ServiceResult("Organization Uid is required");
                }

                var organization = await _unitOfWork.OrganizationDetail.GetOrganizationDetailByUIDAsync(model.orgUid);
                if (organization == null)
                {
                    _logger.LogError(orgNotUpdated);
                    return new ServiceResult(orgNotFound);
                }

                organization.ESealImage = model.eSealImage;

                var updatedOrganization = await _unitOfWork.OrganizationDetail.UpdateOrganizationDetail(organization);
                if (organization == null)
                {
                    _logger.LogError("ESeal Image not updated");
                    return new ServiceResult("ESeal Image not updated");
                }

                return new ServiceResult(true, "ESeal Image updated successfully", updatedOrganization);
            }
            catch (Exception ex)
            {
                string errorMessage = $"UpdateESealImageAsync Error: {ex.Message}";
                _logger.LogError(ex, errorMessage);
                return new ServiceResult("ESeal Image not updated");
            }
        }

        public async Task<ServiceResult> UpdateAgentUrlAndSpocEmailAsync(AgentUrlAndSpocUpdateDTO model)
        {
            try
            {
                _logger.LogInformation("UpdateAgentUrlAndSpocEmailAsync Called");
                if (string.IsNullOrWhiteSpace(model.OrganizationUid))
                {
                    return new ServiceResult("Organization Uid is required");
                }

                var organization = await _unitOfWork.OrganizationDetail.GetOrganizationDetailByUIDAsync(model.OrganizationUid);
                if (organization == null)
                {
                    _logger.LogError(orgNotFound);
                    return new ServiceResult(orgNotFound);
                }

                organization.SpocUgpassEmail = model.SpocUgpassEmail;
                organization.AgentUrl = model.AgentUrl;

                var updatedOrganization = await _unitOfWork.OrganizationDetail.UpdateOrganizationDetail(organization);
                if (organization == null)
                {
                    _logger.LogError(orgNotUpdated);
                    return new ServiceResult(orgNotUpdated);
                }

                return new ServiceResult(true, "Organization detail updated successfully", updatedOrganization);
            }
            catch (Exception ex)
            {
                string errorMessage = $"UpdateAgentUrlAndSpocEmailAsync Error: {ex.Message}";
                _logger.LogError(ex, errorMessage);
                return new ServiceResult(orgNotUpdated);
            }
        }

        public Task<ServiceResult> DeleteOrganizationDetailAsync(OrganizationDetail model)
        {
            try
            {
                _logger.LogInformation("DeleteOrganizationDetailAsync Called");
                var organization = _unitOfWork.OrganizationDetail.RemoveOrganizationDetail(model);
                if (!organization)
                {
                    _logger.LogError(orgNotDeleted);
                    return Task.FromResult(new ServiceResult(orgNotDeleted));
                }
                return Task.FromResult(new ServiceResult(true, "Organization detail deleted successfully", organization));
            }
            catch (Exception ex)
            {
                string errorMessage = $"DeleteOrganizationDetailAsync Error: {ex.Message}";
                _logger.LogError(ex, errorMessage);
                return Task.FromResult(new ServiceResult(orgNotDeleted));
            }
        }

        public async Task<ServiceResult> DeleteOrganizationDetailByIdAsync(int id)
        {
            try
            {
                _logger.LogInformation("DeleteOrganizationDetailAsync Called");
                var organization = await _unitOfWork.OrganizationDetail.RemoveOrganizationDetailById(id);
                if (!organization)
                {
                    _logger.LogError(orgNotDeleted);
                    return new ServiceResult(orgNotDeleted);
                }
                return new ServiceResult(true, "Organization detail deleted successfully", organization);
            }
            catch (Exception ex)
            {
                string errorMessage = $"DeleteOrganizationDetailAsync Error: {ex.Message}";
                _logger.LogError(ex, errorMessage);
                return new ServiceResult(orgNotDeleted);
            }
        }

    }
}
