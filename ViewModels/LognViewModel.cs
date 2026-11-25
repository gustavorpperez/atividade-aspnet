using System.ComponentModel.DataAnnotations;

namespace Bibliotec_MVC.ViewModels;

public class LognViewModel
{
    [Required(ErrorMessage = "Informe o e-mail.")]
    [EmailAddress(ErrorMessage = "informe um e-mail válido.")]

    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "informe a senha.")]

    public string Senha { get; set; } = string.Empty;
}