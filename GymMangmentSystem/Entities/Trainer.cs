using GymMangmentSystem.Entities.Enums;

namespace GymMangmentSystem.Entities
{
    public class Trainer : GymUser
    {
           public Speciality Speciality { get; set; }


         public ICollection<Session> Session {  get; set;}



    }
}