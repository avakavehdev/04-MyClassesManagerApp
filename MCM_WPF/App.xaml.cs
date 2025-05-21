using MCM_Core;
using MCM_Core.Data;
using MCM_Core.Data.Repository;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System.Configuration;
using System.Data;
using System.Net.Http;
using System.Windows;

namespace MCM_WPF;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    public static RepositoryFacade Repository { get; private set; } = null!;
    protected override void OnStartup(StartupEventArgs e)
    {
        InitWithSql();
    }
    public static void InitWithSql()
    {
        var db = new MCM_DBContextFactory().CreateDbContext([]);
        Repository = new RepositoryFacade(
            new SQLClassRepository(db),
            new SQLClassDayRepository(db),
            new SQLTeacherRepository(db),
            new SQLSessionRepository(db),
            new SQLNoteRepository(db)
        );
    }

    //public static void InitWithRest()
    //{
    //    var http = new HttpClient();
    //    Repository = new RepositoryFacade(
    //        new RestClassRepository(http),
    //        new RestClassDayRepository(http),
    //        new RestSessionRepository(http)
    //    );
    //}
}

