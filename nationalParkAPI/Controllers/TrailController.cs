using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using nationalParkAPI.Models;
using nationalParkAPI.Models.DTOs;
using TrailAPI.Repository.IRepository;

namespace nationalParkAPI.Controllers
{
    [Route("api/trail")]
    [ApiController]
    [Authorize]
    public class TrailController : ControllerBase
    {
        private readonly ITrailRepository _trailRepository;
        private readonly IMapper _mapper;
        public TrailController(ITrailRepository trailRepository, IMapper mapper)
        {
            _trailRepository = trailRepository;
            _mapper = mapper;
        }
        [HttpGet]
        public IActionResult GetTrails()
        {
     
            return Ok(_trailRepository.GetTrails().Select(_mapper.Map<Trail, TrailDto>)); //200
        }
        [HttpGet("{trailId:int}",Name= "GetTrail")]
        public IActionResult GetTrail(int trailId)
        {
            var trail = _trailRepository.GetTrail(trailId);
            if(trail==null) return NotFound(); //404
            var trailDto = _mapper.Map<TrailDto>(trail);
            return Ok(trailDto);
        }
        [HttpPost]
        public IActionResult CreateTrail([FromBody]TrailDto trailDto)
        {
            if (trailDto == null) return BadRequest(); //400
            if (_trailRepository.TrailExists(trailDto.Name))
            {
                ModelState.AddModelError("", "Trail already exists in DB");
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            if (!ModelState.IsValid) return BadRequest(); //400
            var trail = _mapper.Map<TrailDto, Trail>(trailDto);
            if (!_trailRepository.CreateTrail(trail))
            {
                ModelState.AddModelError("", $"Something went wrong while creating trail: {trail.Name}");
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            return CreatedAtRoute("GetTrail", new { trailId = trail.Id }, trail); //201
        }
        [HttpPut]
        public IActionResult UpdateTrail([FromBody]TrailDto trailDto)
        {
            if(trailDto == null) return BadRequest(); //400
            if (!ModelState.IsValid) return BadRequest(); //400
            var trail = _mapper.Map<Trail>(trailDto);
            if(!_trailRepository.UpdateTrail(trail))
            {
                ModelState.AddModelError("", $"Something went wrong while updating trail: {trail.Name}");
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            return NoContent(); //204   
        }
        [HttpDelete("{trailId:int}")]
        public IActionResult DeleteTrail(int trailId)
        {
            if(!_trailRepository.TrailExists(trailId)) return BadRequest();
            var trail = _trailRepository.GetTrail(trailId);
            if (trail == null) return NotFound();
            if(!_trailRepository.DeleteTrail(trail))
            {
                ModelState.AddModelError("", $"Something went wrong while deleting trail: {trail.Name}");
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            return Ok();

        }
    }
}
