using ItransitionTask5.Server.Classes;
using ItransitionTask5.Server.Classes.Requests;
using ItransitionTask5.Server.Classes.Responses;
using ItransitionTask5.Server.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Npgsql;
using System.ComponentModel.DataAnnotations;

namespace ItransitionTask5.Server.Controllers;

[ApiController]
[Route("[action]")]
public class AuthController : ControllerBase
{
    private readonly ILogger<AuthController> _logger;
    private readonly IMemoryCache _cache;
    private readonly IUserService _userService;
    public AuthController(
        ILogger<AuthController> logger,
        IUserService userService,
        IMemoryCache cache
    )
    {
        _logger = logger;
        _cache = cache;
        _userService = userService;

    }

    [HttpPost]
    public async Task<IActionResult> Login([Required] string email, [Required] string password)
    {
        try
        {
            var (isExist, user) = await _userService.TryLoginAsync(email, password);

            if (!isExist)
            {
                return NotFound("Wrong user or password");
            }

            if (user!.Status == UserStatus.Blocked)
            {
                return BadRequest("User is blocked");
            }

            var token = Guid.NewGuid().ToString();
            _cache.Set(CacheKeys.GetSessionCacheKey(user.Email), (token, user), TimeSpan.FromHours(1));

            var response = new LoginResponse(
                Token: token,
                Email: user!.Email,
                Fio: user.GetFio()
            );

            return new OkObjectResult(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.ToString());
            return BadRequest("Some error in service. Please contact with us");
        }
    }

    [HttpPost]
    public async Task<IActionResult> LogOut([Required] string email, [Required] string token)
    {
        try
        {
            var isExist = _cache.TryGetValue<(string token, User user)>(CacheKeys.GetSessionCacheKey(email), out var user);
            if (isExist && user.token == token)
            {
                _cache.Remove(CacheKeys.GetSessionCacheKey(email));
                return new OkObjectResult(true);
            }

            return new OkObjectResult(false);
        }
        catch (Exception ex)
        {
            _logger.LogCritical(ex.ToString());
            return BadRequest(ex.Message);
        }
    }

    [HttpGet]
    public async Task<IActionResult> CheckSession([Required] string email, [Required] string token)
    {
        try
        {
            var isExist = _cache.TryGetValue<(string token, User user)>(CacheKeys.GetSessionCacheKey(email), out var user);
            if(user.token == token)
            {
                return new OkObjectResult(isExist);
            }

            return Conflict("Invalid token. Resign in");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.ToString());
            return BadRequest(ex.Message);
        }
    }

    [HttpPost]
    public async Task<IActionResult> Register([Required] RegistrationRequest request)
    {
        try
        {
            var user = new User(
                id: 0,
                name: request.Name.Trim(),
                surname: request.Surname.Trim(),
                middleName: string.IsNullOrWhiteSpace(request.MiddleName) ? null : request.MiddleName.Trim(),
                email: request.Email.Trim().ToLower(),
                password: request.Password,
                lastLoginAt: null,
                confirmedAt: null,
                status: UserStatus.Unverified,
                confirmToken: Guid.NewGuid().ToString(),
                confirmTokenCreatedAt: DateTime.UtcNow
            );


            await _userService.AddUser(user);
            return new OkObjectResult(true);
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            _logger.LogWarning(ex.ToString());
            return BadRequest("This e-mail is already registered");

        }
        catch (Exception ex)
        {
            _logger.LogCritical(ex.ToString());
            return BadRequest("Some error in service. Please contact with us");
        }
    }

    [HttpPost]
    public async Task<IActionResult> Confirm([Required] string confirmToken)
    {
        try
        {
            _logger.LogInformation($"user with token: {confirmToken}. Confirm try to confirm email");
            await _userService.ChangeStatus(confirmToken);
            _logger.LogInformation($"user with token: {confirmToken}. Confirmed");

            return new OkObjectResult(true);
        }
        catch (Exception ex)
        {
            _logger.LogCritical(ex.ToString());
            return BadRequest("Some error in service. Please contact with us");
        }
    }

    [HttpPost]
    public async Task<IActionResult> ChangeStatus(ChangeStatusRequest request)
    {
        try
        {
           var isExist = _cache.TryGetValue<(string token, User user)>(CacheKeys.GetSessionCacheKey(request.AdminEmail), out var cacheState);
            if(
                !isExist 
                || cacheState.token != request.AdminToken 
                || cacheState.user == null 
                || cacheState.user.Status != UserStatus.Active
            )
            {
                return BadRequest("Has no permission for this action");
            }

            _logger.LogInformation($"admin: {request.AdminEmail}. Try to change status for users: {string.Join(", ", request.Emails)}");
            if (request.Status == UserRequestType.Remove)
            {
                await _userService.RemoveUser(request.Emails);
            }
            else
            {
                await _userService.ChangeStatus(request.Emails, request.Status.ToStatus());
            }
            _logger.LogInformation($"users: {string.Join(", ", request.Emails)}.status changed to {request.Status}");

            return new OkObjectResult(true);
        }
        catch (Exception ex)
        {
            _logger.LogCritical(ex.ToString());
            return BadRequest("Some error in service. Please contact with us");
        }
    }

}
