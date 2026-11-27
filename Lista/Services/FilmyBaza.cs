using SQLite;
using Lista.Models;

namespace Lista.Services;

public class FilmyBaza
{
    private SQLiteAsyncConnection? _db;

    private async Task<SQLiteAsyncConnection> Init()
    {
        if (_db != null)
            return _db;

        var sciezka = Path.Combine(FileSystem.AppDataDirectory, "filmy.db3");
        var db = new SQLiteAsyncConnection(sciezka);
        await db.CreateTableAsync<Film>();

        var liczba = await db.Table<Film>().CountAsync();
        if (liczba == 0)
        {
            await db.InsertAsync(new Film { Tytul = "Obsesja", Rodzaj = "Film", Gatunek = "Horror", Platforma = "Kino", RokPremiery = 2026, Obejrzane = true, DataObejrzenia = new DateTime(2026, 10, 12), Ocena = 9, Opinia = "dobry" });
            await db.InsertAsync(new Film { Tytul = "Spider-Man", Rodzaj = "Film", Gatunek = "Akcja", Platforma = "Disney+", RokPremiery = 2026, Obejrzane = true, DataObejrzenia = new DateTime(2026, 10, 15), Ocena = 9, Opinia = "dobry" });
        }

        _db = db;
        return _db;
    }

    public async Task<List<Film>> PobierzWszystkieAsync()
    {
        var db = await Init();
        return await db.Table<Film>().ToListAsync();
    }

    public async Task ZapiszAsync(Film film)
    {
        var db = await Init();
        if (film.Id == 0)
            await db.InsertAsync(film);
        else
            await db.UpdateAsync(film);
    }

    public async Task UsunAsync(Film film)
    {
        var db = await Init();
        await db.DeleteAsync(film);
        UsunPlik(film.ZdjecieSciezka);
    }

    public static void UsunPlik(string? sciezka)
    {
        if (string.IsNullOrEmpty(sciezka))
            return;

        try
        {
            if (File.Exists(sciezka))
                File.Delete(sciezka);
        }
        catch (Exception)
        {
        }
    }
}
