using System.IO;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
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

        private void jsonbeMent(object sender, RoutedEventArgs e) {
            var options = new JsonSerializerOptions { 
                    WriteIndented=true,
                     Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };

            string fajlba = JsonSerializer.Serialize<List<Diak>>(diakok);

            File.WriteAllText("diakok.json", fajlba);
        }

        private void hozzaadas(object sender, RoutedEventArgs e)
        {

            try
            {
                Nev nev = new Nev(knev.Text, vnev.Text);
                Diak ujDiak = new Diak(nev, tel.Text, email.Text, int.Parse(zspenz.Text), teltipus.SelectedValue.ToString());

                diakok.Add(ujDiak);

                dataGrid.Items.Refresh();
                jsonbeMent(sender, e);



            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);

            }
        }


        private void torles(object sender, RoutedEventArgs e)
        {
            try
            {
                if (dataGrid.SelectedItem is Diak)
                {
                    diakok.Remove((Diak)dataGrid.SelectedItem);
                }
                dataGrid.Items.Refresh();

                jsonbeMent(sender, e);
            }


            catch (Exception ex) {
                MessageBox.Show(ex.Message, "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }




        private void valtas(object sender, RoutedEventArgs e) {
            if (dataGrid.SelectedItem is Diak) {
                Diak diak = (Diak)dataGrid.SelectedItem;

                vnev.Text = diak.név.vezetéknév;

                knev.Text = diak.név.keresztnév;

                tel.Text = diak.telefonszám;

                email.Text = diak.emailcím;

                zspenz.Text = diak.zsebpénz.ToString();

                teltipus.Text = diak.telefonTípus.ToString();

            }
        }

        private void modositas(object sender, RoutedEventArgs e) {
            torles(sender, e);

            hozzaadas(sender, e);
        }

    }
}