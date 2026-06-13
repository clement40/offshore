namespace Offshore.Api.DTOs;

public record UserResponse(
    int Id,
    string Email,
    string ClerkId
);

public record SyncUserRequest(string Email);
