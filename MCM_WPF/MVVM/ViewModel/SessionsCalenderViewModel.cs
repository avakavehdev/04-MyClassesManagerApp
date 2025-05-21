using GalaSoft.MvvmLight.Command;
using MCM_Core.Data.Model;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace MCM_WPF.MVVM.ViewModel
{
    public class SessionsCalenderViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string name = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        public ICommand RegisteredCommand { get; set; }
        public ICommand DateChangedCommand { get; set; }
        public SessionsCalenderViewModel()
        {
            RegisteredCommand = new RelayCommand(Registered);
            DateChangedCommand = new RelayCommand(DateChanged);
            ClassDays = new ObservableCollection<ClassDay>();
        }


        private DateTime? userSelectedDate;

        public DateTime? UserSelectedDate
        {
            get { return userSelectedDate; }
            set
            {
                userSelectedDate = value;

            }
        }

        private ObservableCollection<ClassDay> classDays;
        public ObservableCollection<ClassDay> ClassDays
        {
            get { return classDays; }
            set
            {
                classDays = value;
                OnPropertyChanged();
            }
        }

        public void Registered()
        {

            // First Step
            List<ClassDay> selectedClasseDays = ClassDays.Where(x => x.IsSelected == true).ToList();  //In classDays data'haE hastan ke dar ClassDayDataGrid.ItemsSource hastan.

            // Second Step
            List<Session> sessionsToSave = new();

            // Third Step
            if (UserSelectedDate == null)
            {
                MessageBox.Show("Please choose a Date.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            foreach (ClassDay item in selectedClasseDays)
            {
                Session s = new()
                {
                    ID = Guid.NewGuid(),
                    Date = UserSelectedDate.Value,
                    IsHeld = true,
                    //Notes
                    ClassDayID = item.ID,
                };
                sessionsToSave.Add(s);
            }
            try
            {
                var result = App.Repository.Session.AddAsync(sessionsToSave);
                MessageBox.Show("The Session has been successfully added.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch
            {
                MessageBox.Show("Error occurred.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        public async void DateChanged()
        {
            DateTime? selectedDate = UserSelectedDate;

            if (selectedDate != null)
            {
                DayOfWeek dayOfWeek = selectedDate.Value.DayOfWeek;
                var dbData = await App.Repository.ClassDay.GetByDayOfWeekAsync(dayOfWeek);
                ClassDays.Clear();
                foreach (var item in dbData)
                {
                    ClassDays.Add(item);
                }
            }
        }

    }
}
