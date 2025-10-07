using System;
using System.Text;
using System.Threading;
using System.Timers;
using static System.Console;

class Program
{
    //-------------------VARIAVEIS PARA UM JOGADOR---------------------------------
    static int posVara = 4; //posiçao da vara 
    static int peixePego = 0; //qtd de peixes pegos
    static int pontuacao = 0; //pontuacao do jogador
    static bool[] peixePegado = new bool[5]; //vetor para armazenar quais peixes que foram pegos

    //-------------------VARIAVEIS PARA DOIS JOGADORES------------------------------

    //======JOGADOR 1=========
    static int peixePego1 = 0; //qtd de peixes pegos
    static int pontuacao1 = 0; //pontuacao do jogador
    static bool[] peixePegado1 = new bool[5]; //vetor para armazenar quais peixes que foram pegos
    static bool varaDesceu1 = false;
    static bool subiuTudo1 = true;

    //======JOGADOR 2=========
    static int posVara2 = 4; //Vara do jogador 2
    static int peixePego2 = 0; //qtd de peixes pegos
    static int pontuacao2 = 0; //pontuacao do jogador
    static bool[] peixePegado2 = new bool[5]; //vetor para armazenar quais peixes que foram pegos
    static bool varaDesceu2 = false;
    static bool subiuTudo2 = true;

    //-------------------VARIAVEIS PARA TODOS OS JOGADORES--------------------------
    static int[] posX = new int[10];
    static int Timer = 300; //temporizador
    static int modoJogo; //Usado para mudar a função da vara de acordo com a quantidade de jogadores no modo(um jogador / dois jogadores)
    static int aux = 0;

