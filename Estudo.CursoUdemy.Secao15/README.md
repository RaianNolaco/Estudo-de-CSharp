# Seção 15 — Delegates, lambdas e LINQ

O `Program.cs` executa o exercício de leitura de produtos de um arquivo CSV. As chamadas das aulas ficam comentadas no mesmo arquivo.

## `Comparison<T>` e lambdas

`Comparison<T>` é um tipo de delegate que recebe dois valores de `T` e devolve um inteiro. Resultado negativo coloca o primeiro antes do segundo, zero indica empate no critério e resultado positivo coloca o primeiro depois. Ele é útil quando a mesma lista precisa de critérios diferentes de ordenação.

A aula usa `List<Product>.Sort` para reordenar a lista. `CompareProductPrice` delega a decisão a `Price.CompareTo`, gerando ordem crescente por preço. `CompareProductName` transforma os nomes em maiúsculas antes da comparação. Essa mesma regra também aparece como expressão lambda, `(p1, p2) => p1.Name.ToUpper().CompareTo(p2.Name.ToUpper())`. A lambda define a operação diretamente no ponto de uso ou pode ser guardada em uma variável.

[Código](ExemploAula/ComparisonAula/ComparisonAula.cs)

## Delegates

Um delegate é um tipo que representa uma referência a um método. Sua declaração estabelece quais parâmetros e qual retorno um método precisa ter. Isso permite guardar uma operação em uma variável, passá-la para outro método e decidir depois quando executá-la.

```csharp
delegate double BinaryNumericOperation(double n1, double n2);

BinaryNumericOperation op = CalculationService.Max;
double result = op(10, 12);
```

A assinatura pede dois argumentos `double` e um retorno `double`. Na aula, `Max` é um método estático e o resultado da chamada é 12. `calc.Min` demonstra que o delegate também pode guardar um método de uma instância. A associação guarda o método para uso posterior. A execução ocorre em `op(a, b)` ou `op.Invoke(a, b)`.

[Código](ExemploAula/DelegateAula/DelegateAula.cs)

## Delegate multicast

Um delegate multicast guarda uma sequência de métodos compatíveis. Ao invocá-lo, os métodos registrados são executados na ordem em que foram associados, todos com os mesmos argumentos. Isso é útil quando uma chamada precisa acionar várias operações.

A aula usa um delegate com retorno `void`. A variável começa apontando para `ShowMax` e recebe `ShowMin` e `ShowSum` com `+=`. Na primeira chamada com 10 e 12, os métodos imprimem 12, 10 e 22. Depois, `-=` retira `ShowSum` e a chamada seguinte imprime apenas 12 e 10.

[Código](ExemploAula/MultCastDelegateAula/MultCastDelegateAula.cs)

## `Predicate<T>`

`Predicate<T>` representa um teste que recebe um item e retorna `true` ou `false`. Ele serve para passar uma regra a operações de busca ou remoção.

`validaPreco` retorna `true` para preços a partir de 100. Como `RemoveAll` remove os itens que passam no teste, ele deixa na própria lista apenas os produtos abaixo de 100. Já `Where(ProdutosComQuantidadeBaixa)` seleciona produtos com até dez unidades em uma sequência de resultados. `Where` aplica um filtro sem remover itens da lista e recebe um `Func<Produto, bool>` no LINQ. O mesmo formato de método, com um argumento e retorno booleano, se encaixa nas duas operações.

[Código](ExemploAula/PredicateAula/PredicateAula.cs)

## `Action<T>`

`Action<T>` representa uma operação que recebe um argumento e tem retorno `void`. É útil quando o efeito da chamada é alterar um objeto, imprimir uma mensagem ou registrar um resultado. `List<T>.ForEach` executa a ação para cada item.

A aula usa `AtualizarPreco` para aumentar o preço de um produto em 10%. Mostra a passagem do método direto para `ForEach`, por uma variável `Action<ProdutoAction>` e por uma lambda. Todas as formas agem sobre os mesmos produtos. Um preço de 100 vai para 110 na primeira passagem e para 121 na segunda, porque o novo reajuste usa o preço já atualizado.

[Código](ExemploAula/ActionAula/ActionAula.cs)

## `Func<T, TResult>`

`Func<T, TResult>` representa uma função que recebe um argumento de tipo `T` e devolve um resultado de tipo `TResult`. Em `Func<ProdutoFunc, string>`, a entrada é um produto e a saída é um texto. `Select` usa essa função para produzir um resultado por elemento.

