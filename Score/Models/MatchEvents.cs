using System.Linq.Expressions;

namespace Score.Model;

public enum EventType
{
    Goal,
    YellowCard,
    RedCard,
    Subsititutions,
    Offside,
    ExtraTime,
    CornerKick,
    VarCheck
}

public class MatchEvent
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public EventType Type { get; set; }
    public Guid TeamId { get; set; }
    public Guid PlayerId { get; set; }
    public int Minute { get; set; }
}

public class Match
{
    public Guid Id { get; set; }
    public Guid HomeTeamId { get; set; }
    public Guid AwayTeamId { get; set; }
    public string HomeTeamName { get; set; } = string.Empty;
    public string AwayTeamName { get; set; } = string.Empty;
    public int HomeScore { get; private set; }
    public int AwayScore { get; private set; }
    public bool IsFinished { get; private set; }
    public List<MatchEvent> Events { get; private set; } = new();

    public void ScoreGoal(Guid teamId, Guid playerId, int minute)
    {
        if(IsFinished) throw new InvalidOperationException("Match is over");

        if(teamId == HomeTeamId)
        {
            ++HomeScore;
        }
        else if (teamId == AwayTeamId) 
        {
            AwayScore++;
        }
        else 
        {
            throw new ArgumentException("Team does not belong to this match.");
        }

        Events.Add(new MatchEvent { 
            Type = EventType.Goal, 
            TeamId = teamId, 
            PlayerId = playerId, 
            Minute = minute 
        });
    }
}