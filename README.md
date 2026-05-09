# Primeiro Jogo Teste (Godot)

Este é um projeto simples criado na engine **Godot** usando **C#** (`Godot 4.6 / Forward Plus`).
O objetivo principal foi testar a criação de um jogo onde o jogador clica em um alvo, e este realiza algumas ações em resposta.

## 🎯 Como funciona

- O jogador precisa **clicar no alvo** (um `Area2D` com script anexado).
- Quando o alvo é clicado com o **botão esquerdo do mouse**:
  - Um som é reproduzido (`confirmation_003.ogg`), usando um `AudioStreamPlayer`.
  - A posição do alvo é **randomizada**, fazendo-o pular para um local aleatório dentro dos limites da tela.

## 🚀 Tecnologias e Funcionalidades Utilizadas
- **Godot Engine** (versão 4.6 ou superior)
- Linguagem **C#** para scripting.
- Tratamento de entrada (`_InputEvent`) para detectar cliques do mouse.
- Reprodução dinâmica de áudio (`AudioStreamPlayer`).
- Instanciação e randomização de posições com `Godot.GD.Randf()` com base no tamanho da tela (`GetViewportRect().Size`).

## 📁 Arquivos Principais

- `Alvo.cs`: Contém toda a lógica principal, onde o áudio é inicializado, toca ao clicar, e a posição do alvo é alterada.
- `project.godot`: Configuração principal do projeto, nome e versão do motor.
- `node_2d.tscn`: Cena principal (Main Scene).

## 🎮 Como executar
1. Abra o Godot Engine.
2. Importe a pasta deste projeto (`PrimeiroJogoTeste`).
3. Dê Build no projeto C# se o Godot solicitar.
4. Aperte o botão "Play" (ou `F5`) para rodar o jogo e divirta-se clicando!
