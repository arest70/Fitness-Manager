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

namespace fitness_manager.Views.Pages
{
    public partial class CatalogPage : Page
    {
        private readonly AppDbContext _db;
        private readonly TrainerService _trainerSvc;
        private readonly SubscriptionService _subSvc;

        private bool _specIsEdit = false;
        private TrainerSpecialty? _specEditing;

        private bool _planIsEdit = false;
        private SubscriptionPlan? _planEditing;

        public CatalogPage(AppDbContext db)
        {
            _db = db;
            _trainerSvc = new TrainerService(db);
            _subSvc = new SubscriptionService(db);
            InitializeComponent();
            _ = LoadAsync();
        }

        private async System.Threading.Tasks.Task LoadAsync()
        {
            GridSpec.ItemsSource = await _trainerSvc.GetSpecialtiesAsync();
            GridPlans.ItemsSource = await _subSvc.GetPlansAsync();
        }

        // ══════════════════════════════════════════════════════
        // SPECIALTIES
        // ══════════════════════════════════════════════════════
        private void GridSpec_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var s = GridSpec.SelectedItem as TrainerSpecialty;
            BtnSpecEdit.IsEnabled = s != null;
            BtnSpecDelete.IsEnabled = s != null;
            if (s == null) { SpecEmpty.Visibility = Visibility.Visible; SpecDetails.Visibility = Visibility.Collapsed; SpecForm.Visibility = Visibility.Collapsed; return; }
            ShowSpecDetails(s);
        }

        private void ShowSpecDetails(TrainerSpecialty s)
        {
            SpecEmpty.Visibility = Visibility.Collapsed;
            SpecForm.Visibility = Visibility.Collapsed;
            SpecDetails.Visibility = Visibility.Visible;
            DtlSpecName.Text = s.Name;
            DtlSpecDesc.Text = s.Description ?? "—";
        }

        private void ShowSpecForm(TrainerSpecialty? s = null)
        {
            _specIsEdit = s != null;
            _specEditing = s;
            TxtSpecFormTitle.Text = s != null ? "Редагування спеціалізації" : "Нова спеціалізація";
            TxtSpecName.Text = s?.Name ?? "";
            TxtSpecDesc.Text = s?.Description ?? "";
            SpecEmpty.Visibility = Visibility.Collapsed; SpecDetails.Visibility = Visibility.Collapsed; SpecForm.Visibility = Visibility.Visible;
        }

        private void BtnSpecAdd_Click(object sender, RoutedEventArgs e) { GridSpec.SelectedItem = null; ShowSpecForm(); }
        private void BtnSpecEdit_Click(object sender, RoutedEventArgs e) { if (GridSpec.SelectedItem is TrainerSpecialty s) ShowSpecForm(s); }
        private async void BtnSpecDelete_Click(object sender, RoutedEventArgs e)
        {
            if (GridSpec.SelectedItem is not TrainerSpecialty s) return;
            if (MessageBox.Show($"Видалити спеціалізацію «{s.Name}»?", "Підтвердження", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
            await _trainerSvc.DeleteSpecialtyAsync(s.Id);
            await LoadAsync();
            SpecEmpty.Visibility = Visibility.Visible; SpecDetails.Visibility = Visibility.Collapsed;
        }
        private async void BtnSpecSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtSpecName.Text))
            { MessageBox.Show("Введіть назву спеціалізації.", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning); return; }

