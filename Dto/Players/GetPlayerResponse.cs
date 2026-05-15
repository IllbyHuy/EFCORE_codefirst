namespace EFCore_CodeFirst.Dto.Players
{
    // Slide 22 - DTO classes for the Models
    public class GetPlayerResponse
    {
        public int PlayerId { get; set; }
        public string NickName { get; set; }
        public DateTime JoinedDate { get; set; }
        public int InstrumentSubmittedCount { get; set; }
    }
}
