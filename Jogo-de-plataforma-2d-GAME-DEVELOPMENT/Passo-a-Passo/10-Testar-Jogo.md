# Passo 10: Testar o Jogo!

## Controles
| Ação | Tecla |
|------|-------|
| Andar | A / D ou Setas Esquerda/Direita |
| Correr | Shift (segure) + Andar |
| Pular | Barra de Espaço |
| Pausar | Escape |

## Como Testar

1. **Salve a cena**
   - Vá para o menu **File → Save** (ou pressione Ctrl+S)
   - Nomeie a cena como **"Level1"** e salve na pasta Assets/Scenes

2. **Clique no botão Play**
   - No topo da janela do Unity, clique no botão **Play** (triângulo azul)
   - O jogo iniciará no Game Window

3. **Teste as mecânicas**
   - Ande com A/D ou setas
   - Pule com espaço
   - Tente correr com Shift
   - Colete moedas
   - Teste os checkpoints
   - Verifique o parallax background se movendo

4. **Parar o jogo**
   - Clique novamente no botão Play para parar

## Se algo der errado...

- **Player cai pelo chão**: Verifique se o piso tem a Layer "Ground" e se o GroundCheck está posicionado corretamente
- **Player não pula**: Verifique se o GroundCheck está funcionando e se a Layer está correta
- **Nenhum som**: Verifique se o AudioManager está configurado e se os Audio Clips estão atribuídos

## Parabéns!
Se você chegou até aqui, o jogo está funcionando! 🎉

Agora você pode:
- Adicionar mais níveis
- Melhorar os gráficos
- Adicionar mais inimigos
- Exportar o jogo para Windows ou WebGL!
