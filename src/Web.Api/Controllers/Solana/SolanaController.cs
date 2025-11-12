using System.ComponentModel.DataAnnotations;
using Application.Interfaces;

using Domain.DTO.Common;
using Domain.DTO.Solana;
using Microsoft.AspNetCore.Mvc;

using Swashbuckle.AspNetCore.Annotations;

namespace Web.Api.Controllers.Solana;

[ApiController]
[Route("api/[controller]")]
public class SolanaController(ISolanaService solana) : ControllerBase
{
    [HttpPost("wallet/create")]
    [SwaggerOperation(
        OperationId = "Sol_CreateWallet",
        Summary = "Создаёт новый Solana-кошелёк",
        Description = "Возвращает seed phrase, private key и адрес кошелька")]
    [ProducesResponseType(typeof(GeneratedWalletResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateWallet()
    {
        var wallet = await solana.CreateWallet();
        return Ok(wallet);
    }

    [HttpPost("faucet")]
    [SwaggerOperation(
        OperationId = "Sol_RequestAirdrop",
        Summary = "Запрашивает тестовые 1 SOL для кошелька (only DevNet/TestNet).",
        Description = "Возвращает статус и сырой RPC-ответ")]
    [ProducesResponseType(typeof(FaucetResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetTestSol([FromQuery] string walletAddress)
    {
        var response = await solana.RequestTestTokens(walletAddress);

        if (!response.Success)
            return BadRequest(new { response.Message });

        return Ok(response);
    }

    [HttpGet("balance")]
    [SwaggerOperation(
        OperationId = "Sol_GetNativeBalance",
        Summary = "Баланс SOL по адресу кошелька",
        Description = "По кошельку и адресу токена возвращает баланс в десятичных единицах")]
    [ProducesResponseType(typeof(BalanceResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetSolBalance([FromQuery] NativeBalanceRequest request)
    {
        return Ok(await solana.GetNativeTokenBalance(request));
    }

    [HttpPost("send-sol")]
    [SwaggerOperation(OperationId = "Sol_SendSol", Summary = "Отправляет SOL на указанный адрес", Description = "Сумма в SOL" )]
    [ProducesResponseType(typeof(TransactionResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<TransactionResult>> SendSol(
        [FromBody] NativeTransferRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await solana.TransferNativeToken(request);
        return Ok(result);
    }

    [HttpPost("token/create")]
    [SwaggerOperation(OperationId = "Sol_CreateTokenWithMetadata", Summary = "Создаёт новый SPL-токен с метаданными")]
    [ProducesResponseType(typeof(CreateTokenResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateTokenWithMetadata(
        [FromBody] CreateTokenRequest request)
    {
        var result = await solana.CreateTokenWithMetadata(request);
        return Ok(result);
    }
    
    [HttpGet("token/balance")]
    [SwaggerOperation(
        OperationId = "Sol_GetSplBalance",
        Summary = "Баланс SPL-токена",
        Description = "По кошельку и адресу токена возвращает баланс в десятичных единицах")]
    [ProducesResponseType(typeof(BalanceResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetTokenBalance([FromQuery] [Required] BalanceRequest request, CancellationToken ct)
    {
        return Ok(await solana.GetTokenBalance(request, ct));
    }
} 