namespace StatusStrip
{
    partial class Form1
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
            textBox1 = new TextBox();
            btnGuardar = new Button();
            btnLimpiar = new Button();
            statusStrip1 = new System.Windows.Forms.StatusStrip();
            lblEstadoEdicion = new ToolStripStatusLabel();
            lblCursor = new ToolStripStatusLabel();
            pbGuardado = new ToolStripProgressBar();
            lblHoraSistema = new ToolStripStatusLabel();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new Point(389, 98);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(100, 23);
            textBox1.TabIndex = 0;
            textBox1.Click += textBox1_Actualizar;
            textBox1.TextChanged += textBox1_Actualizar;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(532, 205);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(75, 23);
            btnGuardar.TabIndex = 1;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(555, 257);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(75, 23);
            btnLimpiar.TabIndex = 2;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblEstadoEdicion, lblCursor, pbGuardado, lblHoraSistema });
            statusStrip1.Location = new Point(0, 426);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(800, 24);
            statusStrip1.TabIndex = 3;
            statusStrip1.Text = "statusStrip1";
            // 
            // lblEstadoEdicion
            // 
            lblEstadoEdicion.BorderSides = ToolStripStatusLabelBorderSides.Right;
            lblEstadoEdicion.BorderStyle = Border3DStyle.Etched;
            lblEstadoEdicion.Name = "lblEstadoEdicion";
            lblEstadoEdicion.Size = new Size(447, 19);
            lblEstadoEdicion.Spring = true;
            lblEstadoEdicion.Text = "toolStripStatusLabel1";
            // 
            // lblCursor
            // 
            lblCursor.Name = "lblCursor";
            lblCursor.Size = new Size(118, 19);
            lblCursor.Text = "toolStripStatusLabel1";
            // 
            // pbGuardado
            // 
            pbGuardado.Name = "pbGuardado";
            pbGuardado.Size = new Size(100, 18);
            // 
            // lblHoraSistema
            // 
            lblHoraSistema.Name = "lblHoraSistema";
            lblHoraSistema.Size = new Size(118, 19);
            lblHoraSistema.Text = "toolStripStatusLabel1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(statusStrip1);
            Controls.Add(btnLimpiar);
            Controls.Add(btnGuardar);
            Controls.Add(textBox1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private Button btnGuardar;
        private Button btnLimpiar;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private ToolStripStatusLabel lblEstadoEdicion;
        private ToolStripStatusLabel lblCursor;
        private ToolStripProgressBar pbGuardado;
        private ToolStripStatusLabel lblHoraSistema;
    }
}
