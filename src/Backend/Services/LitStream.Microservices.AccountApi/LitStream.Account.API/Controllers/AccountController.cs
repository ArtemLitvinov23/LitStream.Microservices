using Account.API.Models;
using AutoMapper;
using LitApp.Account.BLL.ModelsDto;
using LitApp.Account.BLL.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Polly.CircuitBreaker;

namespace Account.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IAccountService _accountService;
        private readonly IMapper _mapper;

        public AccountController(
            IAccountService accountService,
            IMapper mapper)
        {
            _accountService = accountService;
            _mapper = mapper;
        }


        [AllowAnonymous]
        [HttpPost("[action]")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(TokenResponseModel))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<TokenResponseModel>> Authenticate([FromBody]AuthModel request)
        {
            var requestDto = _mapper.Map<AuthDto>(request);

            var response = await _accountService.AuthenticateAsync(requestDto);

            if (response.Token == null)
                return BadRequest();

            var mapper = _mapper.Map<TokenResponseModel>(response);

            return Ok(mapper);
        }

        [AllowAnonymous]
        [HttpPost("[action]")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> SignUp([FromBody] AccountRegistration request)
        {
            var account = _mapper.Map<AccountRegistrationDto>(request);

            var token = await _accountService.CreateAsync(account);

            return Ok(new { message = $"Registration successful, please check your email for verify instructions - Token: {token}" });
        }



        [Authorize]
        [HttpGet("[action]")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(List<AccountResponseModel>))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<List<AccountResponseModel>>> GetAllAccount()
        {

            var result = await _accountService.GetAllAccountsAsync();

            var mapDto = _mapper.Map<List<AccountResponseModel>>(result);

            return Ok(mapDto);
        }


        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(AccountResponseModel))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<AccountResponseModel>> GetAccountById([FromRoute] Guid id)
        {

            var result = await _accountService.GetAccountByIdAsync(id);
            var mapModel = _mapper.Map<AccountResponseModel>(result);

            return Ok(mapModel);
        }

        [HttpGet("/CircuitBreakerTest")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> TestForCircuitBreaker()
        {
            try
            {
                await _accountService.TestForPolly();
                return Ok();
            }
            catch (BrokenCircuitException e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet("/RetryPolicyTest")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> TestForRetryPolicy()
        {
            await _accountService.TestForPolly2();
            return Ok();
        }


        [HttpPut("{id}")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateAccount(UpdateUserDto user, Guid id)
        {
            user.AccountId = id;
            await _accountService.UpdateAccountAsync(user);

            return Ok("Updated");
        }

        [HttpDelete("{id}")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> DeleteAccount([FromRoute] Guid id)
        {
            await _accountService.DeleteAccountAsync(id);

            return Ok();
        }

    }
}
