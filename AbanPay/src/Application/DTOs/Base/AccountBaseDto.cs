namespace AbanPay.Application.DTOs.Base;

public class AccountBaseDto
{
    public int Id { get; set; }
    
    public string Name { get; set; } = "Unknown";

    public string? Name { get; set; }
    
    public short? Code { get; set; }

    public short Ban { get; set; }

    public short Rank { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }   
}
