using System.ComponentModel.DataAnnotations.Schema;

namespace EShopAspNet.Models
{
    public class Order
    {
        public int Id { get; set; }
        public DateOnly orderDate { get; set; }
        public double totalPrice { get; set; }

        [ForeignKey(nameof(Customer))]
        public int customerId { get; set; }
        public Customer Customer { get; set; }

        public ICollection<OrderItem> orderItems { get; set; } = new HashSet<OrderItem>();
    }

}
