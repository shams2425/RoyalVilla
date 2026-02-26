using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoyalVilla_API.Data;
using RoyalVilla_API.Models;
using RoyalVilla_API.Models.DTOs;

namespace RoyalVilla_API.Controllers;

[Route("api/villa")]
[ApiController]
public class VillaController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    private readonly IMapper _mapper;
    public VillaController(ApplicationDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;

    }


    #region GET
    [HttpGet]

    public async Task<ActionResult<List<VillaDto>>> Get()
    {
        try
        {
            List<Villa> villaList = await _db.Villa.ToListAsync();
            if (villaList == null)
            {
                return BadRequest("villa is null");
            }
            List<VillaDto> dto = _mapper.Map<List<VillaDto>>(villaList);
            return StatusCode(StatusCodes.Status200OK, dto);
        }
        catch (Exception ex)
        {

            return BadRequest($"Error Message : {ex.Message}");
        }

    }

    [HttpGet("{id}")]
    public async Task<ActionResult<VillaDto>> GetById(int id)
    {
        try
        {
            if (id <= 0)
            {
                return BadRequest($"villa id : {id} is less than or equal to 0");
            }
            Villa villaById = await _db.Villa.FirstOrDefaultAsync(v => v.Id == id);
            return StatusCode(StatusCodes.Status200OK, _mapper.Map<VillaDto>(villaById));
        }
        catch (Exception ex)
        {

            return BadRequest($"Error Message : {ex.Message}");
        }

    }

    #endregion

    #region POST

    [HttpPost]
    public async Task<ActionResult<VillaDto>> CreateVilla(CreateVillaDTO createDto)
    {
        try
        {
            if (createDto == null)
            {
                return BadRequest("villa is null");
            }

            bool isExist = _db.Villa.Any(v => v.Name.ToUpper() == createDto.Name.ToUpper());
            if (isExist == true)
            {
                return BadRequest($"villa with name : {createDto.Name} is already exist");
            }

            Villa villa = _mapper.Map<Villa>(createDto);
            villa.CreatedDate = DateTime.Now;

            await _db.Villa.AddAsync(villa);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = villa.Id }, _mapper.Map<VillaDto>(villa));
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }

    }



    #endregion

    #region PUT

    [HttpPut("{id}")]
    public async Task<ActionResult<Villa>> UpdateVilla(int id, UpdateVillaDTO update)
    {
        try
        {
            if (id != update.Id)
            {
                return BadRequest($"id {update.Id} is not match");
            }
            Villa existingVilla = await _db.Villa.FirstOrDefaultAsync(x => x.Id == id);
            if (existingVilla == null)
            {
                return NotFound($"villa with id {id} was not found");
            }

            bool isExist = _db.Villa.Any(v => v.Name.ToUpper() == update.Name.ToUpper() && v.Id != id);
            if (isExist == true)
            {
                return BadRequest($"villa with name : {update.Name} is already exist");
            }

            _mapper.Map(update, existingVilla);
            existingVilla.Updateddate = DateTime.Now;
            await _db.SaveChangesAsync();
            return NoContent();
        }
        catch (Exception ex)
        {

            return BadRequest(ex.Message);
        }
    }



    #endregion

    #region DELETE

    [HttpDelete("{id}")]

    public async Task<IActionResult> DeleteVilla(int id)
    {
        try
        {
            if (id <= 0)
            {
                return BadRequest($"Invalid id {id}");
            }
            Villa existingVilla = await _db.Villa.FirstOrDefaultAsync(x => x.Id == id);
            if (existingVilla == null)
            {
                return NotFound($"villa id is :{id} is not found");
            }
            _db.Remove(existingVilla);
            await _db.SaveChangesAsync();
            return NoContent();
        }
        catch (Exception ex)
        {

            return BadRequest(ex.Message);
        }
    }
}
#endregion