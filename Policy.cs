using System;

namespace Insurance.Domain.Entities
{
    public enum PolicyType { Auto, Life, Health, Property }

    public class Policy
    {
        public Guid Id { get; set; }
        public string PolicyNumber { get; set; } = string.Empty;
        public PolicyType Type { get; set; }
        public Guid CustomerId { get; set; }
        public decimal Premium { get; set; }
        public DateTime EffectiveDate { get; set; }
        public DateTime ExpiryDate { get; set; }
        public string? Status { get; set; }
    }
}
