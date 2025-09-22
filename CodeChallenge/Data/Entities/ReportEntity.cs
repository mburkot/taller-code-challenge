namespace CodeChallenge.Data.Entities
{
    public class ReportEntity
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public string Status { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
