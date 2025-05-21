using MCM_Core.Data.Model;
using System.Windows;

namespace MCM_WPF.NonMVVM.Views
{
    /// <summary>
    /// Interaction logic for AddClassWindow.xaml
    /// </summary>
    public partial class AddClassWindow : Window
    {
        public AddClassWindow()
        {
            InitializeComponent();
            TeacherUC.TeacherCountChanged += doIt;//✅Listen: Inja AddClass dare gush mide be event'e TeacherCountChanged.
                                                  //Be mahze Invoke shodane un evenet, ertefa'e addClass ro Tanzim mikne. (be mahze ruidadi dar TeacherUsercontroller.) 
        }

        private void doIt(int count)
        {
            int height = count * 20;
            this.Height = 520 + height;
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            bool isValidCost = decimal.TryParse(CostTextBox.Text, out decimal validCost);

            if (!isValidCost)
            {
                return;
            }

            Class c = new()
            {
                ID = Guid.NewGuid(),
                Name = NameTextBox.Text,
                Description = DescriptionTextBox.Text,
                CostPerHour = validCost,
                TeacherID = TeacherUC.SelectedTeacher.ID,
            };
            try
            {
                App.Repository.Class.AddAsync(c);
                MessageBox.Show("The Class has successfully added.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch
            {
                MessageBox.Show("Error occurred.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
