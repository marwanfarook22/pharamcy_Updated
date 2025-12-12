using PharmacyInventory.API.DTOs;

namespace PharmacyInventory.API.Services;

public interface IAuthService
{
    Task<AuthResponseDto?> RegisterAsync(RegisterDto registerDto);
    Task<AuthResponseDto?> LoginAsync(LoginDto loginDto);
    Task<ForgotPasswordResponseDto> VerifyEmailAndPhoneAsync(ForgotPasswordDto forgotPasswordDto);
    Task<ResetPasswordResponseDto> ResetPasswordAsync(ResetPasswordDto resetPasswordDto);
    string GenerateJwtToken(int userId, string email, string role);
}

