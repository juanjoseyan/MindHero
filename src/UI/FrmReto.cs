using System.Windows.Forms;
using MindHero.Domain;

namespace MindHero.UI
{
    public class FrmReto : Form
    {
        private readonly ComboBox _cmbTipo = new ComboBox();
        private readonly ComboBox _cmbDificultad = new ComboBox();
        private readonly Button _btnIniciar = new Button();
        private readonly IRetoFactory _factory = new RetoFactory();

        public FrmReto()
        {
            _cmbTipo.Items.AddRange(new object[] { TipoReto.Memoria, TipoReto.Atencion });
            _cmbDificultad.Items.AddRange(new object[] { "Facil", "Medio", "Dificil" });
            _btnIniciar.Text = "Iniciar";
            _btnIniciar.Click += (s, e) => Iniciar();
        }

        private void Iniciar()
        {
            if (_cmbTipo.SelectedItem is null || _cmbDificultad.SelectedItem is null)
            {
                MessageBox.Show("Selecciona tipo de reto y dificultad.");
                return;
            }

            var reto = _factory.CrearReto((TipoReto)_cmbTipo.SelectedItem, _cmbDificultad.SelectedItem.ToString()!);
            var xp = reto.CalcularXP(intentosRestantes: 2);
            MessageBox.Show($"Reto creado: {reto.Nombre} ({reto.Dificultad}). XP estimado: {xp}");
        }
    }
}
