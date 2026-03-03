using Application.User.Request;
using AutoMapper;
using Azure.Core;
using Common.Exceptions;
using Common.Models;
using Domain.Entities;
using Infrastructure;
using Infrastructure.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.User
{
    public class UserRespository: BaseRepository<Domain.Entities.User>, IUserRespository
    {
        public UserRespository(ApplicationContext applicationContext, IMapper mapper) : base(applicationContext, mapper) { }

        public Domain.Entities.User Create(CreateUserRequest createUserRequest)
        {
            // Domain.Entities.User? staffCMD = GetQueryable().FirstOrDefault(en => en.Code == createUserRequest.Code);
            // if(staffCMD != null)
            // {
            //     throw new AppException(ExceptionCode.Notfound, "Trùng mã nhân viên");
            // }

            var staff = _mapper.Map<Domain.Entities.User>(createUserRequest);
            Add(staff);
            return staff;
        }
        public Domain.Entities.User GetDetailById(Guid id)
        {
            Domain.Entities.User? staff = GetById(id);
            if (staff == null){
                throw new AppException(ExceptionCode.Notfound, "User not found");
            }
            return GetById(id);
        }
        public Domain.Entities.User DeleteById(Guid userId)
        {
            Domain.Entities.User? user = GetById(userId);
            if (user == null)
            {
                throw new AppException(ExceptionCode.Notfound, "User not found");
            }
            // Remove related account if needed (update logic if User is not linked by StaffId)
            Account? account = _context.Accounts.FirstOrDefault(a => a.UserId == user.Id);
            if (account != null)
            {
                _context.Accounts.Remove(account);
            }
            _context.Users.Remove(user);
            _context.SaveChanges();

            return user;
        }
        public PaginatedList<Domain.Entities.User> Filter(FilterUserRequest request)
        {
            IQueryable<Domain.Entities.User> query = GetQueryable().OrderByDescending(s => s.CreatedDate).Skip((request.PageNumber - 1) * request.PageSize).Take(request.PageSize);
            PaginatedList<Domain.Entities.User> paginatedList = new PaginatedList<Domain.Entities.User>(query.ToList(), CountTotal(), request.PageNumber, request.PageSize);
            return paginatedList;
        }

        public Domain.Entities.User Update(UpdateUserRequest user)
        {
            Domain.Entities.User? userCMD = GetById(user.Id);
            if (userCMD == null)
            {
                throw new AppException(ExceptionCode.Notfound, "User not found");
            }
            // var existingAccount1 = GetQueryable().FirstOrDefault(a => a.Code == user.Code);
            // if (existingAccount1 != null && existingAccount1.Id != userCMD.Id)
            //     throw new AppException(ExceptionCode.Notfound, "Trùng mã nhân viên");
            _mapper.Map(user, userCMD);
            Update(userCMD);
            return userCMD;
        }
    }
}
