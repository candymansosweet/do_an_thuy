using Application.Accounts;
using Application.Accounts.Request;
using Application.Authenticates.Response;
using Application.User;
using Azure;
using Common.Exceptions;
using Common.Services.JwtTokenService;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Authenticates
{
    public class AuthenticateRespository: IAuthenticateRespository
    {
        private readonly IAccountRepository _accountRepository;
        private readonly IUserRespository _userRespository;
        private readonly IJwtTokenService _jwtTokenService;

        public AuthenticateRespository(
            IAccountRepository accountRepository,
            IUserRespository userRespository,
            IJwtTokenService jwtTokenService
            )
        {
            _accountRepository = accountRepository;
            _userRespository = userRespository;
            _jwtTokenService = jwtTokenService;
        }
        public AuthenticateResponse Authenticate(AuthenticateRequest request, string secretString)
        {
            Account? acc = _accountRepository.GetQueryable().FirstOrDefault(a => a.Name == request.UserName);
            if (acc == null)
            {
                throw new AppException("Không tìm thấy Account " + request.UserName);
            }

            // validate
            if (acc == null || !BCrypt.Net.BCrypt.Verify(request.Password, acc.PasswordHash))
                throw new AppException(ExceptionCode.Invalidate, "Username or password is incorrect");
            Domain.Entities.User? user = _userRespository.GetQueryable().FirstOrDefault(s => s.Id == acc.UserId);
            if (user == null)
                throw new AppException("Không tìm thấy user " + acc.UserId);
            AuthenticateResponse rs = new AuthenticateResponse();
            rs.UserId = acc.Id;
            rs.UserName = acc.Name;
            rs.AccountName = user.FullName;
            rs.Role = acc.Role;
            rs.Token = _jwtTokenService.GenerateToken<Guid>(rs.UserId, secretString);
            return rs;
        }
    }
}
