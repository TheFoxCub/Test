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
    /// Логика взаимодействия для AddPage.xaml
    /// </summary>
    public partial class AddPage : Page
    {
        Computers context;
        public AddPage(Computers computers)
        {
            InitializeComponent();
            CbClass.ItemsSource = App.DB.Class.ToList();
            CbCondition.ItemsSource = App.DB.Condition.ToList();
            context = computers;
            DataContext = context;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if(context.Id == 0)
                App.DB.Computers.Add(context);
            App.DB.SaveChanges();
            NavigationService.GoBack();
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
