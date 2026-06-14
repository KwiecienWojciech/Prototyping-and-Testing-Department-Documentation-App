namespace PrototypingAndTestingRotoDST.Application.Projects.Queries.GetAllProjects
{
    public class ProjectDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = default!;
        public string CostCenter { get; set; } = default!;
    }
}
