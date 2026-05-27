# Relatório Teórico - Jogo de Plataforma 2D - Tema Medieval (Cavaleiros)

## 1. Introdução

Este relatório descreve o desenvolvimento de um jogo de plataforma 2D completo com tema medieval de cavaleiros, utilizando a engine Unity e a linguagem de programação C#. O jogo apresenta parallax background (plano de fundo que sempre muda), mecânicas modernas, design de níveis progressivo e interface de usuário intuitiva, adequado para apresentação acadêmica e portfólio.

## 2. Conceitos de Jogos Plataforma 2D

Jogos de plataforma são um gênero de jogos eletrônicos caracterizados por focar em saltos entre plataformas, evitação de obstáculos e coleta de itens. Os principais elementos deste gênero incluem:

- **Movimento do jogador**: Andar, correr, pular
- **Obstáculos**: Plataformas, espinhos, armadilhas
- **Inimigos**: Personagens controlados por IA que patrulham ou atacam o jogador
- **Coletáveis**: Itens que aumentam a pontuação ou restauram vida
- **Checkpoints**: Pontos de salvamento progressivo

## 3. Design de Níveis

O design de níveis é um aspecto crucial do desenvolvimento de jogos de plataforma. Para este projeto, foram planejadas entre 3 e 5 fases com aumento gradual de dificuldade. Cada fase deve introduzir uma nova mecânica ao jogador, seguindo o princípio de "ensinar pelo jogo".

Elementos de design de níveis:
- Plataformas móveis
- Armadilhas e espinhos
- Áreas secretas
- Coletáveis distribuídos estrategicamente
- Checkpoints posicionados em pontos chave

## 4. Game Loop

O Game Loop é o ciclo principal de qualquer jogo eletrônico, responsável por:

1. **Processar entrada do usuário**: Ler teclado, mouse ou controle
2. **Atualizar estado do jogo**: Mover personagens, verificar colisões, atualizar física
3. **Renderizar gráficos**: Desenhar sprites, animações e interface na tela
4. **Repetir**: Voltar ao passo 1

No Unity, este ciclo é implementado através dos métodos `Update()` e `FixedUpdate()`.

## 5. Física 2D

A Unity utiliza um sistema de física 2D baseado em Rigidbody2D e Colliders. Para o jogador:

- **Rigidbody2D**: Controla a física do personagem (gravidade, velocidade)
- **BoxCollider2D**: Detecta colisões com plataformas e inimigos
- **OverlapCircle**: Verifica se o jogador está no chão
- **Raycast**: Detecta contato com paredes para wall slide e wall climb

## 6. HUD e Interface de Usuário

A Interface de Usuário (UI) e o HUD (Heads-Up Display) são essenciais para fornecer feedback ao jogador. Elementos implementados:

- **Vida**: Número de vidas restantes
- **Pontuação**: Pontos acumulados
- **Coletáveis**: Quantidade de itens coletados
- **Tempo**: Tempo decorrido na fase
- **Menus**: Tela inicial, pause, game over e vitória

## 7. Feedback Visual e Áudio

O feedback é crucial para a experiência do jogador. Foram implementados:

- **Partículas**: Efeitos ao coletar itens
- **Screen Shake**: Treme a tela ao sofrer dano
- **Animações**: Transições suaves entre estados do jogador
- **Sons**: Efeitos para pulo, dano, coleta, vitória, morte e botões UI

## 8. Programação em C#

Foram criados scripts organizados em módulos:

### PlayerController.cs
Gerencia o movimento do jogador, pulo, double jump, wall slide e wall climb.

### GameManager.cs
Controla o estado global do jogo (vidas, pontuação, checkpoints, game over, vitória).

### UIManager.cs
Gerencia a interface de usuário e menus.

### AudioManager.cs
Responsável por reproduzir música de fundo e efeitos sonoros.

### EnemyAI.cs
Implementa a inteligência artificial dos inimigos (patrulha, detecção de colisão).

### CollectibleSystem.cs
Gerencia a coleta de itens (moedas, vida, chaves).

### LevelManager.cs
Controla o progresso da fase e checkpoints.

## 9. Uso da Unity

A Unity é uma engine de jogos multiplataforma que facilita o desenvolvimento 2D e 3D. Principais ferramentas utilizadas:

- **Inspector**: Configura componentes e propriedades
- **Hierarchy**: Organiza GameObjects na cena
- **Project Window**: Gerencia assets (scripts, sprites, áudios)
- **Animator Controller**: Cria máquinas de estado para animações
- **Build Settings**: Exporta o jogo para diferentes plataformas

## 10. Desenvolvimento do Projeto

Etapas do desenvolvimento:

1. Planejamento e definição de requisitos
2. Configuração do projeto Unity
3. Criação da estrutura de pastas
4. Implementação dos scripts em C#
5. Configuração do jogador e movimento
6. Criação de inimigos e coletáveis
7. Design de níveis
8. Implementação da UI e menus
9. Adição de áudio e feedback visual
10. Testes e ajustes
11. Preparação para builds

## 11. Dificuldades Encontradas e Soluções Aplicadas

### Dificuldade 1: Controle do Wall Jump
**Problema**: O jogador pulava na direção errada ao realizar wall jump.
**Solução**: Inverteu-se a direção do jogador ao detectar a parede e aplicou a força de pulo na direção oposta.

### Dificuldade 2: Sincronização de Animações
**Problema**: As animações não transicionavam suavemente entre estados.
**Solução**: Utilizou-se Animator Controller com parâmetros booleanos e floats para controlar as transições.

### Dificuldade 3: Persistência de Dados entre Cenas
**Problema**: O GameManager era reiniciado ao mudar de cena.
**Solução**: Implementou-se o padrão Singleton com `DontDestroyOnLoad()`.

## 12. Conclusão

O projeto resultou em um jogo de plataforma 2D completo, com mecânicas modernas, design profissional e código organizado. O jogo está pronto para apresentação acadêmica e inclusão em portfólio, demonstrando domínio de Unity, C#, física 2D, design de níveis e interface de usuário.

## 13. Referências

- Unity Documentation: https://docs.unity3d.com
- Kenney Assets: https://kenney.nl
- OpenGameArt: https://opengameart.org
- Itch.io: https://itch.io
