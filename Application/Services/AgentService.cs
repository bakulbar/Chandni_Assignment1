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
        private readonly IAuditLogRepository _auditRepo;

        public AgentService(IAgentRepository repository, IPasswordHasher hasher, IJwtTokenGenerator jwt, IAuditLogRepository auditRepo)
        {
            _repository = repository;
            _hasher = hasher;
            _jwt = jwt;
            _auditRepo = auditRepo;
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

            // 🔎 Audit: Registration Success
            await _auditRepo.AddAsync(
                new AuditLog(agent.Id, "REGISTER_SUCCESS", "Agent registered successfully"));
            await _auditRepo.SaveChangesAsync();
        }

        public async Task<AuthResponse> LoginAsync(LoginRequest request)
        {
            var agent = await _repository.GetByEmailAsync(request.Email);

            if (agent == null)
                throw new DomainException("Invalid credentials.");

            if (!_hasher.Verify(request.Password, agent.PasswordHash))
                throw new DomainException("Invalid credentials.");

            var token = _jwt.Generate(agent.Id, agent.Email);

            // 🔎 Audit: Login Success
            await _auditRepo.AddAsync(
                new AuditLog(agent.Id, "LOGIN_SUCCESS", "Agent logged in successfully"));
            await _auditRepo.SaveChangesAsync();

            return new AuthResponse
            {
                Token = token,
                AgentId = agent.Id,
                Email = agent.Email
            };
        }
    }
}
