# Diseño de Reja Frontal de Seguridad en Primera Planta (ARC-01) — HOME PROJECT (Hito 8.4.3)

## 1. Objetivo Arquitectónico y Ubicación Obligatoria

En cumplimiento del requerimiento **ARC-01**, se diseñó e incorporó una **reja metálica contemporánea de seguridad exclusivamente en la primera planta (P1)** de la fachada frontal (Sur), protegiendo el pórtico de acceso peatonal situado a la izquierda del garaje y delante de la puerta principal de madera (`P1_M_Sur_Sala_Puerta1`) y del ventanal frontal de la sala (`P1_M_Sur_Sala_Win3_Glass`).

- **Restricción de altura y nivel verificada**: La reja se ubica estrictamente en **Planta 1** entre `Z = 0.00 m` y `Z = 2.10 m`. **No se instaló ninguna reja nueva en la terraza Roof Grill ni en la tercera altura.**
- **Respeto a linderos y espacio público**: Todo el conjunto se aloja dentro de la franja frontal del paramento (`X = 0.42 .. 4.38 m`, `Y = 0.00 .. 0.10 m`), sin invadir el andén público (`Anden_Frontal`, `Y = -1.50 .. 0.00 m`) y dejando completamente libre el acceso y operación del garaje frontal derecho (`X = 4.62 .. 7.72 m`).

---

## 2. Especificaciones Geométricas y Constructivas (Blender -> FBX -> Unity)

| Objeto en Blender (`14_Fachadas_Y_Vegetacion`) | Paquete FBX | Función Arquitectónica | Coordenadas Blender `X` [m] | Coordenadas Blender `Y` [m] | Coordenadas Blender `Z` [m] | Material |
|---|---|---|---:|---:|---:|---|
| `Fach_Porton_Peatonal_Puerta1` | `interactive_doors.fbx` | Hoja abatible de puerta peatonal de seguridad (`0.98 × 2.03 m`, pivote en `(0.62, 0.05, 0.02)`) con 20 lamas horizontales antiescalamiento y escudete de cerradura inteligente | `0.62 .. 1.60` | `0.025 .. 0.075` | `0.02 .. 2.05` | `MAT_reja_antracita` / `MAT_hvac_display` |
| `Reja_Frontal_P1_Poste_Izq` | `architecture.fbx` / `colliders.fbx` | Columna/jamba metálica izquierda de marco peatonal (`60 × 80 mm`) | `0.56 .. 0.62` | `0.01 .. 0.09` | `0.00 .. 2.10` | `MAT_reja_antracita` |
| `Reja_Frontal_P1_Poste_Jamba_Der` | `architecture.fbx` / `colliders.fbx` | Columna/jamba metálica derecha de cierre y recibidor de cerradura (`60 × 80 mm`) | `1.60 .. 1.66` | `0.01 .. 0.09` | `0.00 .. 2.10` | `MAT_reja_antracita` |
| `Reja_Frontal_P1_Poste_Intermedio_1` | `architecture.fbx` / `colliders.fbx` | Montante estructural intermedio sobre murete frontal (`60 × 80 mm`) | `2.52 .. 2.58` | `0.01 .. 0.09` | `1.01 .. 2.10` | `MAT_reja_antracita` |
| `Reja_Frontal_P1_Poste_Intermedio_2` | `architecture.fbx` / `colliders.fbx` | Montante estructural intermedio sobre murete frontal (`60 × 80 mm`) | `3.44 .. 3.50` | `0.01 .. 0.09` | `1.01 .. 2.10` | `MAT_reja_antracita` |
| `Reja_Frontal_P1_Poste_Der` | `architecture.fbx` / `colliders.fbx` | Montante derecho anclado al pilar central de piedra junto al garaje | `4.32 .. 4.38` | `0.01 .. 0.09` | `1.01 .. 2.10` | `MAT_reja_antracita` |
| `Reja_Frontal_P1_Dintel_Superior` | `architecture.fbx` / `colliders.fbx` | Viga dintel superior continua de arriostramiento (`3.96 m` de luz total) | `0.42 .. 4.38` | `0.01 .. 0.09` | `2.04 .. 2.10` | `MAT_reja_antracita` |
| `Reja_Frontal_P1_Lamas_Izq` | `architecture.fbx` / `colliders.fbx` | Panel fijo izquierdo de 11 lamas horizontales sobre murete izquierdo | `0.42 .. 0.56` | `0.02 .. 0.08` | `1.05 .. 2.02` | `MAT_reja_antracita` |
| `Reja_Frontal_P1_Lamas_Der` | `architecture.fbx` / `colliders.fbx` | Tres módulos fijos de 11 lamas horizontales (`52 mm` de altura, separación libre `34 mm` antiescalamiento) sobre murete derecho | `1.66 .. 4.32` | `0.02 .. 0.08` | `1.01 .. 2.02` | `MAT_reja_antracita` |
| `Reja_Frontal_P1_Anclajes` | `architecture.fbx` | Placas base de anclaje mecánico sobre remate de murete y anclajes laterales a pilares | `0.40 .. 4.39` | `0.00 .. 0.10` | `1.00 .. 2.06` | `MAT_reja_antracita` |
| `Reja_Frontal_P1_Cerradura_Smart` | `architecture.fbx` | Caja receptora de cerradura electromecánica inteligente en jamba derecha | `1.605 .. 1.655` | `-0.005 .. 0.105` | `1.02 .. 1.24` | `MAT_hvac_display` |

