namespace TaskMngment.Model
{
    public class AspNetUserModel
    {
        public string? Id { get; set; }
        public int StatusId { get; set; }
        public string? RoleId { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public string FullName => FirstName + " " + LastName;
        public string? UserName { get; set; }
        public DateTime? LastLoggedOn { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string? CreatedById { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public string? ModifiedById { get; set; }
        public int? CompanyId { get; set; }
    }

    public class AddUserModel : AspNetUserModel
    {
        public required string Password { get; set; }

    }
}
