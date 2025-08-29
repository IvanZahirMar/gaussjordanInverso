using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace gaussjordanInverso
{
    public partial class Form1 : Form
    {
        private int n = 0;

        public Form1()
        {
            InitializeComponent();
        }
       
        private string ResolverGaussJordan(double[,] m, int n)
        {
            for (int i = 0; i < n; i++)
            {
                // Buscar pivote
                if (Math.Abs(m[i, i]) < 1e-10)
                {
                    bool permutado = false;
                    for (int k = i + 1; k < n; k++)
                    {
                        if (Math.Abs(m[k, i]) > 1e-10)
                        {
                            // Intercambiar filas
                            for (int j = 0; j <= n; j++)
                            {
                                double temp = m[i, j];
                                m[i, j] = m[k, j];
                                m[k, j] = temp;
                            }
                            permutado = true;
                            break;
                        }
                    }
                    if (!permutado)
                    {
                        return "Error: El sistema no tiene solución única (matriz singular).";
                    }
                }

                // Normalizar fila pivote
                double pivote = m[i, i];
                for (int j = 0; j <= n; j++)
                    m[i, j] /= pivote;

                // Eliminar otros elementos en la columna pivote
                for (int k = 0; k < n; k++)
                {
                    if (k == i) continue;
                    double factor = m[k, i];
                    for (int j = 0; j <= n; j++)
                        m[k, j] -= factor * m[i, j];
                }
            }

            // Verificar inconsistencia
            for (int i = 0; i < n; i++)
            {
                bool filaCero = true;
                for (int j = 0; j < n; j++)
                {
                    if (Math.Abs(m[i, j]) > 1e-10)
                    {
                        filaCero = false;
                        break;
                    }
                }
                if (filaCero && Math.Abs(m[i, n]) > 1e-10)
                {
                    return "Error: El sistema es inconsistente (no tiene solución).";
                }
            }

            // Construir solución
            string sol = "Solución del sistema:\r\n";
            for (int i = 0; i < n; i++)
                sol += $"x{i + 1} = {m[i, n]:F6}\r\n";

            return sol;
        }

        private void btnGenerar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtN.Text, out n) || n <= 0)
            {
                MessageBox.Show("Ingrese un tamaño válido (entero positivo).");
                return;
            }

            dgvMatriz.Columns.Clear();
            dgvMatriz.Rows.Clear();

            // Crear columnas (n para coeficientes + 1 para términos independientes)
            for (int j = 0; j <= n; j++)
            {
                dgvMatriz.Columns.Add("col" + j, j < n ? $"x{j + 1}" : "b");
            }

            // Crear filas
            dgvMatriz.Rows.Add(n);
        }

        private void btnResolver_Click(object sender, EventArgs e)
        {
            if (n == 0)
            {
                MessageBox.Show("Primero genere la matriz.");
                return;
            }

            double[,] m = new double[n, n + 1];

            // Leer datos de la matriz aumentada
            try
            {
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j <= n; j++)
                    {
                        m[i, j] = Convert.ToDouble(dgvMatriz.Rows[i].Cells[j].Value);
                    }
                }
            }
            catch
            {
                MessageBox.Show("Verifique que todos los valores sean números válidos.");
                return;
            }

            // Resolver por Gauss–Jordan
            string resultado = ResolverGaussJordan(m, n);
            txtResultado.Text = resultado;
        }
    }

}