---

## 3. Criterios de Seguridad, Ventilación y Durabilidad Tropical

1. **Configuración antiescalamiento**: La separación libre vertical entre lamas horizontales (`34 mm`) impide introducir la punta del calzado para escalar, a la vez que incluye un perfil rigidizador vertical central en la hoja peatonal.
2. **Privacidad parcial, iluminación natural y ventilación cruzada**: El paso libre entre lamas permite el flujo constante de brisa hacia el pórtico y la ventana de la sala (`P1_M_Sur_Sala_Win3_Glass`) y conserva visibilidad controlada desde el interior hacia la calle.
3. **Coherencia estética y protección anticorrosiva conceptual**: El acabado `MAT_reja_antracita` (gris antracita mate metalizado, coherente con la estructura `MAT_pergola_antracita` de la pérgola solar) representa tubería estructural de acero galvanizado con recubrimiento electrostático en polvo poliéster para ambiente costero (Soledad, Atlántico).

---

## 4. Comportamiento Interactivo y Preparación Domótica en Unity

- **Interacción con tecla `E`**: `Fach_Porton_Peatonal_Puerta1` cuenta con el componente `InteractiveDoor` y pivote verificado en `(0.62, 0.05, 0.02)` (tolerancia `< 0.02 m`), abriendo hacia el interior del pórtico (`88°`) sin invadir el andén exterior ni obstaculizar la puerta principal (`P1_M_Sur_Sala_Puerta1` situada a `Y = 1.675 m`).
- **Protección contra cierre sobre el jugador (`IsPlayerBlockingDoorway`)**: Si el jugador se encuentra dentro del vano de la reja (`X_unity ∈ [-1.75, -0.45]`, `Z_unity ∈ [-0.48, 0.42]`), `InteractiveDoor.Toggle()` y `SetOpen(false)` bloquean el cierre y activan `LastCloseBlockedByPlayer = true`, impidiendo atrapar o empujar la cápsula del jugador.
- **Identificador domótico preparado**: El componente registra `SmartDeviceId = "GATE_P1_FRONT_SECURITY"` (incluido en `docs/SMART_DEVICE_CATALOG.json` como `SmartDeviceType.SecurityLock`), listo para vincular control de acceso biométrico/remoto en los hitos de seguridad residencial.
- **Visibilidad dual**: Permanece visible y con colisiones activas tanto en **`ArchitectureOnly`** como en **`FullFurnished`**.
