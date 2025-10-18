using System.ComponentModel.Design;

string jogador1, jogador2;
int rodadaAtual = 1;
bool vitoria = false;

void IdentificarJogador( string n1, string n2){
    jogador1 = n1;
    jogador2 = n2;
}

char[,] CriarJogo()
{
    char[,] mtz = new char[3, 3];
    int contador = 1;
    for (int i = 0; i < 3; i++)
    {
        for (int j = 0; j < 3; j++)
        {
            mtz[i,j] = char.Parse(contador.ToString());
            contador++;
        }
    }
    return mtz;
}

void ExibirJogo(char[,] mtz){
    Console.Clear();
    for (int i = 0; i < 3; i++)
    {
        for (int j = 0; j < 3; j++)
        {
           Console.Write(mtz[i,j] + " ");
            if(j < 2)
            Console.Write(" | ");
           
        }

        if(i < 2)
            Console.WriteLine("\n ----------- ");
           
    }

}

char[,] InserirJogada(char[,] mtz)
{
    ExibirJogo(mtz);
    Console.WriteLine(" \nRodada atual " + rodadaAtual);
    if (rodadaAtual % 2 != 0){
        Console.WriteLine($"\nVez do jogador 1 - {jogador1} (X)");
    }
    else{
        Console.WriteLine($"\nVez do jogador 2 - {jogador1} (O)");
    }

    char posicao;
    do
    {
        Console.WriteLine("Informe a posição desejada: ");
        posicao = char.Parse(Console.ReadLine() ?? "0");
    } while (!ValidarJogada(mtz, posicao));
    mtz=PreencherTabuleiro(mtz, posicao, rodadaAtual);
    rodadaAtual++;
        
    return mtz;
}

bool ValidarJogada (char[,] mtz, char posicao){

    if(posicao < '1' || posicao > '9'){
        return false;
    }
    else{

        switch (posicao){
            case '1':
                if (mtz[0,0] == 'X' || mtz[0,0] == 'O'){
                    return false;   
                }
                break;
            case '2':
                if (mtz[0, 1] == 'X' || mtz[0, 1] == 'O')
                {
                    return false;  
                }
                break;
            case '3':
                if (mtz[0, 2] == 'X' || mtz[0, 2] == 'O')
                {
                    return false;   
                }
                break;
            case '4':
                if (mtz[1, 0] == 'X' || mtz[1, 0] == 'O')
                {
                    return false;   
                }
                break;
            case '5':
                if (mtz[1, 1] == 'X' || mtz[1, 1] == 'O')
                {
                    return false;   
                }
                break;
            case '6':
                if (mtz[1, 2] == 'X' || mtz[1, 2] == 'O')
                {
                    return false;   
                }
                break;
            case '7':
                if (mtz[2, 0] == 'X' || mtz[2, 0] == 'O')
                {
                    return false;   
                }
                break;
            case '8':
                if (mtz[2, 1] == 'X' || mtz[2, 1] == 'O')
                {
                    return false;
                }
                break;
            case '9':
                if (mtz[2, 2] == 'X' || mtz[2, 2] == 'O')
                {
                    return false;
                }
                break;
            default:
                break;
        }

    }
        return true;
}

char[,] PreencherTabuleiro(char[,] mtz, char posicao, int jogador)
{   
    for(int i = 1; i < 10; i++){
        if(char.Parse(i.ToString()) == posicao){
            if (jogador % 2 == 0){
                mtz[(i-1) /3, (i-1) % 3] = 'O';
            }
            else{
                mtz[(i - 1) / 3, (i - 1) % 3] = 'X';
            }
        }
    }
    return mtz;
}

bool VerificarVitoria(char[,] mtz){

    for (int linha = 0; linha < 3; linha++) {
        if (mtz[linha, 0] == mtz[linha, 1] && mtz[linha, 2] == mtz[linha, 2]) {
            return true;
        }
    }

    for (int coluna = 0; coluna < 3; coluna++) {
        if (mtz[coluna, 0] == mtz[coluna, 1] && mtz[coluna, 2] == mtz[coluna, 2]) {
            return true;
        }
    }

    if (mtz[0,0] == mtz[1,1] && mtz[1,1] == mtz[2, 2]){
        return true;
    }
    if (mtz[0, 2] == mtz[1, 1] && mtz[1, 1] == mtz[2, 0])
    {
        return true;
    }
    return false;

}

void ExibirVitoria(char[,] mtz){
    if (!VerificarVitoria(mtz) || rodadaAtual > 9){
        Console.WriteLine("Empate!");
    }else{

        if (rodadaAtual % 2 != 0){
            Console.WriteLine($" O jogador  1 - {jogador1} (X) ganhou!");
        }
        else{
            Console.WriteLine($" O jogador 2 - {jogador2} (O) ganhou!");
        }

    }
}


// Início do programa
int op;
do{
    Console.WriteLine("Informe o nome do primeiro jogador: ");
    string nome1 = Console.ReadLine()?? "Jogador1";
    Console.WriteLine("Informe o nome do segundo jogador: ");
    string nome2 = Console.ReadLine() ?? "Jogador2";
    IdentificarJogador(nome1, nome2);
    char[,] jogo = CriarJogo();
    do{
       
        jogo = InserirJogada(jogo);
        if(rodadaAtual >= 6){
           vitoria = VerificarVitoria(jogo);
        }
    }while(!vitoria && rodadaAtual < 10);

    ExibirJogo(jogo);
    ExibirVitoria(jogo);
    rodadaAtual = 1;

    Console.WriteLine("Deseja jogar novamente? 1 - sim || 0 - não");
    op = int.Parse(Console.ReadLine()!);
} while(op != 0);