using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Helpers;
using Newtonsoft.Json;
using Productos;
using Security;


namespace Security
{


    class Usuario
    {
        public string username { get; set; }
        public string nombre { get; set; }
        public string clave { get; set; }


        public Usuario(string _username, string _nombre, string _clave)
        {
            this.nombre = _nombre;
            this.clave = _clave;
            this.username = _username;
            
        }

    }




    public static class EncodeDecode {

        public static string Encode(string plainText)
        {
            byte[] plainTextBytes = Encoding.UTF8.GetBytes(plainText);
            return Convert.ToBase64String(plainTextBytes);
        }

        public static string Decode(string base64EncodedData)
        {
            byte[] base64EncodedBytes = Convert.FromBase64String(base64EncodedData);
            return Encoding.UTF8.GetString(base64EncodedBytes);
        }




    }



}



//Namespace para clases de uso general
namespace Helpers 
{

    public static class Rutas
    {
        public static string archivoCatalogo = @"C:\pers\sample\catalogo.json";
        public static string archivoInventario = @"C:\pers\sample\inventario.json";
        public static string archivousuarios = @"C:\pers\sample\usuarios.json";

    }


    //Clase para guardar en y leer desde archivos
    public static class DataManager
    {

        public static int minimoInventario = 1;


        static List<Usuario> LeerUsuarios()
        {

            string jsonContent = File.ReadAllText(Rutas.archivousuarios);

            List<Usuario> usuariosLeidos = JsonConvert.DeserializeObject<List<Usuario>>(jsonContent);


            return usuariosLeidos;

        }

        public static string validateCredentials(string usuario, string clave) {


            string nombreUsuario = "0";

            List<Usuario> usuarios = LeerUsuarios();

            if (usuarios.Where(w => w.username.Trim() == usuario.Trim() && w.clave.Trim() == EncodeDecode.Encode(clave)).Any())
                nombreUsuario = usuarios.Where(w => w.username.Trim() == usuario.Trim() && w.clave.Trim() == EncodeDecode.Encode(clave)).Select(s => s.nombre).FirstOrDefault();


            return nombreUsuario;
        
        }


        public static bool GuardaCatalogo(List<Articulo> articulos)
        {
            try {

                if (articulos != null)
                {
                    var settings = new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.All, Formatting = Formatting.Indented };
                    
                    string jsonString = JsonConvert.SerializeObject(articulos, settings);
                    System.IO.File.WriteAllText(Rutas.archivoCatalogo, jsonString);
                    return true;
                }
                else {
                    Console.WriteLine($"Listado recibido tiene valor NULO");
                    return false; 
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine($"No se pudo guardar la información del catálogo: {ex.Message}");
                return false;
            }

            
        }

        public static List<Articulo> LeerCatalogo()
        {

            List<Articulo> articulosLeidos;

            try
            {
                string jsonContent = File.ReadAllText(Rutas.archivoCatalogo);

                var settings = new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.All };

                articulosLeidos = JsonConvert.DeserializeObject<List<Articulo>>(jsonContent,settings);
            }

            catch (Exception ex)
            {
                Console.WriteLine($"No se pudo cargar el catálogo: {ex.Message}");
                return new List<Articulo>();
            }

            return articulosLeidos;

        }


        public static bool GuardarInventario(Inventario inventario)
        {
            try
            {

                if (inventario != null)
                {
                    var settings = new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.All, Formatting = Formatting.Indented };
                    string jsonString = JsonConvert.SerializeObject(inventario, settings);
                    System.IO.File.WriteAllText(Rutas.archivoInventario, jsonString);
                    return true;
                }
                else
                {
                    Console.WriteLine($"No se puede guardar un inventario NULO");
                    return false;
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine($"No se pudo guardar del Inventario: {ex.Message}");
                return false;
            }


        }

        public static Inventario LeerInventario()
        {

            Inventario inventarioLeido;

            try
            {
                string jsonContent = File.ReadAllText(Rutas.archivoInventario);

                var settings = new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.All };
                inventarioLeido = JsonConvert.DeserializeObject<Inventario>(jsonContent,settings);
            }

            catch (Exception ex)
            {
                Console.WriteLine($"No se pudo cargar el inventario: {ex.Message}");
                return new Inventario();
            }

            return inventarioLeido;

        }



    }


} //FIN namespace Helpers


//Namespace para clases relacionadas con Artículos que se venden en la librería
namespace Productos
{


    //Enum para categorías de artículos
    public enum CategoriaArticulo
    {
        Libro = 1,
        Cuaderno = 2,
        MaterialOficina =3
    }

    //Clase de artículos. de esta heredan las clases Libro y Cuaderno
    public class Articulo
    {
        public string codigoArticulo { get; set; }
        public string nombre { get; set; }
        public float precio { get; set; }
        public CategoriaArticulo categoria { get; set; }
        

        public Articulo(string _nombre, float _precio, CategoriaArticulo _categoria, string _codigo)
        {
            this.nombre = _nombre;
            this.precio = _precio;
            this.categoria = _categoria;
            this.codigoArticulo = _codigo;

        }

        public virtual string getArticleInfo() { return String.Empty; }

    }

    //Hereda de Artículo y representa un libro
    public class Libro : Articulo 
    {

        public string nombreAutor { get; set; }
        public bool tapaDura { get; set; }
 
