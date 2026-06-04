namespace AppCore.Dtos.Login;

public record RefreshTokenDto(
    string AccessToken,
    string RefreshToken
);