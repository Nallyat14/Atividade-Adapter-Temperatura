namespace TemperaturaAdapter
{
    public class SensorKelvin
    {
        public double temperaturaKelvin { get; set; }

        public SensorKelvin(double temp)
        {
            temperaturaKelvin = temp;
        }

        public double obterKelvin()
        {
            return temperaturaKelvin;
        }
    }
}