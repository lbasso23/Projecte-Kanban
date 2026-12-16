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
    public partial class EditarTasca : Page
    {
        public EditarTasca()
        {
            InitializeComponent();
        }

        // metode per tornar al tauler principal
        private void TornarTauler()
        {
            if (NavigationService != null && NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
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

        // button per desar la tasca
        private void btnDesar_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitol.Text))
            {
                MessageBox.Show("Has d'introduir un títol.");
                txtTitol.Focus();
                return;
            }

            if (rbAlta.IsChecked != true && rbMitja.IsChecked != true && rbBaixa.IsChecked != true)
            {
                MessageBox.Show("Has de seleccionar una prioritat.");
                return;
            }

            // Pendent guardar la tasca a la llista

            TornarTauler();
        }
    }
}