    //Função do movimento do peixe
    static void moverP(int velocidade, int posY, int direcaoPeixe, int ID, int posInicial = 0, int posFinal = 79)
    {
        string peixeD, peixeE;
        peixeE = "<><";
        peixeD = "><>";
        string espacos = new string(' ', velocidade);
        string vPeixeEspacoD = espacos + peixeD;
        string vPeixeEspacoE = peixeE + espacos;

        switch (modoJogo)
        {
            case 1: //===================================JOGO CONTRA TEMPO===================================
                // Espaços
                if (peixePegado[ID] == true)
                {
                    posX[ID] = posInicial;
                    return;
                }
                else
                {
                    // Limites da tela
                    if (posX[ID] < posInicial + vPeixeEspacoE.Length && direcaoPeixe == 1)
                    {
                        SetCursorPosition(posInicial, posY);
                        Console.Write(new string(' ', 79));
                        posX[ID] = posFinal;
                    }
                    if (posX[ID] >= posFinal - vPeixeEspacoD.Length && direcaoPeixe == 0)
                    {
                        SetCursorPosition(posInicial, posY);
                        Console.Write(new string(' ', 79));
                        posX[ID] = posInicial;
                    }

                    // Movimentação do peixe
                    switch (direcaoPeixe)
                    {
                        case 0:
                            SetCursorPosition(posX[ID], posY);
                            Write($"{vPeixeEspacoD}");
                            posX[ID] += velocidade;
                        break;
                        case 1:
                            SetCursorPosition(posX[ID] - vPeixeEspacoE.Length, posY);
                            Write($"{vPeixeEspacoE}");
                            posX[ID] -= velocidade;
                        break;
                    }

                    //Esse código serve para ver se a altura da vara e sua posição no eixo X se encontraram com a de algum peixe
                    switch (direcaoPeixe)
                    {
                        case 0: //Direita
                            if (posVara + 3 == posY && posX[ID] + espacos.Length >= 34 && posX[ID] + espacos.Length <= 36)
                            {
                                peixePego += 1;
                                pontuacao += velocidade;
                                peixePegado[ID] = true;
                                SetCursorPosition(posInicial, posY);
                                Console.Write(new string(' ', 79));
                            }
                        break;
                        case 1: //Esquerda
                            if (posVara + 3 == posY && posX[ID] >= 34 && posX[ID] <= 36)
                            {
                                peixePego += 1;
                                pontuacao += velocidade;
                                peixePegado[ID] = true;
                                SetCursorPosition(posInicial, posY);
                                Console.Write(new string(' ', 79));
                            }
                        break;
                    }
                }
                break;

            case 2: //===================================JOGO CONTRA JOGADOR===================================
                // Espaços
                //===================================PEIXES DO JOGADOR 1===================================
                if (ID <= 4)
                {
                    if (peixePegado1[ID] == true)
                    {
                        posX[ID] = posInicial;
                        return;
                    }
                    else
                    {
                        // Limites da tela
                        if (posX[ID] < posInicial + vPeixeEspacoE.Length && direcaoPeixe == 1)
                        {
                            SetCursorPosition(posInicial, posY);
                            Console.Write(new string(' ', 79));
                            posX[ID] = posFinal;
                        }
                        if (posX[ID] >= posFinal - vPeixeEspacoD.Length && direcaoPeixe == 0)
                        {
                            SetCursorPosition(posInicial, posY);
                            Console.Write(new string(' ', 79));
                            posX[ID] = posInicial;
                        }

                        // Movimentação do peixe
                        switch (direcaoPeixe)
                        {
                            case 0:
                                SetCursorPosition(posX[ID], posY);
                                Write($"{vPeixeEspacoD}");
                                posX[ID] += velocidade;
                            break;
                            case 1:
                                SetCursorPosition(posX[ID] - vPeixeEspacoE.Length, posY);
                                Write($"{vPeixeEspacoE}");
                                posX[ID] -= velocidade;
                            break;
                        }

                        //Esse código serve para ver se a altura da vara e sua posição no eixo X se encontraram com a de algum peixe
                        switch (direcaoPeixe)
                        {
                            case 0: //Direita
                                if (posVara + 3 == posY && posX[ID] + espacos.Length >= 34 && posX[ID] + espacos.Length <= 36)
                                {
                                    peixePego1 += 1;
                                    pontuacao1 += velocidade;
                                    peixePegado1[ID] = true;
                                    SetCursorPosition(posInicial, posY);
                                    Console.Write(new string(' ', 79));
                                }
                            break;
                            case 1: //Esquerda
                                if (posVara + 3 == posY && posX[ID] >= 34 && posX[ID] <= 36)
                                {
                                    peixePego1 += 1;
                                    pontuacao1 += velocidade;
                                    peixePegado1[ID] = true;
                                    SetCursorPosition(posInicial, posY);
                                    Console.Write(new string(' ', 79));
                                }
                            break;
                        }
                    }
                }

                //===================================PEIXES DO JOGADOR 2===================================
                if (ID >= 5)
                {
                    if (peixePegado2[ID - 5] == true)
                    {
                        posX[ID] = posInicial;
                        return;
                    }
                    else
                    {
                        // Limites da tela
                        if (posX[ID] < posInicial + vPeixeEspacoE.Length && direcaoPeixe == 1)
                        {
                            SetCursorPosition(posInicial, posY);
                            Console.Write(new string(' ', 79));
                            posX[ID] = posFinal;
                        }
                        if (posX[ID] >= posFinal - vPeixeEspacoD.Length && direcaoPeixe == 0)
                        {
                            SetCursorPosition(posInicial, posY);
                            Console.Write(new string(' ', 79));
                            posX[ID] = posInicial;
                        }

                        // Movimentação do peixe
                        switch (direcaoPeixe)
                        {
                            case 0:
                                SetCursorPosition(posX[ID], posY);
                                Write($"{vPeixeEspacoD}");
                                posX[ID] += velocidade;
                            break;
                            case 1:
                                SetCursorPosition(posX[ID] - vPeixeEspacoE.Length, posY);
                                Write($"{vPeixeEspacoE}");
                                posX[ID] -= velocidade;
                            break;
                        }

                        //Esse código serve para ver se a altura da vara e sua posição no eixo X se encontraram com a de algum peixe
                        switch (direcaoPeixe)
                        {
                            case 0: //Direita
                                if (posVara2 + 3 == posY && posX[ID] + espacos.Length >= 34 + 81 && posX[ID] + espacos.Length <= 36 + 81)
                                {
                                    peixePego2 += 1;
                                    pontuacao2 += velocidade;
                                    peixePegado2[ID - 5] = true;
                                    SetCursorPosition(posInicial, posY);
                                    Console.Write(new string(' ', 79));
                                }
                            break;
                            case 1: //Esquerda
                                if (posVara2 + 3 == posY && posX[ID] >= 34 + 81 && posX[ID] <= 36 + 81)
                                {
                                    peixePego2 += 1;
                                    pontuacao2 += velocidade;
                                    peixePegado2[ID - 5] = true;
                                    SetCursorPosition(posInicial, posY);
                                    Console.Write(new string(' ', 79));
                                }
                            break;
                        }
                    }
                }
            break;
        }
        if (posX[ID] < posInicial)
        {
            posX[ID] = posInicial;
        }
    }

