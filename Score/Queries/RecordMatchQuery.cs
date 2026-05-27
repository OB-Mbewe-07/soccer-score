using MediatR;

namespace Score.Queries;

public record GetMatchScoreQuery(Guid MatchId) : IRequest<MatchScoreDto>;

public record GetLiveLeaderBoardQuery(): IRequest<List<TeamStandingDto>>;

public record MatchScoreDto(
    string MatchStatus,
    string ScoreLine,
    List<string> ScoreNames
);