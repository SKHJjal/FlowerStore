using Microsoft.AspNetCore.Mvc.Rendering;

namespace FlowerStore.Models;

public class FlowersIndexViewModel
{
    public IEnumerable<Flower> Flowers { get; set; } = Enumerable.Empty<Flower>();
    public SelectList? Categories { get; set; }
    public int? SelectedCategoryId { get; set; }
    public string? SearchString { get; set; }
    public int CurrentPage { get; set; }
    public int TotalPages { get; set; }
}
