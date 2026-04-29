using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SecretHitlerGeekTime;
using SecretHitlerGeekTime.Models.InputModels;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Collections.Generic;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.AspNetCore.Authorization;
namespace SecretHitlerGeekTime.Controllers
{

    [Route("")]
    [ApiController]
    public class AuthenticationController:Controller
    {

        private readonly SignInManager<IdentityUser> _signingManager;
        private readonly IConfiguration _configuration;
        private readonly UserContext _userContext;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;


        public AuthenticationController(UserContext usercontext, IConfiguration configuration, SignInManager<IdentityUser>  signinManager, UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roeManager)
        {
            _signingManager = signinManager;
            _userContext= usercontext;
            _userManager= userManager;
            _roleManager= roeManager;
            _configuration = configuration;

        }



        [Route("/create/check")]
        [Authorize(Roles ="Admin")]
        async public Task<ActionResult> Check()
        {


            return Ok();
        }




        [Route("/create/signout")]
        [Authorize(Roles ="Admin")]
        [HttpPost]
        async public Task<ActionResult> Logout()
        {
        

            await _signingManager.SignOutAsync();
                        

            return Ok();
        }


       

        [Route("/auth/signin")]
        [HttpPost]
        async public Task<ActionResult> Authentication(AuthenticationInput input)
        {


            var user = await _userManager.FindByNameAsync(input.login);
            if ( user== null) {

                return BadRequest();
            

            }


            var authClaims = new List<Claim>
            {new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                   
            };

            try
            {
                await _signingManager.SignInWithClaimsAsync(user, true, authClaims);
            }
            catch (Exception ex) { 

                return BadRequest();
            }
          


            return Ok();



        }

      


    }
}
