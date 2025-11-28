using System;
using System.Linq;
using System.Windows.Forms;

namespace AcademicSystem {
    public partial class Form1 : Form
    {
        ArbolABB arbol = new();

        public Form1() { InitializeComponent(); }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            var est = new Estudiante
            {
                Id = int.Parse(txtId.Text),
                Nombre = txtNombre.Text,
                Edad = int.Parse(txtEdad.Text),
                Calificacion = double.Parse(txtCalificacion.Text)
            };

            arbol.Insertar(est);
            MessageBox.Show("Insertado");
        }

        private void btnListar_Click(object sender, EventArgs e)
        {
            lstEstudiantes.Items.Clear();
            var list = new System.Collections.Generic.List<Estudiante>();
            arbol.InOrden(list);
            list.ForEach(e => lstEstudiantes.Items.Add(e));
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            var r = arbol.Buscar(int.Parse(txtId.Text));
            MessageBox.Show(r == null ? "No encontrado" : r.ToString());
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            arbol.Eliminar(int.Parse(txtId.Text));
            MessageBox.Show("Eliminado (si existía)");
        }

        private void btnPromedio_Click(object sender, EventArgs e)
        {
            var est = arbol.Buscar(int.Parse(txtId.Text));
            if (est == null) { MessageBox.Show("No existe"); return; }
            if (est.Materias.Count == 0) { MessageBox.Show("Sin materias"); return; }
            double p = est.Materias.Values.Average();
            MessageBox.Show($"Promedio: {p}");
        }

        private void btnMaterias_Click(object sender, EventArgs e)
        {
            var est = arbol.Buscar(int.Parse(txtId.Text));
            if (est == null)
            {
                MessageBox.Show("No existe el estudiante");
                return;
            }

            FormMaterias fm = new FormMaterias(est);
            fm.ShowDialog();
        }
    }
}
