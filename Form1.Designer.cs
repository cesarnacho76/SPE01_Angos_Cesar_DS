namespace progrm3
{
    partial class frmTabControl
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tabControl1 = new TabControl();
            tpResumen = new TabPage();
            btnAnterior3 = new Button();
            btnConfirmar = new Button();
            lblResumen = new Label();
            txtNombre = new TextBox();
            txtCorreo = new TextBox();
            chkbeca = new CheckBox();
            btnsiguiente1 = new Button();
            lblNombre = new Label();
            lblCorreo = new Label();
            cmbMateria = new ComboBox();
            btnSiguiente2 = new Button();
            bntAnterior2 = new Button();
            lblMateria = new Label();
            tabPage2 = new TabPage();
            tabPage3 = new TabPage();
            tabControl1.SuspendLayout();
            tpResumen.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tpResumen);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Location = new Point(1, -1);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(905, 598);
            tabControl1.TabIndex = 0;
            // 
            // tpResumen
            // 
            tpResumen.Controls.Add(btnAnterior3);
            tpResumen.Controls.Add(btnConfirmar);
            tpResumen.Controls.Add(lblResumen);
            tpResumen.Location = new Point(4, 24);
            tpResumen.Name = "tpResumen";
            tpResumen.Padding = new Padding(3);
            tpResumen.Size = new Size(897, 570);
            tpResumen.TabIndex = 2;
            tpResumen.Text = "Resumen";
            tpResumen.UseVisualStyleBackColor = true;
            // 
            // btnAnterior3
            // 
            btnAnterior3.Location = new Point(103, 158);
            btnAnterior3.Name = "btnAnterior3";
            btnAnterior3.Size = new Size(75, 23);
            btnAnterior3.TabIndex = 2;
            btnAnterior3.Text = "Anterior";
            btnAnterior3.UseVisualStyleBackColor = true;
            // 
            // btnConfirmar
            // 
            btnConfirmar.Location = new Point(315, 158);
            btnConfirmar.Name = "btnConfirmar";
            btnConfirmar.Size = new Size(75, 23);
            btnConfirmar.TabIndex = 1;
            btnConfirmar.Text = "Confirmar";
            btnConfirmar.UseVisualStyleBackColor = true;
            // 
            // lblResumen
            // 
            lblResumen.AutoSize = true;
            lblResumen.Location = new Point(159, 91);
            lblResumen.Name = "lblResumen";
            lblResumen.Size = new Size(104, 15);
            lblResumen.TabIndex = 0;
            lblResumen.Text = "Resumen de datos";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(175, 105);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(181, 23);
            txtNombre.TabIndex = 0;
            // 
            // txtCorreo
            // 
            txtCorreo.Location = new Point(175, 183);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(181, 23);
            txtCorreo.TabIndex = 1;
            // 
            // chkbeca
            // 
            chkbeca.AutoSize = true;
            chkbeca.Location = new Point(434, 256);
            chkbeca.Name = "chkbeca";
            chkbeca.Size = new Size(158, 19);
            chkbeca.TabIndex = 2;
            chkbeca.Text = "Solicitar Beca Academica";
            chkbeca.UseVisualStyleBackColor = true;
            // 
            // btnsiguiente1
            // 
            btnsiguiente1.Location = new Point(175, 295);
            btnsiguiente1.Name = "btnsiguiente1";
            btnsiguiente1.Size = new Size(75, 23);
            btnsiguiente1.TabIndex = 3;
            btnsiguiente1.Text = "Siguiente";
            btnsiguiente1.UseVisualStyleBackColor = true;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(63, 109);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(110, 15);
            lblNombre.TabIndex = 4;
            lblNombre.Text = "Nombre Completo:";
            // 
            // lblCorreo
            // 
            lblCorreo.AutoSize = true;
            lblCorreo.Location = new Point(61, 186);
            lblCorreo.Name = "lblCorreo";
            lblCorreo.Size = new Size(108, 15);
            lblCorreo.TabIndex = 5;
            lblCorreo.Text = "Correo electronico:";
            // 
            // cmbMateria
            // 
            cmbMateria.FormattingEnabled = true;
            cmbMateria.Location = new Point(271, 188);
            cmbMateria.Name = "cmbMateria";
            cmbMateria.Size = new Size(251, 23);
            cmbMateria.TabIndex = 1;
            // 
            // btnSiguiente2
            // 
            btnSiguiente2.Location = new Point(498, 292);
            btnSiguiente2.Name = "btnSiguiente2";
            btnSiguiente2.Size = new Size(75, 23);
            btnSiguiente2.TabIndex = 2;
            btnSiguiente2.Text = "Siguiente";
            btnSiguiente2.UseVisualStyleBackColor = true;
            // 
            // bntAnterior2
            // 
            bntAnterior2.Location = new Point(240, 292);
            bntAnterior2.Name = "bntAnterior2";
            bntAnterior2.Size = new Size(75, 23);
            bntAnterior2.TabIndex = 3;
            bntAnterior2.Text = "Anterior";
            bntAnterior2.UseVisualStyleBackColor = true;
            // 
            // lblMateria
            // 
            lblMateria.AutoSize = true;
            lblMateria.Location = new Point(271, 154);
            lblMateria.Name = "lblMateria";
            lblMateria.Size = new Size(135, 15);
            lblMateria.TabIndex = 4;
            lblMateria.Text = "Seleccione una materia: ";
            // 
            // tabPage2
            // 
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(897, 570);
            tabPage2.TabIndex = 3;
            tabPage2.Text = "tabPage2";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // tabPage3
            // 
            tabPage3.Location = new Point(4, 24);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(897, 570);
            tabPage3.TabIndex = 4;
            tabPage3.Text = "tabPage3";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // frmTabControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(918, 596);
            Controls.Add(tabControl1);
            Name = "frmTabControl";
            Text = "Asistencia de Registro";
            tabControl1.ResumeLayout(false);
            tpResumen.ResumeLayout(false);
            tpResumen.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tpCurso;
        private TabPage tpResumen;
        private Label lblCorreo;
        private Label lblNombre;
        private Button btnsiguiente1;
        private CheckBox chkbeca;
        private TextBox txtCorreo;
        private TextBox txtNombre;
        private Label lblMateria;
        private Button bntAnterior2;
        private Button btnSiguiente2;
        private ComboBox cmbMateria;
        private Button btnAnterior3;
        private Button btnConfirmar;
        private Label lblResumen;
        private TabPage tabPage2;
        private TabPage tabPage3;
    }
}
