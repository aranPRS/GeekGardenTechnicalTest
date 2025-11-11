using System.Net.Http.Json;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace GeekGardenTestKPIChart.Pages
{
    public partial class Home
    {
        [Inject]
        public HttpClient Http { get; set; } = default!;

        [Inject]
        public IJSRuntime JS { get; set; } = default!;

        public class KpiSummary
        {
            public string Company { get; set; } = string.Empty;
            public double AverageKpi { get; set; }
        }

        private List<KpiSummary>? summary;

        protected override async Task OnInitializedAsync()
        {
            var request = new HttpRequestMessage(HttpMethod.Get, "api/kpi-summary");
            request.Headers.Add("X-User-Email", "mona.managerella@gmail.com");

            var response = await Http.SendAsync(request);
            response.EnsureSuccessStatusCode();

            summary = await response.Content.ReadFromJsonAsync<List<KpiSummary>>();
            StateHasChanged(); 
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (summary != null && summary.Any())
            {
                await JS.InvokeVoidAsync("renderKpiChart",
                    summary.Select(x => x.Company).ToArray(),
                    summary.Select(x => x.AverageKpi).ToArray());
            }
        }
    }
}
