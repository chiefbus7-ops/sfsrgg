using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Inspinia.Models
{
    public class ProDistributionProvider
    {
        public int Id { get; set; }
        
        public int PrincipleId { get; set; }
        public ProDistributionPrinciple Principle { get; set; }

        [MaxLength(50)]
        public string ProviderCode { get; set; } // ym / you / sf

        public int QueueNumber { get; set; }
        
        public ICollection<ProDistributionProviderNetwork> Networks { get; set; } = new List<ProDistributionProviderNetwork>();
    }
}
