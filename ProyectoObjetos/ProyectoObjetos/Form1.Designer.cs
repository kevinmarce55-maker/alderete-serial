namespace ProyectoObjetos
{
    partial class progfiltro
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
            components = new System.ComponentModel.Container();
            label1 = new Label();
            textBox1 = new TextBox();
            label2 = new Label();
            juego = new ComboBox();
            label3 = new Label();
            chkPC = new CheckBox();
            chkconsola = new CheckBox();
            chkmovil = new CheckBox();
            btnfiltro = new Button();
            plataforma = new DataGridView();
            btnBorrar = new Button();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            cmbAltaPlataforma = new ComboBox();
            btnAgregar = new Button();
            txtAltaAmigo = new TextBox();
            txtAltaJuego = new TextBox();
            contextMenuStrip1 = new ContextMenuStrip(components);
            eliminarEsteJuegoDeLaBaseDeDatosToolStripMenuItem = new ToolStripMenuItem();
            editarNombreDeEsteJuegoToolStripMenuItem = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)plataforma).BeginInit();
            contextMenuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 52);
            label1.Name = "label1";
            label1.Size = new Size(81, 15);
            label1.TabIndex = 0;
            label1.Text = "Buscar Amigo";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(12, 71);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(81, 23);
            textBox1.TabIndex = 1;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(131, 52);
            label2.Name = "label2";
            label2.Size = new Size(38, 15);
            label2.TabIndex = 2;
            label2.Text = "Juego";
            // 
            // juego
            // 
            juego.DropDownStyle = ComboBoxStyle.DropDownList;
            juego.FormattingEnabled = true;
            juego.Location = new Point(99, 71);
            juego.Name = "juego";
            juego.Size = new Size(121, 23);
            juego.TabIndex = 3;
            juego.SelectedIndexChanged += juego_SelectedIndexChanged;
            juego.MouseDown += juego_MouseDown;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(579, 99);
            label3.Name = "label3";
            label3.Size = new Size(65, 15);
            label3.TabIndex = 4;
            label3.Text = "Plataforma";
            // 
            // chkPC
            // 
            chkPC.AutoSize = true;
            chkPC.Location = new Point(535, 115);
            chkPC.Name = "chkPC";
            chkPC.Size = new Size(41, 19);
            chkPC.TabIndex = 5;
            chkPC.Text = "PC";
            chkPC.UseVisualStyleBackColor = true;
            chkPC.CheckedChanged += chkPC_CheckedChanged;
            // 
            // chkconsola
            // 
            chkconsola.AutoSize = true;
            chkconsola.Location = new Point(582, 117);
            chkconsola.Name = "chkconsola";
            chkconsola.Size = new Size(69, 19);
            chkconsola.TabIndex = 6;
            chkconsola.Text = "Consola";
            chkconsola.UseVisualStyleBackColor = true;
            chkconsola.CheckedChanged += chkconsola_CheckedChanged;
            // 
            // chkmovil
            // 
            chkmovil.AutoSize = true;
            chkmovil.Location = new Point(657, 117);
            chkmovil.Name = "chkmovil";
            chkmovil.Size = new Size(56, 19);
            chkmovil.TabIndex = 7;
            chkmovil.Text = "Movil";
            chkmovil.UseVisualStyleBackColor = true;
            chkmovil.CheckedChanged += chkmovil_CheckedChanged;
            // 
            // btnfiltro
            // 
            btnfiltro.Location = new Point(555, 150);
            btnfiltro.Name = "btnfiltro";
            btnfiltro.Size = new Size(121, 31);
            btnfiltro.TabIndex = 8;
            btnfiltro.Text = "Filtrar";
            btnfiltro.UseVisualStyleBackColor = true;
            btnfiltro.Click += filtro_Click;
            // 
            // plataforma
            // 
            plataforma.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            plataforma.Location = new Point(12, 115);
            plataforma.Name = "plataforma";
            plataforma.Size = new Size(328, 149);
            plataforma.TabIndex = 9;
            plataforma.CellContentClick += plataforma_CellContentClick;
            // 
            // btnBorrar
            // 
            btnBorrar.Location = new Point(555, 207);
            btnBorrar.Name = "btnBorrar";
            btnBorrar.Size = new Size(121, 31);
            btnBorrar.TabIndex = 10;
            btnBorrar.Text = "Eliminar seleccion";
            btnBorrar.UseVisualStyleBackColor = true;
            btnBorrar.Click += btnBorrar_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(388, 97);
            label4.Name = "label4";
            label4.Size = new Size(46, 15);
            label4.TabIndex = 11;
            label4.Text = "Amigo:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(388, 158);
            label5.Name = "label5";
            label5.Size = new Size(41, 15);
            label5.TabIndex = 13;
            label5.Text = "Juego:";
            label5.Click += label5_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(375, 223);
            label6.Name = "label6";
            label6.Size = new Size(68, 15);
            label6.TabIndex = 15;
            label6.Text = "Plataforma:";
            label6.Click += label6_Click;
            // 
            // cmbAltaPlataforma
            // 
            cmbAltaPlataforma.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAltaPlataforma.FormattingEnabled = true;
            cmbAltaPlataforma.Location = new Point(346, 241);
            cmbAltaPlataforma.Name = "cmbAltaPlataforma";
            cmbAltaPlataforma.Size = new Size(121, 23);
            cmbAltaPlataforma.TabIndex = 16;
            cmbAltaPlataforma.SelectedIndexChanged += cmbAltaPlataforma_SelectedIndexChanged;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(346, 285);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(121, 31);
            btnAgregar.TabIndex = 17;
            btnAgregar.Text = "Guardar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // txtAltaAmigo
            // 
            txtAltaAmigo.Location = new Point(346, 115);
            txtAltaAmigo.Name = "txtAltaAmigo";
            txtAltaAmigo.Size = new Size(121, 23);
            txtAltaAmigo.TabIndex = 18;
            // 
            // txtAltaJuego
            // 
            txtAltaJuego.Location = new Point(346, 176);
            txtAltaJuego.Name = "txtAltaJuego";
            txtAltaJuego.Size = new Size(121, 23);
            txtAltaJuego.TabIndex = 19;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { eliminarEsteJuegoDeLaBaseDeDatosToolStripMenuItem, editarNombreDeEsteJuegoToolStripMenuItem });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(279, 48);
            // 
            // eliminarEsteJuegoDeLaBaseDeDatosToolStripMenuItem
            // 
            eliminarEsteJuegoDeLaBaseDeDatosToolStripMenuItem.Name = "eliminarEsteJuegoDeLaBaseDeDatosToolStripMenuItem";
            eliminarEsteJuegoDeLaBaseDeDatosToolStripMenuItem.Size = new Size(278, 22);
            eliminarEsteJuegoDeLaBaseDeDatosToolStripMenuItem.Text = "Eliminar este juego de la Base de Datos";
            eliminarEsteJuegoDeLaBaseDeDatosToolStripMenuItem.Click += eliminarEsteJuegoDeLaBaseDeDatosToolStripMenuItem_Click_1;
            // 
            // editarNombreDeEsteJuegoToolStripMenuItem
            // 
            editarNombreDeEsteJuegoToolStripMenuItem.Name = "editarNombreDeEsteJuegoToolStripMenuItem";
            editarNombreDeEsteJuegoToolStripMenuItem.Size = new Size(278, 22);
            editarNombreDeEsteJuegoToolStripMenuItem.Text = "Editar nombre de este juego";
            editarNombreDeEsteJuegoToolStripMenuItem.Click += editarNombreDeEsteJuegoToolStripMenuItem_Click;
            // 
            // progfiltro
            // 
            ClientSize = new Size(725, 358);
            Controls.Add(txtAltaJuego);
            Controls.Add(txtAltaAmigo);
            Controls.Add(btnAgregar);
            Controls.Add(cmbAltaPlataforma);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(btnBorrar);
            Controls.Add(plataforma);
            Controls.Add(btnfiltro);
            Controls.Add(chkmovil);
            Controls.Add(chkconsola);
            Controls.Add(chkPC);
            Controls.Add(label3);
            Controls.Add(juego);
            Controls.Add(label2);
            Controls.Add(textBox1);
            Controls.Add(label1);
            Name = "progfiltro";
            Text = "Filtro de Amigos";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)plataforma).EndInit();
            contextMenuStrip1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private Label label1;
        private TextBox textBox1;
        private Label label2;
        private ComboBox juego;
        private Label label3;
        private CheckBox chkPC;
        private CheckBox chkconsola;
        private CheckBox chkmovil;
        private Button btnfiltro;
        private DataGridView plataforma;
        private Button btnBorrar;
        private Label label4;
        private Label label5;
        private Label label6;
        private ComboBox cmbAltaPlataforma;
        private Button btnAgregar;
        private TextBox txtAltaAmigo;
        private TextBox txtAltaJuego;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem eliminarEsteJuegoDeLaBaseDeDatosToolStripMenuItem;
        private ToolStripMenuItem editarNombreDeEsteJuegoToolStripMenuItem;
    }
}