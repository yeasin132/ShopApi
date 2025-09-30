using System.ComponentModel.DataAnnotations;

namespace ShopApi.DTOs; // CORRECTED NAMESPACE

public record RegisterDto([Required] string Email, [Required] string Password);

public record LoginDto([Required] string Email, [Required] string Password);

public record AuthResponseDto(string Token);