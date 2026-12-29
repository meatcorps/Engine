using Meatcorps.Engine.Arcade.Data;
using Meatcorps.Engine.Arcade.Enums;
using Meatcorps.Engine.Arcade.Interfaces;
using Meatcorps.Engine.Core.Interfaces.Services;
using Meatcorps.Engine.Core.ObjectManager;
using Microsoft.Extensions.Logging;

namespace Meatcorps.Engine.Arcade;

public class FallbackArcadeSystem: IArcadePointsMutator, IPlayerCheckin, IBackgroundService
{
    private static FallbackArcadeSystem? _instance;
    public ArcadeGame Game { get; }
    public int GamePrice => Game.PricePoints;
    
    private readonly int _maxPlayers;
    private readonly List<ArcadePlayer> _players = new();
    private readonly Queue<ArcadePlayer> _playerQueue = new();
    private readonly int _nextPlayer = 1;
    private readonly ILogger<FallbackArcadeSystem> _logging;

    public void SetTotalPlayerSessions(int total)
    {
        //
    }

    public int TotalPlayers => _players.Count;

    public bool RemovePlayersAtIdle { get; init; }

    public FallbackArcadeSystem(int maxPlayers = 2, int startingPoints = 3000)
    {
        if (_instance != null)
            throw new InvalidOperationException("Only one instance of FallbackArcadePointMutator is allowed");
        _instance = this;
        
        Game = GlobalObjectManager.ObjectManager.Get<ArcadeGame>()!;
        _maxPlayers = maxPlayers;

        for (var i = 0; i < Game.MaxPlayers; i++)
            _players.Add(new ArcadePlayer
            {
                Id = Guid.NewGuid().ToString(),
                Name = $"Player {_nextPlayer++}",
                Points = startingPoints
            });

        _logging = LoggingService.GetLogger<FallbackArcadeSystem>();
    }


    public bool RequestPoints(int player)
    {
        return RequestPoints(player, GamePrice);
    }

    public int GetPoints(int player)
    {
        if (TryGetPlayer(player, out var points))
            return points!.Points;
        
        return 0;
    }

    public bool RequestPoints(int player, int points)
    {
        if (!TryGetPlayer(player, out var current))
            return false;
        
        if (current!.Points < points)
            return false;
        
        _logging.LogInformation("DEDUCTING POINTS: {Points} TO: {Name} CURRENT: {CurrentPoints}", points, current.Name, current.Points);
        current.Points -= points;
        return true;
    }

    public void SubmitPoints(int player, int points)
    {
        if (!TryGetPlayer(player, out var current))
            return;
        _logging.LogInformation("SUBMITTING POINTS: {Points} TO: {Name} CURRENT: {CurrentPoints}", points, current!.Name, current.Points);
        current.Points += points;
    }

    public bool IsPlayerCheckedIn(int player, out string name)
    {
        if (TryGetPlayer(player, out var current))
        {
            name = current!.Name;
            return true;
        }

        name = string.Empty;
        return false;
    }

    public string GetPlayerName(int player)
    {
        if (TryGetPlayer(player, out var current))
            return current!.Name;
        
        return "SIGNED OUT!";   
    }

    public void SignPlayerOut(int player)
    {
        if (TryGetPlayer(player, out var current))
        {
            _playerQueue.Enqueue(current!);
            _players.Remove(current!);
        }
    }

    public void SignPlayerIn()
    {
        if (_players.Count >= _maxPlayers)
            return;
        if (_playerQueue.TryDequeue(out var player))
            _players.Add(player);
    }

    private bool TryGetPlayer(int player, out ArcadePlayer? playerData)
    {
        playerData = null;
        
        if (player == 0 || player > _players.Count)
            return false;
        
        playerData = _players[player - 1];
        return true;
    }

    public void Initialize()
    {
        
    }

    public void PreUpdate(float deltaTime)
    {
    }

    public void Update(float deltaTime)
    {
        if (Game.State == GameState.Idle && _players.Count > 0 && RemovePlayersAtIdle)
        {
            while (_players.Count > 0)
                SignPlayerOut(1);
        }
    }

    public void LateUpdate(float deltaTime)
    {
    }
}