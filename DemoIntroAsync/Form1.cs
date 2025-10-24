using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DemoIntroAsync
{
    public partial class Form1 : Form
    {
        HttpClient httpClient = new HttpClient();
        public Form1()
        {
            InitializeComponent();
        }
        //peligroso: async void debe ser evitado, Excepto en eventos.
        private async void button1_Click(object sender, EventArgs e)
        {
            pictureBox1.Visible = true;

            var directorioActual = AppDomain.CurrentDomain.BaseDirectory;
            var destinoBaseSecuencial = Path.Combine(directorioActual, @"Imagenes\resultado-secuencial");
            var destinoParalelo = Path.Combine(directorioActual, @"Imagenes\resultado-paralelo");
            PrepararEjecucion(destinoParalelo, destinoBaseSecuencial);

            Console.WriteLine("inicio");
            List<Imagen> imagens = ObtenerImagenes();
            //parte secuencial

            var sw = new Stopwatch();
            sw.Start();

            foreach (var imagen in imagens)
            {
                await ProcesarImagen(destinoBaseSecuencial, imagen);
            }

            Console.WriteLine("secuencial - duracion en segundos: {0}",
                sw.ElapsedMilliseconds / 1000.0);

            sw.Reset();
            sw.Start();

            var tareasEnumerables = imagens.Select(async imagen =>
            {
                await ProcesarImagen(destinoParalelo, imagen);
            });

            await Task.WhenAll(tareasEnumerables);

            Console.WriteLine("paralelo - duracion en segundos: {0}",
                sw.ElapsedMilliseconds / 1000.0);
            
             
            sw.Stop();

            
            pictureBox1.Visible = false;
        }

        private async Task ProcesarImagen(string directorio, Imagen imagen)
        {
            try
            {
                var respuesta = await httpClient.GetAsync(imagen.URL);
                respuesta.EnsureSuccessStatusCode();

                var contenido = await respuesta.Content.ReadAsByteArrayAsync();

                if (contenido.Length == 0)
                {
                    Console.WriteLine($"⚠️ La imagen {imagen.Nombre} está vacía o no se pudo descargar.");
                    return;
                }

                using (var ms = new MemoryStream(contenido))
                using (var bitmap = new Bitmap(ms))
                {
                    bitmap.RotateFlip(RotateFlipType.Rotate90FlipNone);
                    var destino = Path.Combine(directorio, imagen.Nombre);
                    bitmap.Save(destino);
                }

                Console.WriteLine($"✅ Imagen guardada: {imagen.Nombre}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error al procesar {imagen.Nombre}: {ex.Message}");
            }
        }
        private static List<Imagen> ObtenerImagenes()
        {
            var imagenes = new List<Imagen>();
            for (int i = 0; i < 7; i++)
            {
                imagenes.Add(new Imagen()
                {
                    Nombre = $"Cacicazgos_{i}.png",
                    URL = "https://upload.wikimedia.org/wikipedia/commons/f/f4/Cacicazgos_de_la_Hispaniola.png"
                });

                imagenes.Add(new Imagen()
                {
                    Nombre = $"Esclavitud_{i}.jpg",
                    URL = "https://upload.wikimedia.org/wikipedia/commons/7/7b/Th%C3%A9odore_de_Bry_-_Esclaves_noirs_r%C3%A9coltant_l%27or_pour_les_colons_espagnols_%C3%A0_Saint-Domingue_%28gravure_du_XVIe_si%C3%A8cle%29.jpg"
                });

                imagenes.Add(new Imagen()
                {
                    Nombre = $"Toponimia_{i}.jpg",
                    URL = "https://upload.wikimedia.org/wikipedia/commons/2/24/The_Perugia_Altarpiece%2C_Side_Panel_Depicting_St._Dominic.jpg"
                });
            }
            return imagenes;
        }
        private void BorrarArchivos(string directorio)
        {
            var archivos = Directory.EnumerateFiles(directorio);
            foreach (var archivo in archivos)
            {
                File.Delete(archivo);
            }
        }

        private void PrepararEjecucion(string destinoBaseParalelo,
            string destinoBasesecuencial)
        {
            if (!Directory.Exists(destinoBaseParalelo))
            {
                Directory.CreateDirectory(destinoBaseParalelo);
            }
            if (!Directory.Exists(destinoBasesecuencial))
            {
                Directory.CreateDirectory(destinoBasesecuencial);
            }

            BorrarArchivos(destinoBasesecuencial);
            BorrarArchivos(destinoBaseParalelo);
        }


        private async Task<string> ProcesamientoLargo()
        {
            await Task.Delay(5000);//asincrono
            return "Felipe";
        }
        private async Task RealizarProcesamientoLargoA()
        {
            await Task.Delay(1000);//asincrona
            Console.WriteLine("Proceso A finalizado");
        }
        private async Task RealizarProcesamientoLargoB()
        {
            await Task.Delay(1000);//asincrona
            Console.WriteLine("Proceso B finalizado"); ;

        }
        private async Task RealizarProcesamientoLargoC()
        {
            await Task.Delay(1000);//asincrona
            Console.WriteLine("Proceso C finalizado");
        }
    }
}
