# Puentes (Hashi)

Juego de lógica **Hashiwokakero (Puentes)** para uso personal, inspirado en [hashimania.com](https://www.hashimania.com/) y desarrollado en **Unity `6000.7.1f1`**.

<p align="center">
  <img src="Assets/Textures/AppIcon.png" alt="Icono de Puentes" width="128" />
</p>

## Reglas del juego

* Conecta todas las **islas** mediante puentes rectos horizontales o verticales.
* El número de cada isla indica exactamente cuántos puentes deben conectarse a ella.
* Puede haber hasta **2 puentes paralelos** entre un mismo par de islas.
* Los puentes **no pueden cruzarse** ni pasar sobre otras islas.
* Al final, todas las islas deben formar **una única red conectada**.

## Características

* **4 dificultades** con generación procedural sin cruces y solución conectada garantizada:
  * **Fácil** (`7×7`), **Media** (`9×9`), **Difícil** (`11×11`), **Experto** (`13×13`).
* **3 modos de juego:**
  * **Clásico** — resuelve el tablero a tu ritmo.
  * **Reparación** — parte de una red ya empezada para completarla o corregirla.
  * **Contrarreloj** — encadena tableros con contador regresivo y racha.
* **Números codificados por color** (`1`–`8`) para diferenciar las islas de un vistazo; cambian a verde al completarse y a rojo si se exceden.
* **Puentes provisionales** (en ámbar y más finos) para probar hipótesis, con acciones rápidas para **Confirmar** o **Descartar** solo los provisionales.
* **Marcador de prohibido (`×`)** para señalar huecos donde sabes que no puede ir un puente.
* **Pistas lógicas en español**, deshacer/rehacer completo (incluye provisionales y marcas `×`) y **récords** por modo y dificultad en `PlayerPrefs`.
* **Sonidos procedurales y animaciones** (sin assets de audio externos): entrada escalonada de islas, estirado de puentes, ola de brillo que recorre la red final y confeti al ganar.
* **Dos temas visuales:** Oscuro (marino) y Claro (papel).
* **Semilla (`#seed`)** visible en la cabecera para identificar cada tablero.
* **Botón de salir** integrado para cerrar cómodamente la aplicación en builds de escritorio.

## Controles y atajos

| Acción | Ratón / Teclado |
|---|---|
| Añadir / ciclar puente (`0 → 1 → 2 → 0`) | **Clic izquierdo** en un hueco o **arrastrar** entre islas |
| Quitar / ciclar hacia atrás (`0 → 2 → 1 → 0`) | **Clic derecho** en un hueco |
| Marcar / quitar prohibido (`×`) | **`Ctrl` + clic izquierdo**, **clic central**, o modo **`X`** |
| Modo provisional puntual | Mantener **`Shift`** al poner un puente |
| Alternar modo provisional | **`P`** |
| Confirmar provisionales | **`Enter`** |
| Descartar provisionales | **`Retroceso` (`Backspace`)** |
| Deshacer / Rehacer | **`Z`** / **`Ctrl+Z`** · **`Y`** / **`Ctrl+Y`** |
| Pista | **`H`** |
| Reiniciar tablero | **`R`** |
| Nuevo puzle | **`N`** |
| Silenciar / activar sonido | **`M`** |
| Salir del juego | **`Esc`** (o botón **`Salir (Esc)`**) |

## Estructura del proyecto

```text
Assets/
├── Scenes/
│   └── Hashi.unity              # Única escena del juego (UI generada por código)
├── Scripts/Hashi/
│   ├── HashiModel.cs            # Modelo, reglas, cruces, conectividad y pistas
│   ├── HashiGenerator.cs        # Generador procedural por dificultad y modo
│   ├── HashiBoardView.cs        # Renderizado 2D, colores, entrada y animaciones
│   ├── HashiGameController.cs   # UI responsive, modos, atajos y guardado local
│   ├── HashiSprites.cs          # Sprites vectoriales procedurales en memoria
│   ├── HashiAudio.cs            # Síntesis procedural de efectos de sonido
│   ├── HashiConfetti.cs         # Confeti sutil en UGUI al completar un puzle
│   └── Editor/
│       └── HashiSceneBuilder.cs # Menú Puentes → Crear escena / Aplicar icono
└── Textures/
    └── AppIcon.png              # Icono de la aplicación (512×512)
```

## Cómo ejecutarlo en Unity

1. Abre la carpeta del proyecto en **Unity Hub** con la versión **`6000.7.1f1`** (el proyecto usa el nuevo **Input System** y URP).
2. Abre `Assets/Scenes/Hashi.unity`.
3. Pulsa **Play**.

*(Si algún día necesitas recrear la escena o reaplicar el icono, usa el menú **`Puentes`** en la barra superior de Unity.)*

## Exportación para Linux

1. En Unity, ve a **File → Build Profiles / Build Settings** y asegúrate de tener seleccionado **Linux (`StandaloneLinux64`)** con `Assets/Scenes/Hashi.unity` activa.
2. Compila hacia `Builds/Linux/Puentes.x86_64`.
3. Ejecútalo desde terminal:

```bash
./Builds/Linux/Puentes.x86_64
```
