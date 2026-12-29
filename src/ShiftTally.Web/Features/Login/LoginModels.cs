namespace ShiftTally.Web.Features.Login;

public sealed record LineLoginRequest(Guid UserId, string? Pin);

public sealed record LoginRequest(string? LoginName, string? Password);

public sealed record LineLoginScreenResponse(string LineName, IReadOnlyList<LineUserResponse> Users);

public sealed record LineUserResponse(Guid UserId, string Name);

public sealed record SessionResponse(string Name, string Role, string? LineName, bool CanManageFactory);
