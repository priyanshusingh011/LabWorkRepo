namespace WebApp2.Models
{
    public class Tenent
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public List<Subscription> Subscriptions { get; set; }
    }
}
