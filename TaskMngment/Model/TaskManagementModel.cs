namespace TaskMngment.Model
{
    public class TaskManagementModel
    {
        public string? Id { get; set; }
        public int TaskId { get; set; }
        public string? TaskNo { get; set; }
        public required string Name { get; set; }
        public string? Description { get; set; }
        public int TaskStatusId { get; set; }
        public int CompanyId { get; set; }
        public string? AssigneeId { get; set; }
        public int PriorityId { get; set; }
        public DateTime? CreatedOn { get; set; }
        public int? CreatedById { get; set; }
        public int? ModifedById { get; set; }
        public DateTime? ModifedOn { get; set; }
    }
}