        public Libro(string _codigo,string _nombreAutor,string _nombre, float _precio, CategoriaArticulo _categoria,bool _tapaDura)
            : base(_nombre,_precio,_categoria,_codigo)
        {
            this.nombreAutor = _nombreAutor;
            this.tapaDura = _tapaDura;
          
        }

        //Método para obtener información del libro
        public override string getArticleInfo() {

            return $"Categoria: {categoria.ToString()}, Título: {nombre}, Autor: {nombreAutor},Precio: {precio}, Tapa Dura: {tapaDura}";
        
        }

    }

    //Hereda de Artículo y representa un cuaderno
    public class Cuaderno : Articulo
    {

        public int paginas { get; set; }
        public bool cosido { get; set; }
        public string marca { get; set; }

        public Cuaderno(string _codigo, int _paginas, string _nombre, float _precio, CategoriaArticulo _categoria, bool _cosido, string _marca)
            : base(_nombre, _precio, _categoria,_codigo)
        {
            this.paginas = _paginas;
            this.cosido = _cosido;
            this.marca = _marca;
        }

        //Método para obtener información del cuaderno
        public override string getArticleInfo()
        {

            return $"Categoria: {categoria.ToString()}, Marca: {marca}, Páginas: {paginas}, Precio: {precio}, Cosido: {cosido}";

        }

    }

    //Hereda de Artículo y representa material oficina
    public class MaterialOficina : Articulo
    {
        public List<(string, string)> atrubutosParticulares = new List<(string, string)>();

        public MaterialOficina(List<(string,string)> _atributos,string _codigo,string _nombre, float _precio, CategoriaArticulo _categoria)
            : base(_nombre, _precio, _categoria, _codigo)
        {
            if (_atributos != null)
                this.atrubutosParticulares = _atributos;

        }

        //Método para obtener información del cuaderno
        public override string getArticleInfo()
        {

            return $"Categoria: {categoria.ToString()},Código: {codigoArticulo},Nombre: {nombre} Precio: {precio}";

        }


        public void addAtributos(List<(string, string)> _atributos) { 
        
            this.atrubutosParticulares = _atributos;
        
        }

        public void addAtributo(string _nombre, string _valor)
        {

            this.atrubutosParticulares.Add((_nombre, _valor));

        }


    }




    public class Inventario 
    {

        public Dictionary<CategoriaArticulo, List<Articulo>> articulos
            = new Dictionary<CategoriaArticulo, List<Articulo>>();
 


        public int getTotaItems(CategoriaArticulo _categoria)
        {

            if (this.articulos == null || !this.articulos.ContainsKey(_categoria))
            {
                return 0;
            }
            else
            {

                return this.articulos[_categoria].Count();
            }
        }

        public int getTotaItems()
        {
            int count = 0;

            if (this.articulos == null)
            {
                return 0;
            }
            else
            {
       
                foreach (CategoriaArticulo lacategoria in Enum.GetValues(typeof(CategoriaArticulo)))
                {        
                    if (this.articulos.ContainsKey(lacategoria))
                          count += this.articulos[lacategoria].Count();
                }
                return count;

            }
        }


        public void addArticulo(Articulo _articulo, int cantidad)
        {
            

            if (cantidad >= 1)
            {
                CategoriaArticulo cat = _articulo.categoria;

                if (!this.articulos.ContainsKey(cat))
                {
                    this.articulos[cat] = new List<Articulo>();
                }

                for (int i = 1; i <= cantidad; i++)
                    this.articulos[cat].Add(_articulo);

            }
            else {

                Console.WriteLine($"La cantidad de artículos debe ser mayor o igual a 1");

            }

        }// FIN public void addArticulo(Articulo _articulo, int cantidad)


        public bool removerArticulo(CategoriaArticulo cat, string id)
        {

            bool removido = false;


            if (!id.Trim().Equals(""))
            {
               
                if (this.articulos.ContainsKey(cat))
                {

                    var itemToRemove = this.articulos[cat].FirstOrDefault(x => x.codigoArticulo.Trim() == id.Trim());

                    if (itemToRemove != null)
                    {
                        this.articulos[cat].Remove(itemToRemove);
                        removido = true;
                    }


                }


            }
            else
            {

                Console.WriteLine($"Debe indicarse el identificador del artículo");
                
            }

            return removido;

        } // FIN public bool removerArticulo(CategoriaArticulo cat, string id)


        public List<Articulo> getArticulosReponer() {

            List<Articulo> catalogoArticulos = DataManager.LeerCatalogo();
            List<Articulo> listaArticulosReponer = new List<Articulo>();
            List<Articulo> listaSimpleInventario = new List<Articulo>();

            int countArticulo = 0;

            foreach (List<Articulo> listaInventario in this.articulos.Values)
                listaSimpleInventario.AddRange(listaInventario);


              foreach (Articulo itemCatalogo in catalogoArticulos)
              {

                    countArticulo =
                        listaSimpleInventario.Where(
                            w => w.codigoArticulo.Trim() == itemCatalogo.codigoArticulo.Trim()
                            && w.categoria == itemCatalogo.categoria
                        ).Count();

                    if (countArticulo <= DataManager.minimoInventario)
                        listaArticulosReponer.Add(itemCatalogo);
 
                    countArticulo = 0;
                }

            return listaArticulosReponer.Distinct().ToList();

        }




    } // FIN public class Inventario 




} //FIN namespace Productos
