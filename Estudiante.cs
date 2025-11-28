using System.Collections.Generic;

namespace AcademicSystem {
 public class Estudiante {
  public int Id {get;set;}
  public string Nombre {get;set;}
  public int Edad {get;set;}
  public double Calificacion {get;set;}
  public Dictionary<string,double> Materias {get;set;} = new();
  public HashSet<string> Actividades {get;set;} = new();
  public override string ToString()=> $"{Id} - {Nombre} - {Calificacion}";
 }
}
