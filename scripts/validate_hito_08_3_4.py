import json
import math
from pathlib import Path
import bpy
from mathutils import Vector


def bbox_world(obj):
    pts = [obj.matrix_world @ Vector(c) for c in obj.bound_box]
    return (
        min(p.x for p in pts), max(p.x for p in pts),
        min(p.y for p in pts), max(p.y for p in pts),
        min(p.z for p in pts), max(p.z for p in pts),
    )


def boxes_overlap(a, b, tol=0.01):
    return (
        a[0] < b[1] - tol and a[1] > b[0] + tol
        and a[2] < b[3] - tol and a[3] > b[2] + tol
        and a[4] < b[5] - tol and a[5] > b[4] + tol
    )


def render_cam(out_path, loc, target, lens=26.0, samples=32, night=False):
    scene = bpy.context.scene
    scene.render.engine = "CYCLES"
    scene.cycles.samples = samples
    scene.render.resolution_x = 1280
    scene.render.resolution_y = 720
    sun = bpy.data.objects.get("Sun") or next((o for o in bpy.data.objects if o.type == "LIGHT" and o.data.type == "SUN"), None)
    prev_energy = sun.data.energy if sun else None
    if sun and night:
        sun.data.energy = 0.08
    cam_data = bpy.data.cameras.new("_TMP_CAM_08_3_4")
    cam_data.lens = lens
    cam_obj = bpy.data.objects.new("_TMP_CAM_08_3_4", cam_data)
    scene.collection.objects.link(cam_obj)
    cam_obj.location = Vector(loc)
    cam_obj.rotation_euler = (Vector(target) - cam_obj.location).to_track_quat("-Z", "Y").to_euler()
    prev = scene.camera
    scene.camera = cam_obj
    scene.render.filepath = str(out_path)
    bpy.ops.render.render(write_still=True)
    scene.camera = prev
    if sun and prev_energy is not None:
        sun.data.energy = prev_energy
    bpy.data.objects.remove(cam_obj, do_unlink=True)
    bpy.data.cameras.remove(cam_data)


def main():
    root = Path(__file__).resolve().parent.parent
    blend_path = root / "models" / "HOME_PROJECT_HITO_08_3_4.blend"
    out_dir = root / "renders" / "hito_08_3_4"
    out_dir.mkdir(parents=True, exist_ok=True)
    bpy.ops.wm.open_mainfile(filepath=str(blend_path))

    panels = sorted([o for o in bpy.data.objects if o.type == "MESH" and o.name.startswith("Solar_Panel_")], key=lambda x: x.name)
    pergola_cols = [o for o in bpy.data.objects if o.type == "MESH" and o.name.startswith("Pergola_Columna_")]
    pergola_beams = [o for o in bpy.data.objects if o.type == "MESH" and o.name.startswith("Pergola_Viga_")]
    outdoor_hvac = [bpy.data.objects.get(f"HVAC_Outdoor_AC_{k}") for k in ("P1_01", "P1_02", "P2_01", "P2_02", "P2_03")]
    indoor_hvac = [bpy.data.objects.get(f"HVAC_Indoor_AC_{k}") for k in ("P1_01", "P1_02", "P2_01", "P2_02", "P2_03")]
    screen_objs = [o for o in bpy.data.objects if o.type == "MESH" and o.name.startswith("Pantalla_HVAC_")]

    min_beam_z = min(bbox_world(b)[4] for b in pergola_beams) if pergola_beams else 0.0
    clear_height = round(min_beam_z - 5.91, 3)

    cond_boxes = [bbox_world(o) for o in outdoor_hvac if o is not None]
    hvac_overlaps = 0
    min_cond_gap = 99.0
    for i in range(len(cond_boxes)):
        for j in range(i + 1, len(cond_boxes)):
            if boxes_overlap(cond_boxes[i], cond_boxes[j]):
                hvac_overlaps += 1
            gap_x = max(0.0, max(cond_boxes[i][0] - cond_boxes[j][1], cond_boxes[j][0] - cond_boxes[i][1]))
            min_cond_gap = min(min_cond_gap, gap_x)

    panel_min_y = min(bbox_world(p)[2] for p in panels) if panels else 0.0
    panel_max_y = max(bbox_world(p)[3] for p in panels) if panels else 0.0
    screen_min_y = min(bbox_world(s)[2] for s in screen_objs) if screen_objs else 0.0
    no_shadow_from_hvac_screen = screen_min_y > panel_max_y + 0.50

    checks = {
        "solar_panel_count": len(panels),
        "solar_kwp": round(len(panels) * 0.55, 2),
        "pergola_columns": len(pergola_cols),
        "pergola_clear_height_m": clear_height,
        "outdoor_hvac_count": sum(1 for o in outdoor_hvac if o is not None),
        "indoor_hvac_count": sum(1 for o in indoor_hvac if o is not None),
        "hvac_overlaps": hvac_overlaps,
        "min_condenser_gap_m": round(min_cond_gap, 3),
        "hvac_screen_present": len(screen_objs) > 0,
        "no_shadow_from_hvac_screen": no_shadow_from_hvac_screen,
        "roof_grill_present": bpy.data.objects.get("Parrilla_Roof_Grill_Base") is not None and bpy.data.objects.get("Meson_Terraza_Fijo") is not None,
        "inverter_and_batteries_present": bpy.data.objects.get("Inst_Inversor_Hibrido") is not None and bpy.data.objects.get("Inst_Banco_Baterias") is not None,
        "retractable_stair_preserved": bpy.data.objects.get("Esc_Techo_Tramo_1") is not None and bpy.data.objects.get("Escotilla_Techo_Cordel") is not None,
        "all_passed": False,
    }
    checks["all_passed"] = (
        checks["solar_panel_count"] == 14
        and 2.60 <= checks["pergola_clear_height_m"] <= 2.85
        and checks["outdoor_hvac_count"] == 5
        and checks["indoor_hvac_count"] == 5
        and checks["hvac_overlaps"] == 0
        and checks["min_condenser_gap_m"] >= 0.20
        and checks["hvac_screen_present"]
        and checks["no_shadow_from_hvac_screen"]
        and checks["roof_grill_present"]
        and checks["inverter_and_batteries_present"]
        and checks["retractable_stair_preserved"]
    )

    tree_lods = [o for o in bpy.data.objects if o.type == "MESH" and o.name.startswith("Arbol_Tropical_") and "_LOD" in o.name]
    for o in tree_lods:
        if not o.name.endswith("_LOD0"):
            o.hide_render = True

    render_cam(out_dir / "BLENDER_AERIAL_ROOFTOP.png", (12.5, -4.5, 13.5), (3.8, 4.8, 6.8), lens=26.0)
    render_cam(out_dir / "BLENDER_PERGOLA_TOP.png", (4.0, -3.2, 13.0), (3.8, 3.6, 8.6), lens=28.0)
    render_cam(out_dir / "BLENDER_FACHADA_ACTUALIZADA.png", (-6.2, -10.2, 4.8), (3.6, 2.0, 4.8), lens=26.0)
    render_cam(out_dir / "BLENDER_NOCTURNA_CONCEPTUAL.png", (10.5, -3.5, 10.2), (3.6, 3.8, 6.8), lens=26.0, night=True)

    (root / "validation" / "HITO_08_3_4_BLENDER_VALIDATION.json").write_text(json.dumps(checks, indent=2), encoding="utf-8")
    print("VALIDATE_08_3_4:", json.dumps(checks))


if __name__ == "__main__":
    main()
