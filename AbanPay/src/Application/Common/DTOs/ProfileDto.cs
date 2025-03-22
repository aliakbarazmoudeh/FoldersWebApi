namespace AbanPay.Application.Order.Queries.GetOrdersByAccountIdWithPagination;

public class ProfileDto
{
    public int Id { get; set; }

    public string? Idcode { get; set; }

    public string ProfileName { get; set; } = null!;

    public string? Address { get; set; }

    public string? Pin { get; set; }

    public string? Email { get; set; }

    public string? Mobile { get; set; }

    public string? Comment { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

}
