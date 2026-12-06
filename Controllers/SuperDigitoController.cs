using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TestSICOSS.DTOs;
using TestSICOSS.Models;
using TestSICOSS.Data.Interface;
using AutoMapper;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;


namespace TestSICOSS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SuperDigitoController : ControllerBase
    {

        private readonly IApiRepository _repository;

        private readonly IMapper _mapper;

        public SuperDigitoController(IApiRepository repository, IMapper mapper)
        {
            _mapper = mapper;
            _repository = repository;
        }



        [HttpGet("{id:int}")]
        public async Task<ActionResult<List<SuperDigitoUsuario>>> GetSDUsuarios(int id)
        {
            var listsdusuario = await _repository.GetSDUsuariosAsync(id);
            return Ok(listsdusuario);
        }

        [HttpPut("deletesd/{id:int}")]

        public async Task<IActionResult> Put(int id)
        {
            var sdusuarioUpdate = await _repository.UpdateBitSDUsuario(id);
            return Ok("Super Dígito eliminado exitosamente.");
        }


        [HttpPost("deleteallsd/{idusuario:int}")]

        public async Task<IActionResult> DeleteAll(int idusuario)
        {
            var sdusuarioUpdate = await _repository.UpdateAllBitSDUsuario(idusuario);
            return Ok("Historial eliminado exitosamente.");
        }





        [HttpPost("calcularsd")]
        public async Task<IActionResult> CalculaSD(SDUsuarioCreateDto sdusuarioDto)
        {
            var sdusuarioNuevo = _mapper.Map<SuperDigitoUsuario>(sdusuarioDto);
            var sdusuarioReturn = _mapper.Map<SuperDigitoUsuario>(sdusuarioDto);
            if (await _repository.SDUsuarioExists(sdusuarioNuevo))
            {
                var sdusuarioExistente = await _repository.GetSDUsuario(sdusuarioNuevo);
                sdusuarioExistente.DatFecha = sdusuarioNuevo.DatFecha;
                 _repository.UpdateSDUsuario(sdusuarioExistente);
            }
            else
            {
                _repository.Add(sdusuarioNuevo);
               
            }



            if (!await _repository.SaveAll())
            {
                return NoContent();
            }
            return Ok(sdusuarioReturn);


        }


    }
}
