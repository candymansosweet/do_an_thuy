// This file has been removed after migration.
using Application.User.Request;
using Common.Models;
using Infrastructure.Repository;

namespace Application.User
{
    public interface IUserRespository: IGenericRepository<Domain.Entities.User>
    {
        public PaginatedList<Domain.Entities.User> Filter(FilterUserRequest request);
        public Domain.Entities.User GetDetailById(Guid request);
        public Domain.Entities.User Create(CreateUserRequest user);
        public Domain.Entities.User Update(UpdateUserRequest user);
        public Domain.Entities.User DeleteById(Guid userId);
    }
}