            if (_specIsEdit && _specEditing != null)
            {
                _specEditing.Name = TxtSpecName.Text.Trim();
                _specEditing.Description = TxtSpecDesc.Text.Trim();
                await _trainerSvc.UpdateSpecialtyAsync(_specEditing);
            }
            else
            {
                await _trainerSvc.AddSpecialtyAsync(new TrainerSpecialty
                {
                    Name = TxtSpecName.Text.Trim(),
                    Description = TxtSpecDesc.Text.Trim()
                });
            }
            await LoadAsync();
            SpecEmpty.Visibility = Visibility.Visible; SpecForm.Visibility = Visibility.Collapsed;
        }
        private void BtnSpecCancel_Click(object sender, RoutedEventArgs e)
        {
            if (GridSpec.SelectedItem is TrainerSpecialty s) ShowSpecDetails(s);
            else SpecEmpty.Visibility = Visibility.Visible;
            SpecForm.Visibility = Visibility.Collapsed;
        }

        // ══════════════════════════════════════════════════════
        // PLANS
        // ══════════════════════════════════════════════════════
        private void GridPlans_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var p = GridPlans.SelectedItem as SubscriptionPlan;
            BtnPlanEdit.IsEnabled = p != null;
            BtnPlanDelete.IsEnabled = p != null;
            if (p == null) { PlanEmpty.Visibility = Visibility.Visible; PlanDetails.Visibility = Visibility.Collapsed; PlanForm.Visibility = Visibility.Collapsed; return; }
            ShowPlanDetails(p);
        }

        private void ShowPlanDetails(SubscriptionPlan p)
        {
            PlanEmpty.Visibility = Visibility.Collapsed;
            PlanForm.Visibility = Visibility.Collapsed;
            PlanDetails.Visibility = Visibility.Visible;
            DtlPlanName.Text = p.Name;
            DtlPlanPrice.Text = $"{p.Price:N2} грн";
            DtlPlanDays.Text = $"{p.DurationDays} днів";
            DtlPlanDesc.Text = p.Description ?? "—";
        }

        private void ShowPlanForm(SubscriptionPlan? p = null)
        {
            _planIsEdit = p != null;
            _planEditing = p;
            TxtPlanFormTitle.Text = p != null ? "Редагування плану" : "Новий план";
            TxtPlanName.Text = p?.Name ?? "";
            TxtPlanDays.Text = p?.DurationDays.ToString() ?? "";
            TxtPlanPrice.Text = p?.Price.ToString("N2") ?? "";
            TxtPlanDesc.Text = p?.Description ?? "";
            PlanEmpty.Visibility = Visibility.Collapsed; PlanDetails.Visibility = Visibility.Collapsed; PlanForm.Visibility = Visibility.Visible;
        }

        private void BtnPlanAdd_Click(object sender, RoutedEventArgs e) { GridPlans.SelectedItem = null; ShowPlanForm(); }
        private void BtnPlanEdit_Click(object sender, RoutedEventArgs e) { if (GridPlans.SelectedItem is SubscriptionPlan p) ShowPlanForm(p); }
        private async void BtnPlanDelete_Click(object sender, RoutedEventArgs e)
        {
            if (GridPlans.SelectedItem is not SubscriptionPlan p) return;
            if (MessageBox.Show($"Видалити план «{p.Name}»?", "Підтвердження", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
            await _subSvc.DeletePlanAsync(p.Id);
            await LoadAsync();
            PlanEmpty.Visibility = Visibility.Visible; PlanDetails.Visibility = Visibility.Collapsed;
        }
        private async void BtnPlanSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtPlanName.Text))
            { MessageBox.Show("Введіть назву плану.", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            if (!int.TryParse(TxtPlanDays.Text, out var days) || days <= 0)
            { MessageBox.Show("Введіть коректну кількість днів.", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            if (!decimal.TryParse(TxtPlanPrice.Text.Replace(',', '.'), System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out var price) || price < 0)
            { MessageBox.Show("Введіть коректну ціну.", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning); return; }

            if (_planIsEdit && _planEditing != null)
            {
                _planEditing.Name = TxtPlanName.Text.Trim();
                _planEditing.DurationDays = days;
                _planEditing.Price = price;
                _planEditing.Description = TxtPlanDesc.Text.Trim();
                await _subSvc.UpdatePlanAsync(_planEditing);
            }
            else
            {
                await _subSvc.AddPlanAsync(new SubscriptionPlan
                {
                    Name = TxtPlanName.Text.Trim(),
                    DurationDays = days,
                    Price = price,
                    Description = TxtPlanDesc.Text.Trim()
                });
            }
            await LoadAsync();
            PlanEmpty.Visibility = Visibility.Visible; PlanForm.Visibility = Visibility.Collapsed;
        }
        private void BtnPlanCancel_Click(object sender, RoutedEventArgs e)
        {
            if (GridPlans.SelectedItem is SubscriptionPlan p) ShowPlanDetails(p);
            else PlanEmpty.Visibility = Visibility.Visible;
            PlanForm.Visibility = Visibility.Collapsed;
        }
    }
}