using TesteVetor;

Vetor vetorAluno = new Vetor(2);

vetorAluno.AdicionarAluno("Thiago");
vetorAluno.AdicionarAluno("luz");
vetorAluno.AdicionarAluno("fernando");


Console.WriteLine(vetorAluno.ListaAluno());

Console.WriteLine(vetorAluno.GetAluno(1));

Console.WriteLine(vetorAluno.ExisteAluno("thiago"));

vetorAluno.AdicionarPosicao(0,"thais");
vetorAluno.AdicionarPosicao(2,"leticia");

Console.WriteLine(vetorAluno.ListaAluno());