using MCM_Core.Data.Model;
using System.Windows;

namespace MCM_WPF.NonMVVM.Views
{
    /// <summary>
    /// Interaction logic for UpdateClassWindow.xaml
    /// </summary>
    public partial class UpdateClassWindow : Window
    {
        public Class SelectedClass;
        public UpdateClassWindow()
        {
            InitializeComponent();

        }

        public void FillData()
        {
            NameTextBox.Text = SelectedClass.Name;
            DescriptionTextBox.Text = SelectedClass.Description;
            CostTextBox.Text = SelectedClass.CostPerHour.ToString();
        }
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            bool isValid = decimal.TryParse(CostTextBox.Text, out decimal ValidCostPerHour);

            if (!isValid)
            {
                MessageBox.Show("Cost per hour should be decimal!", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            SelectedClass.Name = NameTextBox.Text;
            SelectedClass.Description = DescriptionTextBox.Text;
            SelectedClass.CostPerHour = ValidCostPerHour;

            try
            {
                App.Repository.Class.UpdateAsync(SelectedClass);
                MessageBox.Show("The Class has successfully updated.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);

            }
            catch
            {
                MessageBox.Show("Error occurred.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
