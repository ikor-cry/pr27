using StudentAccounting;
using System.Collections.ObjectModel;
using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using System.Windows;
namespace pr27
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private ObservableCollection<Student> students = new ObservableCollection<Student>();
        private const string FilePath = "students.json";

        public MainWindow()
        {
            InitializeComponent();
            StudentsGrid.ItemsSource = students;
        }
        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            AddStudentWindow addWindow = new AddStudentWindow();
            if (addWindow.ShowDialog() == true)
            {
                students.Add(addWindow.NewStudent);
            }
        }


        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (StudentsGrid.SelectedItem is Student selectedStudent)
            {
                var result = MessageBox.Show($"Удалить студента {selectedStudent.Name}?",
                                             "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    students.Remove(selectedStudent);
                }
            }
            else
            {
                MessageBox.Show("Сначала выберите студента в таблице!", "Внимание");
            }
        }

        
        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
            };

            string json = JsonSerializer.Serialize(students, options);
            File.WriteAllText(FilePath, json);
            MessageBox.Show("Данные успешно сохранены в students.json!", "Сохранение");
        }

     
        private void LoadButton_Click(object sender, RoutedEventArgs e)
        {
            if (File.Exists(FilePath))
            {
                string json = File.ReadAllText(FilePath);
                var loadedList = JsonSerializer.Deserialize<ObservableCollection<Student>>(json);

                if (loadedList != null)
                {
                    students.Clear();
                    foreach (var s in loadedList)
                    {
                        students.Add(s);
                    }
                    MessageBox.Show("Данные загружены!", "Загрузка");
                }
            }
            else
            {
                MessageBox.Show("Файл students.json ещё не создан!", "Ошибка");
            }
        }
    }
}