using Meatcorps.Engine.Core.ObjectManager;
using Meatcorps.Engine.Session.Data;
using Meatcorps.Engine.Session.Interfaces;
using Meatcorps.Engine.Session.ValueTypes;
using Microsoft.Extensions.Logging;

namespace Meatcorps.Engine.Session;

public class SessionDebugger<TEnumSession, TEnumPlater>: ISessionTracker<TEnumSession, TEnumPlater> 
    where TEnumSession : Enum 
    where TEnumPlater : Enum
{
    private readonly ILogger<SessionDebugger<TEnumSession, TEnumPlater>> _logger;

    public SessionDebugger()
    {
        _logger = LoggingService.GetLogger<SessionDebugger<TEnumSession, TEnumPlater>>();
    }
    
    public void SessionStarted(SessionSet<TEnumSession, TEnumPlater> session)
    {
        _logger.LogDebug("Session Started");
    }

    public void SessionEnded(SessionSet<TEnumSession, TEnumPlater> session)
    {
        _logger.LogDebug("Session Ended");
    }

    public void PlayerJoined(SessionDataBag<TEnumSession> session, SessionDataBag<TEnumPlater> player, int totalPlayers)
    {
        _logger.LogDebug("{Get} Joined!", player.Get<string>(PlayerDefaultTypes.PlayerName));
    }

    public void PlayerLeft(SessionDataBag<TEnumSession> session, SessionDataBag<TEnumPlater> player)
    {
        _logger.LogDebug("{Get} Leaved!", player.Get<string>(PlayerDefaultTypes.PlayerName));
    }
}