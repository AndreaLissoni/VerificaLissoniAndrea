using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure.Internal;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using VerificaEfCore.Data;
using VerificaEfCore.Model;

namespace VerificaEfCore;

class Program
{
    static void PopulateDb(CampionatoContext db)
    {
     List<Campionato> listaCampionati = new List<Campionato>()
      {
    new Campionato { Id = 1, Nome = "Serie A", DataInizio = new DateOnly(2026, 8, 22), Paese = "Italia" },
    new Campionato { Id = 2, Nome = "Premier League", DataInizio = new DateOnly(2026, 8, 21), Paese = "Inghilterra" },
    new Campionato { Id = 3, Nome = "La Liga", DataInizio = new DateOnly(2026, 8, 15), Paese = "Spagna" },
    new Campionato { Id = 4, Nome = "Bundesliga", DataInizio = new DateOnly(2026, 8, 28), Paese = "Germania" },
    new Campionato { Id = 5, Nome = "Ligue 1", DataInizio = new DateOnly(2026, 8, 21), Paese = "Francia" }
      };

      listaCampionati.ForEach(s=>db.Add(s));
      db.SaveChanges();

     List<Partita> listaPartite = new List<Partita>()
{
    new Partita { Id = 1, DataPartita = new DateOnly(2026, 9, 20), CampionatoId = 1, Stadio = "San Siro" },
    new Partita { Id = 2, DataPartita = new DateOnly(2026, 10, 25), CampionatoId = 1, Stadio = "Stadio Olimpico" },
    new Partita { Id = 3, DataPartita = new DateOnly(2026, 11, 8), CampionatoId = 1, Stadio = "Stadio Maradona" },
    new Partita { Id = 4, DataPartita = new DateOnly(2026, 9, 13), CampionatoId = 2, Stadio = "Old Trafford" },
    new Partita { Id = 5, DataPartita = new DateOnly(2026, 10, 18), CampionatoId = 2, Stadio = "Anfield" },
    new Partita { Id = 6, DataPartita = new DateOnly(2026, 11, 22), CampionatoId = 2, Stadio = "Emirates Stadium" },
    new Partita { Id = 7, DataPartita = new DateOnly(2026, 9, 13), CampionatoId = 3, Stadio = "Santiago Bernabeu" },
    new Partita { Id = 8, DataPartita = new DateOnly(2026, 10, 18), CampionatoId = 3, Stadio = "Metropolitano" },
    new Partita { Id = 9, DataPartita = new DateOnly(2026, 11, 15), CampionatoId = 3, Stadio = "San Mames" },
    new Partita { Id = 10, DataPartita = new DateOnly(2026, 9, 12), CampionatoId = 4, Stadio = "Allianz Arena" },
    new Partita { Id = 11, DataPartita = new DateOnly(2026, 10, 24), CampionatoId = 4, Stadio = "Signal Iduna Park" },
    new Partita { Id = 12, DataPartita = new DateOnly(2026, 11, 21), CampionatoId = 4, Stadio = "Red Bull Arena" },
    new Partita { Id = 13, DataPartita = new DateOnly(2026, 9, 20), CampionatoId = 5, Stadio = "Parc des Princes" },
    new Partita { Id = 14, DataPartita = new DateOnly(2026, 10, 11), CampionatoId = 5, Stadio = "Stade Velodrome" },
    new Partita { Id = 15, DataPartita = new DateOnly(2026, 11, 22), CampionatoId = 5, Stadio = "Groupama Stadium" }
}; 


      listaPartite.ForEach(s=>db.Add(s));
      db.SaveChanges();

List<Calciatore> listaCalciatori = new List<Calciatore>()
{
    new Calciatore { Id = 1, Nome = "Donyell", Cognome = "Malen", Nazionalità = "Paesi Bassi" },
    new Calciatore { Id = 2, Nome = "Lautaro", Cognome = "Martínez", Nazionalità = "Argentina" },
    new Calciatore { Id = 3, Nome = "Erling", Cognome = "Haaland", Nazionalità = "Norvegia" },
    new Calciatore { Id = 4, Nome = "Bukayo", Cognome = "Saka", Nazionalità = "Inghilterra" },
    new Calciatore { Id = 5, Nome = "Raphinha", Cognome = "Dias", Nazionalità = "Brasile" },
    new Calciatore { Id = 6, Nome = "Kylian", Cognome = "Mbappé", Nazionalità = "Francia" },
    new Calciatore { Id = 7, Nome = "Niclas", Cognome = "Füllkrug", Nazionalità = "Germania" },
    new Calciatore { Id = 8, Nome = "Harry", Cognome = "Kane", Nazionalità = "Inghilterra" },
    new Calciatore { Id = 9, Nome = "Ousmane", Cognome = "Dembélé", Nazionalità = "Francia" },
    new Calciatore { Id = 10, Nome = "Lassine", Cognome = "Sinayoko", Nazionalità = "Mali" }
};


      listaCalciatori.ForEach(s=>db.Add(s));
      db.SaveChanges();

List<Gioca> listaGioca = new List<Gioca>()
{
    new Gioca { Id = 1, CampionatoId = 1, CalciatoreId = 1, GoalSegnati = 12, PartiteGiocate = 12 },
    new Gioca { Id = 2, CampionatoId = 3, CalciatoreId = 1, GoalSegnati = 5, PartiteGiocate = 11 },
    new Gioca { Id = 3, CampionatoId = 4, CalciatoreId = 1, GoalSegnati = 2, PartiteGiocate = 6 },
    new Gioca { Id = 4, CampionatoId = 1, CalciatoreId = 2, GoalSegnati = 10, PartiteGiocate = 12 },
    new Gioca { Id = 5, CampionatoId = 4, CalciatoreId = 2, GoalSegnati = 3, PartiteGiocate = 8 },
    new Gioca { Id = 6, CampionatoId = 2, CalciatoreId = 3, GoalSegnati = 9, PartiteGiocate = 11 },
    new Gioca { Id = 7, CampionatoId = 1, CalciatoreId = 3, GoalSegnati = 0, PartiteGiocate = 4 },
    new Gioca { Id = 8, CampionatoId = 2, CalciatoreId = 4, GoalSegnati = 6, PartiteGiocate = 11 },
    new Gioca { Id = 9, CampionatoId = 5, CalciatoreId = 4, GoalSegnati = 2, PartiteGiocate = 7 },
    new Gioca { Id = 10, CampionatoId = 3, CalciatoreId = 5, GoalSegnati = 15, PartiteGiocate = 12 },
    new Gioca { Id = 11, CampionatoId = 2, CalciatoreId = 5, GoalSegnati = 4, PartiteGiocate = 9 },
    new Gioca { Id = 12, CampionatoId = 3, CalciatoreId = 6, GoalSegnati = 10, PartiteGiocate = 12 },
    new Gioca { Id = 13, CampionatoId = 1, CalciatoreId = 6, GoalSegnati = 6, PartiteGiocate = 10 },
    new Gioca { Id = 14, CampionatoId = 4, CalciatoreId = 7, GoalSegnati = 10, PartiteGiocate = 11 },
    new Gioca { Id = 15, CampionatoId = 2, CalciatoreId = 7, GoalSegnati = 2, PartiteGiocate = 7 },
    new Gioca { Id = 16, CampionatoId = 4, CalciatoreId = 8, GoalSegnati = 9, PartiteGiocate = 11 },
    new Gioca { Id = 17, CampionatoId = 5, CalciatoreId = 8, GoalSegnati = 1, PartiteGiocate = 5 },
    new Gioca { Id = 18, CampionatoId = 5, CalciatoreId = 9, GoalSegnati = 6, PartiteGiocate = 10 },
    new Gioca { Id = 19, CampionatoId = 3, CalciatoreId = 9, GoalSegnati = 3, PartiteGiocate = 8 },
    new Gioca { Id = 20, CampionatoId = 5, CalciatoreId = 10, GoalSegnati = 8, PartiteGiocate = 11 }
};

listaGioca.ForEach(s=>db.Add(s));
db.SaveChanges();



    }
   static void Q1(string paeseinput, CampionatoContext db)
    {
        db.Campionati.Where(s=>s.Paese.Equals(paeseinput)).ToList().ForEach(s=>Console.WriteLine($"nome: {s.Nome}"));
    }
    static void Q2(int goalinput, CampionatoContext db)
    {
         var risultato=db.Gioca.Where(s=>s.GoalSegnati>goalinput)
         .Join(db.Calciatori,
         a=>a.CalciatoreId,
         b=>b.Id,
         (a,b)=>new{Nome=b.Nome, Cognome=b.Cognome}
         
         ).ToList();
        if (!db.Calciatori.Any())
        {
            Console.WriteLine("Giocatori non esistenti");
        }

        risultato.ForEach(s=>Console.WriteLine($"Nome: {s.Nome}, Cognome: {s.Cognome}"));
    }

