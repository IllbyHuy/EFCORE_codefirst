using AutoMapper;
using EFCore_CodeFirst.Db;
using EFCore_CodeFirst.Db.Models;
using EFCore_CodeFirst.Dto;
using EFCore_CodeFirst.Dto.PlayerInstrument;
using EFCore_CodeFirst.Dto.Players;
using Microsoft.EntityFrameworkCore;

namespace EFCore_CodeFirst.Services
{
    // Slide 18 - Create service
    public class PlayerService : IPlayerService
    {
        private readonly CodeFirstDemoContext _dbContext;
        private readonly IMapper _mapper;

        public PlayerService(CodeFirstDemoContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        // Slide 24 - Implementing an HTTP POST endpoint (implementing the service)
        public async Task CreatePlayerAsync(CreatePlayerRequest playerRequest)
        {
            var player = new Player
            {
                NickName = playerRequest.NickName,
                JoinedDate = DateTime.UtcNow,
                Instruments = playerRequest.PlayerInstruments.Select(i => new PlayerInstrument
                {
                    InstrumentTypeId = i.InstrumentTypeId,
                    ModelName = i.ModelName,
                    Level = i.Level
                }).ToList()
            };

            await _dbContext.Players.AddAsync(player);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<bool> UpdatePlayerAsync(int id, UpdatePlayerRequest playerRequest)
        {
            var player = await _dbContext.Players.FindAsync(id);
            if (player == null) return false;

            player.NickName = playerRequest.NickName;
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeletePlayerAsync(int id)
        {
            var player = await _dbContext.Players.FindAsync(id);
            if (player == null) return false;

            _dbContext.Players.Remove(player);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<GetPlayerDetailResponse> GetPlayerDetailAsync(int id)
        {
            var player = await _dbContext.Players
                .Include(p => p.Instruments)
                .FirstOrDefaultAsync(p => p.PlayerId == id);

            if (player == null) return null;

            return new GetPlayerDetailResponse
            {
                NickName = player.NickName,
                JoinedDate = player.JoinedDate,
                PlayerInstruments = player.Instruments.Select(i => new GetPlayerInstrumentResponse
                {
                    PlayerInstrumentId = i.PlayerInstrumentId,
                    InstrumentTypeId = i.InstrumentTypeId,
                    ModelName = i.ModelName,
                    Level = i.Level
                }).ToList()
            };
        }

        public async Task<PagedResponse<GetPlayerResponse>> GetPlayersAsync(UrlQueryParameters urlQueryParameters)
        {
            var totalRecords = await _dbContext.Players.CountAsync();

            var players = await _dbContext.Players
                .Include(p => p.Instruments)
                .Skip((urlQueryParameters.PageNumber - 1) * urlQueryParameters.PageSize)
                .Take(urlQueryParameters.PageSize)
                .ToListAsync();

            var data = players.Select(p => new GetPlayerResponse
            {
                PlayerId = p.PlayerId,
                NickName = p.NickName,
                JoinedDate = p.JoinedDate,
                InstrumentSubmittedCount = p.Instruments?.Count ?? 0
            });

            return new PagedResponse<GetPlayerResponse>
            {
                Data = data,
                PageNumber = urlQueryParameters.PageNumber,
                PageSize = urlQueryParameters.PageSize,
                TotalRecords = totalRecords
            };
        }
    }
}
