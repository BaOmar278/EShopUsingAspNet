using System.ComponentModel.DataAnnotations.Schema;

namespace EShopAspNet.Models
{
    public class CustomerContact
    {
        public int Id { get; set; }
        public string contactType { get; set; }
        public string contactValue { get; set; }


        [ForeignKey(nameof(Customer))]
        public int customerId { get; set; }
        public Customer Customer { get; set; }
    }

}
