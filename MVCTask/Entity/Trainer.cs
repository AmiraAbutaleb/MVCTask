namespace MVCTask.Entity
{
    public class Trainer
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public DateOnly DateOfBirth { get; set; }
        public string Phone { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Specialty { get; set; } = null!;

        public DateOnly CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public ICollection<Session> Sessions { get; set; } = new List<Session>();
    }
}
