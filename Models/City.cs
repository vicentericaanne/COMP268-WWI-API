using System.Text.Json.Serialization;

namespace DemoWebAPI.Models
{
    public partial class City
    {
        public int CityId { get; set; }

        public string CityName { get; set; } = null!;

        public int StateProvinceId { get; set; }

        public long? LatestRecordedPopulation { get; set; }

        public int LastEditedBy { get; set; }
        [JsonIgnore]
        public virtual ICollection<Customer> CustomerDeliveryCities { get; set; } = new List<Customer>();
        [JsonIgnore]
        public virtual ICollection<Customer> CustomerPostalCities { get; set; } = new List<Customer>();
        [JsonIgnore]
        public virtual Person LastEditedByNavigation { get; set; } = null!;

    }
}
