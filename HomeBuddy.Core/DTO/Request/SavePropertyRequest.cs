using HomeBuddy.Domain.Enum;
using System.ComponentModel.DataAnnotations;

namespace HomeBuddy.Core.DTO.Request
{
    // What a landlord fills in, both to add a property and to edit one.
    // Owner and status are left out on purpose: the landlord does not get to choose them.
    public class SavePropertyRequest
    {
        [Required]
        [MaxLength(150)]
        public string Title { get; set; }

        [Required]
        [MaxLength(4000)]
        public string Description { get; set; }

        [EnumDataType(typeof(PropertyPurpose))]
        public PropertyPurpose Purpose { get; set; }

        [Range(1, 100_000_000_000)]
        public decimal Price { get; set; }

        [Required]
        [MaxLength(50)]
        public string State { get; set; }

        [Required]
        [MaxLength(100)]
        public string City { get; set; }

        [Required]
        [MaxLength(250)]
        public string Address { get; set; }

        [Range(0, 100)]
        public int Bedrooms { get; set; }

        [Range(0, 100)]
        public int Bathrooms { get; set; }
    }
}
