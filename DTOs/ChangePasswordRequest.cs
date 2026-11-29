using System.ComponentModel.DataAnnotations;

namespace ArquiteturaBaseApi.DTOs;

public record ChangePasswordRequest(
    [property: Required(ErrorMessage = "A senha atual é obrigatória.")]
    string CurrentPassword,

    [property: Required(ErrorMessage = "A nova senha é obrigatória.")]
    [property: MinLength(6, ErrorMessage = "A nova senha deve ter no mínimo 6 caracteres.")]
    string NewPassword
);
