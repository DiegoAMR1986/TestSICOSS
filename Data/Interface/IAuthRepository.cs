using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TestSICOSS.DTOs;
using TestSICOSS.Models;

namespace TestSICOSS.Data.Interface
{
    public interface IAuthRepository
    {
        Task<Usuario> Register(Usuario usuario);
Task<Usuario> Login(UsuarioLoginDto usuario);
Task<bool> UserExists(string correo);
    }
}