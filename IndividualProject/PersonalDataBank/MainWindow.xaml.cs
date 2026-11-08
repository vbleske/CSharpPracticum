using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using PersonalDataBank.Models;
using PersonalDataBank.Services;

namespace PersonalDataBank;

public partial class MainWindow : Window
{
    private readonly ClientService service;
    private IReadOnlyList<Client> clients = [];
    public MainWindow(ClientService service, string databasePath)
    {
        this.service = service;
        InitializeComponent();
        DatabaseText.Text = "SQLite: " + databasePath;
        StatusFilter.ItemsSource = new[] { new ClientStatus(0, "Все статусы") }.Concat(service.GetStatuses()).ToList();
        StatusFilter.SelectedIndex = 0;
        Reload();
    }

    private void Reload(long? selectedId = null)
    {
        clients = service.GetAll();
        ApplyFilter();
        if (selectedId.HasValue)
        {
            ClientsGrid.SelectedItem = clients.FirstOrDefault(c => c.Id == selectedId);
            if (ClientsGrid.SelectedItem is not null) ClientsGrid.ScrollIntoView(ClientsGrid.SelectedItem);
        }
    }

    private void ApplyFilter()
    {
        if (ClientsGrid is null || StatusFilter is null) return;
        int status = StatusFilter.SelectedValue is int id ? id : 0;
        var visible = service.Search(clients, SearchBox.Text, status == 0 ? null : status);
        ClientsGrid.ItemsSource = visible;
        CountText.Text = $"Показано: {visible.Count} / Всего: {clients.Count}";
        EmptyHint.Visibility = visible.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        EmptyText.Text = clients.Count == 0
            ? "Карточек пока нет\nНажмите «Добавить клиента», чтобы создать первую."
            : "Ничего не найдено\nИзмените запрос или сбросьте фильтры.";
    }

    private void Add_Click(object sender, RoutedEventArgs e) => Execute(() => Edit(null));
    private void Edit_Click(object sender, RoutedEventArgs e) => Execute(() => Edit(ClientsGrid.SelectedItem as Client));
    private void Client_DoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (ItemsControl.ContainerFromElement(ClientsGrid, e.OriginalSource as DependencyObject) is DataGridRow
            && ClientsGrid.SelectedItem is Client selected) Execute(() => Edit(selected));
    }
    private void Edit(Client? client)
    {
        var editor = new ClientEditorWindow(service, client) { Owner = this };
        if (editor.ShowDialog() != true) return;
        SearchBox.Clear();
        StatusFilter.SelectedIndex = 0;
        Reload(editor.SavedId);
        StatusText.Text = client is null ? "Клиент добавлен в базу." : "Изменения сохранены в базе.";
    }

    private void Delete_Click(object sender, RoutedEventArgs e) => Execute(() =>
    {
        if (ClientsGrid.SelectedItem is not Client client) return;
        if (MessageBox.Show(this, $"Удалить карточку «{client.FullName}» ({client.ClientNumber})?\nДействие нельзя отменить.",
            "Удаление клиента", MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No) != MessageBoxResult.Yes) return;
        service.Delete(client.Id);
        Reload();
        StatusText.Text = "Карточка клиента удалена.";
    });

    private void Client_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        bool selected = ClientsGrid.SelectedItem is Client;
        EditButton.IsEnabled = selected;
        DeleteButton.IsEnabled = selected;
        if (ClientsGrid.SelectedItem is Client client)
            StatusText.Text = $"{client.ClientNumber} • {client.FullName} • Возраст: {client.Age} • Адрес: {(client.Address.Length == 0 ? "не указан" : client.Address)}";
        else StatusText.Text = "Выберите клиента или добавьте новую карточку.";
    }
    private void Search_Click(object sender, RoutedEventArgs e) => ApplyFilter();
    private void Search_KeyDown(object sender, KeyEventArgs e) { if (e.Key == Key.Enter) ApplyFilter(); }
    private void Filter_Changed(object sender, SelectionChangedEventArgs e) => ApplyFilter();
    private void Reset_Click(object sender, RoutedEventArgs e) { SearchBox.Clear(); StatusFilter.SelectedIndex = 0; ApplyFilter(); }
    private void Refresh_Click(object sender, RoutedEventArgs e) => Execute(() => { Reload(); StatusText.Text = "Список обновлен из базы."; });
    private void Execute(Action action)
    {
        try { action(); }
        catch (Exception error) { MessageBox.Show(this, ErrorMessages.Describe(error), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning); }
    }
}
