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
using System.Text.Encodings.Web;
using System.Runtime.CompilerServices;

namespace Diakok
{

    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<Diak> diakok = new List<Diak>();
        public MainWindow()
        {
            InitializeComponent();
            Load();
        }
        private void Load()
        {
            var diakokstring = File.ReadAllText("diakok.json");
            diakok = JsonSerializer.Deserialize<List<Diak>>(diakokstring);
            dataGrid.ItemsSource = diakok;
        }
        private void Hozzáadás_Click(object sender, RoutedEventArgs e)
        {
            Diak uj= new Diak(new Nev(keresztnevTextBox.Text, vezeteknevTextBox.Text), telefonszamTextBox.Text, emailcimTextBox.Text, int.Parse(zsebpénzTextBox.Text), telefontipusComboBox.Text);
            diakok.Add(uj);
            dataGrid.Items.Refresh();
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
            string fajlba = JsonSerializer.Serialize(diakok, options);
            File.WriteAllText("diakok.json", fajlba);
        }

        private void Módosítás_Click(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem is Diak)
            {
                var d = dataGrid.SelectedItem as Diak;
                d.név.keresztnév = keresztnevTextBox.Text;
                d.név.vezetéknév = vezeteknevTextBox.Text;
                d.telefonszám = telefonszamTextBox.Text;
                d.emailcím = emailcimTextBox.Text;
                d.zsebpénz = int.Parse(zsebpénzTextBox.Text);
                d.telefonTípus = telefontipusComboBox.Text;
                kiiras();
            }
        }
        private void Kivalasztas(object sender, RoutedEventArgs e)
        {
            if(dataGrid.SelectedItem is Diak)
            {
                var d = dataGrid.SelectedItem as Diak;
                keresztnevTextBox.Text = d.név.keresztnév;
                vezeteknevTextBox.Text = d.név.vezetéknév;
                telefonszamTextBox.Text = d.telefonszám;
                emailcimTextBox.Text = d.emailcím;
                zsebpénzTextBox.Text = "" + d.zsebpénz;
                telefontipusComboBox.Text = d.telefonTípus;
            }
        }
        private void kiiras()
        {
            dataGrid.Items.Refresh();
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
            string fajlba = JsonSerializer.Serialize(diakok, options);
            File.WriteAllText("diakok.json", fajlba);
        }
        private void Törlés_Click(object sender, RoutedEventArgs e)
        {
            if(dataGrid.SelectedItem is Diak)
            {
                var d = dataGrid.SelectedItem as Diak;
                diakok.Remove(d);
                kiiras();  
            }

        }
    }
}