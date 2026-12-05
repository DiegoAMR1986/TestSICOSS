using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TestSICOSS.Data.Interface;
using TestSICOSS.DTOs;
using TestSICOSS.Models;
using TestSICOSS.Tools;

namespace TestSICOSS.Data
{
    public class AuthRepository : IAuthRepository
    {
                private readonly BddpruebaSicossContext _context;

        public AuthRepository(BddpruebaSicossContext context)
        {
            _context = context;
        }

        public async Task<Usuario> Register(Usuario usuario)
        {
          

            await _context.Usuarios.AddAsync(usuario);
            await _context.SaveChangesAsync();

            return usuario;
        }

        public async Task<Usuario> Login(UsuarioLoginDto usuarioLogin)
        {
             var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.StrUsuario == usuarioLogin.StrUsuario && u.StrContrasenia == usuarioLogin.StrContrasenia);
             if(usuario == null)
             {
                 return null!;
             }
            return usuario;
        }


        public async Task<bool> UserExists(string usuario)
        {
           if(await _context.Usuarios.AnyAsync(u => u.StrUsuario == usuario))
           {
                return true;
           }    
           return false;
        }
        
    }
}