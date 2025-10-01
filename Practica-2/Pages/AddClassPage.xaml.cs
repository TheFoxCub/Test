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
    /// Логика взаимодействия для AddClassPage.xaml
    /// </summary>
    public partial class AddClassPage : Page
    {
        Class context;
        public AddClassPage(Class clas)
        {
            InitializeComponent();
            context = clas;
            DataContext = context;

        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (context.Id == 0)
                App.DB.Class.Add(context);
            App.DB.SaveChanges();
            NavigationService.GoBack();
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
