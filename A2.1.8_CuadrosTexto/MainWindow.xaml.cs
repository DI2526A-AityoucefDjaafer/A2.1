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

namespace A2._1._8_CuadrosTexto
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
		private void Campo_KeyDown(object sender, KeyEventArgs e)
		{
			// Nombre o Apellido → tecla F1
			if (e.Key == Key.F1 && sender is TextBox caja)
			{
				if (caja == txtNombre)
				{
					lblAyudaNombre.Visibility =
						lblAyudaNombre.Visibility == Visibility.Visible ? Visibility.Collapsed : Visibility.Visible;
				}
				else if (caja == txtApellido)
				{
					lblAyudaApellido.Visibility =
						lblAyudaApellido.Visibility == Visibility.Visible ? Visibility.Collapsed : Visibility.Visible;
				}
			}

			// Edad → tecla F2
			if (e.Key == Key.F2 && sender == txtEdad)
			{
				if (int.TryParse(txtEdad.Text, out _))
				{
					lblErrorEdad.Visibility = Visibility.Collapsed;
				}
				else
				{
					lblErrorEdad.Visibility = Visibility.Visible;
				}
			}
		}
	}
}