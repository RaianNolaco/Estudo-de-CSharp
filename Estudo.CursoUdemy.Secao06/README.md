# Seção 06 — Tipos de valor, vetores, listas e matrizes

O `Program.cs` inicia o exercício de vizinhos em uma matriz. Os demais exemplos ficam nas pastas de aulas e exercícios.

## Struct

Uma `struct` define um tipo por valor. É útil para representar dados pequenos que formam uma unidade, como as duas coordenadas de um ponto. Ao atribuir uma variável desse tipo a outra, seus campos são copiados.

`Point` tem os campos `X` e `Y` e sobrescreve `ToString()` para exibi-los. A aula atribui `10` e `30` aos campos antes de imprimir o primeiro ponto. Depois, `p = new Point()` substitui o valor anterior por um ponto com os dois campos zerados.

[Código](ExemplosAula/ExemploStruct/ExecStruct.cs)

## Tipos anuláveis

Tipos como `double` e `int` guardam valores numéricos. A sintaxe `double?`, equivalente a `Nullable<double>`, permite representar também a ausência de valor. Em um cadastro, por exemplo, `null` pode indicar que uma altura ainda não foi informada, enquanto `0` continua sendo um número registrado.

- `HasValue` indica se há um valor. Ler `Value` quando o conteúdo é `null` lança uma exceção.
- `GetValueOrDefault()` devolve o número informado ou o valor padrão do tipo. Para `double`, o padrão é zero.
- `x ?? 5` usa `x` quando ele tem valor e usa `5` quando ele é nulo. A aula mostra também `??` com uma string ausente e uma mensagem alternativa.

[Código](ExemplosAula/ExemploNullable_/ExecNullble_.cs)

## Vetores de valores e objetos

Um vetor é uma sequência com tamanho fixo e elementos de um mesmo tipo. Cada posição é acessada por um índice de `0` até `Length - 1`. Ele é útil quando a quantidade de dados é conhecida antes da leitura.

No exemplo de alturas, `new double[qnt]` reserva posições para números. O laço preenche cada posição, e a média divide a soma pelo número de alturas. No exemplo de produtos, `new Produto[qnt]` reserva posições para referências. Elas começam com `null`, e cada `new Produto { Nome = nome, Preco = preco }` cria o objeto que será guardado naquele índice. Os dois cálculos pressupõem que a quantidade de dados seja maior que zero.

[Alturas](ExemplosAula/ExemploVetor/ExecVetor.cs) · [Produtos](ExemplosAula/ExemploVetor/ExecVetorParte2.cs)

## Parâmetro `params`

`params` permite passar uma quantidade variável de argumentos de um mesmo tipo. No método, os valores são recebidos como um vetor, então o mesmo laço serve para dois, três ou mais argumentos. Quando usado, o parâmetro `params` deve ficar no final da assinatura.

A aula compara três soluções. A primeira repete o cálculo em sobrecargas para quantidades fixas. A segunda recebe um vetor que o chamador escreve como `new double[] { 3, 2, 5 }`. A terceira declara `Soma(params int[] numbers)` e aceita a chamada `Soma(3, 2, 5)` ou um vetor de inteiros. As três chamadas do exemplo produzem 10.

[Código](ExemplosAula/ExemploParams/ExecParams.cs)

## Parâmetros por valor, `ref` e `out`

A forma de passagem de parâmetros define se o método recebe uma cópia ou acesso à variável do chamador.

- **Por valor.** `Triple(int x)` recebe uma cópia do inteiro. Triplicar `x` dentro do método deixa o `n1` original igual a 10.
- **Com `ref`.** `Triple(ref n2)` dá ao método acesso à variável já inicializada. Multiplicar seu conteúdo por três faz `n2` passar de 10 para 30 no chamador.
- **Com `out`.** `Triple(n3, out calc)` usa um parâmetro separado para devolver o resultado. `calc` pode começar sem valor, e o método deve atribuir a variável antes de retornar. Essa forma aparece também em operações como `int.TryParse`, cujo retorno principal indica sucesso.

[Código](ExemplosAula/ExemploRefOut_/ExecOutRef.cs)

## Boxing e unboxing

