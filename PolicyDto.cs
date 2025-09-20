using System;
using Insurance.Domain.Entities;

namespace Insurance.Application.DTOs
{
    public class PolicyDto
    {
        public Guid Id { get; set; }
        public string PolicyNumber { get; set; } = string.Empty;
        public PolicyType Type { get; set; }
        public Guid CustomerId { get; set; }
        public decimal Premium { get; set; }
        public DateTime EffectiveDate { get; set; }
        public DateTime ExpiryDate { get; set; }
    }
}
