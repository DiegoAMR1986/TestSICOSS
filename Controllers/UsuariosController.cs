using Microsoft.AspNetCore.Mvc;
using TestSICOSS.Models;
using Microsoft.EntityFrameworkCore;
using TestSICOSS.DTOs;
using AutoMapper;
using TestSICOSS.Data.Interface;
using TestSICOSS.Tools;
namespace TestSICOSS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuariosController : ControllerBase
    {
          private readonly IAuthRepository _repository;

        private readonly IMapper _mapper;

        public UsuariosController(IAuthRepository repository,IMapper mapper)
        {
            _mapper = mapper;
            _repository = repository;
        }

        /*  [HttpGet]
         public async Task<ActionResult<List<Usuario>>> Get()
         {
            return (await _context.Usuarios.ToListAsync()).OrderByDescending(u => u.IntIdUsuario).ToList();
         } */


        [HttpGet]
        public ActionResult<IEnumerable<string>> GetProductos()
        {
            return Ok(new[] { "Teclado", "Mouse", "Monitor" });
        }


        [HttpPost("registro")]
 public async Task<IActionResult> Create(UsuarioCreateDto usuarioDto)
 {
     usuarioDto.StrContrasenia = Utils.EncriptarClave(usuarioDto.StrContrasenia);

     if (await _repository.UserExists(usuarioDto.StrUsuario))
         return BadRequest("El usuario ya está en uso");

     var usuarioNuevo = _mapper.Map<Usuario>(usuarioDto);

     var usuarioCreado = await _repository.Register(usuarioNuevo);

     var usuarioReturn = _mapper.Map<Usuario>(usuarioCreado);


     return Ok(usuarioReturn);
 }



        [HttpPost("login")]
        public async Task<IActionResult> Login(UsuarioLoginDto usuarioDto)
        {

            usuarioDto.StrContrasenia = Utils.EncriptarClave(usuarioDto.StrContrasenia);
            var usuarioFromRepo = await _repository.Login(usuarioDto);

            if (usuarioFromRepo == null)
                return Unauthorized("Correo o contraseña incorrectos");

            

            var usuarioReturn = _mapper.Map<UsuarioSesionDto>(usuarioFromRepo);

            //return Ok(new { Usuario = usuarioReturn });
            return StatusCode(StatusCodes.Status200OK, usuarioReturn);
        }



    }
}