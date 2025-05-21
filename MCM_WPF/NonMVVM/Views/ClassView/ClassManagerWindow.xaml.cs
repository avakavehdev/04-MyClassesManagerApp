using System.Windows;
using MCM_Core.Data.Model;
using MCM_WPF.NonMVVM.Views;

namespace MCM_WPF.NonMVVM.Views
{
    /// <summary>
    /// Interaction logic for ClassManagerWindow.xaml
    /// </summary>
    public partial class ClassManagerWindow : Window
    {
        public ClassManagerWindow()
        {
            InitializeComponent();
            LoadData();
        }

        public async void LoadData()
        {
            ClassDataGrid.ItemsSource = await App.Repository.Class.GetAllClassesAsync();
        }

        private async void ClassDataGrid_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            Class selectedClass = (Class)ClassDataGrid.SelectedItem;
            ClassDayDataGrid.Visibility = Visibility.Hidden;

            if (selectedClass != null)
            {
                ClassDayDataGrid.Visibility = Visibility.Visible;
                lblSchedule.Text = $"📅 {selectedClass.Name} Class Schedule";
                ClassDayDataGrid.ItemsSource = await App.Repository.ClassDay.GetByClassIDAsync(selectedClass.ID);
            }
        }

        private void btnAddClassDays_Click(object sender, RoutedEventArgs e)
        {
            Class selectedClass = (Class)ClassDataGrid.SelectedItem;
            if (selectedClass == null)
            {
                MessageBox.Show("Please choose a Class to add a day.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            AddClassDayWindow cd = new();
            cd.SelectedClass = selectedClass;
            cd.ShowDialog();
            ClassDataGrid_SelectionChanged(sender, null);
        }


        private void btnDeleteClassDays_Click(object sender, RoutedEventArgs e)
        {
            ClassDay SelectedClassDay = (ClassDay)ClassDayDataGrid.SelectedItem;
            if (SelectedClassDay == null)
            {
                MessageBox.Show("Please choose a Class Day to add a day.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            try
            {
                App.Repository.ClassDay.DeleteAsync(SelectedClassDay.ID);
                MessageBox.Show("The Class Day has been successfully deleted.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                ClassDataGrid_SelectionChanged(sender, null);
            }
            catch
            {
                MessageBox.Show("Error occurred.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            AddClassWindow c = new();
            c.ShowDialog();
            LoadData();
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            UpdateClassWindow u = new();
            u.SelectedClass = (Class)ClassDataGrid.SelectedItem;
            u.FillData();
            u.ShowDialog();
            LoadData();
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            Class selectedClass = (Class)ClassDataGrid.SelectedItem;
            if (selectedClass == null)
            {
                MessageBox.Show("Please choose a Class to delete.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            try
            {
                App.Repository.Class.DeleteAsync(selectedClass.ID);
                MessageBox.Show("The Class has successfully added.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadData();
            }
            catch
            {
                MessageBox.Show("Error occurred.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
