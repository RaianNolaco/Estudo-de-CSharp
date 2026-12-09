# Seção 07 — Sintaxe, strings, datas e durações

O `Program.cs` inicia o exemplo de `DateTimeKind` e traz outras chamadas comentadas para alternar a aula.

## Inferência com `var`

Uma variável declarada com `var` tem seu tipo inferido pelo compilador a partir do valor inicial. Isso é útil quando a expressão já deixa o tipo claro, especialmente em nomes de tipos longos. A inferência acontece na compilação e o tipo permanece o mesmo durante a execução.

Em `var y = 3.2`, o literal `3.2` é um `double`. Por isso, `y` pode receber outro `double`, como `8.5`, mas uma atribuição como `y = "texto"` falha na compilação. O inicializador fornece a informação necessária para inferir o tipo.

[Código](ExemploAula/ExemploVar/ExecVar.cs)

## `switch`

O `switch` direciona a execução de acordo com o valor de uma expressão. Funciona bem para menus e opções conhecidas, quando cada valor tem uma ação própria.

O programa converte o texto digitado para inteiro e avalia `switch (i)`. Os casos `0`, `2` e `10` têm mensagens específicas. `default` cobre qualquer outro inteiro, e `break` encerra o caso. Digitar `2` seleciona `case 2`. Digitar `7` chega ao `default`. A conversão de entrada acontece antes do `switch`, então uma entrada como `abc` falha no `int.Parse`.

[Código](ExemploAula/ExemploSwitchCase/ExecSwitchCase.cs)

## Operador ternário

O operador condicional `?:` produz um valor com base em uma condição. Em `condicao ? valorQuandoVerdadeira : valorQuandoFalsa`, o programa avalia apenas a expressão correspondente ao resultado do teste. Ele é útil quando a decisão inteira serve para preencher um valor simples.

Na aula, `(idade >= 18) ? "maior de idade" : "menor de idade"` gera o texto do resultado. A idade `18` já satisfaz a condição. A outra expressão usa `x == 1` para escolher um rótulo. Como só existe esse teste, qualquer inteiro diferente de `1` seleciona o segundo rótulo.

[Código](ExemploAula/ExemploIfTernario/ExecIfTernario.cs)

## Métodos de `string`

Uma `string` representa texto e é imutável. Métodos que transformam o conteúdo devolvem outra string. A aula guarda cada resultado em uma variável própria, então todas as operações partem do mesmo texto original.

- `ToUpper()` e `ToLower()` mudam a caixa das letras. `Trim()` corta espaços em branco das pontas e preserva os do meio.
- `IndexOf` e `LastIndexOf` procuram a primeira e a última ocorrência de um trecho. A posição começa em zero e o retorno é `-1` quando a busca falha.
- `Substring(50)` recorta do índice 50 até o fim. `Substring(50, 5)` pega cinco caracteres a partir dali. Os índices e o comprimento precisam caber no texto.
- `Replace` troca todas as ocorrências do caractere ou trecho indicado. Por exemplo, `"banana".Replace("na", "X")` produz `"baXX"`.
- `IsNullOrEmpty` aceita `null` ou texto vazio. `IsNullOrWhiteSpace` também aceita texto com apenas espaços em branco, como `"   "`.

[Código](ExemploAula/ExemploFuncoesString/ExecFuncoesString.cs)

## `DateTime` — Criação e leitura

**O que é e para que serve.** `System.DateTime` é uma estrutura da biblioteca do .NET que representa uma data com horário. Ela permite guardar, comparar, formatar e calcular datas, como o momento de um cadastro ou o vencimento de uma tarefa. Quando a aula cria `new DateTime(2002, 11, 11)`, a data é 11 de novembro de 2002 à meia-noite.

**Da aula para o código.** O exemplo cria datas de três formas.

- **Com componentes conhecidos.** `new DateTime(2002, 11, 11, 20, 45, 3, 500)` recebe ano, mês, dia, hora, minuto, segundo e milissegundo, nessa ordem. A construção já entrega um valor de data pronto para usar.
- **A partir do relógio.** `DateTime.Now` devolve a data e hora locais. `DateTime.Today` devolve a data local com hora `00:00:00`. `DateTime.UtcNow` devolve a data e hora atuais em UTC. O exemplo também exibe `Ticks`, a contagem de intervalos de 100 nanossegundos desde 1º de janeiro do ano 1 na representação de `DateTime`.
- **A partir de texto.** `DateTime.Parse` interpreta a entrada usando a cultura atual nesta aula. Isso importa em textos como `"03/04/2026"`, que podem indicar 3 de abril ou 4 de março. `ParseExact` exige o padrão que você informar. No exemplo abaixo, `dd` é o dia, `MM` é o mês, `yyyy` é o ano e `HH:mm:ss` representa a hora de 24 horas, os minutos e os segundos.

