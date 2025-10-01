using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using Practica_2.DataBase;

namespace Practica_2
{
    /// <summary>
    /// Логика взаимодействия для App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static ISRPO_Practika_2Entities DB = new ISRPO_Practika_2Entities();
    }
}
