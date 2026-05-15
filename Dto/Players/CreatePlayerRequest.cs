using System.ComponentModel.DataAnnotations;
using EFCore_CodeFirst.Dto.PlayerInstrument;

namespace EFCore_CodeFirst.Dto.Players
{
    // Slide 22 - DTO classes for the Models
    public class CreatePlayerRequest
    {
        [Required]
        public string NickName { get; set; }
        [Required]
        public List<CreatePlayerInstrumentRequest> PlayerInstruments { get; set; }
    }
}
