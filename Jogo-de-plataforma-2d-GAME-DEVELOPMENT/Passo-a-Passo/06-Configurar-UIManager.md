# Passo 6: Configurar o UIManager e a Interface

## Passos

1. **Crie um Canvas**
   - No Hierarchy Window, clique com o botão direito
   - Escolha **"UI" → "Canvas"**
   - O Unity criará automaticamente um Canvas e um EventSystem

2. **Crie os elementos do HUD**
   Vamos criar os textos para o HUD:
   - **Texto de Vidas**:
     - Clique com o botão direito no Canvas → **"UI" → "Text"**
     - Renomeie para **"LivesText"**
     - Posicione no canto superior esquerdo
     - No Inspector, altere o texto para **"Vidas: 3"**
   - **Texto de Pontuação**:
     - Clique com o botão direito no Canvas → **"UI" → "Text"**
     - Renomeie para **"ScoreText"**
     - Posicione no canto superior direito
     - Altere o texto para **"Pontuação: 0"**
   - **Texto de Coletáveis**:
     - Clique com o botão direito no Canvas → **"UI" → "Text"**
     - Renomeie para **"CollectiblesText"**
     - Posicione abaixo do ScoreText
     - Altere o texto para **"Coletáveis: 0"**
   - **Texto de Tempo**:
     - Clique com o botão direito no Canvas → **"UI" → "Text"**
     - Renomeie para **"TimeText"**
     - Posicione abaixo do LivesText
     - Altere o texto para **"Tempo: 00:00"**

3. **Crie o Menu Inicial**
   - Crie um GameObject vazio como filho do Canvas e renomeie para **"MainMenu"**
   - Adicione um **"Panel"** (UI → Panel) como filho do MainMenu para o fundo
   - Adicione um **"Text"** para o título ("Jogo de Plataforma Medieval")
   - Adicione dois **"Buttons"**:
     - Botão "Iniciar Jogo"
     - Botão "Sair"

4. **Crie os outros menus**
   Repita o processo para criar:
   - **PauseMenu**: Botões "Continuar", "Reiniciar", "Sair"
   - **GameOverScreen**: Texto "Game Over" e botão "Reiniciar"
   - **VictoryScreen**: Texto "Vitória!" e botão "Próxima Fase" / "Reiniciar"

5. **Crie o UIManager**
   - No Hierarchy, clique com o botão direito → **"Create Empty"**
   - Renomeie para **"UIManager"**
   - Adicione o script **UIManager**
   - No Inspector, atribua todos os elementos de UI que você criou:
     - Lives Text → LivesText
     - Score Text → ScoreText
     - Collectibles Text → CollectiblesText
     - Time Text → TimeText
     - Main Menu → MainMenu
     - Pause Menu → PauseMenu
     - Game Over Screen → GameOverScreen
     - Victory Screen → VictoryScreen
     - Hud → (crie um GameObject vazio chamado "Hud" e coloque todos os textos do HUD como filho dele, depois arraste para cá)

6. **Conecte os botões**
   - Selecione o botão "Iniciar Jogo" no MainMenu
   - No Inspector, na seção **"Button"**, clique no **"+"** no canto inferior direito do **"On Click ()"**
   - Arraste o UIManager para o campo vazio
   - No menu dropdown, escolha **UIManager → OnStartButtonClicked**
   - Repita para os outros botões, conectando-os aos métodos correspondentes do UIManager

## Próximo Passo
Agora vamos criar as plataformas e o cenário! Vá para o arquivo **07-Criar-Cenario.md**
