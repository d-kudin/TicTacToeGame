# Tic-Tac-Toe Game (Networked Console App)

This is a simple 2-player Tic-Tac-Toe game built in C# using TCP/IP communication over localhost. The game allows two players to play on a shared 3x3 board, communicating in real time through console applications.

## Features

- Two-player mode over network (client-server model)
- 3x3 board with alternating moves
  - Player 1 (X) - Server
  - Player 2 (O) - Client
- Input validation (range + empty fields)
- Win/draw detection
- Option to restart the game without reconnecting
- Communication via serialized board state (string)
- Pure console-based – no external libraries required

## Technologies

- **Language**: C# (.NET 9.0)
- **Environment**: Visual Studio 2022
- **Libraries**:
  - `System.Net.Sockets`
  - `System.Net`
  - `System.Text`
  - `System.Console`

## How to Run

1. Requirements:
   - Visual Studio 2022
   - .NET SDK 9.0 or newer

2. Project structure:
   - `Server` – server app (player 1)
   - `Client` – client app (player 2)

3. Run both in Visual Studio:
   - Open `TicTacToeGame.sln`
   - Right-click on solution → Properties → Startup Projects
   - Choose: Multiple startup projects → Set both to `Start`
   - Press **F5** to run

The server listens on `127.0.0.1:12345`. The client connects to the same.

## Notes

- At the end of each game, both players are asked if they want to play again.
- If only one confirms, the game ends on the other side.