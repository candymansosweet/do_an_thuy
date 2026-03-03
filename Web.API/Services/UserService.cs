using Common.Constants;
using Common.Models;
using Domain.Entities;
using Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Web.API.Services
{
    public interface IUserService
    {
        Guid GetUserIdOnline();
        string GetUserNameOnline();
        UserInfor GetUserInfor(Guid accId);
        Guid GetStaffIdOnline();

    }
    public class UserService : IUserService
    {
        //private readonly AppSettings _appSettings;
        private IHttpContextAccessor _httpContextAccessor;

        //IOptions<AppSettings> appSettings,
        //IMemoryCache cache,
        // public UserService()
        // {
        //    //_cache = cache;
        //    
        // }
        protected readonly ApplicationContext _context;
        public UserService(ApplicationContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }
        public Guid GetUserIdOnline()
        {
            if (_httpContextAccessor?.HttpContext?.Items == null)
            {
                throw new InvalidOperationException("HttpContext is not available");
            }
            return (Guid)_httpContextAccessor.HttpContext.Items[ContextItems.UserId];
        }
        public string GetUserNameOnline()
        {
            if (_httpContextAccessor?.HttpContext?.Items == null)
            {
                return string.Empty;
            }
            try
            {
                return (string)_httpContextAccessor.HttpContext.Items[ContextItems.Username] ?? string.Empty;
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }
        public string GetUserFullNameOnline()
        {
            if (_httpContextAccessor?.HttpContext?.Items == null)
            {
                return string.Empty;
            }
            try
            {
                return (string)_httpContextAccessor.HttpContext.Items[ContextItems.Username] ?? string.Empty;
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }
        public Guid GetStaffIdOnline()
        {
            if (_httpContextAccessor?.HttpContext?.Items == null)
            {
                throw new InvalidOperationException("HttpContext is not available");
            }
            return (Guid)_httpContextAccessor.HttpContext.Items[ContextItems.UserId];
        }
        public UserInfor GetUserInfor(Guid accId)
        {
            Account acc = _context.Accounts.First(en => en.Id == accId);
            User user = _context.Users.First(en => en.Id == acc.UserId);
            return new UserInfor()
            {
                UserId = user.Id,
                UserName = user.FullName,
                Role = acc.Role,
                AccountId = acc.Id,
                AccountName = acc.Name
            };
        }
    }
}