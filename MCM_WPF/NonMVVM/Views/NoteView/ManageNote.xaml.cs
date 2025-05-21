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
    /// Interaction logic for ManageNote.xaml
    /// </summary>
    public partial class ManageNote : Window
    {
        public ManageNote()
        {
            InitializeComponent();
        }

        protected override async void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            await FillData();
        }
        public async Task FillData()
        {
            NotesDataGrid.ItemsSource = await App.Repository.Note.GetAllAsync();
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            EditNote edit = new();
            edit.SelectedNote = (Note)NotesDataGrid.SelectedItem;
            edit.FillData();
            edit.ShowDialog();  //sabr mikne ta page EditNote baste she
        }

        private void btnDel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
