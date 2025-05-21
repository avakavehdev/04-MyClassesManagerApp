using MCM_Core.Data.Model;
using System.Windows;

namespace MCM_WPF.NonMVVM.Views.TeacherView
{
    /// <summary>
    /// Interaction logic for UpdateTeacherWindow.xaml
    /// </summary>
    public partial class UpdateTeacherWindow : Window
    {
        public Teacher teacher = new();
        public UpdateTeacherWindow()
        {
            InitializeComponent();
        }

        public void FillUIData()
        {
            txtName.Text = teacher.Name;
            txtPhone.Text = teacher.PhoneNumber;
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private async void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (txtName.Text == "")
            {
                MessageBox.Show("Please enter a name.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            teacher.Name = txtName.Text;
            teacher.PhoneNumber = txtPhone.Text;

            try
            {
                await App.Repository.Teacher.UpdateAsync(teacher);
                MessageBox.Show("The Teacher has been successfully updated.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch
            {
                MessageBox.Show("Error occurred.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            this.Close();
        }
    }
}
