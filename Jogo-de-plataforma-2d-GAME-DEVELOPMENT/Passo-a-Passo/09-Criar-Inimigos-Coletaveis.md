# Passo 9: Criar Inimigos e Coletáveis

## A. Criar Inimigo - Cavaleiro Esqueleto

1. **Crie o GameObject**
   - No Hierarchy, clique com o botão direito → **"Create Empty"**
   - Renomeie para **"SkeletonKnight"**

2. **Adicione os componentes**
   - Selecione o SkeletonKnight
   - Adicione:
     - Rigidbody2D
     - BoxCollider2D
     - SpriteRenderer (adicione um sprite de cavaleiro esqueleto, ou quadrado colorido)
     - Animator
     - Script **SkeletonKnight**

3. **Crie os pontos de patrulha**
   - Crie dois GameObjects vazios:
     - **LeftPatrolPoint**: posicione à esquerda do inimigo
     - **RightPatrolPoint**: posicione à direita do inimigo
   - Certifique-se de que esses objetos NÃO são filhos do SkeletonKnight! (Arraste-os para fora no Hierarchy)

4. **Configure o script**
   - Selecione o SkeletonKnight
   - No Inspector, no script SkeletonKnight:
     - Arraste LeftPatrolPoint para o campo **Left Patrol Point**
     - Arraste RightPatrolPoint para o campo **Right Patrol Point**
     - Ajuste as outras configurações como quiser (velocidade, vida, etc.)

## B. Criar Coletáveis

1. **Crie um coletável**
   - No Hierarchy, clique com o botão direito → **"Create Empty"**
   - Renomeie para **"Coin"** (ou "Moeda")
   - Adicione:
     - CircleCollider2D (MARQUE A OPÇÃO **"Is Trigger"**!)
     - SpriteRenderer (adicione um sprite de moeda)
     - Script **CollectibleSystem**
   - No script CollectibleSystem, escolha o **Collectible Type** (ex: Coin)

2. **Duplique o coletável**
   - Selecione o Coin e pressione Ctrl+D para duplicar
   - Posicione os coletáveis pelo cenário!

## C. Criar Checkpoints

1. **Crie um checkpoint**
   - No Hierarchy, clique com o botão direito → **"Create Empty"**
   - Renomeie para **"Checkpoint"**
   - Adicione:
     - BoxCollider2D (MARQUE **"Is Trigger"**!)
     - SpriteRenderer
     - Animator
     - Script **Checkpoint**

2. **Posicione o checkpoint**
   - Coloque-o em um ponto estratégico da fase

## Próximo Passo
Agora vamos testar o jogo! Vá para o arquivo **10-Testar-Jogo.md**
