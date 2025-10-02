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

namespace StudentApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Student currentStudent;
        public MainWindow()
        {
            InitializeComponent();
        }

        private void StudentTypeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CreditsTextBox == null || CreditsLabel == null || ThesisTopicTextBox == null || ThesisTopicLabel == null || PublicationsTextBox == null || PublicationsLabel == null)
    {
                // Елементи ще не створені, виходимо з методу
                return;
            }

            var selected = (StudentTypeComboBox.SelectedItem as ComboBoxItem)?.Content.ToString();

            if (selected == "Bachelor")
            {
                CreditsTextBox.Visibility = Visibility.Visible;
                CreditsLabel.Visibility = Visibility.Visible;

                ThesisTopicTextBox.Visibility = Visibility.Collapsed;
                ThesisTopicLabel.Visibility = Visibility.Collapsed;

                PublicationsTextBox.Visibility = Visibility.Collapsed;
                PublicationsLabel.Visibility = Visibility.Collapsed;
            }
            else if (selected == "Master")
            {
                CreditsTextBox.Visibility = Visibility.Collapsed;
                CreditsLabel.Visibility = Visibility.Collapsed;

                ThesisTopicTextBox.Visibility = Visibility.Visible;
                ThesisTopicLabel.Visibility = Visibility.Visible;

                PublicationsTextBox.Visibility = Visibility.Visible;
                PublicationsLabel.Visibility = Visibility.Visible;
            }
        }

        private void CreateStudentButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string fullName = FullNameTextBox.Text;
                string faculty = FacultyTextBox.Text;
                int course = int.Parse(CourseTextBox.Text);

                var selected = (StudentTypeComboBox.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content.ToString();

                if (selected == "Bachelor")
                {
                    int credits = int.Parse(CreditsTextBox.Text);
                    currentStudent = new Bachelor(fullName, faculty, course, credits);
                }
                else if (selected == "Master")
                {
                    string thesis = ThesisTopicTextBox.Text;
                    int pubs = int.Parse(PublicationsTextBox.Text);
                    currentStudent = new Master(fullName, faculty, course, thesis, pubs);
                }

                OutputTextBlock.Text = $"Створено студента: {currentStudent.FullName}, {currentStudent.Faculty}, курс {currentStudent.Course}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка: {ex.Message}");
            }
        }

        private void AddGradeButton_Click(object sender, RoutedEventArgs e)
        {
            if (currentStudent == null)
            {
                MessageBox.Show("Спочатку створіть студента!");
                return;
            }

            try
            {
                int grade = int.Parse(GradeTextBox.Text);
                currentStudent.AddGrade(grade);
                OutputTextBlock.Text = $"Оцінка {grade} додана.";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка: {ex.Message}");
            }
        }

        private void ShowRatingButton_Click(object sender, RoutedEventArgs e)
        {
            if (currentStudent == null)
            {
                MessageBox.Show("Спочатку створіть студента!");
                return;
            }

            double rating = currentStudent.GetRating();
            OutputTextBlock.Text = $"Рейтинг студента {currentStudent.FullName}: {rating:F2}";
        }
    }
}