    static void movimentoVara1()
    {
        if (varaDesceu1 == true && subiuTudo1 == true)
        {
            if (posVara < 20)
            {
                posVara++;
            }
            else
            {
                varaDesceu1 = false;
            }
        }
        if (varaDesceu1 == false)
        {
            if (posVara > 4 && Timer > 0)
            {
                subiuTudo1 = false;
                SetCursorPosition(35, posVara + 3);
                Write("   ");
                SetCursorPosition(35, posVara + 4);
                Write("   ");
                posVara--;
            }
            if (posVara == 4)
            {
                subiuTudo1 = true;
            }
        }
    }

    static void movimentoVara2()
    {
        if (varaDesceu2 == true && subiuTudo2 == true)
        {
            if (posVara2 < 20)
            {
                posVara2++;
            }
            else
            {
                varaDesceu2 = false;
            }
        }
        if (varaDesceu2 == false)
        {
            if (posVara2 > 4 && Timer > 0)
            {
                subiuTudo2 = false;
                SetCursorPosition(35 + 81, posVara2 + 3);
                Write("   ");
                SetCursorPosition(35 + 81, posVara2 + 4);
                Write("   ");
                posVara2--;
            }
            if (posVara2 == 4)
            {
                subiuTudo2 = true;
            }
        }
    }
    static void Main()
    {
        do
        {
            aux = 0;
            //Declaração de variáveis
            string vTipoJogo;
            int corFundo = 9;
            modoJogo = 0;
            //Construir janelas
            janela(0, 0, 79, 24, 15, corFundo, 'd'); //Janela Principal
            janela(1, 1, 78, 3, 15, corFundo, 'd'); //Janela Introdução
            janela(26, 8, 55, 16, 15, corFundo, 's');//Janela Opções
            janela(1, 21, 78, 23, 15, corFundo, 'd'); //Janela Input

            SetCursorPosition(23, 2); Write("* * * * * Jogo da Pesca * * * * *"); //Texto Introdução
            SetCursorPosition(28, 10); Write($"Jogar contra o tempo   [1]"); //Texto Opções
            SetCursorPosition(28, 12); Write($"Jogar contra jogador   [2]"); //Texto Opções
            SetCursorPosition(28, 14); Write($"Sair                   [3]"); //Texto Opções
            SetCursorPosition(3, 22); Write("Digite sua opção: "); //Texto Input 
            vTipoJogo = ReadLine();
            BackgroundColor = ConsoleColor.Black;
            ForegroundColor = ConsoleColor.White;
            Clear();
            switch (vTipoJogo)
            {
                //jogar contra a máquina
                case "1":
                    modoJogo = 1;
                    jogarContraTempo();
                    break;
                //jogar contra outra pessoa
                case "2":
                    modoJogo = 2;
                    jogarContraJogador();
                    break;
                case "3":
                    Environment.Exit(0);
                    break;
                default:
                    janela(1, 21, 78, 23, 15, 4, 'd'); //Janela Input
                    SetCursorPosition(3, 22); Write("ERRO! O número inserido é inválido");
                    System.Threading.Thread.Sleep(2000);
                    break;
            }
        }
        while (true);
    }

