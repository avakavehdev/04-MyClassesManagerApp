using MCM_Core.Data.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.Common;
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

namespace MCM_WPF.NonMVVM.Views.SessionView
{
    /// <summary>
    /// Interaction logic for SessionsCalenderWindow.xaml
    /// </summary>
    /// 

    public partial class SessionsCalenderWindow : Window
    {
        public SessionsCalenderWindow()
        {
            InitializeComponent();
        }



        //private void btnRegister_Click(object sender, RoutedEventArgs e)
        //{
        //    // First Step
        //    List<ClassDay> selectedClasseDays = classDays.Where(x => x.IsSelected == true).ToList();  //In classDays data'haE hastan ke dar ClassDayDataGrid.ItemsSource hastan.

        //    // Second Step
        //    List<Session> sessionsToSave = new();

        //    // Third Step
        //    if (ClassCalendar.SelectedDate == null)
        //    {
        //        MessageBox.Show("Please choose a Date.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
        //        return;
        //    }
        //    foreach (ClassDay item in selectedClasseDays)
        //    {
        //        Session s = new()
        //        {
        //            ID = Guid.NewGuid(),
        //            Date = ClassCalendar.SelectedDate.Value,
        //            IsHeld = true,
        //            //Notes
        //            ClassDayID = item.ID,
        //        };
        //        sessionsToSave.Add(s);
        //    }
        //    try
        //    {
        //        var result = App.Repository.Session.AddAsync(sessionsToSave);
        //        MessageBox.Show("The Session has been successfully added.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        //    }
        //    catch
        //    {
        //        MessageBox.Show("Error occurred.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Error);
        //    }
        //}
    }
}
