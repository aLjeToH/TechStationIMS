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

namespace TechStationIMS.WPF.MVVM.View.Modal
{
    /// <summary>
    /// Логика взаимодействия для AddPartFormView.xaml
    /// </summary>
    public partial class AddPartFormView : UserControl
    {
        public AddPartFormView()
        {
            InitializeComponent();
        }

        public void ShowOverlay()
        {
            Overlay.Visibility = Visibility.Visible;
        }

        public void HideOverlay()
        {
            Overlay.Visibility = Visibility.Collapsed;
        }
    }
}