    static void janela(int c1, int l1, int c2, int l2, int corl, int corf, char borda)
    {
        // ║ -> 186
        // ╗ -> 187
        // ╝ -> 188
        // ╚ -> 200
        // ╔ -> 201
        // ═ -> 205
        char lv, lh, cse, csd, cie, cid;
        switch (borda)
        {
            case 'd':
                lv = '║';
                csd = '╗';
                cid = '╝';
                cie = '╚';
                cse = '╔';
                lh = '═';
                break;
            case 's':
                lv = '│';
                csd = '┐';
                cid = '┘';
                cie = '└';
                cse = '┌';
                lh = '─';
                break;
            default:
                lv = '║';
                csd = '╗';
                cid = '╝';
                cie = '╚';
                cse = '╔';
                lh = '═';
                break;
        }
        ForegroundColor = (ConsoleColor)corl;
        BackgroundColor = (ConsoleColor)corf;
        for (int x = l1; x <= l2; x++)
        {
            SetCursorPosition(c1, x); Write(lv);
            SetCursorPosition(c2, x); Write(lv);
        }
        SetCursorPosition(c1, l1); Write(new string(lh, c2 - c1));
        SetCursorPosition(c1, l2); Write(new string(lh, c2 - c1));
        //Acertando os vértices
        SetCursorPosition(c1, l1); Write(cse);
        SetCursorPosition(c2, l1); Write(csd);
        SetCursorPosition(c1, l2); Write(cie);
        SetCursorPosition(c2, l2); Write(cid);

        for (int x = l1 + 1; x < l2; x++)
        {

            SetCursorPosition(c1 + 1, x);
            Write(new string(' ', c2 - c1 - 1));
        }
    }

