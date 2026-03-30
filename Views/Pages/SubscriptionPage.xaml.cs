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
using fitness_manager.Models;
using fitness_manager.Services;
using System;
using System.Collections.Generic;
using System.Linq;

namespace fitness_manager.Views.Pages
{
    public partial class SubscriptionsPage : Page
    {
        private readonly AppDbContext _db;
        private readonly SubscriptionService _svc;
        private readonly ClientService _clientSvc;
        private readonly TrainerService _trainerSvc;

        private List<Subscription> _all = new();
        private bool _isEdit = false;
        private Subscription? _editing;

        public SubscriptionsPage(AppDbContext db)
        {
            _db = db;
            _svc = new SubscriptionService(db);
            _clientSvc = new ClientService(db);
            _trainerSvc = new TrainerService(db);
            InitializeComponent();
            _ = LoadAsync();
        }

        private async System.Threading.Tasks.Task LoadAsync()
        {
            _all = await _svc.GetAllAsync();
            ApplyFilter();

            // Завантажуємо комбо-списки
            CboClient.ItemsSource = await _clientSvc.GetAllAsync();
            CboTrainer.ItemsSource = await _trainerSvc.GetAllAsync();
            CboPlan.ItemsSource = await _svc.GetPlansAsync();
        }

        private void ApplyFilter()
        {
            var q = TxtSearch.Text.Trim().ToLower();
            Grid.ItemsSource = string.IsNullOrEmpty(q)
                ? _all
                : _all.Where(s =>
                    (s.Client?.FullName.ToLower().Contains(q) == true) ||
                    (s.Trainer?.FullName.ToLower().Contains(q) == true) ||
                    (s.Plan?.Name.ToLower().Contains(q) == true)).ToList();

            TxtCount.Text = $"({(Grid.ItemsSource as System.Collections.IList)?.Count ?? 0})";
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilter();

        private void Grid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var sub = Grid.SelectedItem as Subscription;
            BtnEdit.IsEnabled = sub != null;
            BtnDelete.IsEnabled = sub != null;

            if (sub == null) { ShowEmpty(); return; }

            ShowDetails(sub);
        }

        // ─── ПОКАЗ панелей ─────────────────────────────
        private void ShowEmpty()
        {
            PanelEmpty.Visibility = Visibility.Visible;
            PanelForm.Visibility = Visibility.Collapsed;
            PanelDetails.Visibility = Visibility.Collapsed;
        }

        private void ShowDetails(Subscription s)
        {
            PanelEmpty.Visibility = Visibility.Collapsed;
            PanelForm.Visibility = Visibility.Collapsed;
            PanelDetails.Visibility = Visibility.Visible;

            DtlClient.Text = s.Client?.FullName ?? "—";
            DtlTrainer.Text = s.Trainer?.FullName ?? "—";
            DtlPlan.Text = s.Plan?.Name ?? "—";
            DtlPrice.Text = s.Plan != null ? $"{s.Plan.Price:N2} грн" : "—";
            DtlStart.Text = s.StartDate.ToString("dd.MM.yyyy");
            DtlEnd.Text = s.EndDate.ToString("dd.MM.yyyy");
            DtlNotes.Text = s.Notes ?? "";

            DtlStatus.Text = s.StatusText;
            DtlStatus.Foreground = s.IsActive
                ? (s.IsExpiringSoon
                    ? (SolidColorBrush)FindResource("AccentBrush")
                    : (SolidColorBrush)FindResource("SuccessBrush"))
                : (SolidColorBrush)FindResource("DangerBrush");
        }

        private void ShowForm(Subscription? sub = null)
        {
            _isEdit = sub != null;
            _editing = sub;

            TxtFormTitle.Text = _isEdit ? "Редагування абонементу" : "Новий абонемент";

            if (_isEdit && sub != null)
            {
                CboClient.SelectedValue = sub.ClientId;
                CboTrainer.SelectedValue = sub.TrainerId;
                CboPlan.SelectedValue = sub.PlanId;
                DpStart.SelectedDate = sub.StartDate;
                DpEnd.SelectedDate = sub.EndDate;
                TxtNotes.Text = sub.Notes ?? "";
            }
            else
            {
                CboClient.SelectedIndex = -1;
                CboTrainer.SelectedIndex = -1;
                CboPlan.SelectedIndex = -1;
                DpStart.SelectedDate = DateTime.Today;
                DpEnd.SelectedDate = null;
                TxtNotes.Text = "";
            }

            PanelEmpty.Visibility = Visibility.Collapsed;
            PanelDetails.Visibility = Visibility.Collapsed;
            PanelForm.Visibility = Visibility.Visible;
        }

        // ─── КНОПКИ ────────────────────────────────────
        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            Grid.SelectedItem = null;
            ShowForm();
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (Grid.SelectedItem is Subscription s) ShowForm(s);
        }

        private async void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (Grid.SelectedItem is not Subscription s) return;
            var r = MessageBox.Show($"Видалити абонемент #{s.Id}?", "Підтвердження",
                                    MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (r != MessageBoxResult.Yes) return;

            await _svc.DeleteAsync(s.Id);
            await LoadAsync();
            ShowEmpty();
        }

        private async void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (CboClient.SelectedItem is not Client client ||
                CboTrainer.SelectedItem is not Trainer trainer ||
                CboPlan.SelectedItem is not SubscriptionPlan plan ||
                DpStart.SelectedDate is not DateTime start ||
                DpEnd.SelectedDate is not DateTime end)
            {
                MessageBox.Show("Заповніть усі обов'язкові поля.", "Помилка",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (end < start)
            {
                MessageBox.Show("Дата закінчення не може бути раніше дати початку.", "Помилка",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_isEdit && _editing != null)
            {
                _editing.ClientId = client.Id;
                _editing.TrainerId = trainer.Id;
                _editing.PlanId = plan.Id;
                _editing.StartDate = start;
                _editing.EndDate = end;
                _editing.Notes = TxtNotes.Text.Trim();
                await _svc.UpdateAsync(_editing);
            }
            else
            {
                var sub = new Subscription
                {
                    ClientId = client.Id,
                    TrainerId = trainer.Id,
                    PlanId = plan.Id,
                    StartDate = start,
                    EndDate = end,
                    Notes = TxtNotes.Text.Trim()
                };
                await _svc.AddAsync(sub);
            }

            await LoadAsync();
            ShowEmpty();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            if (Grid.SelectedItem is Subscription s) ShowDetails(s);
            else ShowEmpty();
        }

        // Автоматичне встановлення EndDate на основі плану
        private void CboPlan_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CboPlan.SelectedItem is SubscriptionPlan plan)
            {
                TxtPlanInfo.Text = $"{plan.DurationDays} днів · {plan.Price:N2} грн";
                if (DpStart.SelectedDate.HasValue)
                    DpEnd.SelectedDate = DpStart.SelectedDate.Value.AddDays(plan.DurationDays);
            }
            else TxtPlanInfo.Text = "";
        }

        private void DpStart_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CboPlan.SelectedItem is SubscriptionPlan plan && DpStart.SelectedDate.HasValue)
                DpEnd.SelectedDate = DpStart.SelectedDate.Value.AddDays(plan.DurationDays);
        }
    }
}

