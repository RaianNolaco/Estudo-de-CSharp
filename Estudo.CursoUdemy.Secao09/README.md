# Seção 09 — Herança e polimorfismo

O `Program.cs` executa a demonstração de sobrescrita de saque. Os exemplos deste projeto usam namespaces com `Secao10`.

## Herança

Herança permite definir uma classe especializada a partir de uma classe base. `BusinessAccount : Account` significa que uma conta empresarial também pode ser usada como uma conta e aproveita operações como `Deposit`.

O construtor da classe derivada usa `base(...)` para inicializar número, titular e saldo pela implementação de `Account`. `BusinessAccount` acrescenta `LoanLimit` e o método `loan`. A propriedade `Balance` pode ser lida publicamente, e `protected set` dá à classe base e às classes derivadas acesso para alterar o saldo. O exemplo faz um depósito herdado e testa empréstimos dentro e acima do limite.

[Código](ExemploAula/ExemploHeranca/HerancaExec.cs)

## Upcasting e downcasting

Upcasting muda o tipo da referência para uma classe base. Um objeto `BusinessAccount` pode ser atribuído a uma variável `Account` implicitamente. O objeto preserva seu tipo real, mas o compilador permite acessar pela variável somente os membros conhecidos em `Account`.

Downcasting usa uma referência mais específica para voltar a acessar os membros da classe derivada. No exemplo, `(BusinessAccount)acc2` funciona porque `acc2` aponta para uma conta empresarial. Tentar esse mesmo cast em uma conta poupança falharia com `InvalidCastException`. `is` verifica a compatibilidade, e `as` retorna uma referência convertida ou `null`. A aula usa esses testes para decidir se chama o empréstimo ou a atualização de juros.

[Código](ExemploAula/ExemploUpDonwCast/UpDonwCastExec.cs)

## Sobrescrita e polimorfismo

Polimorfismo permite chamar uma operação da classe base e executar a versão associada ao tipo real do objeto. `virtual` permite que o método seja sobrescrito. `override` declara a versão usada na classe derivada.

`Account.Withdraw(10)` desconta 10 mais a tarifa de 5. A poupança usa `base.Withdraw(amount)` para aplicar essa regra e desconta mais 2. A aula começa com saldo 500, então uma conta comum termina com 485 e uma poupança com 483. A poupança produz o mesmo resultado quando a variável que aponta para ela é declarada como `Account`.

[Código](ExemploAula/ExemploSobreposicaoEtc/SobreposicaoEtc.cs)