    static void jogarContraJogador()
    {
        SetWindowSize(161, 25);//Muda a janela pro multiplayer

        //DECLARAÇÃO DE VARIÁVEIS
        Random escolherAleatorio = new Random();
        string texto = ".,-``'-.,_,.-'``'-.,_,.-'``'-.,_,.-'``'-";
        string[] vara = { "|", "J" };//Vetor que contém os componentes da vara
        aux = 0;
        posVara = 4; //Volta a varinha pra posição original. Se tirar, o texto dos resultados vai cortar
        posVara2 = 4; //Volta a varinha pra posição original. Se tirar, o texto dos resultados vai cortar
        varaDesceu1 = false;
        varaDesceu2 = false;
        subiuTudo1 = true;
        subiuTudo2 = true;

        //===========JOGADOR 1=============
        int[] velocidadePeixe1 = new int[5];
        int[] alturaPeixe1 = new int[5];
        int[] direcaoPeixe1 = new int[5];

        //===========JOGADOR 2=============
        int[] velocidadePeixe2 = new int[5];
        int[] alturaPeixe2 = new int[5];
        int[] direcaoPeixe2 = new int[5];

        //For que define caracteristicas aleatorias para os peixes

        //==========JOGADOR 1=============
        for (int i = 0; i < 5; i++)
        {
            int altEscolhida1 = escolherAleatorio.Next(10, 21);
            int velEscolhida1 = escolherAleatorio.Next(1, 6);

            //Verifica se os peixes tem alturas iguais
            for (int e = 0; e < 5; e++)
            {
                if (alturaPeixe1[e] == altEscolhida1)
                {
                    altEscolhida1 = escolherAleatorio.Next(10, 21);
                    e = 0;
                }
            }
            //Verifica se os peixes tem velocidades iguais
            for (int e = 0; e < 5; e++)
            {
                if (velocidadePeixe1[e] == velEscolhida1)
                {
                    velEscolhida1 = escolherAleatorio.Next(1, 6);
                    e = 0;
                }
            }
            //Define as características de cada peixe
            velocidadePeixe1[i] = velEscolhida1;
            alturaPeixe1[i] = altEscolhida1;
            direcaoPeixe1[i] = escolherAleatorio.Next(0, 2);
        }

        //===========JOGADOR 2============
        for (int i = 0; i < 5; i++)
        {
            int altEscolhida2 = escolherAleatorio.Next(10, 21);
            int velEscolhida2 = escolherAleatorio.Next(1, 6);

            //Verifica se os peixes tem alturas iguais
            for (int e = 0; e < 5; e++)
            {
                if (alturaPeixe2[e] == altEscolhida2)
                {
                    altEscolhida2 = escolherAleatorio.Next(10, 21);
                    e = 0;
                }
            }
            //Verifica se os peixes tem velocidades iguais
            for (int e = 0; e < 5; e++)
            {
                if (velocidadePeixe2[e] == velEscolhida2)
                {
                    velEscolhida2 = escolherAleatorio.Next(1, 6);
                    e = 0;
                }
            }
            //Define as características de cada peixe
            velocidadePeixe2[i] = velEscolhida2;
            alturaPeixe2[i] = altEscolhida2;
            direcaoPeixe2[i] = escolherAleatorio.Next(0, 2);
        }
        //Loop que dura até o jogo terminar
        do
        {

            // Thread para ler as teclas
            Thread inputThread = new Thread(ReadKeys);
            inputThread.Start();

            // Thread para o temporizador
            Thread timerThread = new Thread(temporizador);
            timerThread.Start();

            // Carrega cada função em um frame a cada 100 milissegundos
            while (Timer > 0 && peixePego1 < 5 && peixePego2 < 5)
            {
                //=============LADO DO JOGADOR 1===================
                SetCursorPosition(64, 0);
                Write("Pontuação: " + pontuacao1);
                SetCursorPosition(64, 1);
                Write("Peixes pegos: " + peixePego1);
                SetCursorPosition(56, 2);
                Write("Segundos restantes: " + Timer);

                SetCursorPosition(0, 1);
                WriteLine(@"            __ / ___\ ");
                WriteLine(@"          _____ / ______ | ");
                WriteLine(@"  _______ / _____\_______\____┌----┐");
                WriteLine(@"  \              < < <       /     ");

                SetCursorPosition(0, 5);
                Console.ForegroundColor = ConsoleColor.DarkBlue;
                Write(texto); Write(texto);
                Console.ResetColor();

                //------------LINHA QUE DIVIDE OS DOIS JOGADORES-----------
                for (int i = 0; i < 25; i++)
                {
                    SetCursorPosition(79, i);
                    Write("|");
                }

                //=============LADO DO JOGADOR 2===================
                SetCursorPosition(80 + 64, 0);
                Write("Pontuação: " + pontuacao2);
                SetCursorPosition(80 + 64, 1);
                Write("Peixes pegos: " + peixePego2);
                SetCursorPosition(80 + 56, 2);
                Write("Segundos restantes: " + Timer);

                SetCursorPosition(81, 1); WriteLine(@"            __ / ___\ ");
                SetCursorPosition(81, 2); WriteLine(@"          _____ / ______ | ");
                SetCursorPosition(81, 3); WriteLine(@"  _______ / _____\_______\____┌----┐");
                SetCursorPosition(81, 4); WriteLine(@"  \              < < <       /     ");

                SetCursorPosition(80, 5);
                Console.ForegroundColor = ConsoleColor.DarkBlue;
                Write(texto); Write(texto);
                Console.ResetColor();

                //if`s para mudar a posição do texto se a dezena for mudada
                if (Timer < 10)
                {
                    SetCursorPosition(77, 2);
                    Write("0");
                    SetCursorPosition(78, 2);
                    Write(Timer);
                }
                if (Timer < 100 && Timer > 10)
                {
                    SetCursorPosition(79, 2);
                    Write(" ");
                    SetCursorPosition(77, 2);
                    Write(Timer);
                }

                CursorVisible = false;
                //For para chamar os peixes da tela da esquerda
                for (int i = 0; i < 5; i++)
                {
                    moverP(velocidadePeixe1[i], alturaPeixe1[i], direcaoPeixe1[i], i);
                }

                //For pra chamar os peixes da tela de direita
                for (int i = 5; i < 10; i++)
                {
                    moverP(velocidadePeixe2[i - 5], alturaPeixe2[i - 5], direcaoPeixe2[i - 5], i, 80, 161);
                }
                Thread.Sleep(100); // Velocidade de movimento

                //Movimento da vara Jogador 1
                movimentoVara1();
                //Movimento da vara Jogador 2
                movimentoVara2();

                //Esse if serve para escrever a vara
                if (posVara >= 0 && posVara <= WindowHeight - 4)
                {
                    for (int i = 4; i < posVara; i++)
                    {
                        SetCursorPosition(35, i);
                        WriteLine(vara[0]);
                    }
                    SetCursorPosition(35, posVara);
                    WriteLine(vara[0]);
                    SetCursorPosition(35, posVara + 1);
                    WriteLine(vara[0]);
                    SetCursorPosition(35, posVara + 2);
                    WriteLine(vara[0]);
                    SetCursorPosition(35, posVara + 3);
                    WriteLine(vara[1]);
                }
                    
                //Esse if serve para escrever a vara
                if (posVara2 >= 0 && posVara2 <= WindowHeight - 4)
                {
                    for (int i = 4; i < posVara2; i++)
                    {
                        SetCursorPosition(36 + 80, i);
                        WriteLine(vara[0]);
                    }
                    SetCursorPosition(36 + 80, posVara2);
                    WriteLine(vara[0]);
                    SetCursorPosition(36 + 80, posVara2 + 1);
                    WriteLine(vara[0]);
                    SetCursorPosition(36 + 80, posVara2 + 2);
                    WriteLine(vara[0]);
                    SetCursorPosition(36 + 80, posVara2 + 3);
                    WriteLine(vara[1]);
                }

            }
            //Se o temporizador for igual a 0 o jogo termina e mostra os resultados ou se o jogador pegou todos os peixes
            posVara = 4; //Volta a varinha pra posição original. Se tirar, o texto dos resultados vai cortar
            posVara2 = 4; //Volta a varinha pra posição original. Se tirar, o texto dos resultados vai cortar

            //===============================RESULTADO DA PARTIDA===============================
            Clear();
            if (peixePego1 < 5 && peixePego2 < 5)
            {
                SetCursorPosition(40 - "Seu tempo acabou!".Length / 2, 25 / 2);
                Write("Seu tempo acabou!");
                SetCursorPosition(40 + 81 - "Seu tempo acabou!".Length / 2, 25 / 2);
                Write("Seu tempo acabou!");
                Thread.Sleep(4000);
            }
            else if (peixePego1 == 5 && peixePego2 < 5)
            {
                SetCursorPosition(40 - "Parabéns, você pegou todos os peixes!".Length / 2, 25 / 2);
                Write("Parabéns, você pegou todos os peixes!");
                SetCursorPosition(40 + 81 - "Você perdeu!".Length / 2, 25 / 2);
                Write("Você perdeu!");
                Thread.Sleep(4000);
            }
            else if (peixePego2 == 5 && peixePego1 < 5)
            {
                SetCursorPosition(40 + 81 - "Parabéns, você pegou todos os peixes!".Length / 2, 25 / 2);
                Write("Parabéns, você pegou todos os peixes!");
                SetCursorPosition(40 - "Você perdeu!".Length / 2, 25 / 2);
                Write("Você perdeu!");
                Thread.Sleep(4000);
            }


            Clear();
            SetCursorPosition(40 - $"Total de peixes pescados: {peixePego1}".Length / 2, 25 / 2);
            Write($"Total de peixes pescados: {peixePego1}");
            SetCursorPosition(40 + 81 - $"Total de peixes pescados: {peixePego2}".Length / 2, 25 / 2);
            Write($"Total de peixes pescados: {peixePego2}");
            Thread.Sleep(4000);

            Clear();
            SetCursorPosition(40 - $"Pontuação total: {pontuacao1}".Length / 2, 25 / 2);
            Write($"Pontuação total: {pontuacao1}");
            SetCursorPosition(40 + 81 - $"Pontuação total: {pontuacao2}".Length / 2, 25 / 2);
            Write($"Pontuação total: {pontuacao2}");
            Thread.Sleep(4000);

            Clear();

            //===============================RESULTADO GERAL===============================
            //JOGADOR 1
            SetCursorPosition(40 - $"Total de peixes pescados: {peixePego1}".Length / 2, 25 / 2);
            Write($"Total de peixes pescados: {peixePego1}");

            SetCursorPosition(40 - $"Pontuação total: {pontuacao1}".Length / 2, (25 / 2) + 1);
            Write($"Pontuação total: {pontuacao1}");

            //JOGADOR 2
            SetCursorPosition(40 + 81 - $"Total de peixes pescados: {peixePego2}".Length / 2, 25 / 2);
            Write($"Total de peixes pescados: {peixePego2}");

            SetCursorPosition(40 + 81 - $"Pontuação total: {pontuacao2}".Length / 2, (25 / 2) + 1);
            Write($"Pontuação total: {pontuacao2}");

            //Verifica se o jogador vai continuar
            SetCursorPosition(81 - "Deseja continuar? (S/N): ".Length / 2, 22); Write("Deseja continuar? (S/N): "); //Texto Input
            string vRespt = ReadLine();
            if (vRespt.ToLower() == "n")
            {
                SetWindowSize(80, 25);//Muda a janela pro padrão
                return;
            }
            aux = 0;
            Timer = 300; //Reseta o timer para começar outra partida
            Clear();

            //ZERAR E VOLTAR TODOS OS PEIXES
            //============JOGADOR 1============
            for (int i = 0; i < 5; i++)
            {
                peixePegado1[i] = false;
            }
            peixePego1 = 0;
            pontuacao1 = 0;

            //============JOGADOR 2============
            for (int i = 0; i < 5; i++)
            {
                peixePegado2[i] = false;
            }
            peixePego2 = 0;
            pontuacao2 = 0;

        } while (true);
    }

