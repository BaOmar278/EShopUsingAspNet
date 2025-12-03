using System.ComponentModel.DataAnnotations.Schema;

namespace EShopAspNet.Models
{
    public class Review
    {
        public int Id { get; set; }
        public int rating { get; set; }
        public string comment { get; set; }

        [ForeignKey(nameof(Customer))]
        public int customerId { get; set; }
        public Customer Customer { get; set; }

        [ForeignKey(nameof(Product))]
        public int productId { get; set; }
        public Product Product { get; set; }


    }

}
