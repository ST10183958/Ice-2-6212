using System.ComponentModel.DataAnnotations;
using System.IO;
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

namespace Ice_2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public string filepath;
        public MainWindow()
        {
            InitializeComponent();
            filepath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "EmployeeDetails.txt");
        }

        private void btn_Click(object sender, RoutedEventArgs e)
        {
            //retrieve values from textboxes
            string firstName = FirstNameTextBox.Text;
            string surname = SurnameTextBox.Text;
            string email = EmailTextBox.Text;
            string phone = PhoneTextBox.Text;
            string salaryText = SalaryTextBox.Text;


            Employee employee = new Employee
            {
                FirstName = firstName,
                Surname = surname,
                Email = email,
                Phone = phone,
                salary = int.TryParse(salaryText, out int salaryValue) ? salaryValue : 0
            };

            // Validate the employee object
            var context = new ValidationContext(employee, null, null);
            var results = new List<System.ComponentModel.DataAnnotations.ValidationResult>();
            bool isValid = Validator.TryValidateObject(employee, context, results, true);
            if (isValid)
            {
                MessageBox.Show("Employee details are valid.");
                // Save the employee details to a file async
                try
                {
                    using (StreamWriter writer = new StreamWriter(filepath, true))
                    {
                        writer.WriteLine($"ID: {employee.ID}, FirstName: {employee.FirstName}, Surname: {employee.Surname}, Email: {employee.Email}, Phone: {employee.Phone}, Salary: {employee.salary}");
                    }
                    MessageBox.Show("Employee details saved successfully.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error saving employee details: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                StringBuilder errorMessage = new StringBuilder("Validation errors:\n");
                foreach (var validationResult in results)
                {
                    errorMessage.AppendLine(validationResult.ErrorMessage);
                }
                MessageBox.Show(errorMessage.ToString(), "Validation Errors", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }



    }
    }