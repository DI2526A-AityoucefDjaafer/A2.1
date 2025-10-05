using System;
using System.Windows;
using System.Windows.Input;

namespace A2._1._2_CalculadoraBasica
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
			InitializeComponent();
		}
		private void txtOperador_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
		{
			string operador = txtOperador.Text.Trim();
			btnCalcular.IsEnabled = operador == "+" || operador == "-" || operador == "*" || operador == "/";
		}

		private void btnCalcular_Click(object sender, RoutedEventArgs e)
		{
			try
			{
				double num1 = Convert.ToDouble(txtNumero1.Text);
				double num2 = Convert.ToDouble(txtNumero2.Text);
				string operador = txtOperador.Text.Trim();
				double resultado = 0;

				switch (operador)
				{
					case "+":
						resultado = num1 + num2;
						break;
					case "-":
						resultado = num1 - num2;
						break;
					case "*":
						resultado = num1 * num2;
						break;
					case "/":
						if (num2 == 0)
							throw new DivideByZeroException("No se puede dividir por cero.");
						resultado = num1 / num2;
						break;
					default:
						throw new Exception("Operador no válido");
				}

				txtResultado.Text = resultado.ToString();
			}
			catch (FormatException)
			{
				MessageBox.Show("Ingrese valores numéricos válidos.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
			}
			catch (DivideByZeroException ex)
			{
				MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}

		private void btnLimpiar_Click(object sender, RoutedEventArgs e)
		{
			txtNumero1.Clear();
			txtNumero2.Clear();
			txtOperador.Clear();
			txtResultado.Clear();
			btnCalcular.IsEnabled = false;
		}

		private void Window_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.Key == Key.Escape)
				btnLimpiar_Click(sender, e);
			else if (e.Key == Key.Enter && btnCalcular.IsEnabled)
				btnCalcular_Click(sender, e);
		}
	}
}