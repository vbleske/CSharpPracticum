using System.Net.Mail;
using System.Text.RegularExpressions;
using PersonalDataBank.Data;
using PersonalDataBank.Models;

namespace PersonalDataBank.Services;

public sealed class ClientService(IClientRepository repository)
{
    public IReadOnlyList<ClientStatus> GetStatuses() => repository.GetStatuses();
    public IReadOnlyList<Client> GetAll() => repository.GetAll();

    public IReadOnlyList<Client> Search(IEnumerable<Client> clients, string query, int? statusId)
    {
        query = query.Trim();
        return clients.Where(c => (statusId is null || c.StatusId == statusId)
            && (query.Length == 0 || c.FullName.Contains(query, StringComparison.CurrentCultureIgnoreCase)
                || c.Phone.Contains(query, StringComparison.OrdinalIgnoreCase)
                || c.Email.Contains(query, StringComparison.OrdinalIgnoreCase)
                || c.ClientNumber.Contains(query, StringComparison.OrdinalIgnoreCase)))
            .OrderBy(c => c.LastName).ThenBy(c => c.FirstName).ToList();
    }

    public long Save(Client client)
    {
        Validate(client);
        if (client.Id == 0) return repository.Insert(client);
        repository.Update(client);
        return client.Id;
    }

    public void Delete(long id) => repository.Delete(id);

    private void Validate(Client client)
    {
        client.LastName = client.LastName.Trim();
        client.FirstName = client.FirstName.Trim();
        client.MiddleName = client.MiddleName.Trim();
        client.Email = client.Email.Trim();
        client.Address = client.Address.Trim();
        if (client.LastName.Length is < 1 or > 50 || client.FirstName.Length is < 1 or > 50)
            throw new ArgumentException("Фамилия и имя обязательны: от 1 до 50 символов.");
        if (client.MiddleName.Length > 50) throw new ArgumentException("Отчество: не более 50 символов.");
        if (client.BirthDate.Date > DateTime.Today || client.BirthDate.Date < DateTime.Today.AddYears(-120))
            throw new ArgumentException("Укажите дату рождения за последние 120 лет, не позднее сегодня.");
        client.BirthDate = client.BirthDate.Date;
        if (!Regex.IsMatch(client.Phone, @"^[+0-9()\s-]+$"))
            throw new ArgumentException("Телефон должен содержать номер +7XXXXXXXXXX или 8XXXXXXXXXX.");
        string digits = Regex.Replace(client.Phone, @"\D", "");
        if (digits.Length != 11 || (digits[0] != '7' && digits[0] != '8'))
            throw new ArgumentException("Телефон: 11 цифр с начальной 7 или 8.");
        client.Phone = "+7" + digits[1..];
        if (client.Email.Length > 100 || (client.Email.Length > 0
            && (!MailAddress.TryCreate(client.Email, out var address) || address.Address != client.Email)))
            throw new ArgumentException("Введите корректный email или оставьте поле пустым.");
        if (client.Address.Length > 250) throw new ArgumentException("Адрес: не более 250 символов.");
        if (!repository.GetStatuses().Any(s => s.Id == client.StatusId))
            throw new ArgumentException("Выберите статус клиента.");
    }
}
