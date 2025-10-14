using System.Collections.Generic;

namespace DTOs
{
    public class ClusterDisplayDTO
    {
        public string CanonicalTitle { get; set; }
        public string CanonicalDescription { get; set; }
        public List<ItemDisplayDTO> Members { get; set; } = new();
    }
}