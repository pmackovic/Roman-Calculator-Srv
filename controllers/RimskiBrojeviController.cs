using Kalkulator.Backend;
using Microsoft.AspNetCore.Mvc;

namespace Controllers.Backend
{
    public class CalculationRequest
    {
        public string Operand1 { get; set; } = string.Empty;
        public string Operand2 { get; set; } = string.Empty;
        public string Operator { get; set; } = string.Empty;
    }

    [ApiController]
    [Route("api/[controller]")]
    public class CalculatorController : ControllerBase
    {
        [HttpPost]
        public IActionResult Calculate([FromBody] CalculationRequest request)
        {
            try
            {
                RimskiBroj broj1 = new RimskiBroj(request.Operand1);
                RimskiBroj broj2 = new RimskiBroj(request.Operand2);
                RimskiBroj rezultat;

                switch (request.Operator)
                {
                    case "+":
                        rezultat = broj1 + broj2;
                        break;
                    case "-":
                        rezultat = broj1 - broj2;
                        break;
                    case "*":
                        rezultat = broj1 * broj2;
                        break;
                    case "/":
                        rezultat = broj1 / broj2;
                        break;
                    default:
                        return BadRequest("Nepoznat operator.");
                }

                return Ok(new { result = rezultat.ToString(), arabicValue = rezultat.Vrednost });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}