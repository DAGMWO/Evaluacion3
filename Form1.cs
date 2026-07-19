using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Evaluacion3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            validacion(txtNombre,"Revisa tu nombre");
            validacion(txtApellido,"Revisa tu apellido");
            validacion(txtAdscripcion,"Revisa tu adcripcion");
            validacion(txtTelefono,"Revisa tu Telefono");
            validacion(txtCoreoempresarial, "Revisa tu Correo empresarial");
            validacion(txtFolio, "Revisa tu Folio");
        }


        private void validacion(TextBox Datos, string Error1)
        {
            string Nombre = Datos.Text.Trim();
            string msgError = Error1;

            if (Nombre.Length > 0)
                errorProvider3.SetError(Datos, "");
                
            else
                errorProvider3.SetError(Datos, msgError);
        }
    }
}
