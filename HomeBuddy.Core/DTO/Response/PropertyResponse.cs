using HomeBuddy.Domain.Enum;
using System;

namespace HomeBuddy.Core.DTO.Response
{
    // What we send back about a property.
    public class PropertyResponse
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public PropertyPurpose Purpose { get; set; }
        public string PurposeMeaning => Purpose.ToString();
        public decimal Price { get; set; }
        public string State { get; set; }
        public string City { get; set; }
        public string Address { get; set; }
        public int Bedrooms { get; set; }
        public int Bathrooms { get; set; }
        public PropertyStatus Status { get; set; }
        public string StatusMeaning => Status.ToString();
        public DateTime CreatedAt { get; set; }
    }
}
