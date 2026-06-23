using System;
using System.Windows.Forms;

namespace SistemaVehiculos_Herencia
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            cmbTipoVehiculo.SelectedIndex = 0; // Por defecto "Auto"
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            try
            {
                string marca = txtMarca.Text;
                string modelo = txtModelo.Text;
                int dias = Convert.ToInt32(txtDias.Text);
                double tarifa = 500.0; // Tarifa base ejemplo

                // Creamos una variable del tipo de la clase abstracta padre
                Vehiculo miVehiculoRenta;

                // Aplicación de Polimorfismo: Dependiendo de lo elegido, 
                // instanciamos a la clase hija correspondiente.
                string tipo = cmbTipoVehiculo.SelectedItem.ToString();

                if (tipo == "Auto")
                {
                    // Se instancia un Auto (pasando 'true' simulando que tiene seguro)
                    miVehiculoRenta = new Auto(marca, modelo, tarifa, true);
                }
                else
                {
                    // Se instancia una Moto (simulando que es de 600cc)
                    miVehiculoRenta = new Motocicleta(marca, modelo, tarifa, 600);
                }

                // El programa llama a la fórmula correcta dinámicamente sin usar IFs aquí abajo
                double total = miVehiculoRenta.CalcularCostoRenta(dias);

                // Mostramos el resultado
                MessageBox.Show($"Resumen de Renta:\n\nVehículo: {miVehiculoRenta.ObtenerInformacion()}\nDías: {dias}\nTotal a Pagar: ${total:F2}",
                                "Cálculo Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception)
            {
                MessageBox.Show("Asegúrate de llenar la cantidad de días con un número.", "Error");
            }
        }
    }
}