# Presença no tatame

Aplicação local para organizar turmas de jiu-jitsu e registrar a presença dos alunos em cada aula.

## Requisitos

- SDK .NET 10
- Acesso ao NuGet na primeira restauração dos pacotes

Se precisar instalar o SDK, use a [página oficial do .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0). O runtime sozinho não inclui o comando de compilação.

Confira o SDK instalado:

```powershell
dotnet --list-sdks
```

## Executar

No PowerShell, abra a pasta do projeto e rode:

```powershell
dotnet restore
dotnet build
dotnet run --no-build -- --urls http://localhost:5080 --demonstracao
```

Abra <http://localhost:5080>. Para encerrar, use Ctrl+C no terminal.

O modo de demonstração usa nomes fictícios e guarda os dados em `DadosLocais/demonstracao.db`. Ao iniciar, ele cria exemplos se esse banco ainda não tiver turmas.

Para iniciar sem os dados de demonstração, retire `--demonstracao` do comando. A aplicação usará `DadosLocais/presenca.db`. Os dois arquivos permanecem no computador entre execuções.

## Como os dados são organizados

- `Turma` tem vários alunos e chamadas.
- `Aluno` pertence a uma turma.
- `Chamada` pertence a uma turma e a uma data.
- `Presenca` liga um aluno a uma chamada e registra se esteve presente.

O EF Core cria as tabelas na primeira execução. Uma restrição no banco limita cada turma a uma chamada por data. A chave composta de presença impede repetir o mesmo aluno numa chamada. A lista enviada pelo formulário também é conferida no servidor para garantir que os alunos pertençam à turma.

## Arquivos principais

- `Program.cs` configura o servidor, o banco e os dados de demonstração.
- `Dados/ContextoPresenca.cs` define as tabelas e restrições.
- `Modelos/Entidades.cs` contém as quatro entidades.
- `Pages` tem as páginas de turmas, alunos e chamadas.
- `wwwroot/site.css` contém os estilos.
- `wwwroot/logo-presenca.png` é a imagem usada no cabeçalho. Substitua o arquivo se quiser usar outra marca.

O logo atual foi gerado durante a preparação deste protótipo. Se o trabalho exigir que a identidade visual também seja de sua autoria, troque a imagem por uma criada por você.

## Roteiro de verificação

1. Em **Chamadas**, abra a aula de 25/11/2026 da turma **Iniciantes — segunda e quarta**. Lia Monteiro deve estar marcada e Rui Barreto deve estar desmarcado.
2. Troque as marcações e salve. Reabra a aula pelo histórico. A chamada deve exibir as novas marcações e continuar aparecendo uma única vez.
3. Em **Turmas**, cadastre uma turma. Em **Alunos**, cadastre um aluno nessa turma. Tente enviar o formulário de aluno sem nome para conferir a validação.
4. Abra uma chamada para a turma nova, em outra data. Salve com o aluno desmarcado. O histórico deve mostrar zero presentes.
5. Pare e reinicie a aplicação com o mesmo comando. Reabra as chamadas para conferir que continuam salvas.
6. Para conferir a validação de turma no servidor, abra a chamada dos iniciantes e use as ferramentas de desenvolvedor do navegador para trocar o valor de uma caixa `AlunosPresentes` pelo ID de um aluno da outra turma. Ao enviar o formulário, a chamada deve ser rejeitada e permanecer sem alterações.
