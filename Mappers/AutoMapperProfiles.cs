using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using TestSICOSS.DTOs;
using TestSICOSS.Models;

namespace TestSICOSS.Mappers
{
    public class AutoMapperProfiles :Profile
    {
        public AutoMapperProfiles()
        {
            //create usuario
            CreateMap<DTOs.UsuarioCreateDto, Models.Usuario>();

            //Login usuario
            CreateMap<UsuarioLoginDto, Usuario>();

            //Sesion usuario
            CreateMap<Usuario, UsuarioSesionDto>();


            //create super digito usuario
            CreateMap<DTOs.SDUsuarioCreateDto, Models.SuperDigitoUsuario>();
        }

    }
}