using System.Globalization;
using System.Windows;
using PersonalDataBank.Models;
using PersonalDataBank.Services;

namespace PersonalDataBank;

public partial class ClientEditorWindow : Window
{
    private readonly ClientService service;
    private readonly long clientId;
    public long SavedId { get; private set; }

    public ClientEditorWindow(ClientService service, Client? client)
    {
        this.service = service;
        clientId = client?.Id ?? 0;
        InitializeComponent();
        Heading.Text = client is null ? "Новый клиент" : "Карточка " + client.ClientNumber;
        Title = Heading.Text;
        StatusBox.ItemsSource = service.GetStatuses();
        StatusBox.SelectedValue = client?.StatusId ?? 1;
        LastNameBox.Text = client?.LastName ?? "";
        FirstNameBox.Text = client?.FirstName ?? "";
        MiddleNameBox.Text = client?.MiddleName ?? "";
        BirthDateBox.Text = client?.BirthDate.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture) ?? "";
        PhoneBox.Text = client?.Phone ?? "";
        EmailBox.Text = client?.Email ?? "";
        AddressBox.Text = client?.Address ?? "";
        Loaded += (_, _) => LastNameBox.Focus();
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (!DateTime.TryParseExact(BirthDateBox.Text.Trim(), "dd.MM.yyyy", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out var birthDate))
                throw new ArgumentException("Укажите корректную дату рождения в формате ДД.ММ.ГГГГ.");
            var client = new Client
            {
                Id = clientId, LastName = LastNameBox.Text, FirstName = FirstNameBox.Text,
                MiddleName = MiddleNameBox.Text, BirthDate = birthDate, Phone = PhoneBox.Text,
                Email = EmailBox.Text, Address = AddressBox.Text,
                StatusId = StatusBox.SelectedValue is int id ? id : 0
            };
            SavedId = service.Save(client);
            DialogResult = true;
        }
        catch (Exception error) { ErrorText.Text = ErrorMessages.Describe(error); }
    }
}
