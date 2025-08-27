using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace DeptApi.Models
{
    public class Manager
    {
        [Key]
        public int ManagerId { get; set; }

        [Required]
        [StringLength(30)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        public string LastName { get; set; } = string.Empty;

        // Navigation
        [JsonIgnore]
        public ICollection<Dept> Departments { get; set; } = new List<Dept>();
    }
}
