using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FlowerStore.Models;

public class Purchase
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required(ErrorMessage = "Ім'я є обов'язковим")]
    public string Person { get; set; } = string.Empty;

    [Required(ErrorMessage = "Адреса доставки є обов'язковою")]
    public string Address { get; set; } = string.Empty;

    public int FlowerId { get; set; }
    public Flower? Flower { get; set; }
    
    public DateTime Date { get; set; } = DateTime.Now;
}
