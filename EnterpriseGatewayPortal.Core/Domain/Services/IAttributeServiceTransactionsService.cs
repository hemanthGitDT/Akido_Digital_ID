using EnterpriseGatewayPortal.Core.DTOs;

namespace EnterpriseGatewayPortal.Core.Domain.Services
{
    public interface IAttributeServiceTransactionsService
    {
        Task<IEnumerable<AttributeServiceTransactionListDTO>> GetTransactionsListAsync(string orgUid);

        Task<AttributeServiceTransactionsDTO> GetTransactionsByIdAsync(int id);
    }
}
