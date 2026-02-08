using System.ComponentModel.DataAnnotations;

namespace WebMVC_ClientApi.Models
{
    public class InscriptionDto
    {
        //[Required(ErrorMessage = "Le nom d'utilisateur est obligatoire.")]
        //[StringLength(50, ErrorMessage = "Le nom d'utilisateur ne doit pas dépasser 50 caractères.")]
        public string Username { get; set; }
        //[Required(ErrorMessage = "Le mot de passe est obligatoire.")]
        //[StringLength(100, MinimumLength = 12, ErrorMessage = "Le mot de passe doit contenir au moins 12 caractères.")]
        public string Password { get; set; }
        public string Role { get; set; } = "client"; // valeur par défaut
    }
}
