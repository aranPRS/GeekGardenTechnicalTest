using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace GeekGardenTestEmailRoleKpiAPI.Model
{
    public class KpiModel
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public double Score { get; set; }

        public CompanyModel? Company { get; set; }
    }
}
