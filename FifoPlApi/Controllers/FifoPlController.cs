using FifoPlApi.Models;
using FifoPlApi.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FifoPlApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FifoPlController : ControllerBase
    {
        private readonly FifoPlService _fifoPlService;

        public FifoPlController()
        {
            _fifoPlService = new FifoPlService();
        }

        [HttpPost("calculate")]

        public IActionResult Calculate([FromBody] List<TransactionDto> transactions)
        {
            if (transactions == null || !transactions.Any())
            {
                return BadRequest("No Transactions are provided");
            }
            var result = _fifoPlService.CalculateProfitLoss(transactions);
            return Ok(result);
        }
    }
}
