using System.Text.RegularExpressions;
using System.Windows.Forms;
using MindHero.Domain;

namespace MindHero.UI
{
    public class FrmLogin : Form
    {
        private readonly TextBox _txtCorreo = new TextBox();
        private readonly TextBox _txtContrasena = new TextBox();
        private readonly Button _btnIngresar = new Button();

        public FrmLogin()
        {
            _btnIngresar.Text = "Ingresar";
            _btnIngresar.Click += (s, e) => Ingresar();
        }

        private void Ingresar()
        {
            if (string.IsNullOrWhiteSpace(_txtCorreo.Text) || string.IsNullOrWhiteSpace(_txtContrasena.Text))
            {
                MessageBox.Show("Debes ingresar correo y contraseña.");
                return;
            }

            if (!Regex.IsMatch(_txtCorreo.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Formato de correo inválido.");
                return;
            }

            MessageBox.Show("Ingreso simulado correcto. Redirigiendo al panel...");
            var dashboard = new FrmDashboard();
            dashboard.Show();
        }
    }
}
