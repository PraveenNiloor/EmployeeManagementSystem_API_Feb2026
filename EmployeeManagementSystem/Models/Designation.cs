using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeManagementSystem.Models
{
    [Table("tbl_Designation")]
    public class Designation
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int DesignationId { get; set; }

        // Foreign key
        public int DeptId { get; set; }

        [Required]
        [MaxLength(200)]
        public string DesignationName { get; set; } = string.Empty;
        public Department? Department { get; set; }  // Navigation property
    }
}