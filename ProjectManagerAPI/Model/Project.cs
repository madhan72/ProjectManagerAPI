namespace ProjectManagerAPI.Model
{
    public class Project
    {
        public int ProjectId { get; set; }
        public string ProjectName { get; set; }
        public string ModuleName { get; set; }
        public string StakeHolder { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public int Status { get; set; } // 0: Not Started, 1: In Progress, 2: Completed
    }
}
