# Seção 12 — Interfaces e ordenação

## `IComparable`

Uma interface define as operações que um tipo se compromete a fornecer. `IComparable` exige `CompareTo(object)`, que informa a ordem do objeto atual em relação a outro. Um retorno negativo coloca o atual antes do outro, zero indica empate no critério e um retorno positivo coloca o atual depois.

`Funcionario.CompareTo` delega a comparação a `Salario.CompareTo(outro.Salario)`. Assim, `list.Sort()` reordena a própria lista do menor para o maior salário usando a regra da classe. O valor de `Nome` serve para identificação e exibição. Dois funcionários com o mesmo salário empatam no critério.

O exemplo usa `File.OpenText` e `StreamReader` para ler `C:\temp\in.txt` até `EndOfStream`. Cada linha vira um `Funcionario`. O construtor separa nome e salário com `Split(',')`, e a cultura invariável permite usar ponto decimal. Para testar, coloque `Ana,1500.50` e `Carlos,1300.00` em linhas separadas. Carlos aparece primeiro. O bloco `using` descarta o leitor ao terminar, inclusive se ocorrer uma falha.

[Leitura e ordenação](ExemploAula/InterfaceIComparable.cs) · [Comparação](ExemploAula/Entities/Funcionario.cs)
