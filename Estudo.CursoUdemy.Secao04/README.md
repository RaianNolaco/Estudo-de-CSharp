# Seção 04 — Classes, objetos e métodos

Esta seção usa triângulos, produtos e outros objetos para apresentar os primeiros conceitos de orientação a objetos. Ao executar o projeto, o `Program.cs` inicia o conversor de moeda.

## Aula 38 — Triângulos com variáveis

Uma variável guarda um valor. Nesta versão, cada lado precisa da sua própria variável, como `xA` e `yA`. `double.Parse` converte o texto digitado em número, usando a cultura invariável, que interpreta o ponto como separador decimal.

Para obter a área só com os três lados, o programa usa a fórmula de Heron. Primeiro calcula o semiperímetro `p = (a + b + c) / 2`, depois aplica `Math.Sqrt(p * (p - a) * (p - b) * (p - c))`. Um triângulo de lados 3, 4 e 5 tem área 6. O cálculo aparece duas vezes no código, uma para cada triângulo. Essa repetição prepara a mudança da aula de métodos.

[Código](AulasExemplos/ExemploTriangulo/TrianguloErrado.cs)

## Aula 39 — Classes e atributos

Uma classe define os dados e as operações de um tipo. Um objeto é uma instância criada a partir dessa definição. Na classe `Triangulo`, os campos `A`, `B` e `C` guardam os lados de um triângulo.

As duas chamadas `new Triangulo()` criam objetos independentes. Atribuir `x.A = 3` altera o lado do objeto apontado por `x`, enquanto `y.A` continua com seu próprio valor. O programa ainda calcula as duas áreas fora da classe. Aqui a vantagem é manter os três dados relacionados no mesmo objeto.

[Código](AulasExemplos/ExemploTriangulo/TrianguloAulaClasses.cs)

## Aula 41 — Métodos de instância

Um método de instância descreve uma operação que pertence a um objeto. Ele pode ler os campos dessa instância e devolver um resultado. `Area()` usa os lados do triângulo que recebeu a chamada, por isso sua assinatura dispensa parâmetros.

`x.Area()` usa os lados de `x` e `y.Area()` usa os lados de `y`. As duas chamadas compartilham uma única implementação da fórmula de Heron. Se a regra de cálculo precisar mudar, a alteração fica em `Triangulo.Area()`.

[Código](AulasExemplos/ExemploTriangulo/TrianguloAulaMetodos.cs)

## Aula 42 — Produto e valor em estoque

Modelar um produto significa representar nome, preço unitário e quantidade em um objeto. Os campos guardam o estado, e os métodos podem derivar informações desse estado.

`pedirDadosproduto(p)` recebe a referência ao produto e preenche seus campos com as entradas do console. `ValorTotalEmEstoque()` multiplica `Preco` por `Quantidade`. Com preço unitário de 25 e 8 unidades, o total é 200. O valor é calculado a cada chamada e acompanha a quantidade atual.

[Código](AulasExemplos/ExemploProduto/ProdutoAula.cs)

## Aula 43 — Representação com `ToString()`

`ToString()` é o método que fornece uma representação textual do objeto. Um `override` permite que a classe defina o conteúdo retornado. Essa representação pode ser usada em mensagens e em saídas de diagnóstico.

`Produto.ToString()` concatena nome, preço, quantidade e total. A aula chama `p.ToString()` de forma explícita. Nas outras aulas, concatenar `"Dados do produto: " + p` também usa essa representação. O formato `F2` exibe os valores com duas casas decimais. `CultureInfo.InvariantCulture` fornece um formato independente da configuração regional da máquina.

[Código](AulasExemplos/ExemploProduto/ProdutoAula.cs)

## Aula 44 — Métodos para alterar o estoque

O estado de um objeto é o conjunto dos valores que ele guarda no momento. Métodos de instância podem alterar esse estado. No estoque, `AdicionarProduto` soma a quantidade informada e `RemoverProduto` subtrai essa quantidade do campo do mesmo produto.

Um estoque de 10 unidades passa a 13 após uma entrada de 3 e a 9 após uma saída de 4. Cada impressão chama `ToString()`, que recalcula o total usando a quantidade atual. O exemplo faz a aritmética diretamente, então uma saída acima do estoque pode deixar a quantidade negativa.

[Código](AulasExemplos/ExemploProduto/ProdutoAula.cs)

## Aula 46 — Métodos estáticos na classe do exemplo

Um método `static` pertence à classe e pode ser chamado sem criar uma instância. É adequado para operações que usam os argumentos recebidos e dados compartilhados, sem depender dos campos de um objeto específico.

Na aula, `Circunferecia(raio)` calcula `2 × PI × raio` e `Volume(raio)` calcula `(4/3) × PI × raio³`. Os dois métodos ficam na própria classe do exemplo. `4.0 / 3.0` mantém a parte fracionária do resultado, pois os operandos são números de ponto flutuante.

[Código](AulasExemplos/ExemplosClassesEstaticas/ClassesEstaticas.cs)

## Aula 47 — Classe estática `Calculadora`

Uma classe `static` reúne membros usados diretamente pelo nome do tipo. Ela serve, por exemplo, para agrupar cálculos que recebem todos os dados necessários pela chamada.

Na aula, a classe `Calculadora` reúne `Circunferecia`, `Volume` e o valor compartilhado de `PI`. O código que lê e exibe os dados passa a chamar `Calculadora.Volume(raio)`. Com isso, outra aula pode reaproveitar a fórmula sem depender da leitura feita neste exemplo.

[Código](AulasExemplos/ExemplosClassesEstaticas/ClassesEstaticas.cs)

## Exercícios propostos

Os exercícios aplicam os conceitos de classe, estado e comportamento em situações menores.

- **Pessoa e funcionário.** Os objetos agrupam nome e idade ou nome e salário. O programa consulta esses campos para comparar idades ou calcular a média aritmética de dois salários.
- **Retângulo.** Os métodos da classe calculam área por largura vezes altura, perímetro pela soma dos quatro lados e diagonal pelo teorema de Pitágoras. Com lados 3 e 4, os resultados são 12, 14 e 5.
- **Funcionário Dois.** `SalarioLiquido()` subtrai o imposto do salário bruto. `AumentarSalario(10)` acrescenta 10% ao salário bruto. O líquido seguinte é calculado com esse novo valor.
- **Aluno.** `NotaFinal()` soma as três notas. A implementação de `ValidarNota()` aprova quando a soma é maior que 60. Com exatamente 60, o código atual entra no ramo de reprovação e exibe zero pontos faltantes.
- **Conversor de moeda.** O método estático converte dólares pela cotação e acrescenta 6% de IOF. Por exemplo, 10 dólares a 5 reais por dólar resultam em 50 reais antes da taxa e 53 reais com a taxa.

[Código dos exercícios](ExerciciosPropostos/ExecultorExercicios.cs)
