using System;
using System.Collections;
using System.Collections.Generic;
using Helpers;
using Productos;
using Security;


namespace ProgramacionI
{

    
    internal class Program
    {


        static void Main(string[] args)
        {

            Console.WriteLine("Iniciando");



            //Persiste dos libros (en el archivo catálogo)
            Libro RussellA = new Libro("L234123","Bertrand Russellio", "Pure Math", 1000, CategoriaArticulo.Libro, true);
            Libro NewtonB = new Libro("L444-9090","Isaac Newton", "Principia Matemática", 800, CategoriaArticulo.Libro, false);

            Cuaderno Petete = new Cuaderno("C23234",200, "Cuaderno Veraniego", 100, CategoriaArticulo.Cuaderno, true, "Petete");


            //NUEVO: Artículos de oficina

            MaterialOficina Resma = new MaterialOficina(null, "RS9098", "Resma de 500", 400, CategoriaArticulo.MaterialOficina);
            
            Resma.addAtributo("Marca", "El papelón");
            Resma.addAtributo("Hojas", "500");
            Resma.addAtributo("Tamano", "8.5 x 11");



            //Fin Bloque


            List<Articulo> articulos = new List<Articulo>();

            articulos.Add(RussellA);
            articulos.Add(NewtonB);
            articulos.Add(Petete);
            articulos.Add(Resma);

            bool catalogoGuardado = DataManager.GuardaCatalogo(articulos);
            ///FIN Bloque///


            //Lee el contenido del archivo catálogo
            List<Articulo> articulosLeidos = new List<Articulo>();

            articulosLeidos = DataManager.LeerCatalogo();

            Console.WriteLine($"\nArtículos en el catálogo de productos:\n");

            foreach (Articulo articulo in articulosLeidos) {

                if (articulo.categoria == CategoriaArticulo.Libro)
                    Console.WriteLine($" Info Artículo : {((Libro)articulo).getArticleInfo()}");
                else if (articulo.categoria == CategoriaArticulo.Cuaderno)
                    Console.WriteLine($" Info Artículo : {((Cuaderno)articulo).getArticleInfo()}");
                else
                    Console.WriteLine($" Info Artículo : {((MaterialOficina)articulo).getArticleInfo()}");

            }
            ///FIN Bloque///


            //Agrega al inventario y guarda en el disco

            Console.WriteLine($"\n++++ INVENTARIO ++++\n");

            Inventario invent = new Inventario();

            invent.addArticulo(RussellA,2);
            invent.addArticulo(NewtonB,2);
            invent.addArticulo(Petete,2);
            invent.addArticulo(Resma, 1);

            bool inventarioGuardado = DataManager.GuardarInventario(invent);

            ///FIN Bloque///


            //Lee del inventario en el disco
            Inventario inventarioLeido = DataManager.LeerInventario();

            //Total y subtotales por categoría
            Console.WriteLine($"Total de Items : {inventarioLeido.getTotaItems()}");
            Console.WriteLine($"Total de Items por categoría:");

            foreach (CategoriaArticulo lacategoria in Enum.GetValues(typeof(CategoriaArticulo)))
            {
                Console.WriteLine($"  Subtotal {lacategoria.ToString()} : {inventarioLeido.getTotaItems(lacategoria)}");
            }
            ///FIN Bloque///


            //Borra un libro del inventario Leído del disco

            inventarioLeido.removerArticulo(CategoriaArticulo.Libro, "L234123");
            bool GuardadoLuegoDeEliminar = DataManager.GuardarInventario(inventarioLeido);

            ///FIN Bloque///



            //Leyendo nuevamente todo el inventario para validar borrado en archivo

            Console.WriteLine($"\n**Después de borrar un libro:\n");
            Inventario inventarioLeidoDeNuevo = DataManager.LeerInventario();

            //Total y subtotales por categoría
            Console.WriteLine($"Total de Items : {inventarioLeidoDeNuevo.getTotaItems()}");
            Console.WriteLine($"Total de Items por categoría:");

            //Recorriendo el enum de todas las categorías
            foreach (CategoriaArticulo lacategoria in Enum.GetValues(typeof(CategoriaArticulo)))
            {
                Console.WriteLine($"Subtotal {lacategoria.ToString()} : {inventarioLeidoDeNuevo.getTotaItems(lacategoria)}");
            }
            ///FIN Bloque///



            //Imprimiendo detalles de artículos en inventario  por cateoria

            //LIBROS
            Console.WriteLine($"\nSolo categoría Libros:");
            foreach (Libro libro in inventarioLeidoDeNuevo.articulos[CategoriaArticulo.Libro]) {

                Console.WriteLine(libro.getArticleInfo());
            }


            //CUADERNOS
            Console.WriteLine($" \nSolo categoría Cuadernos:");
            foreach (Cuaderno cuaderno in inventarioLeidoDeNuevo.articulos[CategoriaArticulo.Cuaderno])
            {

                Console.WriteLine(cuaderno.getArticleInfo());
                
            }
            //FIN bloque




            //Imprimiendo todo el inventario sin filtro de categoría:
            Console.WriteLine($" \nInventario Completo:");
            foreach (CategoriaArticulo lacategoria in Enum.GetValues(typeof(CategoriaArticulo)))
            {

                if (inventarioLeidoDeNuevo.articulos.ContainsKey(lacategoria)) { 
                    foreach (var itemInventario in inventarioLeidoDeNuevo.articulos[lacategoria])
                {

                    Console.WriteLine(itemInventario.getArticleInfo());
                    //Nuevo: Imprimiendo atributos adicionales
                    if (itemInventario.categoria == CategoriaArticulo.MaterialOficina)
                    { 
                    
                        foreach((string,string) atributo in ((MaterialOficina)itemInventario).atrubutosParticulares)
                        {
                            Console.WriteLine($"  Atributo Adicional: Nombre {atributo.Item1}, Valor: {atributo.Item2}");


                        }
                    
                    }//FIN Bloque nuevo

                    }
                }



            }



            //Imprimiendo Artículos que necestan reposición seegún parámetro: DataManager.minimoInventario
            Console.WriteLine($" \nLos siguientes artículos necesitan reponerse, cantidad en inventario <= {DataManager.minimoInventario}:\n");

            List<Articulo> listaArticulosReponer = inventarioLeidoDeNuevo.getArticulosReponer();

            foreach(Articulo articuloReponer in listaArticulosReponer)
                Console.WriteLine(articuloReponer.getArticleInfo());


         




            //Encoding/Decoding

            String password = "saimond";
            String encodedPassword = EncodeDecode.Encode(password);
            String decodedPassword = EncodeDecode.Decode(encodedPassword);

            Console.WriteLine($"\n\nPlain: {password}");
            Console.WriteLine($"Encoded: {encodedPassword}");
            Console.WriteLine($"Decoded: {decodedPassword}");

            /*Credenciales validas en el archivo usuarios.json
          
            saimond/saimond
            carmen/metallica

             */
            String nombreUsuario = "";

            Console.WriteLine($" \nValidando saimond/saimond:");
            nombreUsuario = DataManager.validateCredentials("saimond","saimond");
            Console.WriteLine($"Nombre Usuario:{nombreUsuario}");

            Console.WriteLine($" \nValidando carmen/metallica:");
            nombreUsuario = DataManager.validateCredentials("carmen", "metallica");
            Console.WriteLine($"Nombre Usuario:{nombreUsuario}");

            Console.WriteLine($" \nValidando usuariomarciano/galileo:");
            nombreUsuario = DataManager.validateCredentials("usuariomarciano", "galileo");
            Console.WriteLine($"Nombre Usuario:{nombreUsuario}");






            Console.WriteLine("\nFin");

        }




    }
}