`Select(UpperNome)` chama um método nomeado para converter cada nome em maiúsculas. `Select(p => p.Nome.ToUpper())` faz a mesma projeção com uma lambda passada diretamente. O retorno é uma sequência de nomes e os objetos continuam com seus nomes originais. No trecho intermediário, a aula declara uma lambda em uma variável, mas ainda passa a variável do método nomeado à consulta.

[Código](ExemploAula/AulaFunc/AulaFunc.cs)

## Introdução ao LINQ

LINQ é um conjunto de recursos do C# e do .NET para consultar coleções. O código pode escolher elementos, transformá-los e combinar essas operações em uma sequência. A sintaxe de consulta usa palavras como `from`, `where` e `select`. A sintaxe de métodos usa chamadas como `Where(...).Select(...)`.

`Where` decide quais elementos passam. `Select` decide como cada elemento da saída será representado. No vetor da aula, `where numero <= 3` seleciona `2` e `3`. A outra consulta filtra os ímpares `3` e `5`, depois multiplica cada um por 5 para produzir `15` e `25`. A consulta por nomes usa `StartsWith("C")` e encontra Carlos.

As consultas com `Where` e `Select` normalmente são executadas quando os resultados são percorridos. `foreach` faz esse percurso, e `ToList()` executa a consulta e guarda os resultados em outra lista.

[Código](ExemploAula/LinqAula/LinqAula.cs)

## Consultas LINQ com produtos e categorias

A aula usa uma lista de produtos relacionados a categorias para mostrar operações comuns de LINQ e o tipo de resultado que cada uma produz.

- **Filtrar e projetar.** `Where` testa os produtos por categoria, nome ou preço. `Select` pode devolver apenas o nome ou criar um objeto anônimo com nome, preço e categoria. No primeiro filtro, `r1` verifica `Category.Tier`, enquanto `s1`, que é exibida, verifica `Category.Id`. São critérios diferentes no código atual.
- **Ordenar e limitar.** `OrderBy(p => p.Price).ThenBy(p => p.Name)` ordena pelo preço e usa o nome para desempatar. Na sintaxe de consulta, a variante da aula tem dois `orderby` separados e a última ordenação prioriza o preço. Uma cláusula `orderby p.Price, p.Name` expressa o critério de preço seguido do nome. `Skip(2).Take(4)` pula dois resultados e devolve até quatro dos seguintes.
- **Pegar um elemento.** `First()` exige pelo menos um resultado. `FirstOrDefault()` aceita uma sequência vazia e retorna `null` para produtos. `SingleOrDefault()` também aceita zero resultados, mas lança exceção se houver mais de um. Por isso é adequado para uma busca que espera um ID único.
- **Medir e acumular.** `Max` e `Min` obtêm preços extremos, `Sum` soma e `Average` calcula a média. A média de uma sequência vazia de `double` lançaria uma exceção, então a aula usa `DefaultIfEmpty(0)` para fornecer zero. `Aggregate(0.0, (x, y) => x + y)` mostra a soma como um acumulador que começa em zero.
- **Agrupar.** `GroupBy(p => p.Category)` reúne os produtos que usam a mesma categoria. Cada grupo tem uma `Key` e pode ser percorrido para exibir seus produtos.

[Código](ExemploAula/DEMOLinqComLambda/DEMOLinqComLambda.cs)

## Exercício — Média e produtos abaixo da média em um CSV

A leitura transforma linhas de texto em objetos `ProdutoCSV`. Cada linha do arquivo precisa ter nome e preço separados por vírgula, sem cabeçalho, como `Mouse,50.00`. `Split(',')` separa os campos e `InvariantCulture` interpreta o ponto decimal. O exemplo usa um formato simples, então nomes com vírgula entre aspas precisam de um leitor CSV que trate esse caso.

Depois da leitura, `Select` extrai os preços e `Average` calcula a média. `DefaultIfEmpty(0.0)` define a média como zero para um arquivo vazio. Uma segunda consulta filtra preços estritamente abaixo da média, usa `OrderByDescending` para ordenar os nomes de Z a A e projeta apenas o nome.

Com `Mouse,50.00`, `Teclado,100.00` e `Mesa,300.00`, a média é 150. A saída de produtos abaixo da média lista Teclado e Mouse, nessa ordem.

[Código](Exercicios/ExercicioLerCSV/ExercicioLerCSV.cs)
