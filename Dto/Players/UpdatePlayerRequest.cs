using System.ComponentModel.DataAnnotations;

namespace EFCore_CodeFirst.Dto.Players
{
    // Slide 22 - DTO classes for the Models
    public class UpdatePlayerRequest
    {
        [Required]
        public string NickName { get; set; }
    }
}
