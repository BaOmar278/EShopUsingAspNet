using System.ComponentModel.DataAnnotations.Schema;

namespace EShopAspNet.Models
{
    public class ShippingAddress
    {
        public int id { get; set; }
        public string street { get; set; }
        public string city { get; set; }
        public string state { get; set; }
        public string postalCode { get; set; }
        public string country { get; set; }

        [ForeignKey(nameof(Customer))]
        public int customerId { get; set; }
        public Customer Customer { get; set; }
    }
}
