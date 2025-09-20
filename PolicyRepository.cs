using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Insurance.Application.Interfaces;
using Insurance.Application.DTOs;
using Insurance.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Insurance.Infrastructure.Repositories
{
    public class PolicyRepository : IPolicyService
    {
        private readonly InsuranceDbContext _db;

        public PolicyRepository(InsuranceDbContext db)
        {
            _db = db;
        }

        public async Task<PolicyDto> CreatePolicyAsync(PolicyDto dto)
        {
            var entity = new Policy
            {
                Id = Guid.NewGuid(),
                PolicyNumber = dto.PolicyNumber,
                Type = dto.Type,
                CustomerId = dto.CustomerId,
                Premium = dto.Premium,
                EffectiveDate = dto.EffectiveDate,
                ExpiryDate = dto.ExpiryDate,
                Status = "Active"
            };

            _db.Policies.Add(entity);
            await _db.SaveChangesAsync();

            dto.Id = entity.Id;
            return dto;
        }

        public async Task<bool> DeletePolicyAsync(Guid id)
        {
            var e = await _db.Policies.FindAsync(id);
            if (e == null) return false;
            _db.Policies.Remove(e);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<PolicyDto?> GetPolicyAsync(Guid id)
        {
            var e = await _db.Policies.FindAsync(id);
            if (e == null) return null;
            return new PolicyDto
            {
                Id = e.Id,
                PolicyNumber = e.PolicyNumber,
                Type = e.Type,
                CustomerId = e.CustomerId,
                Premium = e.Premium,
                EffectiveDate = e.EffectiveDate,
                ExpiryDate = e.ExpiryDate
            };
        }

        public async Task<IEnumerable<PolicyDto>> GetPoliciesAsync()
        {
            return await _db.Policies.Select(e => new PolicyDto
            {
                Id = e.Id,
                PolicyNumber = e.PolicyNumber,
                Type = e.Type,
                CustomerId = e.CustomerId,
                Premium = e.Premium,
                EffectiveDate = e.EffectiveDate,
                ExpiryDate = e.ExpiryDate
            }).ToListAsync();
        }

        public async Task<PolicyDto?> UpdatePolicyAsync(PolicyDto dto)
        {
            var e = await _db.Policies.FindAsync(dto.Id);
            if (e == null) return null;
            e.PolicyNumber = dto.PolicyNumber;
            e.Type = dto.Type;
            e.Premium = dto.Premium;
            e.EffectiveDate = dto.EffectiveDate;
            e.ExpiryDate = dto.ExpiryDate;
            await _db.SaveChangesAsync();
            return dto;
        }
    }
}
