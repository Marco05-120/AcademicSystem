namespace AcademicSystem
{
    partial class FormMaterias
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtMateria = new System.Windows.Forms.TextBox();
            txtCalificacion = new System.Windows.Forms.TextBox();
            btnAgregarMateria = new System.Windows.Forms.Button();
            listMaterias = new System.Windows.Forms.ListBox();
            label1 = new System.Windows.Forms.Label();
            label2 = new System.Windows.Forms.Label();
            SuspendLayout();
            // 
            // txtMateria
            // 
            txtMateria.Location = new System.Drawing.Point(195, 75);
            txtMateria.Name = "txtMateria";
            txtMateria.Size = new System.Drawing.Size(125, 27);
            txtMateria.TabIndex = 0;
            // 
            // txtCalificacion
            // 
            txtCalificacion.Location = new System.Drawing.Point(195, 131);
            txtCalificacion.Name = "txtCalificacion";
            txtCalificacion.Size = new System.Drawing.Size(125, 27);
            txtCalificacion.TabIndex = 1;
            // 
            // btnAgregarMateria
            // 
            btnAgregarMateria.Location = new System.Drawing.Point(400, 75);
            btnAgregarMateria.Name = "btnAgregarMateria";
            btnAgregarMateria.Size = new System.Drawing.Size(151, 100);
            btnAgregarMateria.TabIndex = 2;
            btnAgregarMateria.Text = "Agregar Materia";
            btnAgregarMateria.UseVisualStyleBackColor = true;
            btnAgregarMateria.Click += btnAgregarMateria_Click;
            // 
            // listMaterias
            // 
            listMaterias.FormattingEnabled = true;
            listMaterias.ItemHeight = 20;
            listMaterias.Location = new System.Drawing.Point(103, 212);
            listMaterias.Name = "listMaterias";
            listMaterias.Size = new System.Drawing.Size(239, 84);
            listMaterias.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new System.Drawing.Point(103, 82);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(60, 20);
            label1.TabIndex = 4;
            label1.Text = "Materia";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new System.Drawing.Point(103, 138);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(37, 20);
            label2.TabIndex = 5;
            label2.Text = "calif";
            // 
            // FormMaterias
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(800, 450);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(listMaterias);
            Controls.Add(btnAgregarMateria);
            Controls.Add(txtCalificacion);
            Controls.Add(txtMateria);
            Name = "FormMaterias";
            Text = "FormMaterias";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TextBox txtMateria;
        private System.Windows.Forms.TextBox txtCalificacion;
        private System.Windows.Forms.Button btnAgregarMateria;
        private System.Windows.Forms.ListBox listMaterias;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}