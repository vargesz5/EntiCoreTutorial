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
using Microsoft.EntityFrameworkCore;
using Tour.Data;
using Tour.Dto;
using Tour.Models;

namespace Tour
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            LoadDataGrid();
        }

        public void LoadDataGrid()
        {
            using var db = new TourDbContext();
            var data = db.Versenyzok.Include(x => x.Csapat).Select(x => new VersenyzoDto
            {
                Id = x.Id,
                Nev = x.Nev,
                CsapatNev = x.Csapat.CsapatNev,
                Nemzetiseg = x.Nemzetiseg,
            }).ToList();

            VersenyzoDataGrid.ItemsSource = data;
        }

        private void VersenyzoDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            using var db = new TourDbContext();
            var selected = VersenyzoDataGrid.SelectedItem as VersenyzoDto;
            var otodik = db.Eredmenyek.Where(x => x.Szakasz == 5 && x.VersenyzoId == selected.Id ).Select(x => x.Ido).FirstOrDefault().ToString("HH:mm:ss");
            SzakaszLabel.Content = $" 5. szakasz eredménye: {otodik}";
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            using var db = new TourDbContext();
            var Csapatok = db.Csapatok.Select(x =>  $"{x.CsapatNev}: {x.Versenyzok.Count()} fő").ToList();
            ListBoxData.ItemsSource= Csapatok;
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            using var db = new TourDbContext();
            var hun = db.Versenyzok.Include(x=>x.Csapat).Where(x => x.Nemzetiseg == "HUN").Count().ToString();
            MessageBox.Show(hun);
        }
    }
}