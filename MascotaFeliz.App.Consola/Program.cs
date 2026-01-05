using System;
using MascotaFeliz.App.Dominio;
using MascotaFeliz.App.Persistencia;
using System.Collections.Generic;

namespace MascotaFeliz.App.consola
{

    class Program
    {

            private static IRepositorioDueno _repoDueno = new RepositorioDueno(new Persistencia.AppContext());
            private static IRepositorioVeterinario _repoVeterinario = new RepositorioVeterinario(new Persistencia.AppContext());
            private static IRepositorioMascota _repoMascota = new RepositorioMascota(new Persistencia.AppContext());
            private static IRepositorioHistoria _repoHistoria = new RepositorioHistoria(new Persistencia.AppContext());
            private static IRepositorioVisitaPyP _repoVisitaPyP = new RepositorioVisitaPyP(new Persistencia.AppContext());


        static void Main(string[] args)
        {
            Console.WriteLine("Hello World!");
            
           //ListarDuenos();
           //AddDueno();
           //BuscarDueno();
           //AsignarDueno();


           //AddVeterinario();
           //AsignarVeterinario();

           //AddHistoria();
           //AsignarHistoria();

           //AddVisitaPyP();
           //AsignarVisitaPyP(2);
           
          
           //AddMascota();
           //ListarMascotas();
           //BuscarMascota(3);
                     
           
        }
        private static void AddDueno()
        {
            var dueno = new Dueno
            {
                //Cedula = "1212",
                Nombres = "Lucas",
                Apellidos = "Sin Miedo",
                Direccion = "Bajo un puente",
                Telefono = "1234567891",
                Correo = "juansinmiedo@gmail.com"
            };
            _repoDueno.AddDueno(dueno);
        }
        private static void AddVeterinario()
        {
            var veterinario = new Veterinario
            {

                Nombres = "mateo",
                Apellidos = "El propio",
                Direccion = "SantaMarta",
                Telefono = "1234567891",                              
                TarjetaProfesional = "555555555",

            };
            _repoVeterinario.AddVeterinario(veterinario);
        }
        private static void AddMascota()
        {
            var mascota = new Mascota
            {

                Nombre = "firulais",
                Color = "Blanco",
                Raza = "criollo",
                Especie = "7337891",                              
                
            };
            _repoMascota.AddMascota(mascota);
        }

        private static void AddHistoria()
        {
            var historia = new Historia
            {
                
                FechaInicial = new DateTime(2020, 09, 19)
            };

            _repoHistoria.AddHistoria(historia);

        }

        private static void AddVisitaPyP()
        {
            var visitaPyP = new VisitaPyP
            {
                Temperatura = 8/7,
                Peso = 20/5,                
                FrecuenciaRespiratoria = 15/8,
                FrecuenciaCardiaca = 30/8,
                EstadoAnimo = "Decaido",
                FechaVisita = new DateTime(2020, 09, 19),
                Recomendaciones = "Comer Bien",                
            };

            _repoVisitaPyP.AddVisitaPyP(visitaPyP);

        }

        private static void AsignarVeterinario()
        {
            var veterinario = _repoMascota.AsignarVeterinario(9,5);
            Console.WriteLine(veterinario.Nombres + "" + veterinario.Apellidos);
        }

        private static void AsignarDueno()
        {
            var dueno = _repoMascota.AsignarDueno(9,1);
            Console.WriteLine(dueno.Nombres + "" + dueno.Apellidos);
        }

        private static void AsignarHistoria()
        {
            var historia = _repoMascota.AsignarHistoria(11,1);
            Console.WriteLine(historia.FechaInicial + " " + " Id #" + historia.Id );
        }

        private static void AsignarVisitaPyP(int idHistoria)
        {
            var historia = _repoHistoria.GetHistoria(idHistoria);
            if (historia != null)
            {
                if (historia.VisitasPyP != null)
                {
                    historia.VisitasPyP.Add(new VisitaPyP { FechaVisita = new DateTime(2020, 01, 01) });
                }
                else
                {
                    historia.VisitasPyP = new List<VisitaPyP>{

                    new VisitaPyP { FechaVisita = new DateTime(2020, 01, 01) }};
                }

                _repoHistoria.UpdateHistoria(historia);                
          

            }
            
        }

        private static void ListarDuenos()
        {
            var duenos = _repoDueno.GetAllDuenos();
            foreach (Dueno d in duenos)
            {
               Console.WriteLine(d.Nombres + " " + d.Apellidos);  
            }
        }                                                 
        private static void ListarMascotas()
        {
            var mascotas = _repoMascota.GetAllMascotas();
            foreach (Mascota m in mascotas)
            {
               Console.WriteLine(m.Nombre + " " + m.Color + " " + m.Raza + " " + " Propietario " + m.Dueno.Nombres + " " + m.Dueno.Apellidos + " Atendido Por " + m.Veterinario.Nombres + " " + m.Veterinario.Apellidos);  
            }
        }               
        private static void BuscarMascota(int idMascota)

        {   
            var mascota = _repoMascota.GetMascota(idMascota);
            Console.WriteLine(mascota.Nombre + " " + mascota.Color + " " + mascota.Raza);
                               
                 
        }

        
                          
    }
}
