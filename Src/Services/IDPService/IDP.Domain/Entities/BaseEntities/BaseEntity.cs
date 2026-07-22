
namespace IDP.Domain.Entities.BaseEntities
{
    public class BaseEntity
    {
        public BaseEntity()
        {
            this.CreateDate = DateTime.UtcNow;
        }

        public Int64 ID { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime UpadateDate { get; set; }
    }
}
