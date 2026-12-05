namespace TestSICOSS.DTOs
{
    public class UsuarioLoginDto
    {



        [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "El campo usuario es obligatorio")]
        public string StrUsuario { get; set; } = null!;


        [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "El campo contraseña es obligatorio")]

        public string StrContrasenia { get; set; } = null!;
    }
}
