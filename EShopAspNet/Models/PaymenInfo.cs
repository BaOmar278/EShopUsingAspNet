using System.ComponentModel.DataAnnotations.Schema;

namespace EShopAspNet.Models
{
    public class PaymenInfo
    {
        public int id { get; set; }
        public string paymentMethod { get; set; }
        public string cardNumber { get; set; }
        public DateOnly expirationDate { get; set; }
        public int cvv { get; set; }

        [ForeignKey(nameof(Customer))]
        public int customerId { get; set; }
        public Customer Customer { get; set; }
    }
}
