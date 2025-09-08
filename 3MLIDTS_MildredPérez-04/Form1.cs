using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3MLIDTS_MildredPérez_04
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text;
            string apellido = txtApellido.Text;
            string telefono = txtTelefono.Text;
            string estatura = txtEstatura.Text;
            string edad = txtEdad.Text;

            string genero = "";
            if (rdMasculino.Checked)
            {
                genero = "Masculino";
            }
            else if (rdFemenino.Checked)
            {
                genero = "Femenino";
            }
            if (string.IsNullOrEmpty(txtNombre.Text) || string.IsNullOrEmpty(txtApellido.Text) || string.IsNullOrEmpty(txtTelefono.Text) || string.IsNullOrEmpty(txtEstatura.Text) || string.IsNullOrEmpty(txtEdad.Text) || !rdMasculino.Checked || !rdFemenino.Checked)
            {
                string datos = $"Nombre: {nombre}\r\nApellido: {apellido}\r\nTeléfono: {telefono}\r\nEstatura: {estatura}\r\nEdad: {edad}\r\nGénero: {genero}";
                // MessageBox.Show("Información de Registro", datos, MessageBoxButtons.OK,MessageBoxIcon.Information);
                string ruta = @"C:\Users\delao\Downloads\3MLIDTSAgosto2025.txt";
                using (StreamWriter writer = new StreamWriter(ruta, true))
                {
                    writer.WriteLine(datos);
                }
                MessageBox.Show("Datos guardados correctamente.");

            }
            else
            {
                MessageBox.Show("Por favor, complete todos los campos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtApellido.Clear();
            txtTelefono.Clear();
            txtEstatura.Clear();
            txtEdad.Clear();
            rdMasculino.Checked = false;
            rdFemenino.Checked = false;
        }
    }
}
