using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using PharmacyInventory.API.Data;
using PharmacyInventory.API.DTOs;
using PharmacyInventory.API.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BCrypt.Net;

namespace PharmacyInventory.API.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthService(AppDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    public async Task<AuthResponseDto?> RegisterAsync(RegisterDto registerDto)
    {
        // Check if user already exists
        if (await _context.Users.AnyAsync(u => u.Email == registerDto.Email))
        {
            return null; // User already exists
        }

        // Hash password
        var passwordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password);

        // Create user
        var user = new User
        {
            FullName = registerDto.FullName,
            Email = registerDto.Email,
            PasswordHash = passwordHash,
            Phone = registerDto.Phone,
            Role = registerDto.Role ?? "Customer",
            CreatedAt = DateTime.UtcNow
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        // Generate token
        var token = GenerateJwtToken(user.Id, user.Email, user.Role);

        return new AuthResponseDto
        {
            Token = token,
            Email = user.Email,
            FullName = user.FullName,
            Role = user.Role,
            UserId = user.Id
        };
    }

    public async Task<AuthResponseDto?> LoginAsync(LoginDto loginDto)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == loginDto.Email);

        if (user == null || !BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash))
        {
            return null; // Invalid credentials
        }

        // Generate token
        var token = GenerateJwtToken(user.Id, user.Email, user.Role);

        return new AuthResponseDto
        {
            Token = token,
            Email = user.Email,
            FullName = user.FullName,
            Role = user.Role,
            UserId = user.Id
        };
    }

    public async Task<ForgotPasswordResponseDto> VerifyEmailAndPhoneAsync(ForgotPasswordDto forgotPasswordDto)
    {
        // Check if email is provided
        if (string.IsNullOrWhiteSpace(forgotPasswordDto.Email))
        {
            return new ForgotPasswordResponseDto
            {
                Success = false,
                Message = "الرجاء إدخال البريد الإلكتروني"
            };
        }

        // Check if phone number is provided
        if (string.IsNullOrWhiteSpace(forgotPasswordDto.PhoneNumber))
        {
            return new ForgotPasswordResponseDto
            {
                Success = false,
                Message = "الرجاء إدخال رقم الهاتف"
            };
        }

        // Find user by email
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == forgotPasswordDto.Email.Trim());

        if (user == null)
        {
            return new ForgotPasswordResponseDto
            {
                Success = false,
                Message = "لم يتم العثور على مستخدم بهذا البريد الإلكتروني"
            };
        }

        // Check if phone number is null in database
        if (string.IsNullOrWhiteSpace(user.Phone))
        {
            return new ForgotPasswordResponseDto
            {
                Success = false,
                Message = "الرجاء إدخال رقم الهاتف"
            };
        }

        // Verify that the phone number matches the email
        if (user.Phone.Trim() != forgotPasswordDto.PhoneNumber.Trim())
        {
            return new ForgotPasswordResponseDto
            {
                Success = false,
                Message = "رقم الهاتف لا يطابق البريد الإلكتروني"
            };
        }

        // Email and phone number verified successfully
        return new ForgotPasswordResponseDto
        {
            Success = true,
            Message = "تم التحقق بنجاح",
            Email = user.Email
        };
    }

    public async Task<ResetPasswordResponseDto> ResetPasswordAsync(ResetPasswordDto resetPasswordDto)
    {
        // Check if email is provided
        if (string.IsNullOrWhiteSpace(resetPasswordDto.Email))
        {
            return new ResetPasswordResponseDto
            {
                Success = false,
                Message = "الرجاء إدخال البريد الإلكتروني"
            };
        }

        // Check if phone number is provided
        if (string.IsNullOrWhiteSpace(resetPasswordDto.PhoneNumber))
        {
            return new ResetPasswordResponseDto
            {
                Success = false,
                Message = "الرجاء إدخال رقم الهاتف"
            };
        }

        // Check if new password is provided
        if (string.IsNullOrWhiteSpace(resetPasswordDto.NewPassword))
        {
            return new ResetPasswordResponseDto
            {
                Success = false,
                Message = "الرجاء إدخال كلمة المرور الجديدة"
            };
        }

        // Validate password length
        if (resetPasswordDto.NewPassword.Length < 6)
        {
            return new ResetPasswordResponseDto
            {
                Success = false,
                Message = "كلمة المرور يجب أن تكون 6 أحرف على الأقل"
            };
        }

        // Find user by email
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == resetPasswordDto.Email.Trim());

        if (user == null)
        {
            return new ResetPasswordResponseDto
            {
                Success = false,
                Message = "لم يتم العثور على مستخدم بهذا البريد الإلكتروني"
            };
        }

        // Verify that the phone number matches the email
        if (string.IsNullOrWhiteSpace(user.Phone) || user.Phone.Trim() != resetPasswordDto.PhoneNumber.Trim())
        {
            return new ResetPasswordResponseDto
            {
                Success = false,
                Message = "رقم الهاتف لا يطابق البريد الإلكتروني"
            };
        }

        // Hash new password
        var passwordHash = BCrypt.Net.BCrypt.HashPassword(resetPasswordDto.NewPassword);

        // Update password
        user.PasswordHash = passwordHash;
        await _context.SaveChangesAsync();

        return new ResetPasswordResponseDto
        {
            Success = true,
            Message = "تم تغيير كلمة المرور بنجاح"
        };
    }

    public string GenerateJwtToken(int userId, string email, string role)
    {
        var jwtSettings = _configuration.GetSection("JwtSettings");
        var secretKey = jwtSettings["SecretKey"] ?? "YourSuperSecretKeyForPharmacyInventorySystem2024!";
        var issuer = jwtSettings["Issuer"] ?? "PharmacyInventoryAPI";
        var audience = jwtSettings["Audience"] ?? "PharmacyInventoryClient";
        var expirationMinutes = int.Parse(jwtSettings["ExpirationInMinutes"] ?? "60");

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
            new Claim(ClaimTypes.Email, email),
            new Claim(ClaimTypes.Role, role),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expirationMinutes),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

