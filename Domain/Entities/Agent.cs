using Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Agent : BaseEntity
    {
        public string CompanyName { get; private set; }
        public string ContactPerson { get; private set; }
        public string Email { get; private set; }
        public string Phone { get; private set; }
        public string PasswordHash { get; private set; }
        public string ApiKey { get; private set; }
        public DateTime RegisteredOn { get; private set; }

        private Agent() { } // EF

        public Agent(
            string companyName,
            string contactPerson,
            string email,
            string phone,
            string passwordHash)
        {
            if (string.IsNullOrWhiteSpace(companyName))
                throw new DomainException("Company name is required.");

            if (string.IsNullOrWhiteSpace(contactPerson))
                throw new DomainException("Contact person is required.");

            if (!IsValidEmail(email))
                throw new DomainException("Invalid email format.");

            if (string.IsNullOrWhiteSpace(phone))
                throw new DomainException("Phone is required.");

            if (string.IsNullOrWhiteSpace(passwordHash))
                throw new DomainException("Password hash is required.");

            CompanyName = companyName.Trim();
            ContactPerson = contactPerson.Trim();
            Email = email.ToLower().Trim();
            Phone = phone.Trim();
            PasswordHash = passwordHash;
            ApiKey = Guid.NewGuid().ToString("N");
            RegisteredOn = DateTime.UtcNow;
        }

        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            return Regex.IsMatch(email,
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
                RegexOptions.IgnoreCase);
        }
    }
}
