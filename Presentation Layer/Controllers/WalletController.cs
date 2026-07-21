using BLL;
using DAL;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Presentation_Layer.Dtos;

namespace Presentation_Layer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WalletController : ControllerBase
    {
        private readonly WalletService _walletService;

        public WalletController(WalletService walletService)
        {
            _walletService = walletService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var wallets = _walletService.GetAll();
            return Ok(wallets);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var wallet = _walletService.GetById(id);
            if (wallet == null)
            {
                return NotFound($"The wallet with id {id} not found.");
            }
            return Ok(wallet);
        }

        [HttpPost]
        public IActionResult Create(Wallet wallet)
        {
            var result = _walletService.CreateWallet(wallet);
            if (!result)
            {
                return BadRequest("The wallet creation failed. Make sure the information is correct and the balance isn't negative.");
            }
            return Ok("The wallet was created successfully.");
        }

        [HttpPost("transfer")]
        public IActionResult Transfer([FromBody] TransferRequest request)
        {
            if (request == null || request.Amount <= 0)
            {
                return BadRequest("Invalid transfer request data.");
            }
            if (request.SenderId == request.ReceiverId)
            {
                return BadRequest("Sender and Receiver cannot be the same account.");
            }
            bool isTransferred = _walletService.TransferMoney(request.SenderId, request.ReceiverId, request.Amount);
            if (!isTransferred)
            {
                return BadRequest("Transfer failed. Please check if the sender has sufficient balance or if accounts are valid.");
            }
            return Ok(new { Message = "Transfer completed successfully!" });
        }

        [HttpGet("{id}/transactions")]
        public IActionResult GetTransactions(int id)
        {
            var transactions = _walletService.GetTransactionsByWalletId(id);

            if (transactions == null || !transactions.Any())
            {
                return NotFound($"No transactions found for wallet ID {id}.");
            }
            return Ok(transactions);
        }
    }
}
