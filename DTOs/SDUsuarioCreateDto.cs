namespace TestSICOSS.DTOs
{
    public class SDUsuarioCreateDto
    {
        public int IntIdUsuario { get; set; }

        [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "El campo número es obligatorio")]
        public int IntNumero { get; set; }

        public int IntResultado { get; set; }




    }
}
