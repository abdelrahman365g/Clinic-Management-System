using ClinicManagement.DTOs.Lookups;
using ClinicManagement.Entities.Enums;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagement.Controllers;

[Route("api/lookups")]
[ApiController]
public class LookupsController : ControllerBase
{
    [HttpGet("doctor-titles")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<EnumOptionDto>> GetDoctorTitles()
    {
        var options = Enum.GetValues<Title>()
            .Select(t => new EnumOptionDto(Convert.ToInt32(t), t.ToString()));

        return Ok(options);
    }
}