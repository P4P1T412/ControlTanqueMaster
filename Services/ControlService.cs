using Plugin.BLE;
using Plugin.BLE.Abstractions.Contracts;
using System.Text;
using System.Text.Json;

namespace ControlTanqueMaster.Services;

public class ControlService
{
    private ICharacteristic _txCharacteristic;
    private readonly HttpClient _httpClient = new HttpClient();
    
    // Asegúrate de que esta URL sea la IP real del servidor de tu compañero
    private const string ApiUrl = "http://server-grupo9-umg/api/logs"; 

    public async Task EnviarComando(string comando, string descripcion)
    {
        // 1. Enviar al Arduino por Bluetooth
        if (_txCharacteristic != null)
        {
            try {
                var bytes = Encoding.UTF8.GetBytes(comando);
                await _txCharacteristic.WriteAsync(bytes);
            } catch (Exception ex) {
                Console.WriteLine($"Error Bluetooth: {ex.Message}");
            }
        }

        // 2. Enviar Log al Servidor 
        var log = new {
            fecha_hora = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
            accion = descripcion,
            origen = "App Móvil C#",
            estado = "Enviado"  
        };

        try {
            var content = new StringContent(JsonSerializer.Serialize(log), Encoding.UTF8, "application/json");
            await _httpClient.PostAsync(ApiUrl, content);
        } catch { 
            /* Manejar error de conexión al servidor */ 
        }
    }

    // Método para asignar la característica una vez conectado el HC-06
    public void SetCharacteristic(ICharacteristic characteristic)
    {
        _txCharacteristic = characteristic;
    }
}