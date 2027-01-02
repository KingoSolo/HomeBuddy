using HomeBuddy.Domain.Common;
using HomeBuddy.Domain.Entities.Base;
using HomeBuddy.Domain.Enum;
using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HomeBuddy.Domain.Entities
{
    // A home that a landlord puts up for rent or sale. 
    public class Property : AuditableEntity
    {
        public Property()
        {
            SetNewId();
        }

        [Column("TITLE")]
        [Required]
        [MaxLength(150)]
        public string Title { get; set; }

        [Column("DESCRIPTION")]
        [Required]
        [MaxLength(4000)]
        public string Description { get; set; }

        [Column("PURPOSE")]
        public PropertyPurpose Purpose { get; set; }

        
        [Column("PRICE")]
        [Precision(18, 2)]
        public decimal Price { get; set; }

        [Column("STATE")]
        [Required]
        [MaxLength(50)]
        public string State { get; set; }

        [Column("CITY")]
        [Required]
        [MaxLength(100)]
        public string City { get; set; }

        [Column("ADDRESS")]
        [Required]
        [MaxLength(250)]
        public string Address { get; set; }

        [Column("BEDROOMS")]
        public int Bedrooms { get; set; }

        [Column("BATHROOMS")]
        public int Bathrooms { get; set; }

        // Every new property waits for an admin.
        [Column("STATUS")]
        public PropertyStatus Status { get; set; } = PropertyStatus.Pending;

        // Why an admin said no. Empty unless the status is Rejected.
        [Column("REJECTION_REASON")]
        [MaxLength(500)]
        public string RejectionReason { get; set; }

        // The id of the user who owns this property.
        [Column("LANDLORD_ID")]
        [Required]
        public string LandlordId { get; set; }

        // The owner's full record, loaded only when the code asks for it. Not a column.
        public User Landlord { get; set; }

        public override void SetNewId()
        {
            Id = $"PRP_{CoreHelpers.CreateUlid(DateTimeOffset.UtcNow)}";
        }
    }
}