    static void jogarContraTempo()
    {
        int[] velocidadePeixe = new int[5];
        int[] alturaPeixe = new int[5];
        int[] direcaoPeixe = new int[5];
        Random escolherAleatorio = new Random();
        for (int i = 0; i < 5; i++)
        {
            int altEscolhida = escolherAleatorio.Next(10, 21);
            int velEscolhida = escolherAleatorio.Next(1, 6);

            //Verifica se os peixes tem alturas iguais
            for (int e = 0; e < 5; e++)
            {
                if (alturaPeixe[e] == altEscolhida)
                {
                    altEscolhida = escolherAleatorio.Next(10, 21);
                    e = 0;
                }
            }
            //Verifica se os peixes tem velocidades iguais
            for (int e = 0; e < 5; e++)
            {
                if (velocidadePeixe[e] == velEscolhida)
                {
                    velEscolhida = escolherAleatorio.Next(1, 6);
                    e = 0;
                }
            }
            //Define as características de cada peixe
            velocidadePeixe[i] = velEscolhida;
            alturaPeixe[i] = altEscolhida;
            direcaoPeixe[i] = escolherAleatorio.Next(0, 2);
        }
        //Loop do deseja continuar
        do
        {
            // Thread para ler as teclas
            Thread inputThread = new Thread(ReadKeys);
            inputThread.Start();

            // Thread para o temporizador
            Thread timerThread = new Thread(temporizador);
            timerThread.Start();

            // Carrega cada função em um frame a cada 100 milissegundos
            while (Timer > 0 && peixePego < 5)
            {
                SetCursorPosition(65, 0);
                Write("Pontuação: " + pontuacao);
                SetCursorPosition(65, 1);
                Write("Peixes pegos: " + peixePego);
                SetCursorPosition(57, 2);
                Write("Segundos restantes: " + Timer);

                SetCursorPosition(0, 1);
                WriteLine(@"            __ / ___\ ");
                WriteLine(@"          _____ / ______ | ");
                WriteLine(@"  _______ / _____\_______\____┌----┐");
                WriteLine(@"  \              < < <       /     ");

                SetCursorPosition(0, 5);
                string texto = ".,-``'-.,_,.-'``'-.,_,.-'``'-.,_,.-'``'-";
                Console.ForegroundColor = ConsoleColor.DarkBlue;
                Write(texto); Write(texto);
                Console.ResetColor();

                //if`s para mudar a posição do texto se a dezena for mudada
                if (Timer < 10)
                {
                    SetCursorPosition(77, 2);
                    Write("0");
                    SetCursorPosition(78, 2);
                    Write(Timer);
                }
                if (Timer < 100 && Timer > 10)
                {
                    SetCursorPosition(79, 2);
                    Write(" ");
                    SetCursorPosition(77, 2);
                    Write(Timer);
                }

                CursorVisible = false;
                for (int i = 0; i < 5; i++)
                {
                    moverP(velocidadePeixe[i], alturaPeixe[i], direcaoPeixe[i], i); //Escreve os peixes
                }

                Thread.Sleep(100); // Velocidade de movimento

                movimentoVara1();//Escreve a vara e faz o movimento

                //Vetor que contém os componentes da vara
                string[] vara = { "|", "J" };

                //Esse if serve para escrever a vara
                if (posVara >= 0 && posVara <= WindowHeight - 4)
                {
                    for (int i = 4; i < posVara; i++)
                    {
                        SetCursorPosition(35, i);
                        WriteLine(vara[0]);
                    }
                    SetCursorPosition(35, posVara);
                    WriteLine(vara[0]);
                    SetCursorPosition(35, posVara + 1);
                    WriteLine(vara[0]);
                    SetCursorPosition(35, posVara + 2);
                    WriteLine(vara[0]);
                    SetCursorPosition(35, posVara + 3);
                    WriteLine(vara[1]);
                }
            }
            //Se o temporizador for igual a 0 o jogo termina e mostra os resultados ou se o jogador pegou todos os peixes
            posVara = 4; //Volta a varinha pra posição original, se tirar o texto dos resultados vai cortar
            Clear();
            if (peixePego < 5)
            {
                SetCursorPosition(40 - "Seu tempo acabou!".Length / 2, 25 / 2);
                Write("Seu tempo acabou!");
                Thread.Sleep(4000);
            }
            else
            {
                SetCursorPosition(40 - "Parabéns, você pegou todos os peixes!".Length / 2, 25 / 2);
                Write("Parabéns, você pegou todos os peixes!");
                Thread.Sleep(4000);
            }


            Clear();
            SetCursorPosition(40 - $"Total de peixes pescados: {peixePego}".Length / 2, 25 / 2);
            Write($"Total de peixes pescados: {peixePego}");
            Thread.Sleep(4000);

            Clear();
            SetCursorPosition(40 - $"Pontuação total: {pontuacao}".Length / 2, 25 / 2);
            Write($"Pontuação total: {pontuacao}");
            Thread.Sleep(4000);

            Clear();

            SetCursorPosition(40 - $"Total de peixes pescados: {peixePego}".Length / 2, 25 / 2);
            Write($"Total de peixes pescados: {peixePego}");

            SetCursorPosition(40 - $"Pontuação total: {pontuacao}".Length / 2, (25 / 2) + 1);
            Write($"Pontuação total: {pontuacao}");

            //Verifica se o jogador vai continuar
            SetCursorPosition(25, 22); Write("Deseja continuar? (S/N): "); //Texto Input
            string vRespt = ReadLine();
            if (vRespt.ToLower() == "n")
            {
                return;
            }

            //For pra voltar todos os peixes
            for (int i = 0; i < 5; i++)
            {
                peixePegado[i] = false;
            }
            peixePego = 0;
            pontuacao = 0;
            Timer = 300; //Reseta o timer para começar outra partida
            Clear();
        } while (true);
    }

    static void ReadKeys()
    {
        while (true)
        {
            var key = ReadKey(true).Key;
            switch (key)
            {
                //Aqui temos uma função atribuida a seta para baixo
                case ConsoleKey.DownArrow:
                    if (subiuTudo1 == true)
                    {
                        varaDesceu1 = true; //Muda uma variavel que é usada no movimento da vara, fazendo ela descer
                    }
                break;
                case ConsoleKey.S:
                    if (subiuTudo2 == true)
                    {
                        varaDesceu2 = true; //Muda uma variavel que é usada no movimento da vara, fazendo ela descer
                    }
                break;
            }
        }
    }

    static void temporizador()
    {
        while (Timer > 0)
        {
            if (aux == 1)
            {
                Clear();    
            }
            aux++;
            Thread.Sleep(1000);
            Timer--;
        }
    }
}

