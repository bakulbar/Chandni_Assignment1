using Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class AuditLog : BaseEntity
    {
        public int? AgentId { get; private set; }
        public string Action { get; private set; }
        public string Details { get; private set; }
        public DateTime CreatedOn { get; private set; }

        private AuditLog() { }

        public AuditLog(int? agentId, string action, string details)
        {
            if (string.IsNullOrWhiteSpace(action))
                throw new DomainException("Action is required.");

            if (string.IsNullOrWhiteSpace(details))
                throw new DomainException("Details are required.");

            AgentId = agentId;
            Action = action.Trim();
            Details = details.Trim();
            CreatedOn = DateTime.UtcNow;
        }
    }
}
