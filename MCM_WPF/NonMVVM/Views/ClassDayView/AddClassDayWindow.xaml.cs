using MCM_Core.Data.Model;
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
    /// Interaction logic for AddClassDayWindow.xaml
    /// </summary>
    public partial class AddClassDayWindow : Window
    {
        public Class SelectedClass;


        public AddClassDayWindow()
        {
            InitializeComponent();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            int selectedDay = int.Parse(DayOfWeekComboBox.SelectedValue.ToString());
            DayOfWeek day = (DayOfWeek)(selectedDay % 7); // Because DayOfWeek enum starts from 0 (Sunday)

            bool isStartTimeValid = TimeSpan.TryParse(StartTimePicker.Text, out TimeSpan strStartTime);
            bool isEndTimeValid = TimeSpan.TryParse(EndTimePicker.Text, out TimeSpan strEndTime);


            ClassDay classDay = new()
            {
                ID = Guid.NewGuid(),
                ClassID = SelectedClass.ID,
                DayOfWeek = day,
                StartTime = strStartTime,
                EndTime = strEndTime,
            };
            try
            {
                App.Repository.ClassDay.AddAsync(classDay);
                MessageBox.Show("The Class Day has successfully added.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch
            {
                MessageBox.Show("Error occurred.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
