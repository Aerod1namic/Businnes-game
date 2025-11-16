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

namespace BC
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void AboutProgramm_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Компьютерная игра БИЗНЕС-КУРС:МАКСИМУМ.\nАвтор:\n   Ческидов Роман Евгеньевич","О программе", MessageBoxButton.OK);
        }

        private void FirmStatus_Click(object sender, RoutedEventArgs e)
        {
            FirmStatus firmStatus = new FirmStatus();
            firmStatus.Show();
        }


    }
}
