using ClinicSystem.DTOs.Clinic;
using ClinicSystem.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Clinic_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClinicsController(IClinicService clinicService) : ControllerBase
    {
        // BaseUrl/api/clinics
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<ClinicDto>>> GetAll(CancellationToken ct = default)
        {
            var result = await clinicService.GetAllAsync(ct);
            return Ok(result);
        }

        // GET :: BaseUrl/api/clinics/5
        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ClinicDto>> GetById(int id, CancellationToken ct = default)
        {
            var result = await clinicService.GetByIdAsync(id, ct);
            if (result is null) return NotFound();
            return Ok(result);
        }

        // POST :: BaseUrl/api/Clinics
        [HttpPost]
        public async Task<ActionResult<ClinicDto>> Create(CreateClinicDto dto, CancellationToken ct = default)
        {
            var result = await clinicService.CreateAsync(dto, ct);
            return CreatedAtAction("GetById", new { id = result.Id }, result); // 201
        }

        // PUT :: BaseUrl/api/Clinics/{id}
        [HttpPut]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Update(int id, UpdateClinicDto dto, CancellationToken ct = default)
        {
            var result = await clinicService.UpdateAsync(id, dto, ct);
            return result ? NoContent() : NotFound();
        }

        // Delete :: BaseUrl/api/Clinics/{id}
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var result = await clinicService.DeleteAsync(id, ct);
            return result ? NoContent() : NotFound();
        }

        [HttpPatch("{id:int}")] // Partial Update
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id, UpdateClinicStatusDto dto, CancellationToken ct = default)
        {
            var result = await clinicService.ChangeStatusAsync(id, dto, ct);
            return result ? NoContent() : NotFound();
        }
    }
}
