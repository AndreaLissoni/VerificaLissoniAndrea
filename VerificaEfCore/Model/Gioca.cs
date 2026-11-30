using System;

namespace VerificaEfCore.Model;

public class Gioca
{
  public int Id { get; set; }
  public int CampionatoId { get; set; }
  public Campionato Campionato { get; set; }
  public int CalciatoreId { get; set; }
  public Calciatore Calciatore { get; set; }
  public int GoalSegnati { get; set; }
  public int PartiteGiocate { get; set; }
}
