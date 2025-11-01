namespace Cliente
{
    partial class Formulario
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
            nombreCaja = new TextBox();
            Nombre = new Label();
            validador = new CheckBox();
            aceptar = new Button();
            plazaAsignada = new TextBox();
            label2 = new Label();
            label3 = new Label();
            errorCaja = new TextBox();
            groupBox1 = new GroupBox();
            SuspendLayout();
            // 
            // nombreCaja
            // 
            nombreCaja.Location = new Point(44, 75);
            nombreCaja.Name = "nombreCaja";
            nombreCaja.Size = new Size(417, 27);
            nombreCaja.TabIndex = 0;
            // 
            // Nombre
            // 
            Nombre.AutoSize = true;
            Nombre.Location = new Point(46, 35);
            Nombre.Name = "Nombre";
            Nombre.Size = new Size(147, 20);
            Nombre.TabIndex = 1;
            Nombre.Text = "Nombre Comprador:";
            // 
            // validador
            // 
            validador.AutoSize = true;
            validador.Location = new Point(52, 139);
            validador.Name = "validador";
            validador.Size = new Size(133, 24);
            validador.TabIndex = 2;
            validador.Text = "Tiene Cargador";
            validador.UseVisualStyleBackColor = true;
            // 
            // aceptar
            // 
            aceptar.Location = new Point(348, 136);
            aceptar.Name = "aceptar";
            aceptar.Size = new Size(113, 29);
            aceptar.TabIndex = 3;
            aceptar.Text = "Aceptar";
            aceptar.UseVisualStyleBackColor = true;
            aceptar.Click += aceptar_Click;
            // 
            // plazaAsignada
            // 
            plazaAsignada.Location = new Point(52, 275);
            plazaAsignada.Name = "plazaAsignada";
            plazaAsignada.Size = new Size(417, 27);
            plazaAsignada.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(54, 239);
            label2.Name = "label2";
            label2.Size = new Size(149, 20);
            label2.TabIndex = 5;
            label2.Text = "Num. Plaza Asignada";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(54, 329);
            label3.Name = "label3";
            label3.Size = new Size(46, 20);
            label3.TabIndex = 6;
            label3.Text = "Errror";
            // 
            // errorCaja
            // 
            errorCaja.Location = new Point(52, 361);
            errorCaja.Name = "errorCaja";
            errorCaja.Size = new Size(417, 27);
            errorCaja.TabIndex = 7;
            // 
            // groupBox1
            // 
            groupBox1.Location = new Point(44, 201);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(437, 208);
            groupBox1.TabIndex = 8;
            groupBox1.TabStop = false;
            groupBox1.Text = "Respuestas";
            // 
            // Formulario
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(531, 441);
            Controls.Add(errorCaja);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(plazaAsignada);
            Controls.Add(aceptar);
            Controls.Add(validador);
            Controls.Add(Nombre);
            Controls.Add(nombreCaja);
            Controls.Add(groupBox1);
            Name = "Formulario";
            Text = "Sistema de Reservas de Plazas";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox nombreCaja;
        private Label Nombre;
        private CheckBox validador;
        private Button aceptar;
        private TextBox plazaAsignada;
        private Label label2;
        private Label label3;
        private TextBox errorCaja;
        private GroupBox groupBox1;
    }
}
