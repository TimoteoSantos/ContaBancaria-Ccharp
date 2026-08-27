
using System.Xml.Serialization;

using ContaBancaria.Model;
using ContaBancaria.Service;

public class Program
{

    public static void Main(string[] args)
    {
        Titular titular_01 = new Titular("TIMOTEO");
        Titular titular_02 = new Titular("TIAGO");

        // testando as contas
        Conta conta_01 = new Conta(titular_01, "1", 0.00);
        Conta conta_02 = new Conta(titular_02, "2", 0.00);

        ContaService contaService = new ContaService();

        //instancia de banco e o servico do banco
        Banco banco = new Banco();
        BancoService bancoService = new BancoService(banco);

        //adicionando as contas ao banco
        bancoService.adicionarConta(conta_01);
        bancoService.adicionarConta(conta_02);

        //depoisitar
        contaService.depositar(conta_01, 10.00);
        contaService.depositar(conta_02,10.00);

        //sacar
        contaService.sacar(conta_01,5.00);
        contaService.sacar(conta_02,5.00);

        //transferir
        contaService.transferir(1.00, conta_01, conta_02);
       
        //verificar contas
        Console.WriteLine(conta_02.getSaldo());

        Conta contaEncontrada = bancoService.buscarConta("1");

        // Console.WriteLine(contaEncontrada.getNumeroConta());

        Console.WriteLine(banco.contas.Count());

        bancoService.listarContas();
    }
}