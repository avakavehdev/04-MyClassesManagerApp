using MCM_WPF.MVVM.ViewModel;
using MCM_WPF.NonMVVM.Views;
using MCM_WPF.NonMVVM.Views.NoteView;
using MCM_WPF.NonMVVM.Views.SessionView;
using MCM_WPF.NonMVVM.Views.TeacherView;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MCM_WPF;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void btnTeacherManager_Click(object sender, RoutedEventArgs e)
    {
        TeacherManagerWindow t = new();
        t.Show();
    }

    private void btnClassManager_Click(object sender, RoutedEventArgs e)
    {
        ClassManagerWindow c = new();
        c.Show();
    }



    private void btnSessions_Click(object sender, RoutedEventArgs e)
    {
        SessionsCalenderNonMVVMWindow s = new();
        s.ShowDialog();
    }

    private void btnManageNote_Click(object sender, RoutedEventArgs e)
    {
        ManageNote m = new();
        m.ShowDialog();
    }
}