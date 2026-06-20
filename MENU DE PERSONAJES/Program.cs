using System.ComponentModel.Design;

namespace MENU_DE_PERSONAJES
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Personajes[] list = new Personajes[3];

            Personajes personaje = new Personajes

                ("Lia",
                  "es una exploradora nata del reino robloxiano, siendo asi que " +
                  "se volvio una habil con los cuchillos y las pistolas (esto gracias a duelos vaya) " +
                  "este personaje es amante de los pankekis, los come todos los dias y no piensa " +
                  "dejar de hacerlo en un buen tiempo, pasa 16 horas del dia dormida... AH y sin olvidar" +
                  "que ama a su esposo Julio el creador",
                  "Sarten de la verdad",
                  15,
                  "Curandera"
                );
            Personajes personaje2 = new Personajes
                (
                  "Aleck",
                  "Un chico optimista y amante del futbol, este cuenta con una agilida nata, el lanzarse " +
                  "a atajar balones sirvio de algo, paso por varias canteras antes de que su equipo cruz" +
                  "azul lo fichara, ahora es el portero estrella del equipo, se dice que es tan bueno que hasta " +
                  "logra parar cualquier tiro, un temperamento irregular pero nunca dudara en ayudar a sus amigos.",
                  "Guantes de portero",
                  15,
                  "Picaro"
                );
            Personajes personaje3 = new Personajes
                (
                  "Cheto",
                  "Cheto era un perro normal como cualquier otro, hasta que al ir al cuarto de Julio el creador " +
                  "este se quedo escuchando un video sobre fisica, al terminar el video Cheto recibio una dosis " +
                  "de inteligencia que lo volvio un perro super inteligente, ahora es capaz de hablar y pensar como un humano, " +
                  "per el no se quedo ahi, desarrollo una inteligencia abismal, el escapo de su caso y ahora es el rey de una " +
                  "jauria de perros, su comida favorita son los chettos y se asocio a chettos company.",
                  "chettos",
                    3,
                    "Mago"
                );

            list[0] = personaje;
            list[1] = personaje2;
            list[2] = personaje3;

           
             

            bool PersonajeElegido = false;

            while (PersonajeElegido == false)
            {
                Console.WriteLine("===SELECCIONA UN INCREIBLE PERSONAJE===");

                Console.WriteLine("1-Lia, la come pankekis");
                Console.WriteLine("2-aleck, portero estrella del cruz azul");
                Console.WriteLine("3-cheto, come chetos a escondidas");

                Console.WriteLine("eliga un numero");
                int numero = Convert.ToInt32(Console.ReadLine());

                if (numero == 1)
                {
                    personaje.Info();

                    Console.WriteLine("¿estas seguro de elegir este personaje?");
                    string respuesta = Console.ReadLine().ToLower();

                    if (respuesta == "si")
                    {
                        PersonajeElegido = true;
                        Console.WriteLine("!Muy bien has elegido a Lia para empezar tu partida¡");
                    }
                    else if (respuesta == "no")
                    {
                        Console.WriteLine("Elige otro personaje entonses");
                    }
                    else
                    {
                        Console.WriteLine("respuesta no válida, por favor responda con 'si' o 'no'.");
                    }
                }
                else if (numero == 2)
                {
                    personaje2.Info();

                    Console.WriteLine("¿esta seguro de elegir a aleck?");

                    string respuesta = Console.ReadLine().ToLower();


                    if (respuesta == "si")
                    {
                        PersonajeElegido = true;

                        Console.WriteLine("¡has elegido a Aleck, el portero del cruz azul!");
                    }
                    else if (respuesta == "no")
                    {
                        Console.WriteLine("¡has cancelado la selección de aleck!");
                    }
                    else
                    {
                        Console.WriteLine("respuesta no válida, por favor responda con 'si' o 'no'.");
                    }
                }
                else if (numero == 3)
                {
                    personaje3.Info();
                    Console.WriteLine("¿esta seguro de elegir a cheto?");

                    string respuesta = Console.ReadLine().ToLower();


                    if (respuesta == "si")
                    {
                        PersonajeElegido = true;
                        Console.WriteLine("¡has elegido a Cheto el come chettos!");
                    }
                    else if (respuesta == "no")
                    {
                        Console.WriteLine("¡has cancelado la selección de cheto!");
                    }
                    else
                    {
                        Console.WriteLine("respuesta no válida, por favor responda con 'si' o 'no'.");
                    }
                }
                else
                {
                    Console.WriteLine("elija uno de los 3 personajes");
                }
            }
            





            Console.ReadKey();
        }
    }
}
