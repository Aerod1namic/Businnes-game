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
using System.Windows.Shapes;

namespace BC
{
    public partial class FirmStatus : Window
    {
        
        public FirmStatus()
        {
            InitializeComponent();
        }

        public static void ViewStatus()
        {
            FirmStatusClass fsclass = new FirmStatusClass();
        }
    }

    public class FirmStatusClass
    {
        public int MainResources { get; set; }
        public int YourCapital { get; set; }
    }
}
