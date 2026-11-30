using GymMangmentSystem.Entities.Enums;

namespace GymMangmentSystem.Entities
{
    public class Member : GymUser
    {
       

        public string? Photo {  get; set; }

        public ICollection<MemberShip> Plans { get; set; }

    }

}
 