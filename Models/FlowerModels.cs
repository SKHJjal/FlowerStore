using System.ComponentModel.DataAnnotations;

namespace FlowerStore.Models;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public ICollection<Flower> Flowers { get; set; } = new List<Flower>();
}

public class Flower
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Назва обов'язкова")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Назва має бути від 3 до 100 символів")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ціна обов'язкова")]
    [Range(0.01, 99999.99, ErrorMessage = "Ціна повинна бути більшою за 0")]
    public decimal Price { get; set; }

    [Required(ErrorMessage = "Опис обов'язковий")]
    public string Description { get; set; } = string.Empty;

    public int CategoryId { get; set; }
    public Category? Category { get; set; }
}
