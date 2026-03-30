using EnterpriseGatewayPortal.Core.Domain.Services.Communication;

namespace EnterpriseGatewayPortal.Core.Domain.Services
{
    public interface IEmailSender
    {
        public Task<int> SendEmail(Message message);
    }
}
