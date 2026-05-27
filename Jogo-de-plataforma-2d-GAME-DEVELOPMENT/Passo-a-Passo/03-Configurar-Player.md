# Passo 3: Configurar o Player (Cavaleiro Medieval)

## Passos

1. **Crie o GameObject do Player**
   - No **Hierarchy Window** (lado esquerdo), clique com o botão direito
   - Escolha **"Create Empty"**
   - Renomeie o novo GameObject para **"Player"** (clique no nome no Hierarchy e digite o novo nome)

2. **Adicione os componentes básicos**
   - Selecione o GameObject "Player" no Hierarchy
   - No **Inspector Window** (lado direito), clique no botão **"Add Component"**
   - Pesquise e adicione os seguintes componentes, um por um:
     - **Rigidbody2D**
     - **BoxCollider2D**
     - **SpriteRenderer**
     - **Animator**

3. **Configure o Rigidbody2D**
   - Selecione o Player e vá para o componente Rigidbody2D no Inspector
   - Altere as configurações:
     - **Gravity Scale**: 3
     - **Constraints**: Marque a opção **"Freeze Rotation Z"** (isso evita que o player gire)

4. **Crie os objetos de verificação (GroundCheck e WallCheck)**
   - **GroundCheck**:
     - Clique com o botão direito no Player no Hierarchy
     - Escolha **"Create Empty"**
     - Renomeie para **"GroundCheck"**
     - Selecione o GroundCheck e, no Inspector, altere a **Position Y** para -0.5 (para ficar abaixo do player)
   - **WallCheck**:
     - Clique com o botão direito no Player no Hierarchy
     - Escolha **"Create Empty"**
     - Renomeie para **"WallCheck"**
     - Selecione o WallCheck e, no Inspector, altere a **Position X** para 0.5 (para ficar na lateral do player)

5. **Adicione o script PlayerController**
   - Selecione o Player no Hierarchy
   - No Inspector, clique em **"Add Component"**
   - Pesquise por **"Player Controller"** e selecione o script
   - Agora, atribua as referências no Inspector:
     - **Ground Check**: Arraste o objeto "GroundCheck" (filho do Player) para este campo
     - **Wall Check**: Arraste o objeto "WallCheck" (filho do Player) para este campo
     - **Ground Layer**: Vamos criar essa Layer no próximo passo!

6. **Crie as Layers (Ground e Wall)**
   - No canto superior direito do Unity, clique no menu **"Layers"**
   - Escolha **"Edit Layers..."**
   - Na seção **"Sorting Layers"** ou **"Layers"**, clique em um slot vazio (ex: User Layer 8)
   - Nomeie-o **"Ground"**
   - Clique em outro slot vazio (ex: User Layer 9)
   - Nomeie-o **"Wall"**
   - Volte para o Player no Inspector e atribua:
     - **Ground Layer**: Selecione "Ground"
     - **Wall Layer**: Selecione "Wall"

7. **Adicione um sprite temporário (para teste)**
   - Se você ainda não tem sprites medievais, podemos usar um quadrado colorido para teste
   - Selecione o Player
   - No SpriteRenderer, clique na pequena bola ao lado de **"Sprite"**
   - Escolha **"Knob"** (ou qualquer sprite padrão do Unity)
   - Altere a cor no campo **"Color"** para algo legal (ex: azul para o cavaleiro)

## Próximo Passo
Agora vamos criar o GameManager! Vá para o arquivo **04-Configurar-GameManager.md**
