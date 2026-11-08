using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Markup;
using PersonalDataBank.Data;
using PersonalDataBank.Services;

namespace PersonalDataBank;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("ru-RU");
        CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("ru-RU");
        FrameworkElement.LanguageProperty.OverrideMetadata(typeof(FrameworkElement),
            new FrameworkPropertyMetadata(XmlLanguage.GetLanguage("ru-RU")));
        try
        {
            if (e.Args.Length != 0 && (e.Args.Length != 2 || e.Args[0] != "--database"))
                throw new ArgumentException("Параметры запуска: --database <путь к SQLite-файлу>.");
            string path = e.Args.Length == 2 ? Path.GetFullPath(e.Args[1])
                : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "PersonalDataBank", "clients.db");
            var database = new Database(path);
            database.Initialize();
            MainWindow = new MainWindow(new ClientService(new ClientRepository(database)), path);
            MainWindow.Show();
        }
        catch (Exception error)
        {
            MessageBox.Show(ErrorMessages.Describe(error), "Ошибка запуска", MessageBoxButton.OK, MessageBoxImage.Error);
            Shutdown(1);
        }
    }
}
