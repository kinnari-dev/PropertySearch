using System.ComponentModel.DataAnnotations;

namespace PropertySearchApi.Models;

public class Property
{
    public int Id { get; set; }
    
    [Required]
    public string Title { get; set; } = string.Empty;
    
    public string Description { get; set; } = string.Empty;
    
    public decimal Price { get; set; }
    
    [Required]
    public string City { get; set; } = string.Empty; // "Bangalore" or "Mumbai"

    [Required]
    public string PropertyType { get; set; } = string.Empty; // "Flat" or "House"
    
    [Required]
    public string Type { get; set; } = string.Empty; // "Buy" or "Rent"
    
    public string ImageUrl { get; set; } = string.Empty;
    
    public string Area { get; set; } = string.Empty; // e.g., "1200 sqft"
    
    public int Bedrooms { get; set; }
    
    public int Bathrooms { get; set; }
}
