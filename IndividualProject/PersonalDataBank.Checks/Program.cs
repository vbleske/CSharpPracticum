using Microsoft.Data.Sqlite;
using PersonalDataBank.Data;
using PersonalDataBank.Models;
using PersonalDataBank.Services;
string folder = Path.Combine(Path.GetTempPath(), "PersonalDataBank.Checks-" + Guid.NewGuid());
Directory.CreateDirectory(folder);
int count = 0;
try
{
    string path = Path.Combine(folder, "test.db");
    var db = new Database(path);
    db.Initialize();
    var service = new ClientService(new ClientRepository(db));
    Check(service.GetAll().Count == 0 && service.GetStatuses().Count == 2, "Создание базы и справочника");
    var client = Valid();
    long id = service.Save(client);
    Check(id > 0 && service.GetAll().Single().Phone == "+79991234567", "INSERT и нормализация телефона");
    db.Initialize();
    var reopened = new ClientService(new ClientRepository(new Database(path)));
    client = reopened.GetAll().Single();
    Check(client.FullName == "Иванов Иван" && client.Id == id, "Сохранение и повторное открытие базы");
    client.Address = "Учебный город, дом 5";
    client.StatusId = 2;
    reopened.Save(client);
    var updated = service.GetAll().Single();
    Check(updated.Address == client.Address && updated.StatusName == "Архивный", "UPDATE и INNER JOIN");
    Check(service.Search(service.GetAll(), "ивАН", 2).Count == 1
        && service.Search(service.GetAll(), "иван", 1).Count == 0, "Поиск без учета регистра и фильтр статуса");
    Check(service.Search(service.GetAll(), client.ClientNumber, null).Count == 1
        && service.Search(service.GetAll(), "нет такого клиента", null).Count == 0, "Поиск по номеру и пустая выдача");
    Expect<SqliteException>(() => service.Save(Valid()), "UNIQUE запрещает повторный телефон");
    var invalid = Valid(); invalid.FirstName = " ";
    Expect<ArgumentException>(() => service.Save(invalid), "Обязательное имя");
    invalid = Valid(); invalid.BirthDate = DateTime.Today.AddDays(1);
    Expect<ArgumentException>(() => service.Save(invalid), "Дата рождения в будущем");
    invalid = Valid(); invalid.Phone = "abc";
    Expect<ArgumentException>(() => service.Save(invalid), "Некорректный телефон");
    invalid = Valid(); invalid.Email = "не email";
    Expect<ArgumentException>(() => service.Save(invalid), "Некорректный email");
    invalid = Valid(); invalid.StatusId = 999;
    Expect<ArgumentException>(() => service.Save(invalid), "Неизвестный статус");
    using (var connection = db.OpenConnection())
    using (var command = connection.CreateCommand())
    {
        command.CommandText = "UPDATE Clients SET StatusId=999 WHERE Id=$id";
        command.Parameters.AddWithValue("$id", id);
        Expect<SqliteException>(() => command.ExecuteNonQuery(), "Внешний ключ включен в соединении");
    }
    var quoted = Valid(); quoted.Phone = "89991234568"; quoted.LastName = "О'Коннор";
    long quotedId = service.Save(quoted);
    Check(service.GetAll().Any(c => c.Id == quotedId && c.LastName == "О'Коннор"), "Апостроф передается как SQL-параметр");
    service.Delete(quotedId);
    service.Delete(id);
    Check(service.GetAll().Count == 0, "DELETE");
    Expect<InvalidOperationException>(() => service.Delete(id), "Повторное удаление отсутствующей записи");
    db.Initialize();
    Check(service.GetAll().Count == 0, "Инициализация не восстанавливает удаленные карточки");
    Check(new Client { BirthDate = DateTime.Today.AddYears(-20) }.Age == 20
        && new Client { BirthDate = DateTime.Today.AddYears(-20).AddDays(1) }.Age == 19, "Возраст до и после дня рождения");
    Console.WriteLine($"Успешно: {count} проверок.");
}
finally { Directory.Delete(folder, recursive: true); }

Client Valid() => new() { LastName = " Иванов ", FirstName = "Иван", BirthDate = new DateTime(2000, 5, 15), Phone = "8 (999) 123-45-67" };
void Check(bool condition, string title)
{
    if (!condition) throw new Exception("FAIL: " + title);
    count++; Console.WriteLine("OK: " + title);
}
void Expect<T>(Action action, string title) where T : Exception
{
    try { action(); }
    catch (T) { Check(true, title); return; }
    throw new Exception("FAIL: " + title);
}
