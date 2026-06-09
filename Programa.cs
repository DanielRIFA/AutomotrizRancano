using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AutomotrizRancaño1
{
    public partial class Programa : Form
    {
        
        public Programa()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(1077, 612);
            imgBD.Visible=false;
            this.FormClosed += Programa_FormClosed;
            pnlForms.Visible=false;
            pnlEliminarforms.Visible = false;
            pnlElimOrd.Visible = false;
            pnlElimClientes.Visible = false;
            pnlElimVehiculos.Visible = false;
            pnlElimRefacciones.Visible = false;
            pnlActualizarForms.Visible = false;
            pnlImprimirForms.Visible = false;








        }
        private void Programa_FormClosed(object sender, FormClosedEventArgs e)
        {
            System.Diagnostics.Process.GetCurrentProcess().Kill();
        }


        private void btnOrdenes_Click(object sender, EventArgs e)
        {
            imgBD.Visible = false;
            lblBD.Text = "# Orden                                    Cliente                                    Vehículo                                    Estatus\r\n" +
                "--------\t-------------------\t-------------------\t--------------\t--------\r\n" +
                "#0041                                   Rosa Flores                                    Toyota Corolla                                    En proceso                                    \r\n#0042                                    " +
                "Carlos Medina                               Nissan Sentra                                    Listo                                    \r\n--------\t-------------------" +
                "\t-------------------\t--------------\t--------\r\n";
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            imgBD.Visible = false;
            lblBD.Text = "Nombre                                    Celular                                    Vehículo                                    Historial\r\n" +
                "--------\t-------------------\t-------------------\t--------------\t--------\r\n" +
                "Rosa Flores                                    6445678987                                    Toyota Corolla                                    Cambio bomba\r\n" +
                "Carlos Medina                               6441789012                                    Nissan Sentra                                    Carroceria                                    \r\n--------\t-------------------" +
                "\t-------------------\t--------------\t--------\r\n";
        }

        private void btnVehículos_Click(object sender, EventArgs e)
        {
            imgBD.Visible = false;
            lblBD.Text = "Nombre                                    Placa                                    Propietario                                    Notas\r\n" +
                "--------\t-------------------\t-------------------\t--------------\t--------\r\n" +
                "Toyota Corolla                                    ASD1234                                    Rosa Flores                                    Daño de fabrica\r\n" +
                "Nissan Sentra                               HGFD4567                                    Carlos Medina                                    Choque fuerte\r\n--------\t-------------------" +
                "\t-------------------\t--------------\t---------\r\n";
        }

        private void btnRefacciones_Click(object sender, EventArgs e)
        {
            imgBD.Visible = false;
            lblBD.Text = "Refacción                                    Categoría                                    Proveedor                                    Costo\r\n" +
                "--------\t-------------------\t-------------------\t--------------\t--------\r\n" +
                "Bomba de gasolina                          Sistema gasolina                           Toyota                                 $1,500\r\n" +
                "Parte frontal cofre                             CarrocerÍa                                    Nissan                                    $2,000\r\n--------\t-------------------" +
                "\t-------------------\t--------------\t--------\r\n";
        }

        private void btnEstadisticas_Click(object sender, EventArgs e)
        {
            lblBD.Text = "";
            imgBD.Visible = true;
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            pnlForms.Visible = true;
            pnlEliminarforms.Visible = false;
            pnlElimOrd.Visible = false;
            pnlElimClientes.Visible = false;
            pnlElimVehiculos.Visible = false;
            pnlElimRefacciones.Visible = false;
            pnlImprimirForms.Visible = false;

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {

            pnlEliminarforms.Visible = true;
            pnlForms.Visible = false;
            pnlElimOrd.Visible = false;
            pnlElimClientes.Visible = false;
            pnlElimVehiculos.Visible = false;
            pnlElimRefacciones.Visible = false;
            pnlImprimirForms.Visible = false;


        }

        private void btnOrdElimForms_Click(object sender, EventArgs e)
        {
            pnlElimOrd.Visible = true;
            pnlForms.Visible = false;
            pnlElimClientes.Visible = false;
            pnlElimVehiculos.Visible = false;
            pnlElimRefacciones.Visible = false;
            pnlImprimirForms.Visible = false;


        }

        private void btnClientesElimForms_Click(object sender, EventArgs e)
        {
            pnlElimClientes.Visible = true;
            pnlForms.Visible = false;
            pnlElimOrd.Visible = false;
            pnlElimVehiculos.Visible = false;
            pnlElimRefacciones.Visible = false;
            pnlImprimirForms.Visible = false;

        }

        private void btnVehiElimForms_Click(object sender, EventArgs e)
        {
            pnlElimVehiculos.Visible = true;
            pnlForms.Visible = false;
            pnlElimOrd.Visible = false;
            pnlElimClientes.Visible = false;
            pnlElimRefacciones.Visible = false;
            pnlImprimirForms.Visible = false;

        }

        private void btnRefaccElimForms_Click(object sender, EventArgs e)
        {
            pnlElimRefacciones.Visible = true;
            pnlForms.Visible = false;
            pnlElimOrd.Visible = false;
            pnlElimClientes.Visible = false;
            pnlElimVehiculos.Visible = false;
            pnlImprimirForms.Visible = false;

        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            pnlActualizarForms.Visible = true;
            pnlForms.Visible = false;
            pnlEliminarforms.Visible = false;
            pnlElimOrd.Visible = false;
            pnlElimClientes.Visible = false;
            pnlElimVehiculos.Visible = false;
            pnlElimRefacciones.Visible = false;
            pnlImprimirForms.Visible = false;

        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            pnlImprimirForms.Visible = true;
            pnlForms.Visible = false;
            pnlEliminarforms.Visible = false;
            pnlElimOrd.Visible = false;
            pnlElimClientes.Visible = false;
            pnlElimVehiculos.Visible = false;
            pnlElimRefacciones.Visible = false;
            pnlActualizarForms.Visible = false;
        }
    }
}
