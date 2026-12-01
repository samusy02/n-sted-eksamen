using System.ComponentModel.DataAnnotations;

namespace Nsted.Models
{
    /// Modell for å registrere en ny bruker.
    public class UserRegistrationModel
    {
        /// Brukerens e-postadresse. Brukes som en unik identifikator for brukeren.
        [Required(ErrorMessage = "E-post må fylles ut")]
        [EmailAddress(ErrorMessage = "Ugyldig e-postadresse")]
        public string Email { get; set; } = string.Empty;

        /// Brukerens passord. Dette passordet skal hashes før det lagres i databasen.
        [Required(ErrorMessage = "Passord må fylles ut")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Passordet må ha minst 8 tegn")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        /// Et felt for å bekrefte passordet. Dette må samsvare med 'Password' feltet.
        /// Anvender 'Compare' attributtet for å validere at dette feltet er likt med 'Password' feltet.
        [Compare("Password", ErrorMessage = "Passordene er ikke like.")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
