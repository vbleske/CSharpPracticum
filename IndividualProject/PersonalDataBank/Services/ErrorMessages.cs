using Microsoft.Data.Sqlite;

namespace PersonalDataBank.Services;

public static class ErrorMessages
{
    public static string Describe(Exception error) => error switch
    {
        SqliteException { SqliteExtendedErrorCode: 2067 } => "Клиент с таким телефоном уже существует. Укажите другой номер.",
        SqliteException { SqliteErrorCode: 5 or 6 } => "База данных занята. Повторите действие через несколько секунд.",
        SqliteException => "Не удалось выполнить запрос к базе данных. Проверьте доступ к файлу базы.",
        ArgumentException or InvalidOperationException => error.Message,
        _ => "Не удалось выполнить действие. Проверьте доступ к папке базы и повторите попытку."
    };
}
