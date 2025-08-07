/*
 * Criado por SharpDevelop.
 * Usuário: ADM
 * Data: 11/05/2025
 * Hora: 22:12
 * 
 * Para alterar este modelo use Ferramentas | Opções | Codificação | Editar Cabeçalhos Padrão.
 */
using System;

namespace Contador_de_Faltas_Console
{
	class Program
	{
		public static void Main(string[] args)
		{
			Console.ForegroundColor = ConsoleColor.Red;
			Console.WriteLine("Contador de Faltas");
			Console.WriteLine("===================");
			Console.WriteLine();
			
			Console.ForegroundColor = ConsoleColor.Green;
			Console.Write("Quantas aulas você tem por semana: ");
			string entrada1 = Console.ReadLine();
			
			Console.Write("Quantas Vezes Você Faltou de Segunda a Quinta: ");
			string entrada2 = Console.ReadLine();
			
			Console.Write("Quntas Vezes Você Faltou nas Sextas: ");
			string entrada3 = Console.ReadLine();

			double aulasPorSemana = double.Parse(entrada1);
			double diasfaltados = double.Parse(entrada2);
			double diasfaltados2 = double.Parse(entrada3);
			
			double aulasPorBimestre = aulasPorSemana * 8;
			double aulasPermitidasFaltar = aulasPorBimestre * 0.25;
			double aulasDesegundaAquinta = 48 / 5;
			double aulasDesexta = 48 / 4;
			double faltasDasemana = aulasDesegundaAquinta - diasfaltados;
			double faltasDesexta = aulasDesexta - diasfaltados2;
			
			Console.Clear();
			
			Console.ForegroundColor = ConsoleColor.Magenta;
			Console.WriteLine();
			Console.WriteLine("Aulas por Bimestre: " + aulasPorBimestre);
			Console.WriteLine();
			
			Console.WriteLine("Aulas Permitidas para Faltar: " + aulasPermitidasFaltar);
			Console.WriteLine();
			
			Console.WriteLine("Faltas Permitidas de Segunda a Quinta: " + aulasDesegundaAquinta);
			Console.WriteLine();
			
			Console.WriteLine("Faltas Permitidas de Sexta-Feira: " + aulasDesexta);
			Console.WriteLine();
			
			Console.WriteLine("De Segunda a Quinta Você Pode Faltar: " + faltasDasemana + " Dias");
			Console.WriteLine();
			
			Console.WriteLine("De Sexta Feiras Você Pode Faltar: " + faltasDesexta + " Dias");
			
			Console.WriteLine();
			Console.WriteLine("=================================================");
			Console.Write("Pressione qualquer tecla para sair do programa...");
			Console.ReadKey(true);
		}
	}
}