using fitness_manager.Data;
using fitness_manager.Views.Pages;
using System;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace fitness_manager
{
    public partial class MainWindow : Window
    {
        private readonly AppDbContext _db;

        // Кешовані сторінки
        private SubscriptionsPage? _subscriptionsPage;
        private PeoplePage? _peoplePage;
        private CatalogPage? _catalogPage;
        private ReportsPage? _reportsPage;

        public MainWindow(AppDbContext db)
        {
            _db = db;
            InitializeComponent();
            Loaded += (_, _) => NavigateTo(nameof(BtnSubscriptions));
        }

        private void BtnSubscriptions_Click(object sender, RoutedEventArgs e)
            => NavigateTo(nameof(BtnSubscriptions));

        private void BtnPeople_Click(object sender, RoutedEventArgs e)
            => NavigateTo(nameof(BtnPeople));

        private void BtnCatalog_Click(object sender, RoutedEventArgs e)
            => NavigateTo(nameof(BtnCatalog));

        private void BtnReports_Click(object sender, RoutedEventArgs e)
            => NavigateTo(nameof(BtnReports));

        private void NavigateTo(string key)
        {
            // Скидаємо стилі всіх кнопок
            BtnSubscriptions.Style = (Style)FindResource("NavButton");
            BtnPeople.Style = (Style)FindResource("NavButton");
            BtnCatalog.Style = (Style)FindResource("NavButton");
            BtnReports.Style = (Style)FindResource("NavButton");

            Page page;
            Button active;

            switch (key)
            {
                case nameof(BtnSubscriptions):
                    _subscriptionsPage ??= new SubscriptionsPage(_db);
                    page = _subscriptionsPage;
                    active = BtnSubscriptions;
                    break;
                case nameof(BtnPeople):
                    _peoplePage ??= new PeoplePage(_db);
                    page = _peoplePage;
                    active = BtnPeople;
                    break;
                case nameof(BtnCatalog):
                    _catalogPage ??= new CatalogPage(_db);
                    page = _catalogPage;
                    active = BtnCatalog;
                    break;
                default:
                    _reportsPage ??= new ReportsPage(_db);
                    page = _reportsPage;
                    active = BtnReports;
                    break;
            }

            active.Style = (Style)FindResource("NavButtonActive");
            MainFrame.Navigate(page);
        }
    }
}