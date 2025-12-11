using Shared.DataTransferObjects.IdentityModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceAbstraction
{
    public interface IAuthenticationService
    {
        //Login
        //Take email and password
        //Return Token.Email,DisplayName
        Task<UserDto> LoginAsync(LoginDto loginDto);

        //Register
        //Take email,password,displayname,Username,phone number
        //Return Token.Email,DisplayName
        Task<UserDto> RegisterAsync(RegisterDto registerDto);

        // Check Email
        //Take Email
        //Return bool
        Task<bool> CheckEmailAsync(string email);

        //Get Current user 
        //Take Email
        //Return UserDto (Token,Email,Display Name)
        Task<UserDto> GetCurrentUserAsync(string email);

        //Get Current user Address
        //Take Email
        //Return AddressDto
        Task<AddressDto> GetCurrentUserAddressAsync(string email);

        //update Current User Address
        //Take Email, AddressDto
        //Return AddressDto
        Task<AddressDto> UpdateCurrentUserAddressAsync(string email, AddressDto addressDto);



    }
}
