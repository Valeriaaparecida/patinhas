using System;
using System.Linq;
using System.Threading.Tasks;
using Api_dog.Data;
using Api_dog.DTO;
using Api_dog.Service;
using API_DOG.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Api_dog.Controllers
{

    [Route("[controller]")]
    [ApiController]
    public class DogController : ControllerBase

    {

        private readonly CaninoContext _context;
        private readonly DogService _dogService;
        public DogController(CaninoContext context, DogService dogService)
        {
            _context = context;
            _dogService = dogService;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] DogCreateDTO dogDto)
        {

            try
            {


        if (string.IsNullOrWhiteSpace(dogDto.Nome))
            return BadRequest("O nome é obrigatório.");

        if (string.IsNullOrWhiteSpace(dogDto.Raca))
            return BadRequest("É necessário informar a raça.");


                var dog = new Dog
                {
                    Nome = dogDto.Nome,
                    Raca = dogDto.Raca,
                    ImagemUrl = await _dogService.ObterImagemAsync(dogDto.Raca)
                };



                if (string.IsNullOrEmpty(dog.ImagemUrl))
                {
                    dog.ImagemUrl = "Raça sem imagem";
                }


                _context.Add(dog);
                await _context.SaveChangesAsync();

                var response = new DogResponseDTO
                {
                    Id = dog.Id,
                    Nome = dog.Nome,
                    Raca = dog.Raca,
                    ImagemUrl = dog.ImagemUrl
                };

                return Ok(response);
            }
            catch (Exception)
            {
                return StatusCode(405, "Método não permitido");

            }
        }



        [HttpGet("Todos")]
        public IActionResult ObterTodos()
        {
            try
            {
                var dogs = _context.Dogs.ToList();

                if (dogs == null || !dogs.Any())
                    return NoContent();

                return Ok(dogs);

            }
            catch (Exception)
            {
                return StatusCode(500, "Tente mais tarde, falha interna");
            }

        }






        [HttpGet("Raça")]
        public IActionResult ObterPorRaca([FromQuery] string raca)
        {
            // Verificar se foi passada uma raça
            if (string.IsNullOrEmpty(raca))
                return BadRequest("É necessário informar a raça.");

            // Filtra os cães pela raça
            var dogs = _context.Dogs.Where(d => d.Raca.Contains(raca, StringComparison.OrdinalIgnoreCase)).ToList();

            if (!dogs.Any())
                return NotFound("Nenhum cão encontrado com a raça especificada.");

            return Ok(dogs);
        }

        [HttpGet("{id}")]
        public IActionResult ObterPorId(int id)
        {
            var dog = _context.Dogs.Find(id);

            if (dog == null)
                return NotFound();
            return Ok(dog);
        }



        [HttpPatch("{id}")]
        public async Task<IActionResult> AtualizarParcialmente(int id, [FromBody] DogUpdateDTO dogDto)
        {
            var dogBanco = await _context.Dogs.FindAsync(id);
            if (dogBanco == null)
                return NotFound();

            // Atualiza nome, se fornecido
            if (!string.IsNullOrEmpty(dogDto.Nome))
            {
                dogBanco.Nome = dogDto.Nome;
            }

            // Atualiza raça, se fornecida
            if (!string.IsNullOrEmpty(dogDto.Raca) && dogBanco.Raca != dogDto.Raca)
            {
                dogBanco.Raca = dogDto.Raca;
                var novaImagemUrl = await _dogService.ObterImagemAsync(dogDto.Raca);
                if (string.IsNullOrEmpty(novaImagemUrl))
                {
                    dogBanco.ImagemUrl = "Raça sem imagem";
                }
                else
                {
                    dogBanco.ImagemUrl = novaImagemUrl;
                }
            }

            await _context.SaveChangesAsync();
            return Ok(dogBanco);
        }



        [HttpDelete("{id}")]
        public IActionResult Deletar(int id)
        {
            var dogBanco = _context.Dogs.Find(id);

            if (dogBanco == null)
                return NotFound();

            _context.Dogs.Remove(dogBanco);
            _context.SaveChanges();
            return NoContent();

        }
    }
}