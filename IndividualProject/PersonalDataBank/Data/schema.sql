CREATE TABLE IF NOT EXISTS ClientStatuses (
    Id INTEGER PRIMARY KEY,
    Name TEXT NOT NULL UNIQUE
);
INSERT OR IGNORE INTO ClientStatuses (Id, Name) VALUES (1, 'Активный'), (2, 'Архивный');

CREATE TABLE IF NOT EXISTS Clients (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    LastName TEXT NOT NULL CHECK(length(trim(LastName)) BETWEEN 1 AND 50),
    FirstName TEXT NOT NULL CHECK(length(trim(FirstName)) BETWEEN 1 AND 50),
    MiddleName TEXT NOT NULL DEFAULT '' CHECK(length(MiddleName) <= 50),
    BirthDate TEXT NOT NULL CHECK(length(BirthDate) = 10),
    Phone TEXT NOT NULL UNIQUE CHECK(length(Phone) = 12 AND substr(Phone, 1, 2) = '+7'),
    Email TEXT NOT NULL DEFAULT '' CHECK(length(Email) <= 100),
    Address TEXT NOT NULL DEFAULT '' CHECK(length(Address) <= 250),
    StatusId INTEGER NOT NULL DEFAULT 1 REFERENCES ClientStatuses(Id)
);
CREATE INDEX IF NOT EXISTS IX_Clients_Name ON Clients(LastName, FirstName);
