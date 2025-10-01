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
using Practica_2.DataBase;

namespace Practica_2.Pages
{
    /// <summary>
    /// Логика взаимодействия для MainPage.xaml
    /// </summary>
    public partial class MainPage : Page
    {
        public MainPage()
        {
            InitializeComponent();
            DGComputers.ItemsSource = App.DB.Computers.ToList();
        }

        private void Refresh()
        {
            DGComputers.ItemsSource = App.DB.Computers.ToList();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddPage(new Computers()));
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            var selectedComputers = DGComputers.SelectedItem as Computers;
            if (selectedComputers == null)
            {
                MessageBox.Show("Выберите Компьютер!");
                return;
            }
            NavigationService.Navigate(new AddPage(selectedComputers));
        }

        private void BtnDel_Click(object sender, RoutedEventArgs e)
        {
            var selectedProduct = DGComputers.SelectedItem as Computers;
            if (selectedProduct == null)
            {
                MessageBox.Show("Выберите товар!");
                return;
            }
            App.DB.Computers.Remove(selectedProduct);
            App.DB.SaveChanges();
            Refresh();
            MessageBox.Show("Удалено");
        }

        private void TBSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TBSearch.Text))
            {
                Refresh();
                return;
            }
            DGComputers.ItemsSource = App.DB.Computers.Where(x => x.IpAddress.Contains(TBSearch.Text)).ToList();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            Refresh();
        }

        private void BtnAddClass_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ClassPage());
        }
    }
}