Boxing ocorre quando um valor, como um `int`, é tratado como `object`. O valor é copiado para um objeto que pode ser guardado em uma referência. Isso permite usar tipos de valor em APIs que recebem `object`.

Na aula, `object obj = x` faz boxing de `10`. Depois, `int y = (int)obj` faz unboxing e recupera um `int`. O desempacotamento precisa usar o tipo de valor original. Um inteiro guardado dessa forma deve ser desempacotado como `int` antes de uma eventual conversão para `double`.

[Código](ExemplosAula/ExemploBoxingUnboxing/ExecBoxingUnboxing.cs)

## `foreach` e cadastro de agentes

`foreach` visita os elementos de uma coleção, um por vez. Ele é útil quando você precisa dos valores e o índice pode ficar a cargo da própria coleção. Na aula, `foreach (string i in vect)` imprime Viper, Chamber e Raze em ordem.

O exemplo de agentes aplica a ideia à pesquisa em `AgentesValorant[]`. Cada iteração compara o campo escolhido, como sexo, classe, nacionalidade ou nome. Criar o vetor reserva lugares para referências, então o cadastro precisa criar o objeto antes de preencher seus campos e a pesquisa precisa tratar lugares vazios. Essas etapas ainda faltam no código do exemplo extra.

[Percurso](ExemplosAula/ExemploForeach/ExecForeach.cs) · [Cadastro](ExemplosAula/ExemploForeach/ExemploDaMinhaCabeca/ValorantCRUD.cs)

## Listas

`List<T>` guarda uma sequência de elementos de tipo `T` e ajusta a capacidade conforme a necessidade. Ela é útil quando a quantidade de itens pode mudar. O índice inicia em zero, e `Count` informa quantos elementos estão na lista no momento.

- `Add` coloca um item no fim. `Insert` insere em uma posição e desloca os itens seguintes.
- `Find` e `FindLast` devolvem o primeiro ou último item que passa no teste. As variantes com `Index` devolvem uma posição ou `-1`. `FindAll` cria uma lista com todos os itens aceitos, como os nomes com seis caracteres.
- `Remove` procura um valor, `RemoveAll` usa uma condição, `RemoveAt` recebe o índice de um item e `RemoveRange` recebe um índice inicial e uma quantidade.

[Criação](ExemplosAula/ExemploList/ExecList.cs) · [Operações](ExemplosAula/ExemploList/ListFuncoes.cs)

## Matrizes e diagonal principal

Uma matriz retangular `T[,]` guarda elementos em linhas e colunas. `mat[linha, coluna]` acessa uma célula. Uma matriz de 2 linhas por 3 colunas tem `Rank = 2`, `Length = 6`, `GetLength(0) = 2` e `GetLength(1) = 3`.

A aula usa dois laços, um para cada dimensão. No exercício da matriz quadrada, a condição `i == i2` identifica a diagonal principal. Por exemplo, as posições `[0, 0]` e `[1, 1]` pertencem à diagonal. A contagem de números negativos verifica todas as células durante a leitura.

[Dimensões](ExemplosAula/ExemploMatrizes/ExecMatriz.cs) · [Diagonal](ExemplosAula/ExemploMatrizes/ExercicioMatriz.cs)

## Exercícios propostos

Os exercícios mostram como escolher a estrutura de dados e percorrê-la.

- **Hotel.** O vetor de 10 posições permite usar o número do quarto como índice. `null` indica uma posição ainda vazia. O programa lista apenas os quartos ocupados e a atribuição ao mesmo índice substitui a reserva anterior.
- **Funcionários.** A lista cresce com os cadastros. `FindIndex` detecta um ID repetido antes da inserção e `FindLastIndex` localiza a posição do funcionário escolhido para o reajuste.
- **Vizinhos na matriz.** Para cada ocorrência do número, o programa verifica as quatro direções. Por exemplo, existe vizinho acima se a linha for maior que zero. Esse teste mantém o índice usado em `mat[i - 1, j]` dentro da matriz.

[Código](ExerciciosPropostos/ExerciciosVetores/ExecHotel.cs) · [Código](ExerciciosPropostos/ExercicoListas/ExecFuncionario.cs) · [Código](ExerciciosPropostos/exercicioMatrizes/ExecMatrizExercicio.cs)
