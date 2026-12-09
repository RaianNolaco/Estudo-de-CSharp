# Seção 11 — Leitura de arquivos

## `FileStream` e `StreamReader`

Um fluxo é uma forma de ler ou escrever dados em sequência. `FileStream` conecta o programa ao arquivo e expõe seus bytes. `StreamReader` lê esses bytes como caracteres, o que permite trabalhar com linhas de texto.

O programa abre `C:\temp\file1.txt` com `FileMode.Open`, que exige um arquivo já existente. Em seguida, passa o fluxo para `StreamReader` e chama `ReadLine()` uma vez. Se o arquivo tiver duas linhas, apenas a primeira aparece. Quando o fim do arquivo foi alcançado sem ler outra linha, o retorno é `null`.

O bloco `catch (IOException e)` exibe a mensagem de falhas de entrada e saída, como a ausência do arquivo. O `finally` roda ao sair do `try` e fecha os recursos que chegaram a ser abertos. Para testar, use um arquivo com duas linhas em `C:\temp\file1.txt`. A seção 12 mostra como usar `using` para cuidar do fechamento automaticamente.

[Código](ExemploAula/FileStreamStreamReader.cs)
