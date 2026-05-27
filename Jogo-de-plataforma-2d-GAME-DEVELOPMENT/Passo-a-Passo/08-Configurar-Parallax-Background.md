# Passo 8: Configurar o Parallax Background (Plano de fundo que sempre muda)

## O que é Parallax?
Parallax é um efeito visual onde camadas de fundo se movem em velocidades diferentes, criando uma sensação de profundidade!

## Passos

1. **Crie as camadas do fundo**
   Vamos criar 3 camadas para o efeito:
   - **Camada 1 (mais distante)**: Montanhas ou céu
   - **Camada 2 (meio)**: Castelo ou floresta
   - **Camada 3 (mais próxima)**: Árvores ou arbustos
   
   Para cada camada:
   - No Hierarchy, clique com o botão direito → **"Create Empty"**
   - Renomeie para **"BackgroundLayer1"**, **"BackgroundLayer2"**, **"BackgroundLayer3"**
   - Adicione um **SpriteRenderer**
   - Adicione um sprite de fundo medieval (ou use um quadrado colorido para teste)
   - Altere a **Order in Layer** no SpriteRenderer para que as camadas fiquem na ordem correta (Layer1 = -10, Layer2 = -5, Layer3 = 0)
   - Redimensione o sprite para cobrir toda a tela

2. **Adicione o script ParallaxBackground**
   Para cada camada:
   - Selecione a camada
   - Adicione o script **ParallaxBackground**
   - Configure o **Parallax Effect Multiplier**:
     - BackgroundLayer1 (mais distante): 0.2
     - BackgroundLayer2 (meio): 0.5
     - BackgroundLayer3 (mais próxima): 0.8

3. **Duplique os sprites para preencher a tela**
   Para que o fundo se repita sem espaços:
   - Selecione a camada
   - Duplique o sprite (Ctrl+D)
   - Posicione a duplicata ao lado do original, para cobrir a largura da tela duas vezes
   - Isso garante que o fundo se repita continuamente enquanto o jogador anda!

## Próximo Passo
Agora vamos criar inimigos e coletáveis! Vá para o arquivo **09-Criar-Inimigos-Coletaveis.md**
