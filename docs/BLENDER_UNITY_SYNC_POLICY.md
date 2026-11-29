# Política Permanente de Sincronización Blender–Unity — HOME PROJECT (Hito 8.4.3)

## 1. Principio Rector: Blender como Fuente Única de Verdad Arquitectónica

En **HOME PROJECT**, el archivo maestro de **Blender** (`models/HOME_PROJECT_HITO_<version>.blend`) es la **fuente única de verdad arquitectónica, geométrica y espacial**. **Unity 6 URP** actúa como motor de simulación interactiva, física, domótica y recorrido en tiempo real, pero **nunca sustituye los entregables visuales de Blender Cycles ni puede contener geometría arquitectónica que no exista en Blender**.

> [!IMPORTANT]
> **Prohibición de divergencias**: Ninguna modificación arquitectónica, estructural, de mobiliario fijo, vegetación, carpintería metálica o instalaciones puede crearse únicamente dentro de la escena de Unity.

---

## 2. Los 8 Pasos Obligatorios ante Cualquier Modificación Arquitectónica

Toda intervención que modifique la geometría, distribución, materiales o apariencia arquitectónica del proyecto debe actualizar obligatoriamente, en orden secuencial, los siguientes **8 artefactos**:

1. **Modelo Maestro Blender (`models/HOME_PROJECT_HITO_<X>.blend`)**:
   - Conservar las colecciones canónicas (`05_Andenes_Publicos`, `06_Calles`, `07_Propuesta_Primera_Planta`, `08_Propuesta_Segunda_Planta`, `09_Estructura_Conceptual`, `10_Vehiculos`, `11_Mobiliario`, `14_Fachadas_Y_Vegetacion`, `16_Instalaciones_Domotica`, `17_Contexto_Urbano`, `18_Camaras_Arquitectonicas`).
2. **Scripts Reproducibles de Construcción (`scripts/build_hito_<X>.py`)**:
   - Todo cambio geométrico debe estar codificado de forma determinista y reproducible en Python (`bpy` / `bmesh`).
3. **Manifiestos Geométricos y de Materiales (`exports/unity/` y `unity/Assets/HomeProject/Settings/`)**:
   - Regenerar `blender_reference_manifest.json`, `doors_pivots_manifest.json` y `blender_materials_detail.json`.
4. **Exportaciones FBX Verificadas (`scripts/export_unity_<X>.py`)**:
   - Exportar los 6 paquetes (`colliders.fbx`, `architecture.fbx`, `furniture.fbx`, `interactive_doors.fbx`, `installations.fbx`, `urban_context.fbx`) y verificar su reimportación (`mesh_match: true`, `dims_match: true` con tolerancia `<= 0.02 m`).
5. **Escena Unity Reconstruida (`Tools/Home Project/Run Full Pipeline`)**:
   - Reimportar FBX, reconstruir materiales URP Lit (`UrpMaterialBuilderService`) y actualizar `Assets/HomeProject/Scenes/HomeProject_Main.unity` (`SceneBuilderService`).
6. **Renders Arquitectónicos Afectados (`renders/hito_<X>/blender/` y `renders/hito_<X>/unity/`)**:
   - Regenerar en **Blender Cycles (4K `3840 × 2160`, AgX, GPU OPTIX)** todas las vistas exteriores, interiores, plantas e isométricas afectadas, manteniéndolas estrictamente separadas de las capturas en tiempo real de **Unity URP** y registrando su hash `SHA256` en `RENDER_MANIFEST.json`.
7. **Validaciones Automatizadas y Pruebas (`validation/HITO_<X>_*.json`)**:
   - Ejecutar validación geométrica en Blender, validación estructural/dimensional en Unity (`0` errores, tolerancia `0.02 m`), pruebas EditMode, pruebas PlayMode (recorrido autónomo continuo por las 18 zonas sin teletransportes), pruebas negativas y benchmarks de rendimiento en **QHD (`2560 × 1440`)** y **4K (`3840 × 2160`)**.
8. **Documentación Técnica y Reportes (`docs/`)**:
   - Actualizar los documentos de diseño, arquitectura de software, catálogos JSON (`SMART_DEVICE_CATALOG.json`) y reporte de hito.

---

## 3. Excepción para Hitos Exclusivamente de Software

Los hitos cuya naturaleza sea **exclusivamente de software o lógica de simulación en Unity** (sin modificar mallas, posiciones, materiales ni apariencia arquitectónica) **no necesitan regenerar todos los renders 4K de Blender Cycles**, siempre que la validación dimensional (`SceneValidatorService.ValidateCurrentScene`) confirme `0` diferencias (`dimensional_checks_failed == 0`) frente al `blender_reference_manifest.json` vigente.
