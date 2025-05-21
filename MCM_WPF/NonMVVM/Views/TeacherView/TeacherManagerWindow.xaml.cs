using MCM_Core.Data.Model;
using MCM_WPF.NonMVVM.Views.TeacherView;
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

namespace MCM_WPF.NonMVVM.Views
{
    /// <summary>
    /// Interaction logic for TeacherManagerWindow.xaml
    /// </summary>
    public partial class TeacherManagerWindow : Window
    {
        public TeacherManagerWindow()
        {
            InitializeComponent();
            LoadData();
        }

        public async void LoadData()
        {
            TeacherDataGrid.ItemsSource = await App.Repository.Teacher.GetAllAsync();
        }
        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            AddTeacherWindow t = new();
            t.ShowDialog();
            LoadData();
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            Teacher selectedTeacher = (Teacher)TeacherDataGrid.SelectedItem;

            if (TeacherDataGrid.SelectedItem == null)
            {
                MessageBox.Show("Please choose a teacher to edit.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            UpdateTeacherWindow p = new();
            p.teacher = selectedTeacher;
            p.FillUIData();
            p.ShowDialog();
            LoadData();
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (TeacherDataGrid.SelectedItem == null)
            {
                MessageBox.Show("Please choose a teacher.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            MessageBoxResult result = MessageBox.Show("Are you sure to delete?", "Question", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.No)
            {
                return;
            }

            Teacher selectedTeacher = (Teacher)TeacherDataGrid.SelectedItem;

            try
            {
                App.Repository.Teacher.DeleteAsync(selectedTeacher.ID);
                MessageBox.Show("The Teacher has successfully added.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                TeacherDataGrid.SelectedItem = null;
                LoadData();
            }
            catch
            {
                MessageBox.Show("Error occurred.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
