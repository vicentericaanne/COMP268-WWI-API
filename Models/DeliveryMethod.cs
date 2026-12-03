using System.Text.Json.Serialization;

namespace DemoWebAPI.Models
{
    public partial class DeliveryMethod
    {
        public int DeliveryMethodId { get; set; }

        public string DeliveryMethodName { get; set; } = null!;

        public int LastEditedBy { get; set; }
        [JsonIgnore]
        public virtual ICollection<Customer> Customers { get; set; } = new List<Customer>();
        [JsonIgnore]
        public virtual Person LastEditedByNavigation { get; set; } = null!;
    }

}
