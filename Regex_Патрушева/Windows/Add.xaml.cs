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
using System.Windows.Shapes;

namespace Regex_Патрушева.Windows
{
    /// <summary>
    /// Логика взаимодействия для Add.xaml
    /// </summary>
    public partial class Add : Window
    {
        public Classes.Passport EditPassports;
        public Add(Classes.Passport EditPassports)
        {
            InitializeComponent();

            if (EditPassports != null)
            {
                Name.Text = EditPassports.Name;
                FirstName.Text = EditPassports.FirstName;
                lastName.Text = EditPassports.LastName;
                Issued.Text = EditPassports.Issued;
                DateOfIssued.Text = EditPassports.DateOfIssued;
                DepartmentCode.Text = EditPassports.DepartmentCode;
                SeriesAndNumber.Text = EditPassports.SeriesAndNumber;
                DateOfBirth.Text = EditPassports.DateOfBirth;
                PlaceOfbirth.Text = EditPassports.PlaceOfBirth;

                this.EditPassports = EditPassports;
                BtnAdd.Content = "Изменить";
            }
        }

        private void AddPassport(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(Name.Text) || !Classes.Common.CheckRegex.Match("^[а-яА-Я]*$", Name.Text))
            {
                MessageBox.Show("Не правильно указано имя пользователя");
                return;
            }

            if (string.IsNullOrEmpty(FirstName.Text) || !Classes.Common.CheckRegex.Match("^[а-яА-Я]*$", FirstName.Text))
            {
                MessageBox.Show("Не правильно указано фамилия пользователя");
                return;
            }

            if (string.IsNullOrEmpty(lastName.Text) || !Classes.Common.CheckRegex.Match("^[а-яА-Я]*$", lastName.Text))
            {
                MessageBox.Show("Не правильно указано отчество пользователя");
                return;
            }

            if (EditPassports == null)
            {
                EditPassports = new Classes.Passport();
                MainWindow.init.Passports.Add(EditPassports);
            }

            Name.Text = EditPassports.Name;
            FirstName.Text = EditPassports.FirstName;
            lastName.Text = EditPassports.LastName;
            Issued.Text = EditPassports.Issued;
            DateOfIssued.Text = EditPassports.DateOfIssued;
            DepartmentCode.Text = EditPassports.DepartmentCode;
            SeriesAndNumber.Text = EditPassports.SeriesAndNumber;
            DateOfBirth.Text = EditPassports.DateOfBirth;
            PlaceOfbirth.Text = EditPassports.PlaceOfBirth;

            MainWindow.init.LoadPassport();
            this.Close();
        }
    }
}
