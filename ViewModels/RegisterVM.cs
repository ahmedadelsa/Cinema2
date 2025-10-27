namespace Cinema.ViewModels
{
    public class RegisterVM
    {
        [Required]
        public string Name { get; set; } =string.Empty;
        [Required,EmailAddress]
        public string Email { get; set; } =string.Empty;
        [Required,DataType(DataType.Password)]
        public string Password { get; set; } =string.Empty;
        [Required, DataType(DataType.Password), Compare(nameof(Password))]
        public string ConfirmedPassword { get; set; } =string.Empty;
        [Required(ErrorMessage = "You must accept the terms.")]
        [Range(typeof(bool), "true", "true", ErrorMessage = "You must accept the terms.")]
        public bool AcceptTerms { get; set; } = false;


    }
}
