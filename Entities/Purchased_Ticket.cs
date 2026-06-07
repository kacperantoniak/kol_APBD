using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace kol_APBD.Entities
{
    [Table("Purchased_Ticket")]
    [PrimaryKey(nameof(TicketConcertId), nameof(CustomerId))]
    public class Purchased_Ticket
    {
        public Ticket_Concert Ticket_Concert { get; set; }
        public int TicketConcertId { get; set; }
        public int CustomerId { get; set; }
        public Customer Customer { get; set; }
        public DateTime PurchaseDate { get; set; }
    }
}
