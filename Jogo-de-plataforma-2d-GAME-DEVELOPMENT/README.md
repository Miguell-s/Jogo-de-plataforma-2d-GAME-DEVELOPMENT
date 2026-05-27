# Jogo de Plataforma 2D - Tema Medieval (Cavaleiros)

Um jogo de plataforma 2D completo, desenvolvido em Unity, com tema medieval de cavaleiros, parallax background e mecânicas modernas e design profissional.

## Mecânicas Principais

### Movimento
- Andar
- Correr (Shift)
- Pular
- Double Jump (opcional)
- Escalar paredes/cordas (opcional)
- Wall Jump (opcional)
- Sistema de checkpoints

### Animações
- Idle
- Walk
- Run
- Jump
- Fall
- Climb
- Damage
- Death

### UI & HUD
- Vida
- Pontuação
- Quantidade de coletáveis
- Tempo de fase
- Menu inicial
- Menu pause
- Tela de Game Over
- Tela de Vitória

### Áudio
- Música de fundo
- Sons de pulo, dano, coleta, vitória, morte e botões UI

## Estrutura do Projeto

```
Assets/
├── Scripts/
│   ├── PlayerController.cs
│   ├── GameManager.cs
│   ├── UIManager.cs
│   ├── AudioManager.cs
│   ├── EnemyAI.cs
│   ├── CollectibleSystem.cs
│   ├── LevelManager.cs
│   ├── Checkpoint.cs
│   ├── ParallaxBackground.cs
│   └── SkeletonKnight.cs
├── Sprites/
│   ├── Medieval/
│   │   ├── Knight/
│   │   ├── Enemies/
│   │   ├── Platforms/
│   │   └── Backgrounds/
├── Animations/
├── Audio/
├── Prefabs/
├── Scenes/
├── UI/
└── Materials/
```

## Como Configurar na Unity

### 1. Criar o Projeto
1. Abra o Unity Hub
2. Clique em "New Project"
3. Selecione "2D Core"
4. Nomeie o projeto e escolha a pasta
5. Clique em "Create Project"

### 2. Importar os Scripts
1. Copie a pasta `Assets/Scripts` para o seu projeto Unity
2. O Unity irá compilar os scripts automaticamente

### 3. Configurar o Player
1. Crie um GameObject vazio e nomeie-o "Player"
2. Adicione os componentes:
   - Rigidbody2D (Gravity Scale = 3)
   - BoxCollider2D
   - SpriteRenderer
   - Animator
   - PlayerController (script)
3. Crie dois objetos filhos: "GroundCheck" e "WallCheck"
4. Posicione "GroundCheck" abaixo do player
5. Posicione "WallCheck" na lateral do player
6. No PlayerController, atribua:
   - groundCheck → objeto "GroundCheck"
   - wallCheck → objeto "WallCheck"
   - groundLayer → Layer "Ground"
   - wallLayer → Layer "Wall"

### 4. Criar o GameManager
1. Crie um GameObject vazio e nomeie-o "GameManager"
2. Adicione o script GameManager
3. Marque a Tag como "GameManager"

### 5. Criar o AudioManager
1. Crie um GameObject vazio e nomeie-o "AudioManager"
2. Adicione o script AudioManager
3. Adicione dois AudioSource components
4. Atribua os Audio Clips no Inspector

### 6. Criar o UIManager
1. Crie um Canvas
2. Crie os elementos de UI (Texts para HUD, Menus)
3. Crie um GameObject vazio e nomeie-o "UIManager"
4. Adicione o script UIManager
5. Atribua os elementos de UI no Inspector

### 7. Criar Inimigos
1. Crie um GameObject para o inimigo
2. Adicione:
   - Rigidbody2D
   - BoxCollider2D
   - SpriteRenderer
   - Animator
   - EnemyAI (script)
3. Crie dois Empty Objects: "LeftPoint" e "RightPoint" para patrulha
4. Atribua no EnemyAI

### 8. Criar Coletáveis
1. Crie um GameObject para o coletável
2. Adicione:
   - CircleCollider2D (marque "Is Trigger")
   - SpriteRenderer
   - CollectibleSystem (script)
3. Escolha o tipo de coletável no Inspector

### 9. Criar Checkpoints
1. Crie um GameObject para o checkpoint
2. Adicione:
   - BoxCollider2D (marque "Is Trigger")
   - SpriteRenderer
   - Animator
   - Checkpoint (script)

### 10. Configurar Parallax Background (Plano de fundo que sempre muda)
1. Crie um GameObject para cada camada do fundo (ex: "BackgroundLayer1", "BackgroundLayer2", "BackgroundLayer3")
2. Para cada camada:
   - Adicione um SpriteRenderer com o sprite do fundo medieval (ex: montanhas, castelo, floresta)
   - Adicione o script ParallaxBackground
   - Configure o "parallaxEffectMultiplier":
     - Camada mais distante: 0.1 - 0.3
     - Camada do meio: 0.4 - 0.6
     - Camada mais próxima: 0.7 - 0.9
3. Posicione as camadas em ordem de distância (mais distante primeiro)

### 11. Criar Inimigo Medieval - Cavaleiro Esqueleto
1. Crie um GameObject e nomeie-o "SkeletonKnight"
2. Adicione:
   - Rigidbody2D
   - BoxCollider2D
   - SpriteRenderer (com sprite de cavaleiro esqueleto)
   - Animator
   - SkeletonKnight (script)
3. Crie dois Empty Objects: "LeftPatrolPoint" e "RightPatrolPoint"
4. Atribua os pontos no SkeletonKnight no Inspector

## Controles

| Ação | Tecla |
|------|-------|
| Andar | A / D ou Setas |
| Correr | Shift + Andar |
| Pular | Espaço |
| Pause | Escape |

## Como Exportar

### Build para Windows
1. Vá para File → Build Settings
2. Selecione "PC, Mac & Linux Standalone"
3. Escolha "Windows" como Target Platform
4. Clique em "Switch Platform"
5. Clique em "Build" ou "Build And Run"

### Build para WebGL
1. Vá para File → Build Settings
2. Selecione "WebGL"
3. Clique em "Switch Platform"
4. Vá para Player Settings → Other Settings
   - Disable "Auto Graphics API"
   - Adicione "WebGL 2.0"
5. Vá para Player Settings → Publishing Settings
   - Configure a compression (Brotli ou Gzip)
6. Clique em "Build"

## Como Publicar no GitHub

1. Crie um repositório no GitHub
2. No terminal, navegue até a pasta do projeto
3. Execute:
   ```bash
   git init
   git add .
   git commit -m "Initial commit"
   git branch -M main
   git remote add origin https://github.com/SEU-USER/SEU-REPO.git
   git push -u origin main
   ```

## Como Publicar WebGL Online

Você pode usar plataformas como:
- **itch.io**: Faça upload do build WebGL
- **GitHub Pages**: Hospede o build no repositório
- **Netlify/Vercel**: Faça deploy do build

## Créditos dos Assets

- Sprites: Kenney Assets (https://kenney.nl)
- Áudio: OpenGameArt (https://opengameart.org)
- Outros: Itch.io (https://itch.io)

## Tecnologias Utilizadas

- Unity 2022.3 LTS
- C#
- Rigidbody2D
- Animator Controller
- UI System

## Licença

Este projeto é para fins educacionais e de portfólio.
