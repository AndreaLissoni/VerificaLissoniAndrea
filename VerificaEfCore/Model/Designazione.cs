using System;

namespace VerificaEfCore.Model;

public class Designazione
{
  public int ArbitroId { get; set; }
  public Arbitro Arbitro { get; set; }
  public int PartitaId { get; set; }
  public Partita Partita { get; set; }
  public DateOnly DataDiAssegnazione { get; set; }
  public int Tariffa { get; set; }
}
