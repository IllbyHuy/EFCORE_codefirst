using EFCore_CodeFirst.Dto.PlayerInstrument;

namespace EFCore_CodeFirst.Dto.Players
{
    // Slide 22 - DTO classes for the Models
    public class GetPlayerDetailResponse
    {
        public string NickName { get; set; }
        public DateTime JoinedDate { get; set; }
        public List<GetPlayerInstrumentResponse> PlayerInstruments { get; set; }
    }
}
