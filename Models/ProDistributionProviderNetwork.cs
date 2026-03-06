using System.ComponentModel.DataAnnotations;

namespace Inspinia.Models
{
    public class ProDistributionProviderNetwork
    {
        public int Id { get; set; }
        
        public int ProDistributionProviderId { get; set; }
        public ProDistributionProvider ProDistributionProvider { get; set; }

        [MaxLength(200)]
        public string NetworkName { get; set; }
    }
}
