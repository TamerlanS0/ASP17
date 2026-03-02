using System.ComponentModel.DataAnnotations;

namespace Project.DTOs;

public record UserRegisterDto(
    [Required] string Name,
    [Required, EmailAddress] string Email,
    [Required, MinLength(6)] string Password
);

public record UserUpdateDto(string Name, string? Address, string? PhoneNumber);

public record PasswordChangeDto([Required] string OldPassword, [Required, MinLength(6)] string NewPassword);