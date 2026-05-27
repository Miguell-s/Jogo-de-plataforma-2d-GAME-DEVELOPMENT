# Passo 5: Configurar o AudioManager

## O que é o AudioManager?
O AudioManager gerencia todos os sons do jogo:
- Música de fundo
- Efeitos sonoros (pulo, dano, coleta, etc.)

## Passos

1. **Crie o GameObject do AudioManager**
   - No Hierarchy Window, clique com o botão direito
   - Escolha **"Create Empty"**
   - Renomeie para **"AudioManager"**

2. **Adicione os Audio Sources**
   - Selecione o AudioManager
   - No Inspector, clique em **"Add Component"**
   - Pesquise por **"Audio Source"** e adicione **dois** deles!
   - Renomeie os Audio Sources no Inspector (para organizar):
     - Primeiro Audio Source: **"Music Source"**
     - Segundo Audio Source: **"SFX Source"**

3. **Configure os Audio Sources**
   - **Music Source**:
     - Marque a opção **"Loop"** (para a música repetir)
     - Deixe **"Play On Awake"** marcado
   - **SFX Source**:
     - Deixe **"Loop"** DESMARCADO
     - Deixe **"Play On Awake"** DESMARCADO

4. **Adicione o script AudioManager**
   - Selecione o AudioManager
   - No Inspector, clique em **"Add Component"**
   - Pesquise por **"Audio Manager"** e selecione o script
   - Atribua os Audio Sources no Inspector:
     - **Music Source**: Arraste o "Music Source" para este campo
     - **Sfx Source**: Arraste o "SFX Source" para este campo

5. **Adicione sons (opcional, para teste)**
   - Você pode usar sons gratuitos de sites como:
     - Kenney: https://kenney.nl/assets?q=audio
     - OpenGameArt: https://opengameart.org
   - Baixe alguns sons e importe para a pasta Assets/Audio do seu projeto
   - Depois, arraste os arquivos de som para os campos correspondentes no AudioManager no Inspector

## Próximo Passo
Agora vamos configurar o UIManager e a interface! Vá para o arquivo **06-Configurar-UIManager.md**
