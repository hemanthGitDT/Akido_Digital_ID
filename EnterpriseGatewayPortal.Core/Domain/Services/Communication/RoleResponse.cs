using EnterpriseGatewayPortal.Core.Domain.Models;

namespace EnterpriseGatewayPortal.Core.Domain.Services.Communication
{
    public class RoleRequest
    {
        public Role role { get; set; }
        public IDictionary<int, bool> selectedActivityIds { get; set; }
    }
    public class RoleResponse : BaseResponse<Role>
    {
        public RoleResponse(Role role) : base(role) { }

        public RoleResponse(string message) : base(message) { }
        public RoleResponse(Role category, string message) :
            base(category, message)
        { }
    }
}
