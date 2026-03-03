
using System.Text.Json.Serialization;


namespace Domain.Entities
{
    public class User : BaseModel
    {
        public string FullName { get; set; } // họ tên
        public string Email { get; set; } // email
    }
}
