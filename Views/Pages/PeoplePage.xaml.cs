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
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace fitness_manager.Views.Pages
{
    public partial class PeoplePage : Page
    {
        private readonly AppDbContext _db;
        private readonly ClientService _clientSvc;
        private readonly TrainerService _trainerSvc;
        private readonly AchievementService _achSvc;

        // ─── Стан клієнтів ─────────────────────────
        private List<Models.Client> _clients = new();
        private bool _clientIsEdit = false;
        private Models.Client? _clientEditing;

        // ─── Стан тренерів ─────────────────────────
        private List<Trainer> _trainers = new();
        private bool _trainerIsEdit = false;
        private Trainer? _trainerEditing;

        // ─── Стан досягнень ─────────────────────────
        private List<Achievement> _achievements = new();
        private bool _achIsEdit = false;
        private Achievement? _achEditing;

        public PeoplePage(AppDbContext db)
        {
            _db = db;
            _clientSvc = new ClientService(db);
            _trainerSvc = new TrainerService(db);
            _achSvc = new AchievementService(db);
            InitializeComponent();
            _ = LoadAllAsync();
        }

        private async System.Threading.Tasks.Task LoadAllAsync()
        {
            _clients = await _clientSvc.GetAllAsync();
            _trainers = await _trainerSvc.GetAllAsync();
            _achievements = await _achSvc.GetAllAsync();

            GridClients.ItemsSource = _clients;
            GridTrainers.ItemsSource = _trainers;
            GridAchievements.ItemsSource = _achievements;

            // Комбо для досягнень
            CboAchClient.ItemsSource = _clients;
            // Комбо спеціалізацій для тренера
            CboTrainerSpecialty.ItemsSource = await _trainerSvc.GetSpecialtiesAsync();
        }

        // ══════════════════════════════════════════════════════
        // CLIENTS
        // ══════════════════════════════════════════════════════
        private void TxtClientSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            var q = TxtClientSearch.Text.Trim().ToLower();
            GridClients.ItemsSource = string.IsNullOrEmpty(q)
                ? _clients
                : _clients.Where(c =>
                    c.FullName.ToLower().Contains(q) ||
                    (c.Phone?.Contains(q) == true) ||
                    (c.Email?.ToLower().Contains(q) == true)).ToList();
        }

        private void GridClients_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var c = GridClients.SelectedItem as Models.Client;
            BtnClientEdit.IsEnabled = c != null;
            BtnClientDelete.IsEnabled = c != null;

            if (c == null) { ClientEmpty.Visibility = Visibility.Visible; ClientDetails.Visibility = Visibility.Collapsed; ClientForm.Visibility = Visibility.Collapsed; return; }
            ShowClientDetails(c);
        }

        private void ShowClientDetails(Models.Client c)
        {
            ClientEmpty.Visibility = Visibility.Collapsed;
            ClientForm.Visibility = Visibility.Collapsed;
            ClientDetails.Visibility = Visibility.Visible;

            DtlClientName.Text = c.FullName;
            DtlClientJoin.Text = $"У клубі з {c.JoinDate:dd.MM.yyyy}";
            DtlClientPhone.Text = c.Phone ?? "—";
            DtlClientEmail.Text = c.Email ?? "—";

            ImgClientDetail.Source = LoadImage(c.PhotoPath);
        }

        private void ShowClientForm(Models.Client? c = null)
        {
            _clientIsEdit = c != null;
            _clientEditing = c;
            TxtClientFormTitle.Text = c != null ? "Редагування клієнта" : "Новий клієнт";

            TxtClientFirst.Text = c?.FirstName ?? "";
            TxtClientLast.Text = c?.LastName ?? "";
            TxtClientPhone.Text = c?.Phone ?? "";
            TxtClientEmail.Text = c?.Email ?? "";
            DpClientJoin.SelectedDate = c?.JoinDate ?? DateTime.Today;
            TxtClientPhoto.Text = c?.PhotoPath ?? "";

            ClientEmpty.Visibility = Visibility.Collapsed;
            ClientDetails.Visibility = Visibility.Collapsed;
            ClientForm.Visibility = Visibility.Visible;
        }

        private void BtnClientAdd_Click(object sender, RoutedEventArgs e)
        {
            GridClients.SelectedItem = null;
            ShowClientForm();
        }
        private void BtnClientEdit_Click(object sender, RoutedEventArgs e)
        {
            if (GridClients.SelectedItem is Models.Client c) ShowClientForm(c);
        }
        private async void BtnClientDelete_Click(object sender, RoutedEventArgs e)
        {
            if (GridClients.SelectedItem is not Models.Client c) return;
            if (MessageBox.Show($"Видалити клієнта {c.FullName}?", "Підтвердження",
                MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;

            await _clientSvc.DeleteAsync(c.Id);
            await LoadAllAsync();
            ClientEmpty.Visibility = Visibility.Visible;
            ClientDetails.Visibility = Visibility.Collapsed;
        }
        private void BtnClientPickPhoto_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog { Filter = "Зображення|*.jpg;*.jpeg;*.png;*.bmp" };
            if (dlg.ShowDialog() != true) return;

            var dest = CopyToAssets(dlg.FileName, "ClientPhotos");
            TxtClientPhoto.Text = dest;
        }
        private async void BtnClientSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtClientFirst.Text) || string.IsNullOrWhiteSpace(TxtClientLast.Text))
            { MessageBox.Show("Введіть ім'я та прізвище.", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning); return; }

            if (_clientIsEdit && _clientEditing != null)
            {
                _clientEditing.FirstName = TxtClientFirst.Text.Trim();
                _clientEditing.LastName = TxtClientLast.Text.Trim();
                _clientEditing.Phone = TxtClientPhone.Text.Trim();
                _clientEditing.Email = TxtClientEmail.Text.Trim();
                _clientEditing.JoinDate = DpClientJoin.SelectedDate ?? DateTime.Today;
                _clientEditing.PhotoPath = TxtClientPhoto.Text.Trim();
                await _clientSvc.UpdateAsync(_clientEditing);
            }
            else
            {
                await _clientSvc.AddAsync(new Models.Client
                {
                    FirstName = TxtClientFirst.Text.Trim(),
                    LastName = TxtClientLast.Text.Trim(),
                    Phone = TxtClientPhone.Text.Trim(),
                    Email = TxtClientEmail.Text.Trim(),
                    JoinDate = DpClientJoin.SelectedDate ?? DateTime.Today,
                    PhotoPath = TxtClientPhoto.Text.Trim()
                });
            }
            await LoadAllAsync();
            ClientEmpty.Visibility = Visibility.Visible;
            ClientForm.Visibility = Visibility.Collapsed;
        }
        private void BtnClientCancel_Click(object sender, RoutedEventArgs e)
        {
            if (GridClients.SelectedItem is Models.Client c) ShowClientDetails(c);
            else ClientEmpty.Visibility = Visibility.Visible;
            ClientForm.Visibility = Visibility.Collapsed;
        }

        // ══════════════════════════════════════════════════════
        // TRAINERS
        // ══════════════════════════════════════════════════════
        private void GridTrainers_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var t = GridTrainers.SelectedItem as Trainer;
            BtnTrainerEdit.IsEnabled = t != null;
            BtnTrainerDelete.IsEnabled = t != null;
            if (t == null) { TrainerEmpty.Visibility = Visibility.Visible; TrainerDetails.Visibility = Visibility.Collapsed; TrainerForm.Visibility = Visibility.Collapsed; return; }
            ShowTrainerDetails(t);
        }

        private void ShowTrainerDetails(Trainer t)
        {
            TrainerEmpty.Visibility = Visibility.Collapsed;
            TrainerForm.Visibility = Visibility.Collapsed;
            TrainerDetails.Visibility = Visibility.Visible;

            DtlTrainerName.Text = t.FullName;
            DtlTrainerSpec.Text = t.Specialty?.Name ?? "Без спеціалізації";
            DtlTrainerPhone.Text = t.Phone ?? "—";
            DtlTrainerEmail.Text = t.Email ?? "—";
            ImgTrainerDetail.Source = LoadImage(t.PhotoPath);
        }

        private void ShowTrainerForm(Trainer? t = null)
        {
            _trainerIsEdit = t != null;
            _trainerEditing = t;
            TxtTrainerFormTitle.Text = t != null ? "Редагування тренера" : "Новий тренер";

            TxtTrainerFirst.Text = t?.FirstName ?? "";
            TxtTrainerLast.Text = t?.LastName ?? "";
            TxtTrainerPhone.Text = t?.Phone ?? "";
            TxtTrainerEmail.Text = t?.Email ?? "";
            TxtTrainerPhoto.Text = t?.PhotoPath ?? "";
            CboTrainerSpecialty.SelectedValue = t?.SpecialtyId;

            TrainerEmpty.Visibility = Visibility.Collapsed;
            TrainerDetails.Visibility = Visibility.Collapsed;
            TrainerForm.Visibility = Visibility.Visible;
        }

        private void BtnTrainerAdd_Click(object sender, RoutedEventArgs e) { GridTrainers.SelectedItem = null; ShowTrainerForm(); }
        private void BtnTrainerEdit_Click(object sender, RoutedEventArgs e) { if (GridTrainers.SelectedItem is Trainer t) ShowTrainerForm(t); }
        private async void BtnTrainerDelete_Click(object sender, RoutedEventArgs e)
        {
            if (GridTrainers.SelectedItem is not Trainer t) return;
            if (MessageBox.Show($"Видалити тренера {t.FullName}?", "Підтвердження", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
            await _trainerSvc.DeleteAsync(t.Id);
            await LoadAllAsync();
            TrainerEmpty.Visibility = Visibility.Visible; TrainerDetails.Visibility = Visibility.Collapsed;
        }
        private void BtnTrainerPickPhoto_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog { Filter = "Зображення|*.jpg;*.jpeg;*.png;*.bmp" };
            if (dlg.ShowDialog() != true) return;
            TxtTrainerPhoto.Text = CopyToAssets(dlg.FileName, "TrainerPhotos");
        }
        private async void BtnTrainerSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtTrainerFirst.Text) || string.IsNullOrWhiteSpace(TxtTrainerLast.Text))
            { MessageBox.Show("Введіть ім'я та прізвище.", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning); return; }

            var specialtyId = (CboTrainerSpecialty.SelectedItem as TrainerSpecialty)?.Id;

            if (_trainerIsEdit && _trainerEditing != null)
            {
                _trainerEditing.FirstName = TxtTrainerFirst.Text.Trim();
                _trainerEditing.LastName = TxtTrainerLast.Text.Trim();
                _trainerEditing.Phone = TxtTrainerPhone.Text.Trim();
                _trainerEditing.Email = TxtTrainerEmail.Text.Trim();
                _trainerEditing.PhotoPath = TxtTrainerPhoto.Text.Trim();
                _trainerEditing.SpecialtyId = specialtyId;
                await _trainerSvc.UpdateAsync(_trainerEditing);
            }
            else
            {
                await _trainerSvc.AddAsync(new Trainer
                {
                    FirstName = TxtTrainerFirst.Text.Trim(),
                    LastName = TxtTrainerLast.Text.Trim(),
                    Phone = TxtTrainerPhone.Text.Trim(),
                    Email = TxtTrainerEmail.Text.Trim(),
                    PhotoPath = TxtTrainerPhoto.Text.Trim(),
                    SpecialtyId = specialtyId
                });
            }
            await LoadAllAsync();
            TrainerEmpty.Visibility = Visibility.Visible; TrainerForm.Visibility = Visibility.Collapsed;
        }
        private void BtnTrainerCancel_Click(object sender, RoutedEventArgs e)
        {
            if (GridTrainers.SelectedItem is Trainer t) ShowTrainerDetails(t);
            else TrainerEmpty.Visibility = Visibility.Visible;
            TrainerForm.Visibility = Visibility.Collapsed;
        }

        // ══════════════════════════════════════════════════════
        // ACHIEVEMENTS
        // ══════════════════════════════════════════════════════
        private void GridAchievements_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var a = GridAchievements.SelectedItem as Achievement;
            BtnAchEdit.IsEnabled = a != null;
            BtnAchDelete.IsEnabled = a != null;
            if (a == null) { AchEmpty.Visibility = Visibility.Visible; AchDetails.Visibility = Visibility.Collapsed; AchForm.Visibility = Visibility.Collapsed; return; }
            ShowAchDetails(a);
        }

        private void ShowAchDetails(Achievement a)
        {
            AchEmpty.Visibility = Visibility.Collapsed;
            AchForm.Visibility = Visibility.Collapsed;
            AchDetails.Visibility = Visibility.Visible;

            DtlAchTitle.Text = a.Title;
            DtlAchClient.Text = a.Client?.FullName ?? "—";
            DtlAchDate.Text = a.Date.ToString("dd.MM.yyyy");
            DtlAchDesc.Text = a.Description ?? "";

            BtnOpenMedia.Visibility = string.IsNullOrWhiteSpace(a.MediaPath)
                ? Visibility.Collapsed : Visibility.Visible;
            BtnOpenMedia.Tag = a.MediaPath;
        }

        private void ShowAchForm(Achievement? a = null)
        {
            _achIsEdit = a != null;
            _achEditing = a;
            TxtAchFormTitle.Text = a != null ? "Редагування досягнення" : "Нове досягнення";

            CboAchClient.SelectedValue = a?.ClientId;
            TxtAchTitle.Text = a?.Title ?? "";
            TxtAchDesc.Text = a?.Description ?? "";
            DpAchDate.SelectedDate = a?.Date ?? DateTime.Today;
            TxtAchMedia.Text = a?.MediaPath ?? "";

            AchEmpty.Visibility = Visibility.Collapsed;
            AchDetails.Visibility = Visibility.Collapsed;
            AchForm.Visibility = Visibility.Visible;
        }

        private void BtnAchAdd_Click(object sender, RoutedEventArgs e) { GridAchievements.SelectedItem = null; ShowAchForm(); }
        private void BtnAchEdit_Click(object sender, RoutedEventArgs e) { if (GridAchievements.SelectedItem is Achievement a) ShowAchForm(a); }
        private async void BtnAchDelete_Click(object sender, RoutedEventArgs e)
        {
            if (GridAchievements.SelectedItem is not Achievement a) return;
            if (MessageBox.Show($"Видалити досягнення «{a.Title}»?", "Підтвердження", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
            await _achSvc.DeleteAsync(a.Id);
            await LoadAllAsync();
            AchEmpty.Visibility = Visibility.Visible; AchDetails.Visibility = Visibility.Collapsed;
        }
        private void BtnAchPickMedia_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog { Filter = "Медіа|*.jpg;*.jpeg;*.png;*.bmp;*.mp4;*.avi;*.mov;*.gif|Всі файли|*.*" };
            if (dlg.ShowDialog() != true) return;
            TxtAchMedia.Text = CopyToAssets(dlg.FileName, "AchievementMedia");
        }
        private async void BtnAchSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtAchTitle.Text) || CboAchClient.SelectedItem == null)
            { MessageBox.Show("Введіть назву та виберіть клієнта.", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning); return; }

            var clientId = ((Models.Client)CboAchClient.SelectedItem).Id;

            if (_achIsEdit && _achEditing != null)
            {
                _achEditing.ClientId = clientId;
                _achEditing.Title = TxtAchTitle.Text.Trim();
                _achEditing.Description = TxtAchDesc.Text.Trim();
                _achEditing.Date = DpAchDate.SelectedDate ?? DateTime.Today;
                _achEditing.MediaPath = TxtAchMedia.Text.Trim();
                await _achSvc.UpdateAsync(_achEditing);
            }
            else
            {
                await _achSvc.AddAsync(new Achievement
                {
                    ClientId = clientId,
                    Title = TxtAchTitle.Text.Trim(),
                    Description = TxtAchDesc.Text.Trim(),
                    Date = DpAchDate.SelectedDate ?? DateTime.Today,
                    MediaPath = TxtAchMedia.Text.Trim()
                });
            }
            await LoadAllAsync();
            AchEmpty.Visibility = Visibility.Visible; AchForm.Visibility = Visibility.Collapsed;
        }
        private void BtnAchCancel_Click(object sender, RoutedEventArgs e)
        {
            if (GridAchievements.SelectedItem is Achievement a) ShowAchDetails(a);
            else AchEmpty.Visibility = Visibility.Visible;
            AchForm.Visibility = Visibility.Collapsed;
        }

        // Відкриття медіа у браузері або медіаплеєрі
        private void BtnOpenMedia_Click(object sender, RoutedEventArgs e)
        {
            var path = (sender as Button)?.Tag as string;
            if (string.IsNullOrWhiteSpace(path)) return;

            try { Process.Start(new ProcessStartInfo(path) { UseShellExecute = true }); }
            catch (Exception ex) { MessageBox.Show($"Не вдалося відкрити: {ex.Message}", "Помилка"); }
        }

        // ══════════════════════════════════════════════════════
        // HELPERS
        // ══════════════════════════════════════════════════════
        private static BitmapImage? LoadImage(string? path)
        {
            if (string.IsNullOrWhiteSpace(path)) return null;
            if (!System.IO.Path.IsPathRooted(path))
            {
                var baseDir = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location)!;
                path = System.IO.Path.Combine(baseDir, path);
            }
            if (!File.Exists(path)) return null;
            try
            {
                var img = new BitmapImage();
                img.BeginInit();
                img.UriSource = new Uri(path, UriKind.Absolute);
                img.CacheOption = BitmapCacheOption.OnLoad;
                img.DecodePixelWidth = 200;
                img.EndInit();
                img.Freeze();
                return img;
            }
            catch { return null; }
        }

        /// <summary>Копіює файл в Assets/subFolder і повертає відносний шлях.</summary>
        private static string CopyToAssets(string srcPath, string subFolder)
        {
            var baseDir = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location)!;
            var destDir = System.IO.Path.Combine(baseDir, "Assets", subFolder);
            Directory.CreateDirectory(destDir);

            var fileName = $"{Guid.NewGuid()}{System.IO.Path.GetExtension(srcPath)}";
            var destPath = System.IO.Path.Combine(destDir, fileName);
            File.Copy(srcPath, destPath, overwrite: true);

            // Повертаємо відносний шлях
            return System.IO.Path.Combine("Assets", subFolder, fileName);
        }
    }
}
