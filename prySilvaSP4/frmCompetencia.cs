namespace prySilvaSP4
{
    public partial class frmCompetencia : Form
    {
        public frmCompetencia()
        {
            InitializeComponent();
        }

        public struct DATOS
        {
            public int Participante;
            public int Puntos;
        }

        int i;

        private void frmCompetencia_Load(object sender, EventArgs e)
        {
            //Carga de Grilla de Participantes
            for (i = 1; i <= 6; i++)
            {
                dgvParticipantes.Rows.Add(i.ToString());
            }

            dgvParticipantes.Columns[0].ReadOnly = true;
            dgvPosiciones.Enabled = false;
        }

        private void cmdAsignarParticipantes_Click(object sender, EventArgs e)
        {
            dgvPosiciones.Rows.Clear();

            for (i = 0; i < 6; i++)
            {
                if (dgvParticipantes.Rows[i].Cells[1].Value == null ||
                dgvParticipantes.Rows[i].Cells[2].Value == null)
                {
                    MessageBox.Show("Debe completar los datos de todos los participantes",
                        "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
            }

            //Carga de Grilla de Posiciones
            for (i = 0; i < 6; i++)
            {
                dgvPosiciones.Columns[i + 1].HeaderText =
                dgvParticipantes.Rows[i].Cells[1].Value.ToString();
            }

            for (i = 0; i < 3; i++)
            {
                dgvPosiciones.Rows.Add();
            }

            dgvPosiciones.Rows[0].Cells[0].Value = "Natación";
            dgvPosiciones.Rows[1].Cells[0].Value = "Ciclismo";
            dgvPosiciones.Rows[2].Cells[0].Value = "Carrera";

            dgvPosiciones.Columns[0].ReadOnly = true;
            dgvPosiciones.Enabled = true;
            dgvParticipantes.ClearSelection();
        }

        private void cmdDeterminarGanadores_Click(object sender, EventArgs e)
        {
            int fila;
            int col;
            string posicion;
            string nombre;
            string nacionalidad;

            // Validaciones de las posiciones ingresadas  
            if (!ValidarPosiciones())
            {
                MessageBox.Show("Los datos son incorrectos, revise las posiciones asignadas",
                    "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            dgvPosiciones.ClearSelection();

            // Matriz para almacenar las posiciones de cada participante
            int[,] puestos = new int[3, 6];

            for (fila = 0; fila < 3; fila++)
            {
                for (col = 0; col < 6; col++)
                {
                    posicion = dgvPosiciones.Rows[fila].Cells[col + 1].Value.ToString();
                    puestos[fila, col] = int.Parse(posicion);
                }
            }

            // Arreglo para computar los puntos de cada participante    
            DATOS[] datos = new DATOS[6];

            for (i = 0; i < 6; i++)
            {
                datos[i].Participante = i + 1;
                datos[i].Puntos = 0;
            }

            // recorrer la matriz y sumar los puntos    
            for (col = 0; col < 6; col++) // las columnas son los participantes    
            {
                for (fila = 0; fila < 3; fila++)// las filas son las posiciones obtenidas por c/participante
                {
                    datos[col].Puntos += ObtenerPuntos(puestos[fila, col]);
                }
            }

            // Arreglo para los ganadores    
            DATOS[] ganadores = new DATOS[3];

            ganadores[0] = BuscarMayorPuntaje(datos, ganadores);
            ganadores[1] = BuscarMayorPuntaje(datos, ganadores);
            ganadores[2] = BuscarMayorPuntaje(datos, ganadores);

            // Carga de Grilla de Ganadores
            dgvGanadores.Rows.Clear();

            for (fila = 0; fila < 3; fila++)
            {
                dgvGanadores.Rows.Add();
                dgvGanadores.Rows[fila].Cells[0].Value = fila + 1;

                // obtener la fila que ocupa el participante en la grilla 1 
                int f = ganadores[fila].Participante - 1;

                // obtener el nombre del participante        
                nombre = dgvParticipantes.Rows[f].Cells[1].Value.ToString();
                dgvGanadores.Rows[fila].Cells[1].Value = nombre;

                // obtener la nacionalidad del participante        
                nacionalidad = dgvParticipantes.Rows[f].Cells[2].Value.ToString();
                dgvGanadores.Rows[fila].Cells[2].Value = nacionalidad;

                // puntos obtenidos por el participante        
                dgvGanadores.Rows[fila].Cells[3].Value = ganadores[fila].Puntos.ToString();
            }

            dgvGanadores.ClearSelection();

            // Picturebox con los nombres de los ganadores    
            EscribirGanadores();
        }

        private bool ValidarPosiciones()
        {
            int f;
            int c;
            int i;
            int valorActual;
            bool resultado = true;

            for (f = 0; f < dgvPosiciones.RowCount; f++)
            {
                for (c = 1; c < dgvPosiciones.ColumnCount; c++)
                {
                    valorActual = int.Parse(dgvPosiciones.Rows[f].Cells[c].Value.ToString());

                    // verificar que el valor de esa celda no salga de los límites 
                    if (valorActual < 1 || valorActual > 6)
                    {
                        resultado = false;
                        break;
                    }
                    // verificar que el valor de esa celda no esté repetido            
                    // en las siguientes posiciones de la fila            
                    for (i = c + 1; i < dgvPosiciones.ColumnCount; i++)
                    {
                        if (valorActual == int.Parse(dgvPosiciones.Rows[f].Cells[i].Value.ToString()))
                        {
                            resultado = false;
                            break;
                        }
                    }
                }
            }
            return resultado;
        }

        private int ObtenerPuntos(int puesto)
        {
            // Arreglo con los puntos por el puesto en cada prueba          
            // puesto 1: 1000 puntos, puesto 2: 920 puntos, puesto 3: 830 puntos...  
            int[] puntos = new int[6] { 1000, 920, 830, 740, 650, 560 };

            return puntos[puesto - 1];
        }

        private DATOS BuscarMayorPuntaje(DATOS[] d, DATOS[] g)
        {
            DATOS resultado;
            int i;
            int f;
            int ganadorPrevio;

            resultado.Participante = 0;
            resultado.Puntos = 0;

            for (i = 0; i < 6; i++)
            {
                if (d[i].Puntos > resultado.Puntos)
                {
                    ganadorPrevio = 0;

                    for (f = 0; f < g.Length; f++) // recorre 'g' (ganadores)                    
                    {
                        if (g[f].Participante == d[i].Participante)
                        {
                            ganadorPrevio = 1;
                        }
                    }

                    if (ganadorPrevio == 0)
                    {
                        resultado.Puntos = d[i].Puntos;
                        resultado.Participante = d[i].Participante;
                    }
                }
            }
            return resultado;
        }

        private void EscribirGanadores()
        {
            int ancho = picGanadores.Width;
            int alto = picGanadores.Height;
            StringFormat formato = new StringFormat();

            formato.Alignment = StringAlignment.Center;
            formato.LineAlignment = StringAlignment.Center;

            // agregar los nombres de los ganadores en el PictureBox            
            Graphics graf = picGanadores.CreateGraphics();

            string nombre = dgvGanadores.Rows[0].Cells[1].Value.ToString();
            graf.DrawString(nombre, new Font("Arial", 9), Brushes.Blue,
            (ancho / 2), alto / 4, formato);

            nombre = dgvGanadores.Rows[1].Cells[1].Value.ToString();
            graf.DrawString(nombre, new Font("Arial", 9), Brushes.Blue,
            (ancho / 4), alto / 2.75f, formato);

            nombre = dgvGanadores.Rows[2].Cells[1].Value.ToString();
            graf.DrawString(nombre, new Font("Arial", 9), Brushes.Blue,
            (ancho / 1.33f), alto / 2, formato);
        }

        private void cmdSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}