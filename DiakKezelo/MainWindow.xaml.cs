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
using System.IO;
using System.Text.Json;
namespace DiakKezelo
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

        public class Nev {
            public string keresztnév { get; set;}
            public string vezetéknév { get; set;}

            public Nev(string keresztnév, string vezetéknév) {
                this.keresztnév = keresztnév;
                this.vezetéknév = vezetéknév;
            }

            public override string? ToString()
            {
                return this.vezetéknév + " " + this.keresztnév;
            }

        };
        public class Diak {
            public Nev név{ get; set; }
            public string telefonszám { get; set; }
            public string emailcím { get; set; }
            public int zsebpénz { get; set; }
            public string telefonTípus { get; set; }

            public Diak(Nev név, string telefonszám, string emailcím, int zsebpénz, string telefonTípus) {
                this.név = név;
                this.telefonszám = telefonszám;
                this.emailcím = emailcím;
                this.zsebpénz = zsebpénz;
                this.telefonTípus = telefonTípus;
            }
        };

        List<Diak> diakok;

        private void beolvas(object sender, RoutedEventArgs e) {
            string jsonFile = File.ReadAllText("diakok.json");

            diakok = JsonSerializer.Deserialize<List<Diak>>(jsonFile);

            dataGrid.ItemsSource =diakok;

        }
    }
}