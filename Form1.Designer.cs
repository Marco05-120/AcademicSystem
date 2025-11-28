namespace AcademicSystem {
 partial class Form1 {
  private System.ComponentModel.IContainer components = null;
  private System.Windows.Forms.TextBox txtId;
  private System.Windows.Forms.TextBox txtNombre;
  private System.Windows.Forms.TextBox txtEdad;
  private System.Windows.Forms.TextBox txtCalificacion;
  private System.Windows.Forms.Button btnAgregar;
  private System.Windows.Forms.Button btnListar;
  private System.Windows.Forms.Button btnBuscar;
  private System.Windows.Forms.Button btnEliminar;
  private System.Windows.Forms.Button btnPromedio;
  private System.Windows.Forms.ListBox lstEstudiantes;

        private void InitializeComponent()
        {
            txtId = new System.Windows.Forms.TextBox();
            txtNombre = new System.Windows.Forms.TextBox();
            txtEdad = new System.Windows.Forms.TextBox();
            txtCalificacion = new System.Windows.Forms.TextBox();
            btnAgregar = new System.Windows.Forms.Button();
            btnListar = new System.Windows.Forms.Button();
            btnBuscar = new System.Windows.Forms.Button();
            btnEliminar = new System.Windows.Forms.Button();
            btnPromedio = new System.Windows.Forms.Button();
            lstEstudiantes = new System.Windows.Forms.ListBox();
            label1 = new System.Windows.Forms.Label();
            label2 = new System.Windows.Forms.Label();
            label3 = new System.Windows.Forms.Label();
            label4 = new System.Windows.Forms.Label();
            btnMaterias = new System.Windows.Forms.Button();
            SuspendLayout();
            // 
            // txtId
            // 
            txtId.Location = new System.Drawing.Point(120, 40);
            txtId.Name = "txtId";
            txtId.Size = new System.Drawing.Size(100, 27);
            txtId.TabIndex = 0;
            // 
            // txtNombre
            // 
            txtNombre.Location = new System.Drawing.Point(120, 80);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new System.Drawing.Size(100, 27);
            txtNombre.TabIndex = 1;
            // 
            // txtEdad
            // 
            txtEdad.Location = new System.Drawing.Point(120, 120);
            txtEdad.Name = "txtEdad";
            txtEdad.Size = new System.Drawing.Size(100, 27);
            txtEdad.TabIndex = 2;
            // 
            // txtCalificacion
            // 
            txtCalificacion.Location = new System.Drawing.Point(120, 160);
            txtCalificacion.Name = "txtCalificacion";
            txtCalificacion.Size = new System.Drawing.Size(100, 27);
            txtCalificacion.TabIndex = 3;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new System.Drawing.Point(350, 40);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new System.Drawing.Size(75, 27);
            btnAgregar.TabIndex = 4;
            btnAgregar.Text = "Agregar";
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnListar
            // 
            btnListar.Location = new System.Drawing.Point(450, 40);
            btnListar.Name = "btnListar";
            btnListar.Size = new System.Drawing.Size(75, 27);
            btnListar.TabIndex = 5;
            btnListar.Text = "Listar";
            btnListar.Click += btnListar_Click;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new System.Drawing.Point(350, 90);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new System.Drawing.Size(84, 34);
            btnBuscar.TabIndex = 6;
            btnBuscar.Text = "Buscar";
            btnBuscar.Click += btnBuscar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new System.Drawing.Point(450, 90);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new System.Drawing.Size(75, 34);
            btnEliminar.TabIndex = 7;
            btnEliminar.Text = "Eliminar";
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnPromedio
            // 
            btnPromedio.Location = new System.Drawing.Point(442, 153);
            btnPromedio.Name = "btnPromedio";
            btnPromedio.Size = new System.Drawing.Size(83, 34);
            btnPromedio.TabIndex = 8;
            btnPromedio.Text = "Promedio";
            btnPromedio.Click += btnPromedio_Click;
            // 
            // lstEstudiantes
            // 
            lstEstudiantes.ItemHeight = 20;
            lstEstudiantes.Location = new System.Drawing.Point(20, 220);
            lstEstudiantes.Name = "lstEstudiantes";
            lstEstudiantes.Size = new System.Drawing.Size(500, 144);
            lstEstudiantes.TabIndex = 9;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new System.Drawing.Point(33, 47);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(71, 20);
            label1.TabIndex = 10;
            label1.Text = "Matricula";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new System.Drawing.Point(40, 90);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(64, 20);
            label2.TabIndex = 11;
            label2.Text = "Nombre";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new System.Drawing.Point(45, 127);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(43, 20);
            label3.TabIndex = 12;
            label3.Text = "Edad";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new System.Drawing.Point(18, 167);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(86, 20);
            label4.TabIndex = 13;
            label4.Text = "Calificacion";
            // 
            // btnMaterias
            // 
            btnMaterias.Location = new System.Drawing.Point(350, 153);
            btnMaterias.Name = "btnMaterias";
            btnMaterias.Size = new System.Drawing.Size(83, 34);
            btnMaterias.TabIndex = 14;
            btnMaterias.Text = "Materias";
            btnMaterias.Click += btnMaterias_Click;
            // 
            // Form1
            // 
            ClientSize = new System.Drawing.Size(600, 400);
            Controls.Add(btnMaterias);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtId);
            Controls.Add(txtNombre);
            Controls.Add(txtEdad);
            Controls.Add(txtCalificacion);
            Controls.Add(btnAgregar);
            Controls.Add(btnListar);
            Controls.Add(btnBuscar);
            Controls.Add(btnEliminar);
            Controls.Add(btnPromedio);
            Controls.Add(lstEstudiantes);
            Name = "Form1";
            Text = "Academic System";
            ResumeLayout(false);
            PerformLayout();
        }
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnMaterias;
    }
}
