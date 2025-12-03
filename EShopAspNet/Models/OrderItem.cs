using System.ComponentModel.DataAnnotations.Schema;

namespace EShopAspNet.Models
{
    public class OrderItem
    {
        public int Id { get; set; }
        public int quantity { get; set; }
        public double price { get; set; }


        [ForeignKey(nameof(Product))]
        public int productId { get; set; }
        public Product Product { get; set; }

        [ForeignKey(nameof(Order))]
        public int orderId { get; set; }
        public Order Order { get; set; }
    }

}
