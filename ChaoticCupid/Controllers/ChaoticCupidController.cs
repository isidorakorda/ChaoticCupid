using ChaoticCupid.DTOs;
using ChaoticCupid.Services.IServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ChaoticCupid.Controllers
{
    [Route("api")]
    [ApiController]
    public class ChaoticCupidController : ControllerBase
    {
        private readonly IPersonService _personService;

        public ChaoticCupidController(IPersonService personService)
        {
            _personService = personService;
        }

        [HttpPost("init_person")]
        public IActionResult InitSinglePerson([FromBody] CreatePersonRequestDTO dto)
        {
            bool result = _personService.InitSinglePerson(dto);
            if (result)
            {
                return Ok();
            }
            return BadRequest();
        }

        [HttpPut("confirm")]
        public IActionResult ReadLetter([FromBody] ReadLetterRequestDTO dto)
        {
            bool result = _personService.ReadLetter(dto);
            if (result)
            {
                return Ok();
            }
            return NotFound();
        }

        [HttpPut("block")]
        public IActionResult BlockPerson([FromBody] BlockPersonRequestDTO dto)
        {
            bool result = _personService.BlockPerson(dto);
            if (result)
            {
                return Ok();
            }
            return NotFound();
        }
    }
}
