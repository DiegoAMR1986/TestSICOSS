using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using TestSICOSS.Tools;

namespace TestSICOSS.DTOs
{
    public class UsuarioCreateDto
    {
        [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "El campo usuario es obligatorio")]
        public string StrUsuario { get; set; } = null!;


        [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "El campo contraseña es obligatorio")]

        public string StrContrasenia { get; set; } = null!;

         [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Debes confirmar tu contraseña.")]
         [System.ComponentModel.DataAnnotations.Compare(nameof(StrContrasenia), ErrorMessage = "Las contraseñas no coinciden.")]
    public string ConfirmStrContrasenia { get; set; } = string.Empty;

       
    }
    
}