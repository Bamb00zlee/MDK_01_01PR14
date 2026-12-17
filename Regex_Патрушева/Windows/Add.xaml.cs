using Microsoft.Win32;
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

            // Кем выдан
            if (string.IsNullOrEmpty(Issued.Text) || !Classes.Common.CheckRegex.Match(@"^[а-яА-ЯёЁa-zA-Z0-9\s\-\.\,]+$", Issued.Text))
            {
                MessageBox.Show("Неправильно указано, кем выдан паспорт");
                return;
            }

            // дата
            if (string.IsNullOrEmpty(DateOfIssued.Text) || !Classes.Common.CheckRegex.Match(@"^\d{2}\.\d{2}\.\d{4}$", DateOfIssued.Text))
            {
                MessageBox.Show("Неправильно указана дата выдачи (формат ДД.ММ.ГГГГ)");
                return;
            }

            // код подразделения
            if (string.IsNullOrEmpty(DepartmentCode.Text) || !Classes.Common.CheckRegex.Match(@"^\d{3}-\d{3}$", DepartmentCode.Text))
            {
                MessageBox.Show("Неправильно указан код подразделения (формат XXX-XXX)");
                return;
            }

            // серия номер
            if (string.IsNullOrEmpty(SeriesAndNumber.Text) || !Classes.Common.CheckRegex.Match(@"^\d{4}\s\d{6}$", SeriesAndNumber.Text))
            {
                MessageBox.Show("Неправильно указаны серия и номер (формат 0000 000000)");
                return;
            }

            // дата рождения
            if (string.IsNullOrEmpty(DateOfBirth.Text) || !Classes.Common.CheckRegex.Match(@"^\d{2}\.\d{2}\.\d{4}$", DateOfBirth.Text))
            {
                MessageBox.Show("Неправильно указана дата рождения (формат ДД.ММ.ГГГГ)");
                return;
            }

            //место рождения
            if (string.IsNullOrEmpty(PlaceOfbirth.Text) || !Classes.Common.CheckRegex.Match(@"^[а-яА-ЯёЁa-zA-Z0-9\s\-\.\,]+$", PlaceOfbirth.Text))
            {
                MessageBox.Show("Неправильно указано место рождения");
                return;
            }

            if (EditPassports == null)
            {
                EditPassports = new Classes.Passport();
                MainWindow.init.Passports.Add(EditPassports);
            }

            EditPassports.Name = Name.Text;
            EditPassports.FirstName = FirstName.Text;
            EditPassports.LastName = lastName.Text;
            EditPassports.Issued = Issued.Text;
            EditPassports.DateOfIssued = DateOfIssued.Text;
            EditPassports.DepartmentCode = DepartmentCode.Text;
            EditPassports.SeriesAndNumber = SeriesAndNumber.Text;
            EditPassports.DateOfBirth = DateOfBirth.Text;
            EditPassports.PlaceOfBirth = PlaceOfbirth.Text;
            EditPassports.ImagePath = imagePath;

            MainWindow.init.LoadPassport();
            this.Close();
        }

        private string imagePath = "";
        private void sekect_Foto(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Изображения (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp";

            if (dialog.ShowDialog() == true)
            {
                imagePath = dialog.FileName;
                MessageBox.Show("Фото добавлено!");
            }
        }
    }
}
