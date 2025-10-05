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

namespace A2._1._7_TamanyoTexto
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
		private void CambiarTamano(object sender, RoutedEventArgs e)
		{
			if (sender is RadioButton boton && boton.Tag is string tagValue)
			{
				if (double.TryParse(tagValue, out double nuevoTamano))
				{
					txtEjemplo.FontSize = nuevoTamano;
				}
			}
		}
	}
}