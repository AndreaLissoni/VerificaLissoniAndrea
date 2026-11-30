using System;
using System.Security.AccessControl;

namespace VerificaEfCore.Model;

public class Partita
{
 public int Id { get; set; }
 public DateOnly DataPartita { get; set; }
 public int CampionatoId { get; set; }
 public Campionato Campionato { get; set; }
 public string Stadio { get; set; }
 public List<Calciatore> Calciatores { get; set; }=[];
 public List<Designazione> designaziones { get; set; }=[]; 
}
