using Microsoft.Maui.Controls;
using System;

namespace ControlTanqueMaster
{
    public partial class MainPage : ContentPage
    {
        private bool _isConnected = false;
        private readonly List<string> _logs = new();

        public MainPage()
        {
            InitializeComponent();
        }

        // ─── BLUETOOTH ───────────────────────────────────────
        private async void OnConnectClicked(object sender, EventArgs e)
        {
            // TODO: Reemplaza esto con tu lógica real de Bluetooth (ControlService)
            _isConnected = !_isConnected;

            if (_isConnected)
            {
                StatusIcon.Text = "🟢";
                StatusLabel.Text = "Conectado";
                StatusLabel.TextColor = Color.FromArgb("#00c896");
                ConnectBtn.Text = "❌  DESCONECTAR";
                AddLog("Sistema", "Bluetooth conectado");
            }
            else
            {
                StatusIcon.Text = "🔴";
                StatusLabel.Text = "Desconectado";
                StatusLabel.TextColor = Color.FromArgb("#e94560");
                ConnectBtn.Text = "📡  CONECTAR BLUETOOTH";
                AddLog("Sistema", "Bluetooth desconectado");
            }
        }

        // ─── MOVIMIENTO ──────────────────────────────────────
        private void OnForwardClicked(object sender, EventArgs e)
        {
            SendCommand("F");
            AddLog("Mando", "Avanzar");
        }

        private void OnBackwardClicked(object sender, EventArgs e)
        {
            SendCommand("B");
            AddLog("Mando", "Retroceder");
        }

        private void OnLeftClicked(object sender, EventArgs e)
        {
            SendCommand("L");
            AddLog("Mando", "Girar izquierda");
        }

        private void OnRightClicked(object sender, EventArgs e)
        {
            SendCommand("R");
            AddLog("Mando", "Girar derecha");
        }

        private void OnStopClicked(object sender, EventArgs e)
        {
            SendCommand("S");
            AddLog("Mando", "Detenido");
        }

        // ─── TORRETA ─────────────────────────────────────────
        private void OnTurretChanged(object sender, ValueChangedEventArgs e)
        {
            int angle = (int)e.NewValue;
            TurretAngleLabel.Text = $"{angle}°";
            // Envía el ángulo al Arduino: "T{angle}" ej: "T135"
            SendCommand($"T{angle}");
        }

        // ─── DISPARAR ────────────────────────────────────────
        private void OnFireClicked(object sender, EventArgs e)
        {
            SendCommand("FIRE");
            AddLog("Mando", "¡Disparo!");
        }

        // ─── HELPERS ─────────────────────────────────────────
        private void SendCommand(string cmd)
        {
            if (!_isConnected)
            {
                // Opcional: mostrar alerta si no está conectado
                return;
            }
            // TODO: usa tu ControlService aquí para enviar 'cmd' por Bluetooth
            // Ejemplo: await _controlService.SendAsync(cmd);
        }

        private void AddLog(string origen, string accion)
        {
            string timestamp = DateTime.Now.ToString("HH:mm:ss");
            string entry = $"[{timestamp}] [{origen}] {accion}";
            _logs.Insert(0, entry);                 // más reciente primero

            // Limitar a últimas 50 entradas
            if (_logs.Count > 50) _logs.RemoveAt(_logs.Count - 1);

            LogLabel.Text = string.Join("\n", _logs);
        }
    }
}
