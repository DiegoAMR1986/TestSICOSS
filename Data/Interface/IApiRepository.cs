using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TestSICOSS.Models;

namespace TestSICOSS.Data.Interface
{
    public interface IApiRepository
    {
           void Add<T>(T entity) where T : class;
           void Update<T>(T entity) where T : class;    
           void Delete<T>(T entity) where T : class;

           Task<SuperDigitoUsuario> UpdateSDUsuario(SuperDigitoUsuario sdUsuario);

            Task<SuperDigitoUsuario> UpdateBitSDUsuario(int intIdSDUsuario);

            Task<SuperDigitoUsuario> UpdateAllBitSDUsuario(int intIdUsuario);
            Task<bool> SaveAll();

           Task<IEnumerable<SuperDigitoUsuario>> GetSuperDigitoAsync();

            Task<bool> SDUsuarioExists(SuperDigitoUsuario sdUsuario);

            Task<SuperDigitoUsuario> GetSDUsuario(SuperDigitoUsuario sdUsuario);

            Task<List<SuperDigitoUsuario>> GetSDUsuariosAsync(int intIdUsuario);

    }
}