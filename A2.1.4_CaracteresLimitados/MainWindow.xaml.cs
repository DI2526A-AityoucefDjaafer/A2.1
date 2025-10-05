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

namespace A2._1._4_CaracteresLimitados
{
    public partial class MainWindow : Window
    {
		private const int MAX_CARACTERES = 140;

		public MainWindow()
		{
			InitializeComponent();
			lblContador.Text = $"{MAX_CARACTERES} caracteres restantes";
		}

		private void txtEntrada_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
		{
			string texto = txtEntrada.Text;

			if (texto.Length > MAX_CARACTERES)
			{
				txtEntrada.Text = texto.Substring(0, MAX_CARACTERES);
				txtEntrada.CaretIndex = txtEntrada.Text.Length;
			}

			int restantes = MAX_CARACTERES - txtEntrada.Text.Length;
			lblContador.Text = $"{restantes} caracteres restantes";

			txtEntrada.IsReadOnly = (restantes == 0);
		}
	}
}