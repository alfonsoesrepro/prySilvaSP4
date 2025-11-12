namespace prySilvaSP4
{
    partial class frmCompetencia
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
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCompetencia));
            lblParticipantes = new Label();
            lblPosiciones = new Label();
            dgvPosiciones = new DataGridView();
            clmPrueba = new DataGridViewTextBoxColumn();
            clmParticipante1 = new DataGridViewTextBoxColumn();
            clmParticipante2 = new DataGridViewTextBoxColumn();
            clmParticipante3 = new DataGridViewTextBoxColumn();
            clmParticipante4 = new DataGridViewTextBoxColumn();
            clmParticipante5 = new DataGridViewTextBoxColumn();
            clmParticipante6 = new DataGridViewTextBoxColumn();
            lblGanadores = new Label();
            dgvGanadores = new DataGridView();
            clmPuesto = new DataGridViewTextBoxColumn();
            clmNombre2 = new DataGridViewTextBoxColumn();
            clmPais2 = new DataGridViewTextBoxColumn();
            clmPuntos = new DataGridViewTextBoxColumn();
            picGanadores = new PictureBox();
            cmdAsignarParticipantes = new Button();
            cmdDeterminarGanadores = new Button();
            cmdSalir = new Button();
            dgvParticipantes = new DataGridView();
            clmNumero = new DataGridViewTextBoxColumn();
            clmNombre = new DataGridViewTextBoxColumn();
            clmPais = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvPosiciones).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvGanadores).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picGanadores).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvParticipantes).BeginInit();
            SuspendLayout();
            // 
            // lblParticipantes
            // 
            lblParticipantes.AutoSize = true;
            lblParticipantes.Location = new Point(12, 9);
            lblParticipantes.Name = "lblParticipantes";
            lblParticipantes.Size = new Size(75, 15);
            lblParticipantes.TabIndex = 1;
            lblParticipantes.Text = "Participantes";
            // 
            // lblPosiciones
            // 
            lblPosiciones.AutoSize = true;
            lblPosiciones.Location = new Point(12, 213);
            lblPosiciones.Name = "lblPosiciones";
            lblPosiciones.Size = new Size(63, 15);
            lblPosiciones.TabIndex = 3;
            lblPosiciones.Text = "Posiciones";
            // 
            // dgvPosiciones
            // 
            dgvPosiciones.AllowUserToAddRows = false;
            dgvPosiciones.AllowUserToDeleteRows = false;
            dgvPosiciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPosiciones.Columns.AddRange(new DataGridViewColumn[] { clmPrueba, clmParticipante1, clmParticipante2, clmParticipante3, clmParticipante4, clmParticipante5, clmParticipante6 });
            dgvPosiciones.Location = new Point(12, 231);
            dgvPosiciones.Name = "dgvPosiciones";
            dgvPosiciones.RowHeadersVisible = false;
            dgvPosiciones.Size = new Size(785, 94);
            dgvPosiciones.TabIndex = 2;
            // 
            // clmPrueba
            // 
            clmPrueba.HeaderText = "Prueba";
            clmPrueba.Name = "clmPrueba";
            // 
            // clmParticipante1
            // 
            clmParticipante1.HeaderText = "Participante 1";
            clmParticipante1.Name = "clmParticipante1";
            clmParticipante1.Width = 110;
            // 
            // clmParticipante2
            // 
            clmParticipante2.HeaderText = "Participante 2";
            clmParticipante2.Name = "clmParticipante2";
            clmParticipante2.Width = 110;
            // 
            // clmParticipante3
            // 
            clmParticipante3.HeaderText = "Participante 3";
            clmParticipante3.Name = "clmParticipante3";
            clmParticipante3.Width = 110;
            // 
            // clmParticipante4
            // 
            clmParticipante4.HeaderText = "Participante 4";
            clmParticipante4.Name = "clmParticipante4";
            clmParticipante4.Width = 110;
            // 
            // clmParticipante5
            // 
            clmParticipante5.HeaderText = "Participante 5";
            clmParticipante5.Name = "clmParticipante5";
            clmParticipante5.Width = 110;
            // 
            // clmParticipante6
            // 
            clmParticipante6.HeaderText = "Participante 6";
            clmParticipante6.Name = "clmParticipante6";
            clmParticipante6.Width = 110;
            // 
            // lblGanadores
            // 
            lblGanadores.AutoSize = true;
            lblGanadores.Location = new Point(12, 402);
            lblGanadores.Name = "lblGanadores";
            lblGanadores.Size = new Size(63, 15);
            lblGanadores.TabIndex = 5;
            lblGanadores.Text = "Ganadores";
            // 
            // dgvGanadores
            // 
            dgvGanadores.AllowUserToAddRows = false;
            dgvGanadores.AllowUserToDeleteRows = false;
            dgvGanadores.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGanadores.Columns.AddRange(new DataGridViewColumn[] { clmPuesto, clmNombre2, clmPais2, clmPuntos });
            dgvGanadores.Location = new Point(12, 420);
            dgvGanadores.Name = "dgvGanadores";
            dgvGanadores.ReadOnly = true;
            dgvGanadores.RowHeadersVisible = false;
            dgvGanadores.Size = new Size(553, 94);
            dgvGanadores.TabIndex = 4;
            // 
            // clmPuesto
            // 
            clmPuesto.HeaderText = "Puesto";
            clmPuesto.Name = "clmPuesto";
            clmPuesto.ReadOnly = true;
            // 
            // clmNombre2
            // 
            clmNombre2.HeaderText = "Nombre";
            clmNombre2.Name = "clmNombre2";
            clmNombre2.ReadOnly = true;
            clmNombre2.Width = 250;
            // 
            // clmPais2
            // 
            clmPais2.HeaderText = "País";
            clmPais2.Name = "clmPais2";
            clmPais2.ReadOnly = true;
            // 
            // clmPuntos
            // 
            clmPuntos.HeaderText = "Puntos";
            clmPuntos.Name = "clmPuntos";
            clmPuntos.ReadOnly = true;
            // 
            // picGanadores
            // 
            picGanadores.Image = Properties.Resources.istockphoto_1257541902_612x612;
            picGanadores.Location = new Point(585, 346);
            picGanadores.Name = "picGanadores";
            picGanadores.Size = new Size(190, 168);
            picGanadores.SizeMode = PictureBoxSizeMode.StretchImage;
            picGanadores.TabIndex = 6;
            picGanadores.TabStop = false;
            // 
            // cmdAsignarParticipantes
            // 
            cmdAsignarParticipantes.Location = new Point(659, 27);
            cmdAsignarParticipantes.Name = "cmdAsignarParticipantes";
            cmdAsignarParticipantes.Size = new Size(116, 41);
            cmdAsignarParticipantes.TabIndex = 7;
            cmdAsignarParticipantes.Text = "&Asignar Participantes";
            cmdAsignarParticipantes.UseVisualStyleBackColor = true;
            cmdAsignarParticipantes.Click += cmdAsignarParticipantes_Click;
            // 
            // cmdDeterminarGanadores
            // 
            cmdDeterminarGanadores.Location = new Point(659, 84);
            cmdDeterminarGanadores.Name = "cmdDeterminarGanadores";
            cmdDeterminarGanadores.Size = new Size(116, 41);
            cmdDeterminarGanadores.TabIndex = 8;
            cmdDeterminarGanadores.Text = "&Determinar Ganadores";
            cmdDeterminarGanadores.UseVisualStyleBackColor = true;
            cmdDeterminarGanadores.Click += cmdDeterminarGanadores_Click;
            // 
            // cmdSalir
            // 
            cmdSalir.Location = new Point(659, 145);
            cmdSalir.Name = "cmdSalir";
            cmdSalir.Size = new Size(116, 41);
            cmdSalir.TabIndex = 9;
            cmdSalir.Text = "&Salir";
            cmdSalir.UseVisualStyleBackColor = true;
            cmdSalir.Click += cmdSalir_Click;
            // 
            // dgvParticipantes
            // 
            dgvParticipantes.AllowUserToAddRows = false;
            dgvParticipantes.AllowUserToDeleteRows = false;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(224, 224, 224);
            dgvParticipantes.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle2;
            dgvParticipantes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvParticipantes.Columns.AddRange(new DataGridViewColumn[] { clmNumero, clmNombre, clmPais });
            dgvParticipantes.Location = new Point(12, 27);
            dgvParticipantes.Name = "dgvParticipantes";
            dgvParticipantes.RowHeadersVisible = false;
            dgvParticipantes.Size = new Size(573, 150);
            dgvParticipantes.TabIndex = 0;
            // 
            // clmNumero
            // 
            clmNumero.HeaderText = "Número";
            clmNumero.Name = "clmNumero";
            // 
            // clmNombre
            // 
            clmNombre.HeaderText = "Nombre";
            clmNombre.Name = "clmNombre";
            clmNombre.Width = 250;
            // 
            // clmPais
            // 
            clmPais.HeaderText = "País";
            clmPais.Name = "clmPais";
            clmPais.Width = 200;
            // 
            // frmCompetencia
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(809, 526);
            Controls.Add(cmdSalir);
            Controls.Add(cmdDeterminarGanadores);
            Controls.Add(cmdAsignarParticipantes);
            Controls.Add(picGanadores);
            Controls.Add(lblGanadores);
            Controls.Add(dgvGanadores);
            Controls.Add(lblPosiciones);
            Controls.Add(dgvPosiciones);
            Controls.Add(lblParticipantes);
            Controls.Add(dgvParticipantes);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "frmCompetencia";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Triatlón";
            Load += frmCompetencia_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPosiciones).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvGanadores).EndInit();
            ((System.ComponentModel.ISupportInitialize)picGanadores).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvParticipantes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblParticipantes;
        private Label lblPosiciones;
        private DataGridView dgvPosiciones;
        private Label lblGanadores;
        private DataGridView dgvGanadores;
        private PictureBox picGanadores;
        private Button cmdAsignarParticipantes;
        private Button cmdDeterminarGanadores;
        private Button cmdSalir;
        private DataGridView dgvParticipantes;
        private DataGridViewTextBoxColumn clmNumero;
        private DataGridViewTextBoxColumn clmNombre;
        private DataGridViewTextBoxColumn clmPais;
        private DataGridViewTextBoxColumn clmPrueba;
        private DataGridViewTextBoxColumn clmParticipante1;
        private DataGridViewTextBoxColumn clmParticipante2;
        private DataGridViewTextBoxColumn clmParticipante3;
        private DataGridViewTextBoxColumn clmParticipante4;
        private DataGridViewTextBoxColumn clmParticipante5;
        private DataGridViewTextBoxColumn clmParticipante6;
        private DataGridViewTextBoxColumn clmPuesto;
        private DataGridViewTextBoxColumn clmNombre2;
        private DataGridViewTextBoxColumn clmPais2;
        private DataGridViewTextBoxColumn clmPuntos;
    }
}
