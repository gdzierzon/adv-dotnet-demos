using AppendixBWebServices.Models;
using Microsoft.AspNetCore.Mvc;

namespace AppendixBWebServices.Controllers
{
    /// <summary>
    /// ASP.NET Core Controller mirroring the Student Guide's Calculator .asmx Web Service
    /// (Appendix B, pages B-14 to B-16: Add, Subtract, Multiply, Divide).
    /// </summary>
    // [NET 10 NOTE]:
    // In .NET Framework 4.x:
    //   [WebService(Description = "A simple calculator", Namespace = "www.demo.com")]
    //   public class Service : System.Web.Services.WebService
    //   {
    //       [WebMethod(Description = "Adds two numbers")]
    //       public double Add(double x, double y) => x + y;
    //   }
    // System.Web.Services and .asmx files DO NOT EXIST in .NET 10.
    // The modern replacement is an ASP.NET Core [ApiController] (or Minimal API endpoints).
    [ApiController]
    [Route("api/[controller]")]
    public class CalculatorController : ControllerBase
    {
        [HttpGet("add")]
        public ActionResult<CalculationResult> Add([FromQuery] double x, [FromQuery] double y)
        {
            return Ok(new CalculationResult("Add", x, y, x + y));
        }

        [HttpGet("subtract")]
        public ActionResult<CalculationResult> Subtract([FromQuery] double x, [FromQuery] double y)
        {
            return Ok(new CalculationResult("Subtract", x, y, x - y));
        }

        [HttpGet("multiply")]
        public ActionResult<CalculationResult> Multiply([FromQuery] double x, [FromQuery] double y)
        {
            return Ok(new CalculationResult("Multiply", x, y, x * y));
        }

        [HttpGet("divide")]
        public ActionResult<CalculationResult> Divide([FromQuery] double x, [FromQuery] double y)
        {
            if (y == 0)
            {
                return BadRequest(new { error = "Division by zero is not allowed." });
            }

            return Ok(new CalculationResult("Divide", x, y, x / y));
        }

        [HttpPost("calculate")]
        public ActionResult<CalculationResult> Calculate([FromBody] CalculationRequest request)
        {
            string op = request.Operation.Trim().ToLowerInvariant();

            switch (op)
            {
                case "add":
                    return Ok(new CalculationResult("Add", request.X, request.Y, request.X + request.Y));
                case "subtract":
                    return Ok(new CalculationResult("Subtract", request.X, request.Y, request.X - request.Y));
                case "multiply":
                    return Ok(new CalculationResult("Multiply", request.X, request.Y, request.X * request.Y));
                case "divide":
                    if (request.Y == 0)
                    {
                        return BadRequest(new { error = "Division by zero is not allowed." });
                    }

                    return Ok(new CalculationResult("Divide", request.X, request.Y, request.X / request.Y));
                default:
                    return BadRequest(new
                    {
                        error = $"Unsupported operation '{request.Operation}'. Use Add, Subtract, Multiply, or Divide."
                    });
            }
        }
    }
}
