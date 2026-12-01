using pr27;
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

namespace StudentAccounting
{
    public partial class AddStudentWindow : Window
    {
        public Student NewStudent { get; private set; }

        public AddStudentWindow()
        {
            InitializeComponent();
        }
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            
            if (int.TryParse(AgeBox.Text, out int age) && double.TryParse(GradeBox.Text.Replace('.', ','), out double grade))
            {
                NewStudent = new Student
                {
                    Name = NameBox.Text,
                    Age = age,
                    Group = GroupBox.Text,
                    Grade = grade,
                    Email = EmailBox.Text
                };

                DialogResult = true; 
            }
            else
            {
                MessageBox.Show("Проверьте правильность ввода возраста и балла!", "Ошибка");
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}