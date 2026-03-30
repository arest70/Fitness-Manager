using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using fitness_manager.Data;
using fitness_manager.Services;
using System;
using System.Collections.Generic;
using System.Linq;

namespace fitness_manager.Views.Pages
{
    public partial class ReportsPage : Page
    {
        private readonly AppDbContext _db;
        private readonly SubscriptionService _subSvc;
        private readonly TrainerService _trainerSvc;
        private readonly ClientService _clientSvc;
        private readonly StatisticsService _statSvc;

        public ReportsPage(AppDbContext db)
        {
            _db = db;
            _subSvc = new SubscriptionService(db);
            _trainerSvc = new TrainerService(db);
            _clientSvc = new ClientService(db);
            _statSvc = new StatisticsService(db);
            InitializeComponent();
            _ = LoadAllAsync();
        }

        private async System.Threading.Tasks.Task LoadAllAsync()
        {
            await LoadExpiringAsync();
            await LoadTopTrainersAsync();
            await LoadOldestAsync();
            await LoadStatsAsync();
        }

        // ─── Абонементи що закінчуються ────────────────────
        private async System.Threading.Tasks.Task LoadExpiringAsync()
        {
            var items = await _subSvc.GetExpiringSoonAsync();
            GridExpiring.ItemsSource = items;
        }

        private void BtnRefreshExpiring_Click(object sender, RoutedEventArgs e)
            => _ = LoadExpiringAsync();

        // ─── Топ тренери ────────────────────────────────────
        private async System.Threading.Tasks.Task LoadTopTrainersAsync()
        {
            var raw = await _trainerSvc.GetTopByClientsAsync(20);
            GridTopTrainers.ItemsSource = raw.Select((x, i) => new
            {
                Rank = i + 1,
                TrainerName = x.Trainer.FullName,
                Specialty = x.Trainer.Specialty?.Name ?? "—",
                ClientCount = x.ClientCount
            }).ToList();
        }

        private void BtnRefreshTopTrainers_Click(object sender, RoutedEventArgs e)
            => _ = LoadTopTrainersAsync();

        // ─── Найстаріші клієнти ──────────────────────────────
        private async System.Threading.Tasks.Task LoadOldestAsync()
        {
            var clients = await _clientSvc.GetOldestAsync(20);
            GridOldest.ItemsSource = clients.Select((c, i) => new
            {
                Rank = i + 1,
                c.FullName,
                c.Phone,
                c.JoinDate,
                YearsInClub = FormatStazh(c.JoinDate)
            }).ToList();
        }

        private void BtnRefreshOldest_Click(object sender, RoutedEventArgs e)
            => _ = LoadOldestAsync();

        // ─── Статистика ─────────────────────────────────────
        private async System.Threading.Tasks.Task LoadStatsAsync()
        {
            GridStats.ItemsSource = await _statSvc.GetStatsAsync();
        }

        private void BtnRefreshStats_Click(object sender, RoutedEventArgs e)
            => _ = LoadStatsAsync();

        // ─── Helper ─────────────────────────────────────────
        private static string FormatStazh(DateTime joinDate)
        {
            var span = DateTime.Today - joinDate;
            var years = (int)(span.Days / 365.25);
            var months = (int)((span.Days % 365.25) / 30);
            if (years > 0) return $"{years} р. {months} міс.";
            if (months > 0) return $"{months} міс.";
            return $"{span.Days} дн.";
        }
    }
}
