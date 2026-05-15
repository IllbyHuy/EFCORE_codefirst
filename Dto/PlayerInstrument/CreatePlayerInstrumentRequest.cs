using System.ComponentModel.DataAnnotations;

namespace EFCore_CodeFirst.Dto.PlayerInstrument
{
    // Slide 21, 22 - DTO classes for the Models
    public class CreatePlayerInstrumentRequest
    {
        [Required]
        public int InstrumentTypeId { get; set; }
        [Required]
        public string ModelName { get; set; }
        [Required]
        public string Level { get; set; }
    }
}