```csharp
DateTime data = DateTime.ParseExact(
    "11/11/2002 13:05:58",
    "dd/MM/yyyy HH:mm:ss",
    CultureInfo.InvariantCulture);
```

Use o construtor quando já tiver os componentes como números. Use `ParseExact` quando a origem dos dados promete um formato fixo, como um arquivo exportado com o padrão `yyyy-MM-dd`. Uma entrada inválida pode lançar `FormatException`. Para texto digitado livremente, métodos como `TryParse` e `TryParseExact` permitem testar a conversão pelo retorno booleano.

[Código](ExemploAula/ExemploDateTime/ExecDateTime.cs)

## `TimeSpan` — Criação de durações

`TimeSpan` representa uma duração. Ele serve para indicar quanto tempo uma partida durou, quanto falta para um prazo ou qual é a diferença entre dois horários. Um valor pode ser zero, positivo ou negativo.

A aula constrói a mesma duração de 1 minuto e 30 segundos com `new TimeSpan(0, 1, 30)` e `new TimeSpan(900000000L)`. A primeira chamada passa horas, minutos e segundos. A segunda passa ticks de 100 nanossegundos, totalizando 90 segundos. Os outros construtores acrescentam dias e, em uma das sobrecargas, milissegundos.

[Código](ExemploAula/TimeSpan_I/TimeSpan_I.cs)

## `DateTime` — Propriedades, formatos e operações

As propriedades de `DateTime` leem partes de um valor. `Day`, `Month` e `DayOfWeek` dão informações do calendário. `TimeOfDay` retorna um `TimeSpan` desde a meia-noite. O programa imprime essas partes para a mesma data de exemplo.

- **Exibir.** `ToShortDateString()` e `ToLongDateString()` produzem texto conforme a cultura atual. Um formato explícito como `ToString("yyyy/MM/dd HH:mm:ss")` controla os componentes exibidos. O exemplo tem `mm` também na posição do mês e, por isso, imprime os minutos ali. Para o mês, o padrão é `MM`.
- **Calcular.** `AddHours`, `AddMinutes` e `AddDays` retornam um novo `DateTime`. A data original continua igual porque a estrutura é imutável. Para guardar o cálculo, atribua o retorno a uma variável.
- **Medir a diferença.** `d1.Subtract(d0)` resulta em `TimeSpan`, pois o resultado mede o intervalo entre as duas datas. Por exemplo, subtrair 12h de 14h no mesmo dia produz uma duração de duas horas.

[Código](ExemploAula/ExemploDateTime_II/ExecDateTime_II.cs)

## `TimeSpan` — Componentes e operações

Uma duração pode ser lida em partes ou convertida inteira em uma unidade. Para `new TimeSpan(2, 3, 5, 7, 11)`, `Days` é `2` e `Hours` é `3`. `TotalHours` inclui também as 48 horas dos dois dias e a fração dos minutos, segundos e milissegundos.

A aula exibe os limites `MinValue` e `MaxValue` e usa `Zero` como exemplo de intervalo nulo. `Add` e `Subtract` combinam durações. `Multiply` e `Divide` redimensionam uma duração por um fator. Dois intervalos de 10 minutos somam 20 minutos. Dividir um intervalo de 10 minutos por 2 produz 5 minutos. Cada operação devolve um novo valor.

[Código](ExemploAula/ExemploTimeSpan_II/ExecTimeSpan_II.cs)

## `DateTimeKind`, UTC e ISO 8601

`DateTime.Kind` indica como interpretar o horário junto da data. `Local` usa o fuso local da máquina, `Utc` indica UTC e `Unspecified` indica que a origem do horário ficou sem marcação. Escolher o `Kind` no construtor rotula os componentes fornecidos. A conversão de hora acontece com `ToLocalTime()` ou `ToUniversalTime()`.

A aula cria três valores com a mesma data e hora e marca cada um de um jeito. Em seguida, imprime as conversões. Para um valor `Unspecified`, `ToUniversalTime()` assume que a origem é local, enquanto `ToLocalTime()` assume UTC. Isso explica por que preservar a informação de origem evita interpretar o mesmo horário de duas maneiras.

Em um texto ISO 8601 como `2000-08-15T13:05:58Z`, `T` separa a data da hora e `Z` indica UTC. Com a chamada `Parse` usada na aula, a presença de `Z` leva à conversão para a hora local. Ao gerar texto com um `Z` literal, converta o valor a UTC antes de formatar. O exemplo final já usa `d2` em UTC, então as duas impressões de `d2` têm o mesmo horário.

[Código](ExemploAula/ExemploDateTimeKind/ExecDateTimeKind.cs)
