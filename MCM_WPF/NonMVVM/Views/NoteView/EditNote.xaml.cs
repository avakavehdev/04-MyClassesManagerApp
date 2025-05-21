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
    /// Interaction logic for EditNote.xaml
    /// </summary>
    public partial class EditNote : Window
    {
        public Note SelectedNote;
        public EditNote()
        {
            InitializeComponent();
        }

        public void FillData()
        {
            NoteTextBox.Text = SelectedNote.NoteText;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private async void Update_Click(object sender, RoutedEventArgs e)
        {
            if (NoteTextBox.Text == null)
            {
                MessageBox.Show("Note text shouldn't be empty.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            SelectedNote.NoteText = NoteTextBox.Text;

            try
            {
                await App.Repository.Note.UpdateAsync(SelectedNote);
                MessageBox.Show("The note has been edited.", "Succeded", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch
            {
                MessageBox.Show("Error occurred.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
