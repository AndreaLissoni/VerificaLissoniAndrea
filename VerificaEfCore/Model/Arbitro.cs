using System;

namespace VerificaEfCore.Model;

public class Arbitro
{
 public int ArbitroId { get; set; }
 public string Cognome { get; set; }
 public string Nome { get; set; }
 public int Età { get; set; }
 public string Città { get; set; }
 public List<Designazione> Designaziones { get; set; }=[];
}
