using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Facebook;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MrFix.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OAuthController : BaseController
    {
        [HttpGet("google/login")]
        [AllowAnonymous]
        public IActionResult GoogleLogin()
        {
            AuthenticationProperties properties = new AuthenticationProperties { RedirectUri = "/api/oauth/google/callback" };
            return Challenge(properties, GoogleDefaults.AuthenticationScheme);
        }

        [HttpGet("facebook/login")]
        [AllowAnonymous]
        public IActionResult FacebookLogin()
        {
            AuthenticationProperties properties = new AuthenticationProperties { RedirectUri = "/api/oauth/facebook/callback" };
            return Challenge(properties, FacebookDefaults.AuthenticationScheme);
        }
    }
}

