using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
namespace Task_en_C__y_Paralelizacion
{
    internal class Program
    {
        static ConcurrentBag<string> resultados =
            new ConcurrentBag<string>();
        static async Task Main(string[] args)
        {
            Console.WriteLine("Sistema iniciado\n");       
            Thread monitor = new Thread(MonitorearSistema);
            monitor.Start();
            List<string> archivos = new List<string>()
            {
                "archivo1.txt",
                "archivo2.txt",
                "archivo3.txt",
                "archivo4.txt"
            };       
            await ProcesarArchivosAsync(archivos);

            Console.WriteLine("\nResultados procesados:");

            foreach (var resultado in resultados)
            {
                Console.WriteLine(resultado);
            }

            Console.WriteLine("\nProceso finalizado");
        }
        static async Task ProcesarArchivosAsync(List<string> archivos)
        {
            await Task.Run(() =>
            {
                Parallel.ForEach(archivos, archivo =>
                {
                    Console.WriteLine(
                        $"Procesando {archivo}..."
                    );
                    Thread.Sleep(2000);
                    resultados.Add(
                        $"{archivo} procesado correctamente"
                    );
                });
            });
        }
        static void MonitorearSistema()
        {
            for (int i = 1; i <= 5; i++)
            {
                Console.WriteLine(
                    $"[Monitor] Sistema activo {i}"
                );
                Thread.Sleep(1000);
            }
        }
    }
}