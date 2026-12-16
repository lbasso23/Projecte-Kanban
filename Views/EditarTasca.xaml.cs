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

namespace ProjecteKanban.Views
{
    /// <summary>
    /// Lógica de interacción para EditarTasca.xaml
    /// </summary>
    public partial class EditarTasca : Page
    {
        public EditarTasca()
        {
            InitializeComponent();
        }

        // Button de eliminar tasca
        private void btnEliminar_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult resultat = MessageBox.Show(
                "Segur que vols eliminar aqueta tasca?",
                "Eliminar tasca",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if(resultat == MessageBoxButton.Yes)
            {
                // pendent eliminar tasca

                TornarTauler();
            }   
        }

        // Button per cancel·lar els canvis
        private void btnCancellar_Click(object sender, RoutedEventArgs e)
        {
            TornarTauler();
        }
    }
}
