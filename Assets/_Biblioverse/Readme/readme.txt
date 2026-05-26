Projeto Biblioteca Virtual (Biblioverse)


Nome: Dalila de Souza Santos


Sobre o Projeto e Objetivo
- O Biblioverse é um cenário de biblioteca em estilo Low Poly feito no Unity para óculos de VR (Meta Quest). O foco do projeto é o pilar da Educação: usar a imersão da Realidade Virtual para prender a atenção do aluno e isolar distrações. No cenário, o usuário encontra paredes, chão texturizado, uma estante de livros, uma poltrona de couro e uma mesa central com o Livro Mestre azul (objeto feito juntando três cubos).

Montagem do projeto
-Cenário: Posicionei os móveis, as paredes e o chão no Unity. Temos no cenário itens importados e itens criados através das formas 3D do Unity
-Configuração de VR: Coloquei colisores e peso no livro, junto com o componente XR Grab Interactable para permitir que o jogador consiga segurar o objeto.
-Animação: Usei a janela Animation para fazer o livro dar uma volta de 360 graus no próprio eixo.
-Programação: Criei o script C# InteracaoLivro para fazer a animação começar somente quando o jogador tocar e segurar o item.


Desafios e Soluções
-Livro se desfazendo ou fugindo da mesa: Na animação, as capas e o miolo se separavam e o livro voava para o chão. Solução: Agrupei os cubos dentro de um objeto Pai (livro_completo), zerei a coordenada dos cubos filhos para 0,0,0 e movi apenas o objeto principal para a posição exata da mesa (-4, 1, 1).
-Erros no código: O script travou por letras maiúsculas incorretas ou nome do arquivo diferente da classe. Solução: Corrigi o texto revisando a programação linha por linha.

Testes por Limitação de Hardware
-O Unity 6 apresentou muitos travamentos e telas piscando ao tentar usar o modo Play devido às limitações do meu computador atual. Por isso, validei o projeto de forma estática com o jogo pausado:
-Código C#: Verifiquei que a lógica está correta, iniciando a animação travada em velocidade zero e liberando o giro apenas no comando do gatilho de VR.
-Animação e Ambiente: Testei o movimento arrastando a barra de segundos manualmente na janela de animação, confirmando o giro perfeito de 360 graus sem sair do lugar.Depois usei a própria simulação na janela de animação para ver o objeto montado.
-O chão está com o Mesh Collider ativo e o céu padrão (Skybox) está funcionando. A estrutura está totalmente pronta para rodar ao ser aberta nos óculos Meta Quest.