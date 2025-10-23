using ExemploExplorando.Models;

Pessoa p1 = new Pessoa();

p1.Nome = "Antonio";
p1.Idade = 32;
p1.Sobrenome = "Thiago";

Pessoa p2 = new Pessoa();

p2.Nome = "Diane";
p2.Idade = 36;
p2.Sobrenome = "Pereira";

Curso cursoDeInformatica = new Curso();

cursoDeInformatica.Nome = "Informatica";
cursoDeInformatica.Alunos = new List<Pessoa>();

cursoDeInformatica.AdicionarAluno(p1);
cursoDeInformatica.AdicionarAluno(p2);



cursoDeInformatica.ListarAlunos();











// Pessoa p1 = new Pessoa();

// p1.Nome = "Antonio";
// p1.Idade = 32;
// p1.Sobrenome = "Thiago";

// p1.Apresentar();