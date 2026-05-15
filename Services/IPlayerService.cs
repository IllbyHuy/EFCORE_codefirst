using EFCore_CodeFirst.Dto;
using EFCore_CodeFirst.Dto.Players;

namespace EFCore_CodeFirst.Services
{
    // Slide 18 - IPlayerService interface (interface abstraction - Slide 26)
    public interface IPlayerService
    {
        Task CreatePlayerAsync(CreatePlayerRequest playerRequest);
        Task<bool> UpdatePlayerAsync(int id, UpdatePlayerRequest playerRequest);
        Task<bool> DeletePlayerAsync(int id);
        Task<GetPlayerDetailResponse> GetPlayerDetailAsync(int id);
        Task<PagedResponse<GetPlayerResponse>> GetPlayersAsync(UrlQueryParameters urlQueryParameters);
    }
}
