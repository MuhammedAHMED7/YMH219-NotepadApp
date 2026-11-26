namespace NotepadApp;

public sealed record Not(Guid Id, string Baslik, string Icerik,
    DateTimeOffset Olusturulma, DateTimeOffset Duzenlenme);