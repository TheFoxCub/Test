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
    /// Логика взаимодействия для ClassPage.xaml
    /// </summary>
    public partial class ClassPage : Page
    {
        public ClassPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            Refresh();
        }

        private void TBSearch_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddClassPage(new Class()));
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            var selectedItem = DGClass.SelectedItem as Class;
            if (selectedItem == null)
            {
                MessageBox.Show("Выберите Класс!");
                return;
            }
            else
            {
                NavigationService.Navigate(new AddClassPage(selectedItem));
            }
        }

        private void BtnDel_Click(object sender, RoutedEventArgs e)
        {
            var selectedItem = DGClass.SelectedItem as Class;
            if (selectedItem == null)
            {
                MessageBox.Show("Выберите Класс!");
                return;
            }
            else
            {
                App.DB.Class.Remove(selectedItem);
                App.DB.SaveChanges();
                Refresh();
                MessageBox.Show("Удалено");
            }
        }

        private void Refresh()
        {
            DGClass.ItemsSource = App.DB.Class.ToList();
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
