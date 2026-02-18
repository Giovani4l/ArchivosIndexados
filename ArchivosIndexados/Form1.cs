using System.Text;
using System.Text.Json;
using System.Xml.Linq;

namespace ArchivosIndexados
{
    public partial class Form1 : Form
    {
        // Usar rutas organizadas en una carpeta de datos
        private const string CarpetaDatos = "ArchivosIndexados";
        private readonly string ArchivoIndice;
        private readonly string ArchivoDatos;
        private Dictionary<int, long> indice = new Dictionary<int, long>();

        public Form1()
        {
            InitializeComponent();

            // Crear carpeta si no existe
            if (!Directory.Exists(CarpetaDatos))
            {
                Directory.CreateDirectory(CarpetaDatos);
            }

            ArchivoIndice = Path.Combine(CarpetaDatos, "indice.idx");
            ArchivoDatos = Path.Combine(CarpetaDatos, "registros.dat");

            CargarIndice();
            ActualizarLista();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text) || string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Por favor, completa todos los campos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("El ID debe ser un número.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (indice.ContainsKey(id))
            {
                MessageBox.Show("Ya existe un registro con ese ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            AgregarRegistro(id, txtNombre.Text, txtDatos.Text);
            LimpiarCampos();
            ActualizarLista();
            MessageBox.Show($"Registro {id} agregado correctamente.\nArchivos guardados en: {CarpetaDatos}", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Ingresa un ID válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Medir tiempo de búsqueda (demuestra eficiencia del índice)
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            var registro = BuscarRegistro(id);
            stopwatch.Stop();

            if (registro != null)
            {
                txtNombre.Text = registro.Nombre;
                txtDatos.Text = registro.Datos;
                MessageBox.Show($"Registro encontrado en {stopwatch.ElapsedMilliseconds} ms.\n(Búsqueda directa usando índice)", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Registro no encontrado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Ingresa un ID válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (indice.Remove(id))
            {
                GuardarIndice();
                ActualizarLista();
                LimpiarCampos();
                MessageBox.Show($"Registro {id} eliminado (eliminación lógica).\nEl índice ha sido actualizado.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Registro no encontrado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Title = "Guardar registros";
                saveFileDialog.Filter = "Archivo de texto (*.txt)|*.txt|Archivo CSV (*.csv)|*.csv|Archivo XML (*.xml)|*.xml|Archivo JSON (*.json)|*.json";
                saveFileDialog.FilterIndex = 1;
                saveFileDialog.InitialDirectory = Path.GetFullPath(CarpetaDatos);

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string extension = Path.GetExtension(saveFileDialog.FileName).ToLower();

                    switch (extension)
                    {
                        case ".txt":
                            GuardarComoTxt(saveFileDialog.FileName);
                            break;
                        case ".csv":
                            GuardarComoCsv(saveFileDialog.FileName);
                            break;
                        case ".xml":
                            GuardarComoXml(saveFileDialog.FileName);
                            break;
                        case ".json":
                            GuardarComoJson(saveFileDialog.FileName);
                            break;
                        default:
                            MessageBox.Show("Formato de archivo no válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            break;
                    }
                }
            }
        }

        /// <summary>
        /// Guarda todos los registros en formato TXT.
        /// </summary>
        private void GuardarComoTxt(string archivo)
        {
            try
            {
                using (StreamWriter sw = new StreamWriter(archivo, false, Encoding.UTF8))
                {
                    sw.WriteLine("=================================");
                    sw.WriteLine("  EXPORTACIÓN DE REGISTROS");
                    sw.WriteLine($"  Fecha: {DateTime.Now:dd/MM/yyyy HH:mm:ss}");
                    sw.WriteLine($"  Total: {indice.Count} registros");
                    sw.WriteLine("=================================");
                    sw.WriteLine();

                    foreach (var id in indice.Keys.OrderBy(k => k))
                    {
                        var registro = BuscarRegistro(id);
                        if (registro != null)
                        {
                            sw.WriteLine($"ID: {registro.Id}");
                            sw.WriteLine($"Nombre: {registro.Nombre}");
                            sw.WriteLine($"Datos: {registro.Datos}");
                            sw.WriteLine(new string('-', 40));
                        }
                    }
                }
                MessageBox.Show($"Datos guardados en formato TXT:\n{archivo}", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar TXT: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Guarda todos los registros en formato CSV.
        /// </summary>
        private void GuardarComoCsv(string archivo)
        {
            try
            {
                using (StreamWriter sw = new StreamWriter(archivo, false, Encoding.UTF8))
                {
                    // Encabezado
                    sw.WriteLine("ID,Nombre,Datos");

                    foreach (var id in indice.Keys.OrderBy(k => k))
                    {
                        var registro = BuscarRegistro(id);
                        if (registro != null)
                        {
                            // Escapar comillas y comas en los datos
                            string nombre = EscaparCsv(registro.Nombre);
                            string datos = EscaparCsv(registro.Datos);
                            sw.WriteLine($"{registro.Id},{nombre},{datos}");
                        }
                    }
                }
                MessageBox.Show($"Datos guardados en formato CSV:\n{archivo}", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar CSV: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Guarda todos los registros en formato XML.
        /// </summary>
        private void GuardarComoXml(string archivo)
        {
            try
            {
                XDocument doc = new XDocument(
                    new XDeclaration("1.0", "utf-8", "yes"),
                    new XElement("Registros",
                        new XAttribute("FechaExportacion", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")),
                        new XAttribute("Total", indice.Count),
                        from id in indice.Keys.OrderBy(k => k)
                        let registro = BuscarRegistro(id)
                        where registro != null
                        select new XElement("Registro",
                            new XElement("Id", registro.Id),
                            new XElement("Nombre", registro.Nombre),
                            new XElement("Datos", registro.Datos)
                        )
                    )
                );
                doc.Save(archivo);
                MessageBox.Show($"Datos guardados en formato XML:\n{archivo}", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar XML: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Guarda todos los registros en formato JSON.
        /// </summary>
        private void GuardarComoJson(string archivo)
        {
            try
            {
                var registros = new List<Registro>();

                foreach (var id in indice.Keys.OrderBy(k => k))
                {
                    var registro = BuscarRegistro(id);
                    if (registro != null)
                    {
                        registros.Add(registro);
                    }
                }

                var exportacion = new
                {
                    FechaExportacion = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    Total = registros.Count,
                    Registros = registros
                };

                string json = JsonSerializer.Serialize(exportacion, new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                });

                File.WriteAllText(archivo, json, Encoding.UTF8);
                MessageBox.Show($"Datos guardados en formato JSON:\n{archivo}", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar JSON: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Escapa valores para formato CSV.
        /// </summary>
        private string EscaparCsv(string valor)
        {
            if (string.IsNullOrEmpty(valor))
                return string.Empty;

            if (valor.Contains(',') || valor.Contains('"') || valor.Contains('\n'))
            {
                return $"\"{valor.Replace("\"", "\"\"")}\"";
            }
            return valor;
        }

        /// <summary>
        /// Agrega un nuevo registro al archivo de datos y actualiza el índice.
        /// Complejidad: O(1) para escritura + actualización de índice.
        /// </summary>
        private void AgregarRegistro(int id, string nombre, string datos)
        {
            using (FileStream fs = new FileStream(ArchivoDatos, FileMode.Append, FileAccess.Write))
            {
                long posicion = fs.Position;
                string registro = $"{id}|{nombre}|{datos}\n";
                byte[] buffer = Encoding.UTF8.GetBytes(registro);
                fs.Write(buffer, 0, buffer.Length);

                // Actualizar índice en memoria
                indice[id] = posicion;
                GuardarIndice();
            }
        }

        /// <summary>
        /// Actualiza un registro existente reconstruyendo el archivo.
        /// Nota: En sistemas reales se usarían técnicas de overflow o registros de tamaño fijo.
        /// </summary>
        private void ActualizarRegistro(int id, string nombre, string datos)
        {
            var registrosTemp = new List<(int Id, string Nombre, string Datos)>();

            foreach (var kvp in indice)
            {
                var reg = BuscarRegistro(kvp.Key);
                if (reg != null)
                {
                    if (reg.Id == id)
                    {
                        registrosTemp.Add((id, nombre, datos));
                    }
                    else
                    {
                        registrosTemp.Add((reg.Id, reg.Nombre, reg.Datos));
                    }
                }
            }

            indice.Clear();
            File.Delete(ArchivoDatos);

            foreach (var (Id, Nombre, Datos) in registrosTemp)
            {
                AgregarRegistro(Id, Nombre, Datos);
            }

            MessageBox.Show("Registro actualizado.\nArchivo reconstruido con nuevas posiciones.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Busca un registro usando acceso directo mediante el índice.
        /// Complejidad: O(1) para búsqueda en índice + O(1) para lectura directa.
        /// </summary>
        private Registro? BuscarRegistro(int id)
        {
            if (!indice.TryGetValue(id, out long posicion))
                return null;

            using (FileStream fs = new FileStream(ArchivoDatos, FileMode.Open, FileAccess.Read))
            using (StreamReader sr = new StreamReader(fs, Encoding.UTF8))
            {
                // Acceso directo a la posición (clave del archivo indexado)
                fs.Seek(posicion, SeekOrigin.Begin);
                string? linea = sr.ReadLine();

                if (linea != null)
                {
                    var partes = linea.Split('|');
                    if (partes.Length >= 3)
                    {
                        return new Registro
                        {
                            Id = int.Parse(partes[0]),
                            Nombre = partes[1],
                            Datos = partes[2]
                        };
                    }
                }
            }

            return null;
        }

        /// <summary>
        /// Carga el índice desde el archivo al iniciar el programa.
        /// El índice se mantiene en memoria para búsquedas rápidas.
        /// </summary>
        private void CargarIndice()
        {
            if (File.Exists(ArchivoIndice))
            {
                using (StreamReader sr = new StreamReader(ArchivoIndice))
                {
                    string? linea;
                    while ((linea = sr.ReadLine()) != null)
                    {
                        // Omitir líneas de comentario y líneas vacías
                        if (string.IsNullOrWhiteSpace(linea) || linea.TrimStart().StartsWith("#"))
                            continue;

                        var partes = linea.Split('|');
                        if (partes.Length == 2 && int.TryParse(partes[0], out int id) && long.TryParse(partes[1], out long posicion))
                        {
                            indice[id] = posicion;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Guarda el índice en disco. Formato: ID|Posicion
        /// </summary>
        private void GuardarIndice()
        {
            using (StreamWriter sw = new StreamWriter(ArchivoIndice, false))
            {
                // Encabezado para claridad
                sw.WriteLine("# Archivo de Índice - Formato: ID|Posición");
                sw.WriteLine($"# Total de registros: {indice.Count}");
                sw.WriteLine($"# Fecha generación: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                sw.WriteLine("# ----------------------------------------");

                foreach (var kvp in indice.OrderBy(k => k.Key))
                {
                    sw.WriteLine($"{kvp.Key}|{kvp.Value}");
                }
            }
        }

        private void ActualizarLista()
        {
            lstRegistros.Items.Clear();
            lstRegistros.Items.Add($"=== Total de registros: {indice.Count} ===");
            lstRegistros.Items.Add("");

            foreach (var id in indice.Keys.OrderBy(k => k))
            {
                var registro = BuscarRegistro(id);
                if (registro != null)
                {
                    lstRegistros.Items.Add($"ID: {registro.Id} - {registro.Nombre}");
                }
            }
        }

        private void LimpiarCampos()
        {
            txtId.Clear();
            txtNombre.Clear();
            txtDatos.Clear();
            txtId.Focus();
        }

        /// <summary>
        /// Clase interna que representa la estructura de un registro.
        /// </summary>
        private class Registro
        {
            public int Id { get; set; }
            public string Nombre { get; set; } = "";
            public string Datos { get; set; } = "";
        }
    }
}
