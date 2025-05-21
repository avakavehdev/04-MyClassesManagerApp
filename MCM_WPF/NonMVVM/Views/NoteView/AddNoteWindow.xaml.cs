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

namespace MCM_WPF.NonMVVM.Views.NoteView
{
    /// <summary>
    /// Interaction logic for AddNoteWindow.xaml
    /// </summary>
    public partial class AddNoteWindow : Window
    {
        public Guid InjectedSessionId;
        public AddNoteWindow()
        {
            InitializeComponent();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (NoteTextBox.Text == "")
            {
                MessageBox.Show("Note text shouldn't be empty.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Note n = new()
            {
                ID = Guid.NewGuid(),
                RegDate = DateTime.Now,
                NoteText = NoteTextBox.Text,
                SessionID = InjectedSessionId,
            };

            try
            {
                App.Repository.Note.AddAsync(n);
                MessageBox.Show("The note has been added.", "Succeded", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch
            {
                MessageBox.Show("Error occurred.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}


