namespace companyZITS.EF.BusinessServices.ProfileService.Dto;

public class MenuProfileDto
{
    public string Name { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string PhoneNumber { get; set; } = null!;
    
    public string? ProfileImageUrl { get; set; }
    public string? CoverImageUrl { get; set; }

    public SubscriptionDto Subscription { get; set; } = null!;

    public List<AddressDto> Addresses { get; set; } = new();
}

public class SubscriptionDto
{
    public string Type { get; set; } = null!;

    public int? RemainingDays { get; set; }

    public bool IsActive { get; set; }
}

public class AddressDto
{
    public int Id { get; set; }

    public string Address { get; set; } = null!;
}
