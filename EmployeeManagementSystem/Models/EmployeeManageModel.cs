using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementSystem.Models
{
    public class EmployeeManageModel
    {
       
            [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
            public int registrationId { get; set; }
            public string Name { get; set; }
            public string mobileNo { get; set; }
            public string emailid { get; set; }
            public string linkedinprofileurl { get; set; }
            public string isWorking { get; set; }
            public string DeptName { get; set; }
            public string collegeName { get; set; }
            public string city { get; set; }
            public string gender { get; set; }
            public bool? isDelete { get; set; }
        

    }

}
