using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TestSICOSS.Data.Interface;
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

public void Delete<T>(T entity) where T : class
{
    _context.Remove(entity);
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
    }

}