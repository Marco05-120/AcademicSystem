using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AcademicSystem
{
    public partial class FormMaterias : Form
    {
        public Estudiante estudiante;
        public FormMaterias(Estudiante est)
        {
            InitializeComponent();
            estudiante = est;
            CargarMaterias();
        }

        private void CargarMaterias()
        {
            listMaterias.Items.Clear();
            foreach (var m in estudiante.Materias)
            {
                listMaterias.Items.Add($"{m.Key} - {m.Value}");
            }
        }

        private void btnAgregarMateria_Click(object sender, EventArgs e)
        {
            string materia = txtMateria.Text;
            double calificacion = double.Parse(txtCalificacion.Text);

            estudiante.Materias[materia] = calificacion;

            CargarMaterias();
        }
    }
}
