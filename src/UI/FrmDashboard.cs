using System.Collections.Generic;
using System.Windows.Forms;
using MindHero.Domain;

namespace MindHero.UI
{
    public class FrmDashboard : Form
    {
        private readonly Label _lblRacha = new Label();
        private readonly Label _lblXP = new Label();
        private readonly Button _btnReto = new Button();
        private readonly Button _btnHistorial = new Button();
        private readonly ListBox _lstHistorial = new ListBox();
        private readonly List<string> _historialMock = new() { "Memoria: +12 XP", "Atención: +20 XP" };

        public FrmDashboard()
        {
            _btnReto.Text = "Empezar reto";
            _btnHistorial.Text = "Historial";
            _lblRacha.Text = "Racha: 3 días";
            _lblXP.Text = "XP: 150";

            _btnReto.Click += (s, e) => new FrmReto().Show();
            _btnHistorial.Click += (s, e) => MostrarHistorial();
        }

        private void MostrarHistorial()
        {
            _lstHistorial.Items.Clear();
            _lstHistorial.Items.AddRange(_historialMock.ToArray());
            MessageBox.Show("Historial cargado (datos simulados).");
        }
    }
}
