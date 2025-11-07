// // // // // // // // // // // See https://aka.ms/new-console-template for more information
// // // // // // // // // // Console.WriteLine("Hello World");
// // // // // // // // // // /////////////////////////////////////////////
// // // // // // // // // // int i = 10;
// // // // // // // // // // string name = "Fred";
// // // // // // // // // // decimal balance = 100.00m; // Sufixo 'm' para Decimal
// // // // // // // // // // var age = 39; // Tipagem implícita (var)
// // // // // // // // // // ///////////////////////////////////////////// 
// // // // // // // // // // if (age >= 18)
// // // // // // // // // // {
// // // // // // // // // //     Console.WriteLine("Você é maior de idade"); // Consequência
// // // // // // // // // // }
// // // // // // // // // // else if (age == 12)
// // // // // // // // // // {
// // // // // // // // // //     Console.WriteLine("Você tem 12 anos");
// // // // // // // // // // }
// // // // // // // // // // else
// // // // // // // // // // {
// // // // // // // // // //     Console.WriteLine("Você é menor de idade"); // Alternativa
// // // // // // // // // // }
// // // // // // // // // // /////////////////////////
// // // // // // // // // // for (int i = 0; i < names.Length; i++) 
// // // // // // // // // // {
// // // // // // // // // //     Console.WriteLine(names[i]); 
// // // // // // // // // // }
// // // // // // // // // // Usa-se a propriedade Length para arrays.
// // // // // // // // // // Loop foreach (Baseado em coleção):
// // // // // // // // // // foreach (string name in names)
// // // // // // // // // // {
// // // // // // // // // //     Console.WriteLine(name);
// // // // // // // // // // }
// // // // // // // // // // /////////////////////////////////////    
// // // // // // // // // public class BankAccount 
// // // // // // // // // {
// // // // // // // // //     private decimal balance; 
// // // // // // // // //     private string name; 

// // // // // // // // //     public BankAccount(string name, decimal balance) 
// // // // // // // // //     {
// // // // // // // // //         // Uso de 'this' para referenciar campos da instância [32]
// // // // // // // // //         if (string.IsNullOrWhiteSpace(name)) // Validação [33]
// // // // // // // // //         {
// // // // // // // // //             // Lançamento de Exceção [33, 34]
// // // // // // // // //             throw new ArgumentException("Nome é inválido", nameof(name));
// // // // // // // // //         }

// // // // // // // // //         this.name = name; 
// // // // // // // // //         this.balance = balance; 
// // // // // // // // //     }
// // // // // // // // // }
// // // // // // // // public void Deposit(decimal amount)
// // // // // // // // {
// // // // // // // //     // Operador de soma composta com atribuição [39]
// // // // // // // //     balance += amount; 

// // // // // // // //     // Validação para evitar depósitos <= 0 [38]
// // // // // // // //     if (amount <= 0) 
// // // // // // // //     {
// // // // // // // //         return; // Finaliza o método, impedindo o depósito.
// // // // // // // //     }
// // // // // // // // }
// // // // // // // nterfaces definem um contrato (membros públicos sem corpo):
// // // // // // // public interface ILogger 
// // // // // // // {
// // // // // // //     void Log(string message); // Implícito public e sem corpo
// // // // // // // }
// // // // // // // A implementação de uma interface é feita com dois pontos ::
// // // // // // // public class ConsoleLogger : ILogger 
// // // // // // // {
// // // // // // //     // Implementação do método do contrato
// // // // // // //     public void Log(string message) 
// // // // // // //     {
// // // // // // //         Console.WriteLine($"[Logger] {message}"); 
// // // // // // //     }
// // // // // // // }

// // // // // // // Lista que só pode armazenar objetos BankAccount
// // // // // // List<BankAccount> accounts = new List<BankAccount>(); 

// // // // // // // Adicionando um item
// // // // // // accounts.Add(account1); 

// // // // // // Lambda para soma (corpo de expressão simples)
// // // // // Func<int, int, int> calculate = (x, y) => x + y; 

// // // // // // Lambda mais complexa (corpo de bloco)
// // // // // Func<string, bool> check = name => { return name == "Fred"; };

// // // // var query = from number in numbers
// // // //             where number < 10
// // // //             select number; 
// // // var query2 = numbers.Where(number => number < 10);
// // // // Filtra (Where), ordena (OrderBy), ou seleciona (Select)

// // // O método Main deve retornar Task ou Task<T>
// // public static async Task Main() 
// // {
// //     Console.WriteLine("Executando");

// //     // Task.Run inicia a operação em outra thread
// //     Task<int> task = Task.Run(() => 
// //     {
// //         Thread.Sleep(5000); // Simula trabalho pesado
// //         return 42; 
// //     }); 

// //     // 'await' suspende Main até que a task termine, retornando o resultado
// //     int result = await task; 

// //     Console.WriteLine($"Pronto {result}"); 
// // }
