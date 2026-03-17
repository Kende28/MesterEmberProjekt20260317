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

namespace MesterEmberProjekt
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Adatbazis adatbazis = new Adatbazis();
        List<Mesterember> mesteremberek = new List<Mesterember>();
        List<Burkolo> burkolok = new List<Burkolo>();
        List<VizvezetekSzerelo> vizvezetekSzerelok = new List<VizvezetekSzerelo>();
        public MainWindow()
        {
            InitializeComponent();

            mesteremberek = adatbazis.Beolvasas();
            dgMesteremberek.ItemsSource = mesteremberek;
            btnTipus.Content = "Burkolók";
        }

        private void btnTipus_Click(object sender, RoutedEventArgs e)
        {
            if (btnTipus.Content == "Burkolók")
            {
                btnTipus.Content = "Vízvezeték szerelők";
                vizvezetekSzerelok = mesteremberek.OfType<VizvezetekSzerelo>().ToList();
                dgMesteremberek.ItemsSource = vizvezetekSzerelok;
            }
            else
            {
                btnTipus.Content = "Burkolók";
                burkolok = mesteremberek.OfType<Burkolo>().ToList();
                dgMesteremberek.ItemsSource = burkolok;
            }
        }

        private void btnOssz_Click(object sender, RoutedEventArgs e)
        {
            dgMesteremberek.ItemsSource = mesteremberek;
        }

        private void nap_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            lblNap.Content = $"{nap.Value}";
        }

        private void btnRendel_Click(object sender, RoutedEventArgs e)
        {
            if (dgMesteremberek.SelectedItem.GetType() == typeof(Burkolo))
            {
                Burkolo selectedBurkolo = dgMesteremberek.SelectedItem as Burkolo;

                if (selectedBurkolo.MunkatVallal((int)nap.Value))
                {  
                    adatbazis.Modosit("Burkoló", (int)nap.Value, selectedBurkolo.Nev);
                }
            }
            else if (dgMesteremberek.SelectedItem.GetType() == typeof(VizvezetekSzerelo))
            {
                VizvezetekSzerelo selectedVizvezetekSzerelo = dgMesteremberek.SelectedItem as VizvezetekSzerelo;

                adatbazis.Modosit("VízvezetékSzerelő", (int)nap.Value, selectedVizvezetekSzerelo.Nev);
            }
        }

        private void btnSzabad_Click(object sender, RoutedEventArgs e)
        {
            burkolok = mesteremberek.OfType<Burkolo>().ToList();
            Burkolo legszabadabb = burkolok.OrderByDescending(b => b.OsszesSzabadnap()).FirstOrDefault();

            MessageBox.Show($"A legtöb szabadnappal rendelkező burkoló: {legszabadabb?.Nev}, szabad napok száma: {legszabadabb?.OsszesSzabadnap()}");
        }
    }
}