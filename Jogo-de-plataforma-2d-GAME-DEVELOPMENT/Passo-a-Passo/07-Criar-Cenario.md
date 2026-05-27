# Passo 7: Criar o Cenário (Plataformas, Piso)

## Passos

1. **Crie o piso (Ground)**
   - No Hierarchy, clique com o botão direito → **"Create Empty"**
   - Renomeie para **"Ground"**
   - Adicione um **SpriteRenderer** e um **BoxCollider2D**
   - Selecione um sprite para o piso (ou use um quadrado colorido para teste)
   - Redimensione o BoxCollider2D para cobrir toda a área do piso
   - No Inspector, no menu **"Layer"**, selecione **"Ground"** (a Layer que criamos no Passo 3!)

2. **Crie plataformas**
   - Repita o processo para criar plataformas:
     - Crie um GameObject vazio
     - Adicione SpriteRenderer e BoxCollider2D
     - Atribua a Layer "Ground"
     - Posicione-as no cenário para o jogador pular

3. **Crie paredes para wall climb/wall jump**
   - Crie GameObjects para as paredes
   - Adicione SpriteRenderer e BoxCollider2D
   - Atribua a Layer **"Wall"**
   - Posicione-as no cenário

4. **Posicione o Player**
   - Selecione o Player no Hierarchy
   - Mova-o para cima do piso, para que ele não caia quando o jogo iniciar!

## Próximo Passo
Agora vamos adicionar o Parallax Background! Vá para o arquivo **08-Configurar-Parallax-Background.md**
