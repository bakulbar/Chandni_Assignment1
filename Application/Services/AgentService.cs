using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Application.Services
{
    public class AgentService : IAgentService
    {
        private readonly IAgentRepository _repository;
        private readonly IPasswordHasher _hasher;
        private readonly IJwtTokenGenerator _jwt;

        public AgentService(
            IAgentRepository repository,
            IPasswordHasher hasher,
            IJwtTokenGenerator jwt)
        {
            _repository = repository;
            _hasher = hasher;
            _jwt = jwt;
        }

        public async Task RegisterAsync(RegisterAgentRequest request)
        {
            if (await _repository.ExistsByEmailAsync(request.Email))
                throw new DomainException("Email already exists.");

            var hash = _hasher.Hash(request.Password);

            var agent = new Agent(
                request.CompanyName,
                request.ContactPerson,
                request.Email,
                request.Phone,
                hash);

            await _repository.AddAsync(agent);
            await _repository.SaveChangesAsync();
        }

        public async Task<AuthResponse> LoginAsync(LoginRequest request)
        {
            var agent = await _repository.GetByEmailAsync(request.Email);

            if (agent == null)
                throw new DomainException("Invalid credentials.");

            if (!_hasher.Verify(request.Password, agent.PasswordHash))
                throw new DomainException("Invalid credentials.");

            var token = _jwt.Generate(agent.Id, agent.Email);

            return new AuthResponse
            {
                Token = token,
                AgentId = agent.Id,
                Email = agent.Email
            };
        }
    }
}
