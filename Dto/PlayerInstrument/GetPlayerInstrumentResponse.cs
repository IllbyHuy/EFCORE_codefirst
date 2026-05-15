namespace EFCore_CodeFirst.Dto.PlayerInstrument
{
    // Slide 21, 22 - DTO classes for the Models
    public class GetPlayerInstrumentResponse
    {
        public int PlayerInstrumentId { get; set; }
        public int InstrumentTypeId { get; set; }
        public string ModelName { get; set; }
        public string Level { get; set; }
    }
}
