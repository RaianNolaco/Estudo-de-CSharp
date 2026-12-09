# Seção 14 — Métodos de extensão

## Extensões de `DateTime` e `string`

Um método de extensão oferece uma operação sobre um tipo existente, como `DateTime` ou `string`. A implementação fica em uma classe estática e o primeiro parâmetro tem `this`. Na chamada `texto.Cut(10)`, o compilador passa `texto` como primeiro argumento e `10` como segundo. A extensão fica disponível quando o namespace correspondente está em escopo.

- **`ElapsedTime(this DateTime obj)`.** Calcula `DateTime.Now.Subtract(obj)` para obter um `TimeSpan`. Se o tempo decorrido tiver menos de 24 horas, formata `TotalHours`. Caso contrário, formata `TotalDays`. O exemplo usa uma data fixa, então a saída muda conforme o dia da execução.
- **`Cut(this string obj, int count)`.** Compara `obj.Length` com o limite. Textos longos são recortados com `Substring(0, count)` e recebem `...`. Por exemplo, `"Computador".Cut(4)` resulta em `"Comp..."`, e `"TV".Cut(4)` resulta em `"TV"`.

O código da seção 14 mostra as chamadas. As duas implementações ficam na seção 13, que é referenciada pelo projeto.

[Exemplo](ExemploAula/ExtensionMethods.cs) · [Data](../Estudo.CursoUdemy.Secao13/Extantisons/DateTimeExtensions.cs) · [Texto](../Estudo.CursoUdemy.Secao13/Extantisons/StringExtensions.cs)
