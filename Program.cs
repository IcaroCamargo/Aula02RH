using System;
using Aula02RH.Models;
using Aula02RH.Models.Enuns;

namespace Aula02RH
{
    public class Program
    {
        static void Main(string[] args)
        {
           /* Funcionario f = new Funcionario();
            f.Id = 10;
            f.Nome = "Ikaraio";
            f.Cpf = "12345678910";
            f.DataAdmissao = DateTime.Parse("01/01/2000");
            f.Salario = 1000.00M;
            f.TipoFuncionario = TipoFuncionarioEnum.Aprendiz; 

            string mensagem = f.ExibirPeriodoExperiencia();
            Console.WriteLine(mensagem);

            bool cpf = f.ValidarCpf();
            Console.WriteLine(cpf);*/

            Funcionario func = new Funcionario();

            Console.WriteLine("Digite o Id do funcionário: ");
            func.Id = int.Parse(Console.ReadLine());

            Console.WriteLine("Digite o nome do funcionário: ");
            func.Nome = Console.ReadLine();

            Console.WriteLine("Digite o CPF: ");
            func.Cpf = Console.ReadLine();

            Console.WriteLine("Digite a data de admissão: ");
            func.DataAdmissao = DateTime.Parse(Console.ReadLine());

            Console.WriteLine("Digite o Salário: ");
            func.Salario = decimal.Parse(Console.ReadLine());

            Console.WriteLine("Escolha o tipo de Funcionário (1 -CLT / 2 - Aprendiz): ");
            int opcao = int.Parse(Console.ReadLine());

            func.TipoFuncionario = (opcao == 1) ? TipoFuncionarioEnum.CLT : TipoFuncionarioEnum.Aprendiz;

            func.ReajustarSalario();
            decimal valorDescontoVT = func.CalcularDescontoVT(6);

            Console.WriteLine("======================");
            Console.WriteLine($"O salário reajustado é {func.Salario}.\n");
            Console.WriteLine($"O Desconto do VT é {valorDescontoVT}.\n");
            Console.WriteLine("====================="); 
        }
    }
}