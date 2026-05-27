using MediatR;

namespace Score.Commands;

public record RecordGoalCommand(
    Guid MetchId,
    Guid TeamId,
    Guid PlayerId,
    int minute
): IRequest<bool>;

public record EndMatchCommand(Guid MatchId) : IRequest<bool>;