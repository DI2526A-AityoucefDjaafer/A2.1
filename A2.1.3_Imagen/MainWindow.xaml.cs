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

namespace A2._1._3_Imagen
{
    public partial class MainWindow : Window
    {
		public MainWindow()
		{
			InitializeComponent();

			cbOpacidad.SelectedIndex = 0;
			cbAjuste.SelectedIndex = 2;
		}

		private void cbOpacidad_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			if (cbOpacidad.SelectedItem is ComboBoxItem item)
			{
				double opacidad = double.Parse(item.Tag.ToString());
				miImagen.Opacity = opacidad;
			}
		}

		private void cbAjuste_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			if (cbAjuste.SelectedItem is ComboBoxItem item)
			{
				miImagen.Stretch = (Stretch)System.Enum.Parse(typeof(Stretch), item.Tag.ToString());
			}
		}
	}
}