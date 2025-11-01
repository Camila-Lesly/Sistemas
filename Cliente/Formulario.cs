namespace Cliente
{
    public partial class Formulario : Form
    {
        Client client;

        public Formulario()
        {
            InitializeComponent();

            this.client = new Client("localhost", 13000);
        }

        private void aceptar_Click(object sender, EventArgs e)
        {
            string respuesta = client.SendRequest(this.nombreCaja.Text + ";" + (this.validador.Checked ? "S" : "N"));
            string plaza = respuesta.Split(';')[0];
            string error = respuesta.Split(';')[1];


            this.plazaAsignada.Text = plaza;
            this.errorCaja.Text = error;
        }
    }
}
