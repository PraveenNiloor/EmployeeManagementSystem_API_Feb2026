using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementSystem.Models
{
    public class EmployeeManageDBContext: DbContext
    {
        public EmployeeManageDBContext(DbContextOptions options) : base(options)
        {
            
        }

        public DbSet<Employee> employees { get; set; }
        public DbSet<Users> userDetails { get; set; }


    }
    [Table("Users")]
    public class Users
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int userId { get; set; }
        [Required]
        public string emailId { get; set; }
        [Required]
        public string password { get; set; }
        public DateTime createDate { get; set; }
        public string fullName { get; set; }
        public string mobileNo { get; set; }

    }

    public class Userslogin
    {
        public string emailId { get; set; }

        public string password { get; set; }
    }
}

