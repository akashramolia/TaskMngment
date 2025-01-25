using System.ComponentModel.DataAnnotations;

namespace TaskMngment.Model
{
    public class CompanyModel
    {
        public int CompanyId { get; set; }
        public required string Name { get; set; }
        public required AddUserModel AspNetUser { get; set; }
    }
}
