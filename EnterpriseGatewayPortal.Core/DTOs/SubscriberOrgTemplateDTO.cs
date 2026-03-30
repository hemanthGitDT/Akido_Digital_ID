using EnterpriseGatewayPortal.Core.Domain.Models;

namespace EnterpriseGatewayPortal.Core.DTOs
{
    public class SubscriberOrgTemplateDTO
    {
        public string Suid { get; set; }

        public string OrganizationId { get; set; }

        public string TemplateId { get; set; }

        public IList<Template>? TemplateDetails { get; set; }

        public virtual string _id { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}
