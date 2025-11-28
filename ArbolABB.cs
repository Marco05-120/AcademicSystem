using System;
using System.Collections.Generic;

namespace AcademicSystem {
 public class ArbolABB {
  public Nodo Raiz;

  public void Insertar(Estudiante e){ Raiz = InsertarRec(Raiz,e); }
  private Nodo InsertarRec(Nodo r, Estudiante e){
    if(r==null) return new Nodo(e);
    if(e.Id < r.Est.Id) r.Izq = InsertarRec(r.Izq,e);
    else if(e.Id > r.Est.Id) r.Der = InsertarRec(r.Der,e);
    return r;
  }

  public Estudiante Buscar(int id){
    var p=Raiz;
    while(p!=null){
      if(id==p.Est.Id) return p.Est;
      p = id < p.Est.Id ? p.Izq : p.Der;
    }
    return null;
  }

  public void Eliminar(int id){ Raiz = EliminarRec(Raiz,id); }
  private Nodo EliminarRec(Nodo r,int id){
    if(r==null) return null;
    if(id < r.Est.Id) r.Izq=EliminarRec(r.Izq,id);
    else if(id > r.Est.Id) r.Der=EliminarRec(r.Der,id);
    else {
      if(r.Izq==null) return r.Der;
      if(r.Der==null) return r.Izq;
      Nodo min = r.Der;
      while(min.Izq!=null) min=min.Izq;
      r.Est = min.Est;
      r.Der = EliminarRec(r.Der,min.Est.Id);
    }
    return r;
  }

  public void InOrden(List<Estudiante> l) => In(r=>l.Add(r.Est),Raiz);
  private void In(Action<Nodo> a, Nodo r){
    if(r==null) return;
    In(a,r.Izq); a(r); In(a,r.Der);
  }
 }
}
