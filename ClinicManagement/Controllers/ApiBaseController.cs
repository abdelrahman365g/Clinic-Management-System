using FluentValidation.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace ClinicManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ProducesResponseType(StatusCodes.Status500InternalServerError,  Type = typeof(ProblemDetails))]
    public class ApiBaseController : ControllerBase
    {
        [NonAction]
        protected ModelStateDictionary ToModelState(ValidationResult validationResult)
        {
            var modelState = new ModelStateDictionary();

            foreach (var error in validationResult.Errors)
            {
                modelState.AddModelError(error.PropertyName, error.ErrorMessage);
            }
            
            return modelState;
        }
    }
}
