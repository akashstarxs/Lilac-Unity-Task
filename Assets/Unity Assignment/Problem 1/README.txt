Optimized Position Sync – Unity Assignment (Problem 1)

Name: Akash SK  Unity Version: 6000.2.7f2

Overview This project demonstrates a local simulation of optimized
position transfer between a Local Player and a Remote Player. No real
networking is used. A simulated server layer mimics client → server →
remote communication.

Key Points - Position data optimized from 96 bits (3 floats) to 48 bits
(3 ushorts) - Uses quantization to compress positions - Local and remote
players are fully decoupled - Communication routed through a
ServerSimulator - Remote player movement is smoothed using
interpolation - Positions are synced in local space

Controls W / A / S / D – Move Local Player

Debug Output Console prints: - Sent position - Data size in bits -
Received (decoded) position

Assumptions - Playable range: –50 to +50 units - Only position is
synchronized - Small precision loss is acceptable

Folder Assets/Problem_1/
