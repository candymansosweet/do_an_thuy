using Application.Common.Mapping;

namespace Application.User.Request
{
    public class UpdateUserRequest : IMapTo<Domain.Entities.User>
    {
        public Guid Id { get; set; } // mã nhân viên
        public string FullName { get; set; } // họ tên
        public string Email { get; set; } // email
    }
}
