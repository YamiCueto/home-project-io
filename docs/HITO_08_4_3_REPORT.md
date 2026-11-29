# Hito 8.4.3 — Climatización inteligente y refinamiento arquitectónico

## Entrega consolidada

Se integran cinco equipos inverter, simulación térmica independiente por ambiente, control mural con E, consignas de temperatura, modos y ventilación, potencia eléctrica, energía acumulada, escenarios y persistencia. La reja frontal conserva apertura/cierre con E y protección contra cierre sobre el jugador. La cápsula conserva radio 0,30 m y altura 1,80 m; los colliders arquitectónicos permanecen activos.

La pérgola completa 15 módulos de 550 Wp en una matriz 3 × 5: **8,25 kWp**. El modelo maestro es `models/HOME_PROJECT_HITO_08_4_3.blend`. La distribución, apoyos y holguras se documentan en [la actualización solar](HITO_08_4_3_SOLAR_UPDATE.md). No se inicia el Hito 8.4.4.

## Conteo domótico

`SmartDeviceRegistry` contiene **24 dispositivos: 19 circuitos de iluminación y 5 sistemas HVAC**. El catálogo describe **25 elementos**, al incluir la reja `GATE_P1_FRONT_SECURITY`, que funciona mediante `InteractiveDoor` y no implementa el registro domótico. Sus comandos son de interacción local; no se atribuye consumo eléctrico simulado a esa reja ni integración remota terminada.

## Consolidación y correcciones

Se conservaron los cambios locales de ambos agentes. Se detuvo únicamente el render redundante de fondo PID 9012, manteniendo la instancia Blender interactiva. Los renders definitivos se generaron secuencialmente después de resolver la concurrencia.

La revisión visual detectó mobiliario oculto y dos encuadres interiores obstruidos. Se habilitó la presentación amoblada para las vistas correspondientes y se corrigieron las cámaras del baño social y vestidor. Las plantas sin mobiliario conservan su finalidad arquitectónica.

La carga de persistencia ahora sincroniza la temperatura recuperada del dispositivo HVAC con el estado de su habitación, evitando que el siguiente frame la sustituya por la temperatura anterior del simulador. La regresión modifica la temperatura entre guardar/cargar y verifica temperatura y energía recuperadas.

Los benchmarks QHD y 4K renderizan a resoluciones explícitas de 2560 × 1440 y 3840 × 2160 con MSAA 4x, 20 frames de calentamiento y 80 muestras. Miden intervalos de frame dentro del editor, incluidos sus costes; no son mediciones de GPU aislada ni de una aplicación standalone. La medición del recorrido se identifica separadamente con su resolución real.

## Evidencias finales

Los resultados definitivos se conservan en `validation/HITO_08_4_3_EDITMODE_RESULTS.json`, `HITO_08_4_3_PLAYMODE_RESULTS.json`, `HITO_08_4_3_VALIDATION.json`, `HITO_08_4_3_NEGATIVE_TESTS.json`, `HITO_08_4_3_NAVIGATION_TRACE.json` y los informes `PERFORMANCE_QHD`, `PERFORMANCE_4K` y `PERFORMANCE_TOUR`.

Los seis paquetes FBX se exportan y reimportan con comparación de mallas y dimensiones (`exports/unity/fbx_reimport_verification_08_4_3.json`). Unity se reconstruye mediante `Tools/Home Project/Run Full Pipeline`.

Las imágenes Blender Cycles GPU/OptiX, AgX y denoising se guardan en `renders/hito_08_4_3/blender/` a 3840 × 2160. Las evidencias Unity independientes se guardan en `renders/hito_08_4_3/unity/`, con subcarpetas de navegación, cubierta e iluminación. `docs/RENDER_MANIFEST.json` registra dimensiones, motor, fecha de archivo, hashes SHA256 y archivo fuente. `scripts/finalize_hito_08_4_3.py` verifica hashes Blender y CRC de todos los PNG antes de escribir el manifiesto.

Los archivos modificados de hitos anteriores se preservan. Sus rutas históricas también eran destinos de las pruebas y validadores heredados; por ello, el QA de esta entrega debe utilizar las evidencias identificadas expresamente como Hito 8.4.3.

## Limitaciones y QA del propietario

Unity advierte que reduce la resolución de algunas sombras cuando todas las luces exceden el atlas de 2048 × 2048. Se conserva esta advertencia en los resultados de pruebas. La consola también contiene mensajes `NoSubscription` del generador AI de Unity, ajeno al pipeline de este hito.

El modelo térmico es una simulación interactiva simplificada, no un cálculo HVAC certificado. Las verificaciones geométricas no certifican cargas, viento, anclajes, instalación eléctrica ni acceso social definitivo a la cubierta. Esas limitaciones ya estaban presentes en el diseño conceptual.

La PR se entrega contra `develop` para QA manual del propietario, sin fusionar. Revisar las vistas diurnas/nocturnas, los controles HVAC, la reja y el acceso a cubierta antes de integrar.
