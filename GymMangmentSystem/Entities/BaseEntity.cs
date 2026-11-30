namespace GymMangmentSystem.Entities
{
    public class BaseEntity<TKey>
    {
       public TKey  Id { get; set; }
        public DateTime GreatedAT { get; set; }
        public DateTime? UpdateAT {  get; set; }
    }
}
