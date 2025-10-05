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

namespace Ejercicios_A2._1
{
 
    public partial class MainWindow : Window
    {
		private int numeroSecreto;
		private Random random;
		public MainWindow()
        {
            InitializeComponent();
			random = new Random();
			GenerarNumero();
		}
		private void GenerarNumero()
		{
			numeroSecreto = random.Next(0, 101);
			lblMensaje.Text = "";
			txtNumero.Text = "";
		}

		private void Comprobar_Click(object sender, RoutedEventArgs e)
		{
			if (int.TryParse(txtNumero.Text, out int numero))
			{
				if (numero == numeroSecreto)
				{
					lblMensaje.Text = "¡Felicidades! Has acertado el número.";
				}
				else if (numero < numeroSecreto)
				{
					lblMensaje.Text = "Te has quedado corto.";
				}
				else
				{
					lblMensaje.Text = "Te has pasado.";
				}
			}
			else
			{
				lblMensaje.Text = "Introduce un número válido.";
			}
		}

		private void Reiniciar_Click(object sender, RoutedEventArgs e)
		{
			GenerarNumero();
		}
	}
}