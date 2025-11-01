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
            string respuesta = client.SendRequest(Xml.XmlParser.GenerarPaqueteXmlRequest(nombreCaja.Text, validador.Checked));
            int slot;
            string error = Xml.XmlParser.ProcesarXmlResponse(respuesta, out slot);


            if (slot >= 0)
            {
                this.plazaAsignada.Text = slot.ToString();               
            } else
            {
                this.plazaAsignada.Text = "";
            }
                this.errorCaja.Text = error;
        }
    }
}