    static void Q3(string nome,CampionatoContext db)
    {
        db.Campionati.Where(s=>s.Nome.Equals(nome))
        .Join(db.Partite,
         a=>a.Id,
         b=>b.Id,
         (a,b)=>new{data=a.DataInizio, NomeStadio=a.Nome}

        ).ToList().ForEach(s=>Console.WriteLine($"DataInizio: {s.data}, NomeStadio: {s.NomeStadio}"));
    }
    static void Q3_1(string nome, CampionatoContext db)
    {
         db.Campionati.Where(s=>s.Nome.Equals(nome))
        .Join(db.Partite,
         a=>a.Id,
         b=>b.Id,
         (a,b)=>new{data=a.DataInizio, NomeStadio=a.Nome}

        ).ToList().ForEach(s=>Console.WriteLine($"DataInizio: {s.data}, NomeStadio: {s.NomeStadio}"));
    }

    static void Q4(CampionatoContext db)
    {
        db.Calciatori.Join(db.Gioca,
        a=>a.Id,
        b=>b.Id,
        (a,b)=>new{a,b}

    ).GroupBy(s=>s.a.Cognome)
    .Select(s=>new{Congome=s.Key, NumeroPartite=s.Count()});
        
    }
    static void Q5(int id,CampionatoContext db)
    {
        db.Partite.Where(s=>s.Id.Equals(id));
    }
    static void Main(string[] args)
    {
        var db=new CampionatoContext();
        //PopulateDb(db);
        //Q1("Italia", db);
        //Q2(0,db);
        //Q3("Serie A",db);
        Q4(db);
        Console.ReadLine();
  }
}

    

