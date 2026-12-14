using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagerApp.Models;

public class Equipment
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    [Display(Name = "Item Name")]
    public required string ItemName { get; set; }

    [Required]
    [StringLength(50)]
    public required string Category { get; set; }

    [Precision(18, 2)]
    [Range(typeof(decimal), "1", "500000",
        ParseLimitsInInvariantCulture = true,
        ConvertValueInInvariantCulture = true,
        ErrorMessage = "Price must be between 1 and 500,000.")]
    public decimal Price { get; set; }
}