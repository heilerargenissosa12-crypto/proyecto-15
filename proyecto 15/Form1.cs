using System;
using System.Drawing;
using System.Windows.Forms;
using System.Diagnostics;
using System.Collections.Generic;

namespace proyecto15
{
    public partial class Form1 : Form
    {
        private TextBox txtLatitud;
        private TextBox txtLongitud;
        private TextBox txtDireccion;
        private Button btnAbrirMapa;
        private Button btnBuscarDireccion;
        private Button btnMiUbicacion;
        private Label lblTitulo;
        private Label lblLatitud;
        private Label lblLongitud;
        private WebBrowser webBrowserMapa;
        private Dictionary<string, string[]> ciudades;

        public Form1()
        {
            InitializeCustomComponents();
        }

        private void InitializeCustomComponents()
        {
            // Configurar el formulario
            this.Text = "Mi Google Maps Personalizado";
            this.Size = new Size(900, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MaximizeBox = true;

            // Inicializar diccionario de ciudades
            InicializarCiudades();

            // Título
            lblTitulo = new Label();
            lblTitulo.Text = "GOOGLE MAPS PERSONALIZADO - CON REPÚBLICA DOMINICANA";
            lblTitulo.Font = new Font("Arial", 14, FontStyle.Bold);
            lblTitulo.ForeColor = Color.DarkBlue;
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(200, 15);
            this.Controls.Add(lblTitulo);

            // Label y TextBox para Latitud
            lblLatitud = new Label();
            lblLatitud.Text = "Latitud:";
            lblLatitud.Location = new Point(20, 60);
            lblLatitud.AutoSize = true;
            this.Controls.Add(lblLatitud);

            txtLatitud = new TextBox();
            txtLatitud.Location = new Point(80, 57);
            txtLatitud.Size = new Size(150, 20);
            txtLatitud.Text = "18.7357"; // Santo Domingo por defecto
            this.Controls.Add(txtLatitud);

            // Label y TextBox para Longitud
            lblLongitud = new Label();
            lblLongitud.Text = "Longitud:";
            lblLongitud.Location = new Point(20, 90);
            lblLongitud.AutoSize = true;
            this.Controls.Add(lblLongitud);

            txtLongitud = new TextBox();
            txtLongitud.Location = new Point(80, 87);
            txtLongitud.Size = new Size(150, 20);
            txtLongitud.Text = "-70.1627";
            this.Controls.Add(txtLongitud);

            // TextBox para dirección
            txtDireccion = new TextBox();
            txtDireccion.Location = new Point(250, 70);
            txtDireccion.Size = new Size(200, 20);
            txtDireccion.Text = "Santo Domingo";
            this.Controls.Add(txtDireccion);

            // Botón Abrir Mapa
            btnAbrirMapa = new Button();
            btnAbrirMapa.Location = new Point(470, 67);
            btnAbrirMapa.Size = new Size(100, 25);
            btnAbrirMapa.Text = "Abrir Mapa";
            btnAbrirMapa.BackColor = Color.LightGreen;
            btnAbrirMapa.Click += btnAbrirMapa_Click;
            this.Controls.Add(btnAbrirMapa);

            // Botón Buscar Dirección
            btnBuscarDireccion = new Button();
            btnBuscarDireccion.Location = new Point(580, 67);
            btnBuscarDireccion.Size = new Size(120, 25);
            btnBuscarDireccion.Text = "Buscar Dirección";
            btnBuscarDireccion.BackColor = Color.LightBlue;
            btnBuscarDireccion.Click += btnBuscarDireccion_Click;
            this.Controls.Add(btnBuscarDireccion);

            // Botón Mi Ubicación
            btnMiUbicacion = new Button();
            btnMiUbicacion.Location = new Point(710, 67);
            btnMiUbicacion.Size = new Size(100, 25);
            btnMiUbicacion.Text = "Mi Ubicación";
            btnMiUbicacion.BackColor = Color.LightYellow;
            btnMiUbicacion.Click += btnMiUbicacion_Click;
            this.Controls.Add(btnMiUbicacion);

            // WebBrowser para mostrar mapa
            webBrowserMapa = new WebBrowser();
            webBrowserMapa.Location = new Point(20, 120);
            webBrowserMapa.Size = new Size(850, 520);
            webBrowserMapa.ScriptErrorsSuppressed = true;
            this.Controls.Add(webBrowserMapa);

            // Cargar mapa inicial (Santo Domingo)
            CargarMapa(txtLatitud.Text, txtLongitud.Text);
        }

        private void InicializarCiudades()
        {
            ciudades = new Dictionary<string, string[]>
            {
                // República Dominicana
                {"santo domingo", new[] {"18.7357", "-70.1627"}},
                {"santiago", new[] {"19.4517", "-70.6970"}},
                {"la romana", new[] {"18.4273", "-68.9729"}},
                {"punta cana", new[] {"18.5820", "-68.4055"}},
                {"puerto plata", new[] {"19.7934", "-70.6884"}},
                {"san pedro de macorís", new[] {"18.4616", "-69.2972"}},
                {"bávaro", new[] {"18.7175", "-68.4548"}},
                {"higüey", new[] {"18.6167", "-68.7167"}},
                {"san cristóbal", new[] {"18.4167", "-70.1000"}},
                {"baní", new[] {"18.2833", "-70.3333"}},
                
                // Otras ciudades internacionales
                {"ciudad de méxico", new[] {"19.4326", "-99.1332"}},
                {"new york", new[] {"40.7128", "-74.0060"}},
                {"parís", new[] {"48.8566", "2.3522"}},
                {"tokio", new[] {"35.6762", "139.6503"}},
                {"madrid", new[] {"40.4168", "-3.7038"}},
                {"buenos aires", new[] {"-34.6037", "-58.3816"}},
                {"miami", new[] {"25.7617", "-80.1918"}},
                {"los ángeles", new[] {"34.0522", "-118.2437"}}
            };
        }

        private void CargarMapa(string latitud, string longitud)
        {
            string htmlMapa = $@"
            <!DOCTYPE html>
            <html>
            <head>
                <title>Mapa República Dominicana</title>
                <style>
                    #map {{ 
                        height: 500px; 
                        width: 100%; 
                        border: 2px solid #0078D7;
                        border-radius: 10px;
                    }}
                    body {{ 
                        margin: 0; 
                        padding: 10px;
                        font-family: Arial, sans-serif;
                    }}
                </style>
            </head>
            <body>
                <h3 style='color: #0078D7; text-align: center;'>Mapa de República Dominicana</h3>
                <div id='map'></div>
                <script>
                    function initMap() {{
                        var center = {{ lat: {latitud.Replace(",", ".")}, lng: {longitud.Replace(",", ".")} }};
                        var map = new google.maps.Map(document.getElementById('map'), {{
                            zoom: 12,
                            center: center,
                            mapTypeId: 'hybrid'
                        }});
                        
                        var marker = new google.maps.Marker({{
                            position: center,
                            map: map,
                            title: 'Ubicación en República Dominicana',
                            animation: google.maps.Animation.DROP
                        }});

                        // Agregar información del marcador
                        var infowindow = new google.maps.InfoWindow({{
                            content: '<h3>¡Bienvenido a República Dominicana!</h3><p>Lat: {latitud}<br>Lng: {longitud}</p>'
                        }});

                        marker.addListener('click', function() {{
                            infowindow.open(map, marker);
                        }});
                    }}
                </script>
                <script async defer 
                    src='https://maps.googleapis.com/maps/api/js?key=AIzaSyCwH_ZncAw4c3v2e3xQHpcd2JbHmsXqT8U&callback=initMap'>
                </script>
            </body>
            </html>";

