using System.ComponentModel.DataAnnotations;
using Application.Interfaces;
using Domain.DTO.Common;
using Domain.DTO.Ethereum;

using Microsoft.AspNetCore.Mvc;

using Swashbuckle.AspNetCore.Annotations;

namespace Web.Api.Controllers.Ethereum;

[ApiController]
[Route("api/[controller]")]
public class EthereumController(IEthereumService ethService) : ControllerBase
{
    [HttpPost("wallet/create")]
    [SwaggerOperation(
        OperationId = "Eth_CreateWallet",
        Summary = "Создаёт EVM-кошелёк (HD, BIP-39/44)",
        Description = "Возвращает seed phrase, private key и адрес кошелька"
    )]
    [ProducesResponseType(typeof(GeneratedWalletResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<GeneratedWalletResult>> CreateWallet()
    {
        var wallet = await ethService.CreateWallet();
        return Ok(wallet);
    }
    
    [HttpGet("token/balance")]
    [SwaggerOperation(
        OperationId = "Eth_GetErc20Balance",
        Summary = "Баланс ERC-20 токена",
        Description = "По адресу кошелька и адресу токена возвращает баланс в десятичных единицах и символ."
    )]
    [ProducesResponseType(typeof(BalanceResult), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTokenBalance(
        [FromQuery, Required] BalanceRequest request)
    {
        return Ok(await ethService.GetTokenBalance(request));
    }
    
    [HttpGet("token/eth-balance")]
    [SwaggerOperation(
        OperationId = "Eth_GetNativeBalance",
        Summary = "Баланс ETH",
        Description = "Возвращает баланс ETH по адресу кошелька в десятичных единицах (ETH)."
    )]
    [ProducesResponseType(typeof(BalanceResult), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetEthBalance([FromQuery] NativeBalanceRequest request)
    {
        return Ok(await ethService.GetNativeTokenBalance(request));
    }
    
    [HttpPost("transfer/token")]
    [SwaggerOperation(
        OperationId = "Eth_TransferToken",
        Summary = "Перевод ERC-20 токена",
        Description = "Принимает адрес токена, адрес получателя и сумму. Возвращает хэш транзакции."
    )]
    [ProducesResponseType(typeof(TransactionResult), StatusCodes.Status200OK)]
    public async Task<IActionResult> TransferToken([FromQuery] TokenTransferRequest request)
    {
        var transactionHash = await ethService.TransferToken(request);
        return Ok(new { TransactionHash = transactionHash });
    }
    
    [HttpPost("transfer/eth")]
    [SwaggerOperation(
        OperationId = "Eth_TransferEth",
        Summary = "Перевод ETH",
        Description = "Переводит ETH на указанный адрес. Возвращает объект с хэшем транзакции."
    )]
    [ProducesResponseType(typeof(TransactionResult), StatusCodes.Status200OK)]
    public async Task<IActionResult> TransferEth([FromQuery] NativeTransferRequest request, CancellationToken cancellationToken)
    {
        var transactionHash = await ethService.TransferNativeToken(request, cancellationToken);
        return Ok(new { TransactionHash = transactionHash });
    }

    [HttpPost("swap/eth")]
    [SwaggerOperation(
        OperationId = "Eth_SwapEthForToken",
        Summary = "Обмен ETH → ERC-20 (Uniswap V2)",
        Description = "Параметры: toAddress, tokenAddress, ethAmount (в ETH). amountOutMin и deadlineSeconds заданы по умолчанию в сервисе."
    )]
    [ProducesResponseType(typeof(TransactionResult), StatusCodes.Status200OK)]
    public async Task<IActionResult> SwapEth([FromQuery] string toAddress, [FromQuery] string tokenAddress, [FromQuery] decimal ethAmount)
    {
        var transactionHash = await ethService.SwapEth(tokenAddress, toAddress, ethAmount);
        return Ok(new { TransactionHash = transactionHash });
    }
    
    [HttpPost("faucet")]
    [SwaggerOperation(
        OperationId = "ETH_RequestAirdrop",
        Summary = "Метод-подсказка ",
        Description = "Возвращает ссылку, где легче всего запросить тестовые токены")]
    [ProducesResponseType(typeof(FaucetResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetTestSol([FromQuery] string walletAddress)
    {
        var response = await ethService.RequestTestTokens(walletAddress);

        if (!response.Success)
            return BadRequest(new { response.Message });

        return Ok(response);
    }
}
