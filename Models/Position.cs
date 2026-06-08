using WebApplication10.Models.Base;

namespace WebApplication10.Models
{
    public class Position : BaseEntity
    {
        public string Name { get; set; }
        public List<Member> Member { get; set; }

    }
}
