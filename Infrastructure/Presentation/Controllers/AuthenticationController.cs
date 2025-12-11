using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.SignalR.Management;
using Shared.DataTransferObjects.IdentityModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ServiceAbstraction;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
namespace Presentation.Controllers
{

    public class AuthenticationController(ServiceAbstraction.IServiceManager _serviceManager) : ApiBaseController
    {
        //Login
        [HttpPost("Login")] //BaseUrl/api/authentication/Login
        public async Task<ActionResult<UserDto>> Login(LoginDto loginDto)
        {
            var user = await _serviceManager.AuthenticationService.LoginAsync(loginDto);
            return Ok(user);
        }
            //Register
        [HttpPost("Register")]  //Post :BaseUrl/api/authentication/Register
        public async Task<ActionResult<UserDto>> Register(RegisterDto registerDto)
            {
                var user = await _serviceManager.AuthenticationService.RegisterAsync(registerDto);
                return Ok(user);
 
        }

        //Check Email
        [HttpGet("CheckEmail")] //Get :BaseUrl/api/authentication/CheckEmail
        public async Task<ActionResult<bool>> CheckEmail(string email)
        {
            var result = await _serviceManager.AuthenticationService.CheckEmailAsync(email);
            return Ok(result);
        }
        //Get Current User
        [Authorize]
        [HttpGet("CurrentUser")] //Get :BaseUrl/api/authentication/CurrentUser
        public async Task<ActionResult<UserDto>> GetCurrentUser()
        {
            var email=User.FindFirstValue(ClaimTypes.Email);
            var appUser = await _serviceManager.AuthenticationService.GetCurrentUserAsync(email!);
            return Ok(appUser);
        }
        //Get Current User Address
        [Authorize]
        [HttpGet("Address")] //Get :BaseUrl/api/authentication/Address
        public async Task<ActionResult<AddressDto>> GetCurrentUserAddress()
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            var address = await _serviceManager.AuthenticationService.GetCurrentUserAddressAsync(email!);
            return Ok(address);
        }
        //Update Current User Address
        [Authorize]
        [HttpPut("Address")] //Put :BaseUrl/api/authentication/Address
        public async Task<ActionResult<AddressDto>> UpdateCurrentUserAddress(AddressDto address)
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            var updatedAddress = await _serviceManager.AuthenticationService.UpdateCurrentUserAddressAsync(email!, address);
            return Ok(updatedAddress);
        } 

    }
}
