using System.ComponentModel.DataAnnotations;

namespace Bibliotec_MVC.ViewModels
{
    public class LoginViewModels
    {
        [Required(ErrorMessage = "[Error] Informe o e-mail.")]
        [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "[Error] Informe a senha.")]
        [MinLength(8, ErrorMessage = "[Error] Sua senha deve conter pelo menos 8 caracteres")]
        public string Senha { get; set; } = string.Empty;
        
        
    }
}