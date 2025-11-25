using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;


namespace WpfInvoiceSimple
{
    public partial class MainWindow : Window
    {
        public ObservableCollection<Item> Items { get; set; } = new ObservableCollection<Item>();


        public MainWindow()
        {
            InitializeComponent();
            GridItems.ItemsSource = Items;
            DatePick.SelectedDate = DateTime.Now;
        }



        private void BtnExport_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtNumber.Text))
            {
                MessageBox.Show("Vyplň číslo faktury.");
                return;
            }


            var sb = new StringBuilder();
            sb.AppendLine("--- FAKTURA ---");
            sb.AppendLine($"Číslo: {TxtNumber.Text}");
            sb.AppendLine($"Datum: {DatePick.SelectedDate:dd.MM.yyyy}");
            sb.AppendLine($"Zákazník: {TxtCustomer.Text}");
            sb.AppendLine();


            sb.AppendLine("Položky:");
            sb.AppendLine("Popis | Množství | Cena/ks | Celkem");


            decimal total = 0;
            foreach (var it in Items)
            {
                decimal t = it.Quantity * it.UnitPrice;
                total += t;
                sb.AppendLine($"{it.Description} | {it.Quantity} | {it.UnitPrice} | {t}");
            }


            sb.AppendLine();
            sb.AppendLine($"CELKEM: {total} Kč");


            var file = $"faktura_{TxtNumber.Text}.txt";
            File.WriteAllText(file, sb.ToString());


            MessageBox.Show($"Faktura uložena do souboru: {file}");
        }
    }


    public class Item
    {
        public string Description { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}