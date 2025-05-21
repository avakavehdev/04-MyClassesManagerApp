using MCM_Core.Data.Model;
using MCM_WPF.NonMVVM.Views.NoteView;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace MCM_WPF.NonMVVM.Views
{
    /// <summary>
    /// Interaction logic for SessionsCalenderWindow.xaml
    /// </summary>
    public partial class SessionsCalenderNonMVVMWindow : Window
    {
        public SessionsCalenderNonMVVMWindow()
        {
            InitializeComponent();
        }

        private async void CalenderControl_SelectedDatesChanged(object sender, SelectionChangedEventArgs e)
        {
            DateTime? selectedDate = CalenderControl.SelectedDate;

            if (selectedDate != null)
            {
                DayOfWeek selectedDayOfWeek = selectedDate.Value.DayOfWeek;
                List<ClassDay> CDList = (await App.Repository.ClassDay.GetByDayOfWeekAsync(selectedDayOfWeek)).ToList();



                for (int i = 0; i < CDList.Count; i++)
                {
                    List<Session> currentCDsessions = await App.Repository.Session.GetByClassDayIdAndDateAsync(CDList[i].ID, selectedDate.Value);

                    CDList[i].IsSelected = true;

                    if (currentCDsessions.Count < 1)
                    {
                        CDList[i].IsSelected = false;
                    }
                }
                ClassDaysDataGrid.ItemsSource = CDList;
            }
        }
        private async void btnRegister_Click(object sender, RoutedEventArgs e)
        {
            List<ClassDay> classDays = (List<ClassDay>)ClassDaysDataGrid.ItemsSource;

            if (CalenderControl.SelectedDate == null)
            {
                MessageBox.Show("You need to select a date.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            for (int i = 0; i < classDays.Count; i++)
            {
                List<Session> sessions = await App.Repository.Session.GetByClassDayIdAndDateAsync(classDays[i].ID, CalenderControl.SelectedDate.Value);


                //آیا CD[i] تیک دارد => yes:
                if (classDays[i].IsSelected == true)
                {

                    //ایا قبلا سشنی برای این کلاس دی برای این تاریخ ثبت شده
                    if (sessions.Count == 0)
                    {
                        Session s = new()
                        {
                            ID = Guid.NewGuid(),
                            Date = (DateTime)CalenderControl.SelectedDate,
                            IsHeld = true,
                            ClassDayID = classDays[i].ID,
                        };
                        try
                        {
                            await App.Repository.Session.AddAsync(s);
                        }
                        catch
                        {
                            MessageBox.Show("Error occurred.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                }

                //آیا CD[i] تیک دارد => No:
                else
                {
                    if (sessions.Count > 0)
                    {
                        for (int j = 0; j < sessions.Count; j++)
                        {
                            try
                            {
                                await App.Repository.Session.DeleteAsync(sessions[i].ID);
                            }
                            catch
                            {
                                MessageBox.Show("Error occurred.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Error);
                            }
                        }
                    }
                }
            }

            MessageBox.Show("Registerd.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        private async void btnAddNote_Click(object sender, RoutedEventArgs e)
        {
            if (ClassDaysDataGrid.SelectedItem == null || CalenderControl.SelectedDate == null)
            {
                MessageBox.Show("Either Class Day or Date or both hasn't been selected.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            AddNoteWindow a = new();
            List<Session> s = await App.Repository.Session.GetByClassDayIdAndDateAsync(((ClassDay)ClassDaysDataGrid.SelectedItem).ID, (DateTime)CalenderControl.SelectedDate);
            if (s.Count < 1)
            {
                MessageBox.Show("There is no session for this Class Day and Date availabe", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            a.InjectedSessionId = s.FirstOrDefault().ID;
            a.ShowDialog();
        }


    }
}
