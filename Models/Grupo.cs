namespace GrupoWeb.Models
{
    public class Grupo
    {
        private Dictionary<int, Integrante> Integrantes;

        public Grupo()
        {
            Integrantes = new Dictionary<int, Integrante>();
            CargaDatosManual();
        }

        private void CargaDatosManual()
        {
            Integrante integrante1 = new Integrante(42150301,"Lucas Martínez",
                                        new DateTime(2005, 3, 14), "lucas.png",
                                        new List<string>
                                        {
                                            "Papá: Roberto Martínez",
                                            "Mamá: Claudia Fernández",
                                            "Hermano: Tomás Martínez",
                                            "Abuela: Elsa Ruiz"
                                        },
                                        new List<string>
                                        {
                                            "Jugar al Fútbol",
                                            "Programar videojuegos",
                                            "Escuchar música rock",
                                            "Ver anime",
                                            "Jugar al ajedrez online"
                                        }
            );

            Integrante integrante2 = new Integrante(43287654, "Valentina López",
                                        new DateTime(2005, 7, 22), "valentina.png",
                                        new List<string>() { "Papá: Diego López", "Mamá: Marcela Torres", "Hermana: Sofía López", "Tío: Javier Torres" },
                                        new List<string>(){"Diseño gráfico","Fotografía","Bailar cumbia","Leer novelas de ciencia ficción","Cocinar repostería"});

            Integrante integrante3 = new Integrante(41998823,"Mateo González",
                                        new DateTime(2004, 11, 5), "mateo.png",
                                        new List<string>() {"Papá: Hernán González","Mamá: Patricia Sosa","Hermana: Camila González","Abuelo: Oscar González"},
                                        new List<string>(){"Robótica y electrónica","Jugar al básquet","Mirar documentales de ciencia","Tocar la guitarra","Aprender inglés"});

            Integrante integrante4 = new Integrante(44103577, "Agustina Romero",
                                        new DateTime(2006, 1, 18),"agustina.png",
                                        new List<string>(){"Papá: Carlos Romero","Mamá: Laura Méndez","Hermano: Facundo Romero","Prima: Luciana Méndez"},
                                        new List<string>(){"Natación competitiva","Desarrollo de apps móviles","Escuchar podcasts","Dibujar caricaturas","Viajar y conocer culturas"}
            );

            Integrantes.Add(integrante1.GetDNI(), integrante1);
            Integrantes.Add(integrante2.GetDNI(), integrante2);
            Integrantes.Add(integrante3.GetDNI(), integrante3);
            Integrantes.Add(integrante4.GetDNI(), integrante4);
        }

        public Dictionary<int, Integrante> DevolverIntegrantes()
        {
            return Integrantes;
        }

        public Integrante GetIntegrante(int dni)
        {
            if (Integrantes.ContainsKey(dni))
                return Integrantes[dni];
            return null;
        }
    }
}
