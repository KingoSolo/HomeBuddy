using System.ComponentModel.DataAnnotations;

namespace HomeBuddy.Core.DTO.Request
{
    public class RejectPropertyRequest
    {
        [Required]
        [MaxLength(500)]
        public string Reason { get; set; }
    }
}
