using System;

namespace VerificaEfCore.Model;

public class Campionato
{
  public int Id { get; set; }
  public string Nome { get; set; }
  public DateOnly DataInizio { get; set; }
  public string Paese { get; set; }
  public List<Gioca> giocas { get; set; }=[];
  
  }
