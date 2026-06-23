using System;

namespace SistemaVehiculos_Herencia
{
    // CLASE ABSTRACTA: No se puede instanciar, solo sirve de padre
    public abstract class Vehiculo
    {
        // Atributos protegidos (visibles para el padre y sus hijas)
        protected string Marca { get; set; }
        protected string Modelo { get; set; }
        protected double TarifaBaseDia { get; set; }

        // Constructor de la clase base
        public Vehiculo(string marca, string modelo, double tarifaBase)
        {
            this.Marca = marca;
            this.Modelo = modelo;
            this.TarifaBaseDia = tarifaBase;
        }

        // MÉTODO ABSTRACTO: Obliga a las hijas a tener su propia fórmula
        public abstract double CalcularCostoRenta(int diasRenta);

        // Método común (se hereda tal cual a las hijas)
        public string ObtenerInformacion()
        {
            return $"{Marca} {Modelo}";
        }
    }
}