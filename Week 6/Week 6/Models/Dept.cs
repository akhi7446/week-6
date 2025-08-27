using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DeptApi.Models
{
    public class Dept
    {
        [Key]
        public int DeptId { get; set; }

        [Required]
        [StringLength(50)]
        public string DeptName { get; set; } = string.Empty;

        [Range(1, 10000, ErrorMessage = "Employees must be between 1 and 10000")]
        public int NumOfEmployees { get; set; }

        // Required foreign key to Manager
        [Required]
        public int ManagerId { get; set; }

        [ForeignKey(nameof(ManagerId))]
        public Manager? Manager { get; set; }
    }
}
