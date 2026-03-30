using EnterpriseGatewayPortal.Core.DTOs;

namespace EnterpriseGatewayPortal.Core.Domain.Services
{
    public interface IUserPasswordService
    {
        Task<Response> ChangePassword(int userId, string oldPassword, string newPassword);
        Task<Response> ResetPassword(int userId, string newPassword);
    }
}
