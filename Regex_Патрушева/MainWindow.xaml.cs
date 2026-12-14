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

namespace Regex_Патрушева
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public List<Classes.Passport> Passports = new List<Classes.Passport>();
        public static MainWindow init;
        public MainWindow()
        {
            InitializeComponent();
            init = this;
        }

        private void Delete(object sender, RoutedEventArgs e)
        {
            if (lv_passport.SelectedIndex > -1)
            {
                Passports.Remove(lv_passport.SelectedItem as Classes.Passport);
                LoadPassport();
            }
            else
                MessageBox.Show("Выберите элемент для удаления");
                
        }

        private void Update(object sender, RoutedEventArgs e)
        {
            if (lv_passport.SelectedIndex > -1)
                new Windows.Add(lv_passport.SelectedItem as Classes.Passport).ShowDialog();
            else
                MessageBox.Show("Выберите элемент для изменения");
        }

        private void Add(object sender, RoutedEventArgs e)
        {
            new Windows.Add(null).ShowDialog();
        }

        public void LoadPassport()
        {
            lv_passport.Items.Clear();
            foreach (Classes.Passport passport in Passports)
                lv_passport.Items.Add(passport);
        }

        private void for_serch(object sender, TextChangedEventArgs e)
        {
            string serch = SearchBox.Text.Trim().ToLower();

            lv_passport.Items.Clear();

            foreach (Classes.Passport passport in Passports)
            {
                string fio = $"{passport.Name} {passport.FirstName} {passport.LastName}".ToLower();

                if (string.IsNullOrEmpty(serch) || fio.Contains(serch))
                    lv_passport.Items.Add(passport);
            }
        }
    }
}
