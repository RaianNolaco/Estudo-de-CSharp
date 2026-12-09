# Seção 08 — Enumeração e composição

O `Program.cs` executa o exemplo de publicações e comentários. As pastas do projeto usam namespaces com `Secao9`.

## Enumeração de status

Um `enum` define um tipo com valores nomeados. Ele serve para representar opções conhecidas, como os estágios de um pedido. `OrderStatus.PendingPayment` expressa o significado do estado no próprio código.

O programa inicializa um pedido com esse estado. `OrderStatus.PendingPayment.ToString()` devolve o nome `"PendingPayment"`. Já `Enum.Parse<OrderStatus>("Delivered")` converte um nome válido no valor do enum. Com as opções usadas na aula, a leitura distingue maiúsculas e minúsculas.

[Código](ExemploAula/Enumeracao/ExecEnumeracao.cs)

## Exercício resolvido 1 — Trabalhador e contratos

Composição modela um objeto usando outros objetos que fazem parte de seus dados ou de seu comportamento. Um trabalhador referencia um departamento e mantém uma lista dos contratos que serão usados para calcular sua renda.

Durante a entrada, o programa cria um `HourContract` por prestação registrada. Cada contrato calcula seu valor em `totalValue()` multiplicando valor por hora e quantidade de horas. `Worker.income(mes, ano)` começa pelo salário-base e soma apenas os contratos daquele mês e ano. Com salário de 1.200 e um contrato do mês de 5 horas a 50, a renda consultada é 1.450.

[Código](ExerciciosPropostos/ExercicioResolvido_01/MainExemploUm.cs)

## Exercício resolvido 2 — Publicações e comentários

Uma relação de um para muitos permite que um objeto tenha vários objetos associados. Neste exemplo, um `Post` possui sua própria `List<Comment>`. `AddComment` adiciona um comentário àquela publicação e `RemoveComment` permite retirá-lo.

Na impressão, `Post.ToString()` cria um `StringBuilder`, que acumula as linhas do título, do conteúdo e dos comentários antes de produzir o texto final. O laço percorre a lista daquela publicação. Assim, os comentários da primeira postagem e os da segunda aparecem em blocos independentes.

[Código](ExerciciosPropostos/ExercicioResolvido_02/MainExemploDois.cs)

## Exercício proposto — Pedido, cliente e itens

O exercício modela um pedido em partes. `Client` guarda os dados do comprador. `Order` tem estado, data e itens. `OrderItem` reúne um `Product`, quantidade e preço unitário.

O item copia o preço do produto ao ser criado, de modo que seu subtotal use o valor gravado naquele momento. `subTotal()` multiplica quantidade por preço e `total()` soma os subtotais de todos os itens. Dois itens de 20 e um de 30 resultariam em um total de 70.

O programa atual coleta cliente e status e cria um objeto `Product` dentro do laço. Ainda faltam o preenchimento dos produtos, a criação dos itens, a inicialização da lista `Items` e a associação dos dados ao pedido antes de calcular o total.

[Entrada](ExerciciosPropostos/ExercicioProposto/MainExercicioProposto.cs) · [Modelo do pedido](ExerciciosPropostos/ExercicioProposto/Entities/order.cs)
