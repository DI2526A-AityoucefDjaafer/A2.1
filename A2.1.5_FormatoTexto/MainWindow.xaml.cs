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

namespace A2._1._5_FormatoTexto
{
    public partial class MainWindow : Window
    {
		public MainWindow()
		{
			InitializeComponent();
		}

		private void AplicarFormato_Click(object sender, RoutedEventArgs e)
		{
			TextoFormateado.Text = EntradaTexto.Text;

			TextoFormateado.FontWeight = CheckNegrita.IsChecked == true ? FontWeights.Bold : FontWeights.Normal;
			TextoFormateado.FontStyle = CheckCursiva.IsChecked == true ? FontStyles.Italic : FontStyles.Normal;

			if ((bool)((RadioButton)FindName("Azul")).IsChecked)
				TextoFormateado.Foreground = Brushes.Blue;
			else if ((bool)((RadioButton)FindName("Rojo")).IsChecked)
				TextoFormateado.Foreground = Brushes.Red;
			else if ((bool)((RadioButton)FindName("Verde")).IsChecked)
				TextoFormateado.Foreground = Brushes.Green;
		}

		private void ColorChanged(object sender, RoutedEventArgs e)
		{
			AplicarFormato_Click(sender, e);
		}
	}
}