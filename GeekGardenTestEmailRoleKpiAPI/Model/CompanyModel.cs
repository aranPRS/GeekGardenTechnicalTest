namespace GeekGardenTestEmailRoleKpiAPI.Model
{
    public class CompanyModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public ICollection<KpiModel> Kpis { get; set; } = new List<KpiModel>();
    }
}
