using Application.Interfaces;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistent.Repositories
{
    public class AgentRepository : IAgentRepository
    {
        private readonly AppDbContext _context;

        public AgentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> ExistsByEmailAsync(string email)
            => await _context.Agents.AnyAsync(x => x.Email == email);

        public async Task<Agent?> GetByEmailAsync(string email)
            => await _context.Agents
                .FirstOrDefaultAsync(x => x.Email == email);

        public async Task AddAsync(Agent agent)
            => await _context.Agents.AddAsync(agent);

        public async Task SaveChangesAsync()
            => await _context.SaveChangesAsync();
    }
}
