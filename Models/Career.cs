

namespace Triumph.Models
{
    public partial class Career
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? DocumentUrl { get; set; }
        public string? Message { get; set; }
        public string? Phone { get; set; }
    }
}
