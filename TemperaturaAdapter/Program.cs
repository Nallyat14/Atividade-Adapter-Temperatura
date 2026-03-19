using TemperaturaAdapter;

public class Program
{
    static void Main()
    {
        // Sensores Legado
        SensorFahrenheit sensorFahrenheit = new SensorFahrenheit(89.7);
        SensorKelvin sensorKelvin = new SensorKelvin(300.0);

        // Adaptadores
        ISensorTemperatura adapter1 = new FahrenheitAdapter(sensorFahrenheit);
        ISensorTemperatura adapter2 = new KelvinAdapter(sensorKelvin);

        // Cliente final usa apenas a interface
        Console.WriteLine($"Sensor 1 (Fahrenheit): {adapter1.obterCelsius():F1}°C");
        Console.WriteLine($"Sensor 2 (Kelvin): {adapter2.obterCelsius():F1}°C");
    }
}