            webBrowserMapa.DocumentText = htmlMapa;
        }

        private void btnAbrirMapa_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtLatitud.Text) && !string.IsNullOrEmpty(txtLongitud.Text))
            {
                try
                {
                    string url = $"https://www.google.com/maps/@{txtLatitud.Text},{txtLongitud.Text},15z";
                    Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al abrir el mapa: {ex.Message}");
                }
            }
            else
            {
                MessageBox.Show("Por favor, ingresa latitud y longitud válidas");
            }
        }

        private void btnBuscarDireccion_Click(object sender, EventArgs e)
        {
            string direccion = txtDireccion.Text.Trim().ToLower();
            if (!string.IsNullOrEmpty(direccion))
            {
                if (ciudades.ContainsKey(direccion))
                {
                    var coords = ciudades[direccion];
                    txtLatitud.Text = coords[0];
                    txtLongitud.Text = coords[1];
                    CargarMapa(coords[0], coords[1]);

                    string nombreCiudad = char.ToUpper(direccion[0]) + direccion.Substring(1);
                    MessageBox.Show($"Mostrando: {nombreCiudad}", "Ubicación Encontrada",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    string ciudadesDisponibles = "Ciudades disponibles:\n\n" +
                                                "REPÚBLICA DOMINICANA:\n" +
                                                "- Santo Domingo\n- Santiago\n- La Romana\n- Punta Cana\n" +
                                                "- Puerto Plata\n- San Pedro de Macorís\n- Bávaro\n- Higüey\n\n" +
                                                "INTERNACIONALES:\n" +
                                                "- Ciudad de México\n- New York\n- París\n- Tokio\n- Madrid";

                    MessageBox.Show(ciudadesDisponibles, "Ciudades Disponibles",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnMiUbicacion_Click(object sender, EventArgs e)
        {
            // Ubicaciones en República Dominicana
            string[] ubicacionesRD = {
                "18.7357,-70.1627", // Santo Domingo
                "19.4517,-70.6970", // Santiago
                "18.4273,-68.9729", // La Romana
                "18.5820,-68.4055", // Punta Cana
                "19.7934,-70.6884"  // Puerto Plata
            };

            Random rnd = new Random();
            string[] coords = ubicacionesRD[rnd.Next(ubicacionesRD.Length)].Split(',');

            txtLatitud.Text = coords[0];
            txtLongitud.Text = coords[1];
            CargarMapa(coords[0], coords[1]);

            string[] nombres = { "Santo Domingo", "Santiago", "La Romana", "Punta Cana", "Puerto Plata" };
            MessageBox.Show($"Ubicación establecida: {nombres[Array.IndexOf(ubicacionesRD, coords[0] + "," + coords[1])]}",
                          "Ubicación en RD", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}