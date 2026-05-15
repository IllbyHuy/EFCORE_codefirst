using AutoMapper;
using EFCore_CodeFirst.Db.Models;
using EFCore_CodeFirst.Dto.PlayerInstrument;
using EFCore_CodeFirst.Dto.Players;

namespace EFCore_CodeFirst
{
    // Slide 23 - Auto mapping between DTOs and entities
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Player, GetPlayerResponse>()
                .ForMember(dest => dest.InstrumentSubmittedCount,
                    opt => opt.MapFrom(src => src.Instruments != null ? src.Instruments.Count : 0));

            CreateMap<Player, GetPlayerDetailResponse>()
                .ForMember(dest => dest.PlayerInstruments,
                    opt => opt.MapFrom(src => src.Instruments));

            CreateMap<PlayerInstrument, GetPlayerInstrumentResponse>();

            CreateMap<CreatePlayerRequest, Player>()
                .ForMember(dest => dest.JoinedDate, opt => opt.MapFrom(_ => DateTime.UtcNow))
                .ForMember(dest => dest.Instruments,
                    opt => opt.MapFrom(src => src.PlayerInstruments));

            CreateMap<CreatePlayerInstrumentRequest, PlayerInstrument>();
        }
    }
}
