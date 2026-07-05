using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using nationalParkAPI.Models;
using nationalParkAPI.Models.DTOs;
using nationalParkAPI.Repository.IRepository;

namespace nationalParkAPI.Controllers
{
    [Route("api/NationalPark")]
    [ApiController]
    [Authorize]
    public class NationalParkController : ControllerBase
    {
        private readonly INationalParkRepository _nationalParkRepository;
        private readonly IMapper _mapper;
        public NationalParkController(INationalParkRepository nationalParkRepository,IMapper mapper)
        {
            _nationalParkRepository = nationalParkRepository;
            _mapper = mapper;
        }
        [HttpGet]
        public IActionResult GetNationParks()
        {
            var nationalParkDto = _nationalParkRepository.GetNationalParks().Select(_mapper.Map<NationalPark, NationalPrakDto>);
             return Ok(nationalParkDto); //200
        }
        [HttpGet("{nationalParkId:int}",Name= "GetNationalPark")]
        public IActionResult GetNationalPark(int nationalParkId)
        {
            var nationalPark = _nationalParkRepository.GetNationalPark(nationalParkId);
            if(nationalPark==null ) return NotFound();  //404
            var nationalParkDto = _mapper.Map<NationalPrakDto>(nationalPark);
            return Ok(nationalParkDto);

        }
        [HttpPost]
        public IActionResult CreateNationalPark([FromBody]NationalPrakDto nationalPrakDto)
        {
            if (nationalPrakDto == null) return BadRequest();//400
            if(_nationalParkRepository.NationalParkExists(nationalPrakDto.Name))
            {
                ModelState.AddModelError("", "National Park in DB......");
                return StatusCode(StatusCodes.Status500InternalServerError);

            }
            if (!ModelState.IsValid) return BadRequest();//400
            var nationalPark = _mapper.Map<NationalPrakDto, NationalPark>(nationalPrakDto);
            if(!_nationalParkRepository.CreateNationalPark(nationalPark))
            {
                ModelState.AddModelError("", $"Something went wrong while create NP:" + nationalPark.Name);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            //return Ok();
            return CreatedAtRoute("GetNationalPark", new { nationalParkId = nationalPark.Id }, nationalPark); //201
        }
        [HttpPut]
        public IActionResult UpdateNationalPark([FromBody]NationalPrakDto nationalPrakDto)
        {
            if (nationalPrakDto == null) return BadRequest();
            if (!ModelState.IsValid) return BadRequest();
            var nationalPark = _mapper.Map<NationalPark>(nationalPrakDto);
            if(!_nationalParkRepository.UpdateNationalPark(nationalPark))
            {
                ModelState.AddModelError("", $"Something went wrong while Update Up" +
                    $"date NP:" + nationalPark.Name);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            return NoContent();  //204 success
        }
        [HttpDelete("{nationalParkId:int}")]
        public IActionResult DeleteNationalPark(int nationalParkId)
        {
            if (!_nationalParkRepository.NationalParkExists(nationalParkId))
                return NotFound();
            var nationalPark = _nationalParkRepository.GetNationalPark(nationalParkId);
            if (nationalPark == null) return NotFound();
            if(!_nationalParkRepository.DeleteNationalPark(nationalPark))
            {
                ModelState.AddModelError("", $"Something went wrong while Delete NP:" + nationalPark.Name);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            return Ok();
         }
    }
}
