using Application.Common.Mapping;
namespace Application.User.Request
{
    public class CreateUserRequest : IMapTo<Domain.Entities.User>
    {
        public string FullName { get; set; } // họ tên
        public string Email { get; set; } // email
    }
}
