using EnterpriseGatewayPortal.Core.Constants;
using EnterpriseGatewayPortal.Core.Domain.Lookups;
using EnterpriseGatewayPortal.Core.Domain.Models;
using EnterpriseGatewayPortal.Core.Domain.Repositories;
using EnterpriseGatewayPortal.Core.Domain.Services;
using EnterpriseGatewayPortal.Core.Domain.Services.Communication;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace EnterpriseGatewayPortal.Core.Services
{
    public class RoleManagementService : IRoleManagementService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger _logger;
        private readonly IMCValidationService _mcValidationService;
        private readonly string roleActivitiesNotFoundMessage = "No role activites found";
        private readonly string roleNotFoundMessage = "Role not found";

        private readonly string statusActive = "ACTIVE";

        public RoleManagementService(IUnitOfWork unitOfWork,
            ILogger<RoleManagementService> logger,
            IMCValidationService mcValidationService)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mcValidationService = mcValidationService;
        }
        // ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
        public async Task<IEnumerable<RoleLookupItem>> GetRoleLookupItemsAsync()
        {
            _logger.LogInformation("-->GetRoleLookupItemsAsync");
            return await _unitOfWork.Roles.GetRoleLookupItemsAsync();
        }

        public async Task<IEnumerable<ActivityLookupItem>> GetActivityLookupItemsAsync()
        {
            return await _unitOfWork.Activities.GetActivityLookupItemsAsync();
        }

        public async Task<Role> GetRoleAsync(int id)
        {
            try
            {
                return await _unitOfWork.Roles.GetRoleByRoleIdWithActivities(id);
            }
            catch (Exception error)
            {
                string errorMessage = $"GetRoleAsync Failed: {error.Message}";
                _logger.LogError(error, errorMessage);
                return null;
            }
        }

        public async Task<RoleResponse> AddRoleAsync(Role role,
            IDictionary<int, bool> selectedActivityIds,
            bool makerCheckerFlag = false)
        {
            if (null == role)
            {
                _logger.LogError("Invalid input");
                return new RoleResponse("Invalid input");
            }

            var isExists = await _unitOfWork.Roles.IsRoleExistsByName(role);
            if (isExists)
            {
                _logger.LogError("IsRoleExistsByName: Role already exists: {0}", role.Name);
                return new RoleResponse("Role already exists, Please try with different name");
            }

            // Check isMCEnabled
            var isEnabled = await _mcValidationService.IsMCEnabled(ActivityIdConstants.RoleActivityId);

            if (makerCheckerFlag)
            {
                var activityList = await _unitOfWork.Activities.GetActivityLookupItemsAsync();

                foreach (var activityId in activityList.Select(x => x.Id))
                {
                    selectedActivityIds.TryGetValue(activityId, out var isChecker);

                    var roleActivity = new RoleActivity
                    {
                        ActivityId = activityId,
                        IsChecker = isChecker,
                        LocationOnlyAccess = false,
                        NativeAccess = true,
                        WebAccess = false,
                        CreatedDate = DateTime.Now,
                        ModifiedDate = DateTime.Now,
                        CreatedBy = role.CreatedBy,
                        UpdatedBy = role.UpdatedBy,
                        IsEnabled = selectedActivityIds.ContainsKey(activityId)
                    };

                    role.RoleActivities.Add(roleActivity);
                }
            }

            role.CreatedDate = DateTime.Now;
            role.ModifiedDate = DateTime.Now;
            role.Status = statusActive;

            RoleRequest request = new RoleRequest()
            {
                role = role,
                selectedActivityIds = selectedActivityIds
            };

            if (!makerCheckerFlag && isEnabled)
            {
                var response = await _mcValidationService.IsCheckerApprovalRequired(
                    ActivityIdConstants.RoleActivityId,
                    "CREATE", role.CreatedBy,
                    JsonConvert.SerializeObject(request));
                if (!response.Success)
                {
                    _logger.LogError("IsCheckerApprovalRequired Failed");
                    return new RoleResponse(response.Message);
                }
                if (response.Result)
                {
                    return new RoleResponse(role, "Your request sent for approval");
                }

            }
            try
            {
                await _unitOfWork.Roles.AddAsync(role);
                await _unitOfWork.SaveAsync();

                return new RoleResponse(role, "Role created successfully");
            }
            catch
            {
                return new RoleResponse("An error occurred while creating the role." +
                    " Please contact the admin.");
            }
        }

        private async Task<RoleResponse> UpdateMCOffRoleAsync(Role role,
            IDictionary<int, bool> selectedActivityIds)
        {

            var rolesinDb = await _unitOfWork.Roles.GetRoleByRoleIdWithActivities(role.Id);
            if (null == rolesinDb)
            {
                _logger.LogError(roleActivitiesNotFoundMessage);
                return new RoleResponse(roleActivitiesNotFoundMessage);
            }

            foreach (var item in rolesinDb.RoleActivities)
            {
                if (selectedActivityIds.ContainsKey(item.ActivityId))

                {
                    selectedActivityIds.TryGetValue(item.ActivityId, out var val);

                    item.IsChecker = val;
                    item.IsEnabled = true;
                }
                else
                {
                    item.IsChecker = false;
                    item.IsEnabled = false;
                }
            }

            rolesinDb.Description = role.Description;
            rolesinDb.ModifiedDate = DateTime.Now;
            rolesinDb.UpdatedBy = role.UpdatedBy;

            try
            {
                _unitOfWork.Roles.Update(rolesinDb);
                await _unitOfWork.SaveAsync();


                return new RoleResponse(role, "Role updated successfully");
            }
            catch (Exception error)
            {
                string errorMessage = $"UpdateMCOffRoleAsync Failed: {error.Message}";
                _logger.LogError(error, errorMessage);
                return new RoleResponse("An error occurred while updating the role. Please contact the admin.");
            }
        }

        public async Task<RoleResponse> UpdateRoleAsync(Role role,
            IDictionary<int, bool> selectedActivityIds, bool makerCheckerFlag = false)
        {
            var isEnabled = await _mcValidationService
                .IsMCEnabled(ActivityIdConstants.RoleActivityId);

            if (!makerCheckerFlag && !isEnabled)
                return await UpdateMCOffRoleAsync(role, selectedActivityIds);

            var roleInDb = await _unitOfWork.Roles.GetRoleByRoleIdWithActivities(role.Id);
            if (roleInDb == null)
            {
                _logger.LogError(roleActivitiesNotFoundMessage);
                return new RoleResponse(roleActivitiesNotFoundMessage);
            }

            if (roleInDb.Status == "DELETED")
            {
                _logger.LogError("Role already deleted");
                return new RoleResponse("Role already deleted");
            }

            if (!makerCheckerFlag)
                PrepareRoleForMakerChecker(role);

            var request = new RoleRequest
            {
                role = role,
                selectedActivityIds = selectedActivityIds
            };

            var mcResponse = await HandleMakerCheckerAsync(request, role, makerCheckerFlag, isEnabled);
            if (mcResponse != null)
                return mcResponse;

            if (!makerCheckerFlag)
                _unitOfWork.DisableDetectChanges();

            return await UpdateMCOffRoleAsync(role, selectedActivityIds);
        }

        private void PrepareRoleForMakerChecker(Role role)
        {
            _unitOfWork.DisableDetectChanges();

            foreach (var item in role.RoleActivities)
            {
                item.Role = null;
                item.Activity = null;
            }

            role.CreatedDate = DateTime.Now;
            role.ModifiedDate = DateTime.Now;
            role.Status = statusActive;
        }

        private async Task<RoleResponse?> HandleMakerCheckerAsync(RoleRequest request, Role role,
            bool makerCheckerFlag, bool isEnabled)
        {
            if (makerCheckerFlag || !isEnabled)
                return null;

            _unitOfWork.DisableDetectChanges();

            var response = await _mcValidationService.IsCheckerApprovalRequired(
                ActivityIdConstants.RoleActivityId,
                "UPDATE",
                role.UpdatedBy,
                JsonConvert.SerializeObject(request));

            if (!response.Success)
            {
                _logger.LogError("IsCheckerApprovalRequired Failed");
                return new RoleResponse(response.Message);
            }

            if (response.Result)
                return new RoleResponse(role, "Your request sent for approval");

            return null;
        }

        public async Task<RoleResponse> DeleteRoleAsync(int id, string updatedBy,
            bool makerCheckerFlag = false)
        {
            var roleInDB = await _unitOfWork.Roles.GetByIdAsync(id);
            if (roleInDB == null)
            {
                return new RoleResponse(roleNotFoundMessage);
            }

            // Check isMCEnabled
            var isEnabled = await _mcValidationService.IsMCEnabled(
                ActivityIdConstants.RoleActivityId);

            if (!makerCheckerFlag && isEnabled)
            {
                // Validation in makerchecker table
                var response = await _mcValidationService.IsCheckerApprovalRequired(ActivityIdConstants.RoleActivityId,
                    "DELETE",
                    roleInDB.UpdatedBy,
                    JsonConvert.SerializeObject(new { Id = id, UpdatedBy = updatedBy }));
                if (!response.Success)
                {
                    _logger.LogError("IsCheckerApprovalRequired Failed");
                    return new RoleResponse(response.Message);
                }
                if (response.Result)
                {
                    return new RoleResponse(roleInDB, "Your request sent for approval");
                }


            }
            try
            {
                roleInDB.Status = "DELETED";
                roleInDB.UpdatedBy = updatedBy;
                roleInDB.ModifiedDate = DateTime.Now;

                _unitOfWork.Roles.Update(roleInDB);
                await _unitOfWork.SaveAsync();

                return new RoleResponse(roleInDB, "Role deleted successfully");
            }
            catch (Exception)
            {
                // Do some logging stuff
                return new RoleResponse($"An error occurred while deleting the role. Please contact the admin.");
            }
        }
        // ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

        public async Task<RoleResponse> UpdateRoleState(int id,
            bool isApproved, string reason = null)
        {
            var roleInDB = await _unitOfWork.Roles.GetByIdAsync(id);
            if (roleInDB == null)
            {
                return new RoleResponse(roleNotFoundMessage);
            }

            if (isApproved)
            {
                roleInDB.Status = statusActive;
            }
            else
            {
                roleInDB.Status = "BLOCKED";
            }
            try
            {
                _unitOfWork.Roles.Update(roleInDB);
                await _unitOfWork.SaveAsync();

                return new RoleResponse(roleInDB);
            }
            catch (Exception)
            {
                // Do some logging stuff
                return new RoleResponse($"An error occurred while changing state of the role. Please contact the admin.");
            }
        }

        public async Task<RoleResponse> ActivateRoleAsync(int id)
        {

            var roleInDB = await _unitOfWork.Roles.GetByIdAsync(id);
            if (roleInDB == null)
            {
                return new RoleResponse(roleNotFoundMessage);
            }

            roleInDB.Status = statusActive;

            try
            {
                _unitOfWork.Roles.Update(roleInDB);
                await _unitOfWork.SaveAsync();

                return new RoleResponse(roleInDB);
            }
            catch (Exception)
            {
                // Do some logging stuff
                return new RoleResponse($"An error occurred while changing state of the role. Please contact the admin.");
            }
        }

        public async Task<RoleResponse> DeActivateRoleAsync(int id)
        {

            var roleInDB = await _unitOfWork.Roles.GetByIdAsync(id);
            if (roleInDB == null)
            {
                return new RoleResponse(roleNotFoundMessage);
            }

            roleInDB.Status = "DEACTIVATED";

            try
            {
                _unitOfWork.Roles.Update(roleInDB);
                await _unitOfWork.SaveAsync();

                return new RoleResponse(roleInDB);
            }
            catch (Exception)
            {
                // Do some logging stuff
                return new RoleResponse($"An error occurred while changing state of the role. Please contact the admin.");
            }
        }
    }
}
