using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IAgentRepository
    {
        Task<bool> ExistsByEmailAsync(string email);
        Task<Agent?> GetByEmailAsync(string email);
        Task AddAsync(Agent agent);
        Task SaveChangesAsync();
    }
}
