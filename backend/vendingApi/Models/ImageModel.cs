using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VendingApi.Models
{
    public class ImageModel
    {
        public int Id { get; set; }

        public string? NameTitle { get; set; }

        [NotMapped]
        public required IFormFile ImageFile { get; set; }

    }
}
