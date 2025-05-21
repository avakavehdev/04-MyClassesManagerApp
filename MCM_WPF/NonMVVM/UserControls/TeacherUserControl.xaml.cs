using MCM_Core.Data.Model;
using System.Windows;
using System.Windows.Controls;

namespace MCM_WPF.NonMVVM.UserControls
{
    /// <summary>
    /// Interaction logic for TeacherUserControl.xaml
    /// </summary>
    public partial class TeacherUserControl : UserControl
    {
        public Teacher SelectedTeacher { get; set; }
        public event Action<int>? TeacherCountChanged; // ✅Tarife Event

        public TeacherUserControl()
        {
            InitializeComponent();
        }

        private async void ShowTeachertxt_TextChanged(object sender, TextChangedEventArgs e) // ✅Injast ke tedade Teacher'ha bar'asase searche User avaz mishe.
        {
            if (ShowTeachertxt.Text != "")
            {
                string input = ShowTeachertxt.Text;
                TeacherDataGrid.Visibility = Visibility.Visible;
                IEnumerable<Teacher> teachers = await App.Repository.Teacher.GetAllAsync(input);
                TeacherDataGrid.ItemsSource = teachers;

                TeacherCountChanged?.Invoke(teachers.Count()); // ✅Raise Event (Invoke: Be mahze inke tedade Teacher'ha bar'asase serache Karbar avaz mishe, mire be har ja ke behesh gush mide, khabar mide.)
            }
            if (ShowTeachertxt.Text == "")
            {
                TeacherDataGrid.Visibility = Visibility.Hidden;
            }
        }

        private void TeacherDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (TeacherDataGrid.SelectedItem != null)
            {
                ShowTeachertxt.Text = ((Teacher)TeacherDataGrid.SelectedItem).Name;
            }
            TeacherDataGrid.Visibility = Visibility.Hidden;

            SelectedTeacher = (Teacher)TeacherDataGrid.SelectedItem;
        }
    }
}
