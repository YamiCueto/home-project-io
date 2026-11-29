# Guía de Contribución y Regla Permanente de Sincronización — HOME PROJECT

## 1. Regla Permanente de Sincronización Blender–Unity

**Blender constituye la fuente principal de verdad arquitectónica y geométrica de HOME PROJECT.** Unity 6 URP no sustituye el modelo maestro `.blend` ni los entregables visuales fotorrealistas de Blender Cycles. No se permiten divergencias geométricas entre Blender y Unity.

Toda modificación arquitectónica deberá actualizar obligatoriamente los siguientes ocho entregables:

1. **Modelo Blender** (`models/HOME_PROJECT_HITO_<version>.blend`).
2. **Scripts reproducibles de construcción** (`scripts/build_hito_<version>.py`).
3. **Manifiestos geométricos** (`exports/unity/blender_reference_manifest.json`, `doors_pivots_manifest.json`, `blender_materials_detail.json`).
4. **Exportaciones FBX** (`scripts/export_unity_<version>.py` con verificación de reimportación `mesh_match: true` y `dims_match: true`).
5. **Escena Unity** (`Assets/HomeProject/Scenes/HomeProject_Main.unity` reconstruida mediante `Tools/Home Project/Run Full Pipeline`).
6. **Renders arquitectónicos afectados** (`renders/hito_<version>/blender/` en Blender Cycles 4K `3840 × 2160` y `renders/hito_<version>/unity/` en Unity URP, registrados con hash `SHA256` en `docs/RENDER_MANIFEST.json`).
7. **Validaciones** (`validation/HITO_<version>_VALIDATION.json`, `NEGATIVE_TESTS.json`, `NAVIGATION_TRACE.json`, `PERFORMANCE_QHD.json` y `PERFORMANCE_4K.json`).
8. **Documentación** (`docs/` y reportes técnicos del hito).

### Excepción para hitos exclusivamente de software

Los hitos exclusivamente de software (lógica domótica, controladores, UI o persistencia) no necesitan regenerar todos los renders de Blender Cycles si no modifican la geometría, materiales o apariencia arquitectónica, siempre que la validación dimensional Blender–Unity confirme `0` discrepancias.

---

## 2. Estándares de Código y Validación

- **Cero comentarios en código**: Mantener todos los archivos de código fuente libres de comentarios.
- **Integridad física y espacial**: No reducir la cápsula del jugador (`r = 0.30 m, h = 1.80 m`), no desactivar colliders arquitectónicos y no usar teletransportes intermedios durante el recorrido autónomo de las 18 zonas.
- **Control de versiones**: Trabajar en ramas `feature/hito-*` creadas desde `develop`, publicar binarios mediante **Git LFS** y abrir Pull Request hacia `develop` sin modificar directamente `main` ni fusionar la PR automáticamente.
