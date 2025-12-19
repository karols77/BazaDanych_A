// See https://aka.ms/new-console-template for more information
using Microsoft.Data.Sqlite;
using System.Diagnostics;
Console.WriteLine("Aplikacja połączenia z bazą danych");
try
{
    SqliteConnection connection = null;
    string dbpath = Process.GetCurrentProcess().MainModule.FileName;
    dbpath = Path.GetDirectoryName(dbpath);
    dbpath += @"\" + "MojaBaza.db";
    dbpath = @"Data Source = " + dbpath;
    ConnectToDatabase(dbpath);
    CloseDatabase(connection);
}
catch (Exception ex)
{
    Console.WriteLine($"Wystąpił błąd: {ex.Message}");
}
//Otwarcie bazy danych
void ConnectToDatabase(string name)
{
    var connection = new SqliteConnection(name);
    if (connection != null)
        Console.WriteLine($"Połączenie udane z bazą: {connection.DataSource}");
    else
        throw new Exception("Nieudane połączenie z bazą danych!!!");
    connection.Open();
}
//Zamknięcie bazy danych
void CloseDatabase(SqliteConnection connection)
{
    connection.Close();
}
