using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TestSICOSS.Data.Interface;
using TestSICOSS.DTOs;
using TestSICOSS.Models;

namespace TestSICOSS.Data
{
    public class ApiRepository : IApiRepository
    {
        private readonly BddpruebaSicossContext _context;

public ApiRepository(BddpruebaSicossContext context)
{
    _context = context;
}

public void Add<T>(T entity) where T : class
{
    _context.Add(entity);
}


        public void Update<T>(T entity) where T : class
        {
            _context.Add(entity);
        }

        public void Delete<T>(T entity) where T : class
{
    _context.Remove(entity);

}


        public async Task<SuperDigitoUsuario> UpdateSDUsuario(SuperDigitoUsuario sdUsuario)
        {
            _context.Update(sdUsuario);
            _context.Entry(sdUsuario.IntIdUsuarioNavigation).State = EntityState.Unchanged;
            await _context.SaveChangesAsync();
            return sdUsuario;

        }
        public async Task<bool> SaveAll()
{
    return await _context.SaveChangesAsync() > 0;
}

    public async Task<IEnumerable<SuperDigitoUsuario>> GetSuperDigitoAsync()
    {
            var usuarios = await _context.SuperDigitoUsuarios.ToListAsync();
            return usuarios;
    }


        public async Task<bool> SDUsuarioExists(SuperDigitoUsuario sdUsuario)
        {
            if (await _context.SuperDigitoUsuarios.AnyAsync(u => u.IntIdUsuario == sdUsuario.IntIdUsuario && u.IntNumero == sdUsuario.IntNumero))
            {
                return true;
            }
            return false;
        }


        public async Task<SuperDigitoUsuario> UpdateBitSDUsuario(int intIdSDUsuario)
        {
            var sdusuario = await _context.SuperDigitoUsuarios.FirstOrDefaultAsync(u => u.IntIdSuperDigito == intIdSDUsuario);
            if (sdusuario != null)
            {
                sdusuario.BitBaja = true;
                _context.Update(sdusuario);
                await _context.SaveChangesAsync();
            }
            return sdusuario!;
        }

        public async Task<SuperDigitoUsuario> UpdateAllBitSDUsuario(int intIdUsuario)
        {
            var sdusuarios = await _context.SuperDigitoUsuarios.Where(u => u.IntIdUsuario == intIdUsuario).ToListAsync();
            foreach (var sdusuario in sdusuarios)
            {
                sdusuario.BitBaja = true;
                _context.Update(sdusuario);
                await _context.SaveChangesAsync();
            }
            return sdusuarios.FirstOrDefault()!;
        }

        public async Task<SuperDigitoUsuario> GetSDUsuario(SuperDigitoUsuario sdUsuario)
        {   
            Usuario usuarioNav = new Usuario();
            var sdusuario = await _context.SuperDigitoUsuarios.FirstOrDefaultAsync(u => u.IntIdUsuario == sdUsuario.IntIdUsuario && u.IntNumero == sdUsuario.IntNumero);
            usuarioNav.IntIdUsuario = sdusuario.IntIdUsuario;
            sdUsuario.IntIdUsuarioNavigation = usuarioNav;
            return sdusuario;
        }


        public async Task<List<SuperDigitoUsuario>> GetSDUsuariosAsync(int intIdUsuario)
        {
            var sdusuario = (await _context.SuperDigitoUsuarios.Where(u => u.IntIdUsuario == intIdUsuario && u.BitBaja == false).ToListAsync()).ToList();
            return sdusuario;
        }



    }

}