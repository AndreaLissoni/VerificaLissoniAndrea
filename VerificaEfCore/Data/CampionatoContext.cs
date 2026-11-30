using System;
using Microsoft.EntityFrameworkCore;
using VerificaEfCore.Model;

namespace VerificaEfCore.Data;

public class CampionatoContext:DbContext
{
  public string DbPath { get; }
  public DbSet<Calciatore> Calciatori { get; set; }
  public DbSet<Campionato> Campionati{ get; set; }
  public DbSet<Gioca> Gioca { get; set; }
  public DbSet<Partita> Partite { get; set; }
  public CampionatoContext()
  {
     var folder=AppContext.BaseDirectory;
     var path=Path.Combine(folder,"../../../campionato.db");
     DbPath=path;
  }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite($"Data Source = {DbPath}");
    }
}
