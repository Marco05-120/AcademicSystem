namespace AcademicSystem {
 public class Nodo {
  public Estudiante Est {get;set;}
  public Nodo Izq {get;set;}
  public Nodo Der {get;set;}
  public Nodo(Estudiante e){Est=e;}
 }
}
