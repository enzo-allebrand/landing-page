using System.ComponentModel.DataAnnotations;

namespace EnzoAllebrand.Models;

public sealed class ContactFormInput
{
    [Required(ErrorMessage = "Informe seu nome.")]
    [StringLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres.")]
    [Display(Name = "Nome")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe seu e-mail.")]
    [EmailAddress(ErrorMessage = "Informe um endereço de e-mail válido.")]
    [StringLength(150, ErrorMessage = "O e-mail deve ter no máximo 150 caracteres.")]
    [Display(Name = "E-mail")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Escreva uma mensagem.")]
    [StringLength(2000, MinimumLength = 10, ErrorMessage = "A mensagem deve ter entre 10 e 2000 caracteres.")]
    [Display(Name = "Mensagem")]
    public string Message { get; set; } = string.Empty;

    // Campo honeypot invisível para humanos; bots costumam preencher automaticamente.
    [StringLength(200)]
    public string? Website { get; set; }
}

public sealed record StoredContactMessage(
    Guid Id,
    DateTimeOffset ReceivedAtUtc,
    string Name,
    string Email,
    string Message
);
