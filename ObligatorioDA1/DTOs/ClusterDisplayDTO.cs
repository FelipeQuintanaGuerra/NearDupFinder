namespace DTOs;

public class ClusterDisplayDTO
{
    public int ClusterId { get; set; }
    public string CanonicalTitle { get; set; }
    public string CanonicalDescription { get; set; }
    public List<ItemDisplayDTO> Members { get; set; }

    public ClusterDisplayDTO()
    {
        Members = new List<ItemDisplayDTO>();
    }
}