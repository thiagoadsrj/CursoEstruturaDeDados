using System.Text;

namespace TesteVetor;

public class Vetor
{
    private string[] aluno;
    private int tamanho;
    private StringBuilder str;
    public Vetor(int comprimento)
    {
        aluno = new string[comprimento];
        tamanho = 0;
    }

    private void AumentaCapacidade()
    {
        if (tamanho == aluno.Length)
        {
            
            string[] capacidadeAumentada = new  string[tamanho*2];
            for (int i = 0; i < tamanho; i++)
            {
                capacidadeAumentada[i] = aluno[i];
            }
            aluno = capacidadeAumentada;
        }
    }
    public void AdicionarAluno(string elemento )
    {
        AumentaCapacidade();
        if (tamanho <= aluno.Length)
        {
            aluno[tamanho] = elemento;
            tamanho++;
        }
       
    }

    public void AdicionarPosicao(int posicao, string nome)
    {
        AumentaCapacidade();
        for (int i = tamanho-1; i >= posicao; i--)
        {
            aluno[i+1] = aluno[i];
        }

        aluno[posicao] = nome;
        tamanho++;

    }

    public string ListaAluno()
    {
        str = new StringBuilder();
        str.Append("[");
        for (int i = 0; i < tamanho-1; i++)
        {
            str.Append(aluno[i]);
            str.Append(", ");
        }

        if (tamanho > 0)
        {
            str.Append(aluno[tamanho-1]);
            str.Append("]");
        }
        return str.ToString();
    }

    public string GetAluno(int posicao)
    {
        if (!(posicao >= 0 && posicao < aluno.Length))
        {
            throw new ArgumentOutOfRangeException("Valor fora do Ranger"); 
        }
            
        str = new StringBuilder();
        
        str.Append(aluno[posicao]);
        return str.ToString();
    }

    public bool ExisteAluno(string aluno)
    {
        for (int i = 0; i < tamanho; i++)
        {
            aluno[i].Equals(aluno);
            return true;
        }

        return false;
    }

   
}