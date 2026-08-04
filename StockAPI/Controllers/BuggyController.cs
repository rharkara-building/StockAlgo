using Core.Entities;
using Microsoft.AspNetCore.Mvc;
using StockAPI.DTO;

namespace StockAPI.Controllers
{
    public class BuggyController : BaseApiController
    {
        [HttpGet("unauthorized")]
        public IActionResult GetUnAuthorized()
        {
            return Unauthorized();
        }
        [HttpGet("badrequest")]
        public IActionResult GetBadRequest()
        {
            return BadRequest();
        }
        [HttpGet("notfound")]
        public IActionResult GetNotFound()
        {
            return NotFound();
        }
        [HttpGet("internalerror")]
        public IActionResult GetInternalError()
        {
            throw new Exception("Test Exception");
        }
        [HttpPost("validationerror")]
        public IActionResult GetInternalError(CreateProductDto product)
        {
            return Ok();
        }
    }
}
