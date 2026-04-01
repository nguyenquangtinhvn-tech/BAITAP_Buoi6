using System.ComponentModel.DataAnnotations;

namespace BAITAP_Buoi6.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên chủ đề là bắt buộc")]
        [StringLength(100)]
        public string Name { get; set; }

        public List<Product>? Products { get; set; }
    }
}
