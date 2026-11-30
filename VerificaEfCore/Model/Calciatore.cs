using System;

namespace VerificaEfCore.Model;

public class Calciatore
{
  public int Id { get; set; }
  public string Nome { get; set; }
  public string Cognome { get; set; }
  public string Nazionalità { get; set; }
public List<Gioca> giocas { get; set; }=[];
}
