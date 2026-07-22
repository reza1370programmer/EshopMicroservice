

using IDP.Domain.Entities.BaseEntities;

namespace IDP.Domain.Entities
{
    public class User : BaseEntity
    {
        public required string FullName { get; set; }
        public required string CodeNumber { get; set; }
        public  string? UserName { get; set; }
        public  string? Password { get; set; }
        public  string ?Salt { get; set; }
        public required string MobileNumber { get; set; }
    }
}
