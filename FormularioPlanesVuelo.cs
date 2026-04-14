using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FlightLib;

namespace InterfazGrafica
{
    public partial class FormularioPlanesVuelo : Form
    {
        FlightPlanList miLista;

        public FormularioPlanesVuelo()
        {
            InitializeComponent();

        }

        private void botonAceptar_Click(object sender, EventArgs e)
        {
            string id1, id2;
            double cpx1, cpy1, fpx1, fpy1, velocidad1;
            double cpx2, cpy2, fpx2, fpy2, velocidad2;

            if (txtId1.Text == "")
            {
                MessageBox.Show("Introduce el identificador del primer plan de vuelo");
            }

            if (txtId2.Text == "")
            {
                MessageBox.Show("Introduce el identificador del segundo plan de vuelo");
            }

            if (txtCpx1.Text == "" || txtCpy1.Text == "" || txtFpx1.Text == "" || txtFpy1.Text == "" || txtVel1.Text == "")
            {
                MessageBox.Show("Faltan datos en el primer plan de vuelo");
            }

            if (txtCpx2.Text == "" || txtCpy2.Text == "" || txtFpx2.Text == "" || txtFpy2.Text == "" || txtVel2.Text == "")
            {
                MessageBox.Show("Faltan datos en el segundo plan de vuelo");
            }

            try
            {
                id1 = txtId1.Text;
                id2 = txtId2.Text;

                cpx1 = Convert.ToDouble(txtCpx1.Text);
                cpy1 = Convert.ToDouble(txtCpy1.Text);
                fpx1 = Convert.ToDouble(txtFpx1.Text);
                fpy1 = Convert.ToDouble(txtFpy1.Text);
                velocidad1 = Convert.ToDouble(txtVel1.Text);

                cpx2 = Convert.ToDouble(txtCpx2.Text);
                cpy2 = Convert.ToDouble(txtCpy2.Text);
                fpx2 = Convert.ToDouble(txtFpx2.Text);
                fpy2 = Convert.ToDouble(txtFpy2.Text);
                velocidad2 = Convert.ToDouble(txtVel2.Text);

                if (velocidad1 <= 0 || velocidad2 <= 0)
                {
                    MessageBox.Show("Las velocidades deben ser positivos");
                }
                else if (cpx1 <= 0 || cpy1 <= 0 || fpx1 <= 0 || fpy1 <= 0 || cpx2 <= 0 || cpy2 <= 0 || fpx2 <= 0 || fpy2 <= 0)
                {
                    MessageBox.Show("Las posiciones deben ser positivas.");
                }
                else if (miLista == null)
                {
                    miLista = new FlightPlanList();
                }
                else
                {
                    miLista.AddFlightPlan(new FlightPlan(id1, cpx1, cpy1, fpx1, fpy1, velocidad1));
                    miLista.AddFlightPlan(new FlightPlan(id2, cpx2, cpy2, fpx2, fpy2, velocidad2));

                    MessageBox.Show("Planes de vuelo creados correctamente");
                    Close();
                }

            }
            catch
            {
                MessageBox.Show("Las posiciones y la velocidad deben ser numéricas");
            }
        }

        private void botonAuto_Click(object sender, EventArgs e)
        {
            txtId1.Text = "Iberia123";
            txtCpx1.Text = "0";
            txtCpy1.Text = "0";
            txtFpx1.Text = "500";
            txtFpy1.Text = "500";
            txtVel1.Text = "80";

            txtId2.Text = "Iberia321";
            txtCpx2.Text = "500";
            txtCpy2.Text = "0";
            txtFpx2.Text = "0";
            txtFpy2.Text = "500";
            txtVel2.Text = "80";

        }

        public void SetFlightPlanList(FlightPlanList lista)
        {
            miLista = lista;
        }

        public FlightPlanList GetFlightPlanList()
        {
            return miLista;
        }

        private void botonCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
