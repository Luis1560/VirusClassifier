using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VirusClassifier
{
    public partial class Form1 : Form
    {
        List<Virus> listaVirus = new List<Virus>();
        public Form1()
        {
            InitializeComponent();
            dgvShow.Visible = false;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Virus newVirus = new Virus
            {
                Nombre = txtName.Text,
                Tipo = cbType.SelectedItem?.ToString(),
                Propag = cbSpread.SelectedItem?.ToString(),
                Accion = txtAction.Text
            };
            listaVirus.Add(newVirus);
            dgvShow.Visible = true;
            UpdGrid();
            Clear();

        }
        private void UpdGrid()
        {
            dgvShow.DataSource = null;
            dgvShow.DataSource = listaVirus;

        }

        private void Clear()
        {
            txtName.Clear();
            cbType.SelectedIndex = -1;
            cbSpread.SelectedIndex = -1;
            txtAction.Clear();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            using (StreamWriter wr = new StreamWriter("virus.txt"))
            {
                foreach (var virus in listaVirus)
                {
                    string linea = $"{virus.Nombre} | {virus.Tipo} | {virus.Propag} | {virus.Accion}";
                    wr.WriteLine(linea);

                }
                MessageBox.Show("Archivo exportado correctamente", "Exportación", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
