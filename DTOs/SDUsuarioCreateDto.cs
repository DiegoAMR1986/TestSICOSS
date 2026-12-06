namespace TestSICOSS.DTOs
{
    public class SDUsuarioCreateDto
    {
        public int IntIdUsuario { get; set; }

        [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "El campo número es obligatorio")]
        public string IntNumero { get; set;  } = null!;

        public string IntResultado { get; set; } = null!;


        public DateTime DatFecha { get; set; }
        public SDUsuarioCreateDto()
        {
            //IntResultado = "10";
        }




    }
}
