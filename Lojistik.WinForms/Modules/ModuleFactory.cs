using Lojistik.WinForms.ViewModels;

namespace Lojistik.WinForms.Modules
{
    /// <summary>ViewModel türüne göre ekranı seçer (WPF'teki MainView DataTemplate eşlemesinin karşılığı).</summary>
    public static class ModuleFactory
    {
        public static Control Create(object viewModel) => viewModel switch
        {
            DashboardViewModel vm => new DashboardModule(vm),
            ShipmentPlanningViewModel vm => new ShipmentPlanningModule(vm),
            KanbanViewModel vm => new KanbanModule(vm),
            AIAnalysisViewModel vm => new AIAnalysisModule(vm),
            StatisticsViewModel vm => new StatisticsModule(vm),
            LogsViewModel vm => new LogsModule(vm),
            ProfileViewModel vm => new ProfileModule(vm),
            VehicleManagementViewModel vm => new VehicleManagementModule(vm),
            MusteriYonetimiViewModel vm => new MusteriYonetimiModule(vm),
            SoforYonetimiViewModel vm => new SoforYonetimiModule(vm),
            _ => null
        };
    }
}
