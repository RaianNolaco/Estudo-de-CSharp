# Seção 05 — Construtores, propriedades e encapsulamento

`Produto` e `Conta` mostram como inicializar objetos e controlar a alteração de seus dados. O `Program.cs` roda o exercício bancário.

## Aula 51 — Construtor

Um construtor executa na criação do objeto. Ele tem o nome da classe e recebe os dados de que a instância precisa para começar a funcionar. É um lugar para definir o estado inicial, como o nome, o preço e a quantidade de um produto.

`new Produto(nome, preco, quantidade)` chama o construtor de três parâmetros. No código atual, esse construtor coloca o nome diretamente em `_nome` e preenche `Preco` e `Quantidade`. Depois disso, a aula usa os métodos de estoque para alterar a quantidade.

[Código](AulasExemplos/ExemploProduto/ProdutoExecAula.cs)

## Aula 52 — Sobrecarga

Sobrecarga permite declarar construtores ou métodos com o mesmo nome e assinaturas diferentes. O compilador usa a quantidade e os tipos dos argumentos para escolher a declaração correspondente.

A aula 52 conserva em comentário uma chamada a `new Produto(nome, preco)` de uma versão anterior. Em `Conta`, as duas assinaturas seguem em uso. `new Conta(numero, nome)` inicializa os dados da conta. `new Conta(numero, nome, depositoInicial)` usa `this(numero, nome)` para reaproveitar essa inicialização e depois chama `Depositar`.

[Produto](AulasExemplos/ExemploProduto/ProdutoExecAula.cs) · [Conta](ExerciciosPropostos/Classes/Conta.cs)

## Aula 53 — Inicializador de objeto

Um inicializador de objeto reúne atribuições em um bloco colocado depois de `new`. Primeiro o construtor é executado. Em seguida, as propriedades ou os campos acessíveis recebem os valores escritos entre chaves.

O exemplo comentado da aula usava `new Produto { Nome = "Geladeira", ... }`. Na classe atual, a criação exige os três argumentos do construtor, e o código de fora da classe pode atribuir `Nome`, cujo setter é público. Um exemplo válido com a classe atual seria `new Produto("TV", 900, 10) { Nome = "Smart TV" }`.

[Código](AulasExemplos/ExemploProduto/ProdutoExecAula.cs)

## Aula 55 — Encapsulamento e propriedades

Encapsulamento controla como outros trechos leem e modificam o estado de um objeto. Uma propriedade oferece pontos de acesso chamados `get` e `set`. Neles, a classe decide como ler, validar ou atribuir um valor.

- `Nome` guarda o texto em `_nome`, um campo privado. Ao escrever `p.Nome = n`, o setter recebe `n` como `value` e só aceita textos não nulos com pelo menos dois caracteres. A aula imprime o nome antes e depois para mostrar o efeito.
- `Preco` e `Quantidade` têm `get` público e `private set`. O console consegue ler essas propriedades, mas a atribuição fica dentro de `Produto`.
- `AdicionarProduto` e `RemoverProduto` são os pontos públicos para mudar a quantidade. O construtor atual escreve diretamente em `_nome`, então a validação do setter vale para alterações feitas pela propriedade.

[Código](AulasExemplos/ExemploProduto/Classe/Produto.cs)

## Exercício — Conta bancária

O exercício combina construtores sobrecarregados e propriedades com escrita controlada. O console coleta número e titular, pergunta se haverá um depósito inicial e usa o construtor correspondente.

`Depositar` aumenta o saldo diretamente. `Sacar` inclui uma tarifa de 5 no valor a debitar e verifica o saldo antes de descontar. Com saldo 100, um saque de 80 debita 85 e deixa 15. Uma tentativa de sacar 100 com saldo 100 exigiria 105, então o saldo fica igual. `ToString()` exibe os dados da conta depois de cada operação.

[Código](ExerciciosPropostos/ExercicosExec.cs)
