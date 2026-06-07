using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace kol_APBD.Entities
{
    [Table("Concert")]
    public class Concert
    {
        [Key]
        public int ConcertId { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public int AvailableTickets { get; set; }

        public ICollection<Ticket_Concert> ticket_Concerts { get; set; } = [];
    }
}
