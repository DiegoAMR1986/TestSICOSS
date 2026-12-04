using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;

namespace TestSICOSS.Mappers
{
    public class AutoMapperProfiles :Profile
    {
        public AutoMapperProfiles()
        {
            //create usuario
            CreateMap<DTOs.UsuarioCreateDto, Models.Usuario>();
        }
        
    }
}