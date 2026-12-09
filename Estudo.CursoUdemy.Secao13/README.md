# Seção 13 — Genéricos, igualdade, conjuntos e dicionários

O `Program.cs` inicia o exercício de apuração de votos. Para testar, informe o caminho completo do [arquivo de exemplo](ExercicioProposto/in.txt).

## Introdução a genéricos

Genéricos permitem escrever uma classe ou método com um parâmetro de tipo. Em `PrintServiceGeneric<T>`, `T` representa o tipo escolhido por quem usa a classe. Isso evita duplicar o mesmo serviço para inteiros, strings e outros tipos, e preserva a verificação de tipos em compilação.

`PrintService` guarda apenas `int`. A versão genérica troca `int[]` por `T[]`. `PrintServiceGeneric<int>` aceita inteiros e `PrintServiceGeneric<string>` aceita strings. `addValue` guarda itens até completar 10 posições, `first` exibe o primeiro e exige um vetor ocupado, e `dataType` mostra o tipo do vetor criado.

O programa pede uma quantidade para inteiros e outra para strings. O segundo laço ainda usa a primeira quantidade como limite. Essa diferença afeta a quantidade de dados lidos, enquanto o tipo de dado é definido pelo argumento genérico.

[Código](ExemploAula/IntroGenerics/IntroGenericsParte1.cs)

## Restrições genéricas

Uma restrição genérica define quais tipos podem ser usados no lugar de `T`. Em `Max<T>(List<T> list) where T : IComparable`, cada elemento precisa disponibilizar `CompareTo`. Sem essa informação, o método genérico não teria como comparar dois valores de `T` com essa operação.

O algoritmo assume o primeiro item como máximo, percorre os demais e troca o máximo quando `CompareTo(max) > 0`. Para `[4, 9, 2]`, o valor inicial é 4, passa a 9 e permanece 9. A lista vazia gera uma exceção, pois o cálculo precisa de um item inicial. Ao passar `List<int>`, o compilador infere `T` como `int`.

[Código](ExemploAula/RestricoesGenerics/CalculationService.cs)

## `Equals` e `GetHashCode`

`Equals` decide se dois valores representam a mesma coisa segundo uma regra. `GetHashCode` devolve um número que ajuda coleções como `HashSet<T>` e `Dictionary<TKey, TValue>` a localizar candidatos antes de verificar a igualdade.

Em `Client`, o e-mail define a igualdade. Dois clientes com o mesmo e-mail são iguais mesmo com nomes diferentes. O hash usa o mesmo campo, pois objetos iguais precisam produzir o mesmo hash. Valores diferentes podem ter o mesmo hash. Nesse caso, `Equals` resolve a comparação. A demonstração também compara textos com caixa diferente, como `"Maria"` e `"maria"`.

[Código](ExemploAula/HashCodeEquals/Client.cs)

## `HashSet` e `SortedSet`

Um conjunto guarda elementos únicos e permite testar pertencimento. `HashSet<T>` usa a igualdade e o hash para localizar elementos. `SortedSet<T>` mantém os elementos ordenados de acordo com um comparador. No primeiro exemplo, inserir `Notebook` duas vezes mantém uma única ocorrência.

Com `a = { 1, 2 }` e `b = { 2, 3 }`, a união contém `{ 1, 2, 3 }`, a interseção contém `{ 2 }` e a diferença de `a` para `b` contém `{ 1 }`. `UnionWith`, `IntersectWith` e `ExceptWith` alteram o conjunto que recebe a chamada. Por isso, a aula copia o conjunto inicial antes de calcular cada resultado. O trecho com listas também mostra `Intersect` e usa `All` para verificar se todos os itens de uma lista aparecem na outra.

[Código](ExemploAula/HashSetSortedSet/HashSetSortedSet.cs)

## `Dictionary` e `SortedDictionary`

Um dicionário associa uma chave única a um valor. Ele é útil para consultar um dado pelo seu identificador, como buscar um e-mail pela chave `"email"`. Ao percorrer o dicionário você recebe pares com `Key` e `Value`.

No código, `Add` insere uma chave nova e lança uma exceção se ela já estiver cadastrada. A atribuição `cookies["phone"] = valor` cria ou atualiza essa chave. `Remove("phone")` a exclui e `ContainsKey("phone")` permite verificar sua existência antes de tentar ler pelo indexador.

`Dictionary<TKey, TValue>` é o tipo instanciado no exemplo. `SortedDictionary<TKey, TValue>` também guarda pares de chave e valor e percorre as chaves na ordem definida pelo comparador. Ele é adequado quando a aplicação precisa dessa ordenação ao percorrer os dados.

[Código](ExemploAula/DictionaryESortedDictionary/DictionaryESortedDictionary.cs)

## Exercícios propostos

Os exercícios usam coleções para resolver dois problemas de contagem.

- **Alunos em três cursos.** Um mesmo ID pode aparecer em mais de uma lista. `Union` combina duas sequências e elimina valores repetidos. Com `[1, 2]`, `[2, 3]` e `[3]`, as duas uniões reúnem os IDs 1, 2 e 3, e `Count()` retorna 3.
- **Apuração de votos.** Cada linha fornece um candidato e um total parcial. O dicionário usa o nome como chave. A primeira ocorrência cria a entrada, e as seguintes somam votos ao valor existente. As linhas `Ana,5` e `Ana,8` resultam em uma única entrada para Ana com 13 votos.

[Código](ExercicioProposto/ExercicioPropostoConjuntos.cs) · [Código](ExercicioProposto/ExercicioPropostaDictionary.cs)

## Extensões usadas na seção 14

As extensões deste projeto são métodos estáticos que podem ser chamados como se pertencessem ao tipo do primeiro argumento. Elas ficam no namespace `Estudo.CursoUdemy.Secao13.Extantisons`, importado pelo projeto da seção 14.

`ElapsedTime(this DateTime obj)` subtrai a data recebida do horário atual e usa as unidades totais de `TimeSpan` para exibir horas ou dias. `Cut(this string obj, int count)` preserva o texto quando ele cabe no limite. Para textos mais longos, usa `Substring(0, count)` e acrescenta reticências.

[Exemplo na seção 14](../Estudo.CursoUdemy.Secao14/README.md)
