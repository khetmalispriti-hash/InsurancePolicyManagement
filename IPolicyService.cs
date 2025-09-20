using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Insurance.Application.DTOs;

namespace Insurance.Application.Interfaces
{
    public interface IPolicyService
    {
        Task<PolicyDto> CreatePolicyAsync(PolicyDto dto);
        Task<PolicyDto?> GetPolicyAsync(Guid id);
        Task<IEnumerable<PolicyDto>> GetPoliciesAsync();
        Task<PolicyDto?> UpdatePolicyAsync(PolicyDto dto);
        Task<bool> DeletePolicyAsync(Guid id);
    }
}
