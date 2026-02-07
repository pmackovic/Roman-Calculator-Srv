using Kalkulator.Backend;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers
{
    public class CalculationRequestLarge
    {
        public string Operand1 { get; set; } = "";
        public string Operand2 { get; set; } = "";
        public string Operator { get; set; } = "";
    }

    [ApiController]
    [Route("api/[controller]")]
    public class LargeNumberController : ControllerBase
    {
        [HttpPost]
        public IActionResult Calculate([FromBody] CalculationRequestLarge request)
        {
            try
            {
                VelikiBroj br1 = new VelikiBroj(request.Operand1);
                VelikiBroj br2 = new VelikiBroj(request.Operand2);
                VelikiBroj rezultat;

                switch (request.Operator)
                {
                    case "+": rezultat = br1 + br2; break;
                    case "-": rezultat = br1 - br2; break;
                    case "*": rezultat = br1 * br2; break;
                    default: return BadRequest("Nepoznat operator.");
                }

                return Ok(new { result = rezultat.ToString() });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}