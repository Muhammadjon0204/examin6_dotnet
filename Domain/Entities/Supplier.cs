using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Runtime.CompilerServices;

namespace Domain.Entities;

public class Supplier
{
    [Key] public int Id { get; set; }

    [Required]
    [MinLength(3)]
    [MaxLength(100)]
    public string Name { get; set; } = String.Empty;

    [Required]
    [MinLength(9)]
    [MaxLength(20)]
    public string Phone { get; set; } = String.Empty;

    public ICollection<Product> Products { get; set; } = new List<Product>();
}