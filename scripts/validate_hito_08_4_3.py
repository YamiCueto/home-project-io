import hashlib
import json
import time
import runpy
from pathlib import Path
import bpy
from mathutils import Vector


BASE_COMMIT = "07e8296423705c274b69e03712b7880b7a7f3e2d"


def bbox_world(obj):
    pts = [obj.matrix_world @ Vector(c) for c in obj.bound_box]
    return (
        min(p.x for p in pts), max(p.x for p in pts),
        min(p.y for p in pts), max(p.y for p in pts),
        min(p.z for p in pts), max(p.z for p in pts),
    )


def sha256_file(path):
    h = hashlib.sha256()
    with open(path, "rb") as f:
        while True:
            chunk = f.read(65536)
            if not chunk:
                break
            h.update(chunk)
    return h.hexdigest()


def configure_cycles_gpu(rx=3840, ry=2160, samples=28):
    scene = bpy.context.scene
    scene.render.engine = "CYCLES"
    prefs = bpy.context.preferences.addons["cycles"].preferences
    prefs.compute_device_type = "OPTIX"
    prefs.get_devices()
    gpu_name = "GPU"
    for d in prefs.devices:
        d.use = (d.type in ("OPTIX", "CUDA"))
        if d.type == "OPTIX":
            gpu_name = d.name
    scene.cycles.device = "GPU"
    scene.cycles.samples = samples
    scene.cycles.use_adaptive_sampling = True
    scene.cycles.adaptive_threshold = 0.05
    scene.cycles.max_bounces = 6
    scene.cycles.diffuse_bounces = 2
    scene.cycles.glossy_bounces = 2
    scene.cycles.transmission_bounces = 4
    scene.cycles.transparent_max_bounces = 8
    scene.cycles.use_denoising = True
    scene.cycles.denoiser = "OPTIX"
    scene.view_settings.view_transform = "AgX"
    scene.render.resolution_x = rx
    scene.render.resolution_y = ry
    scene.render.resolution_percentage = 100
    scene.render.image_settings.media_type = "IMAGE"
    scene.render.image_settings.file_format = "PNG"
    return gpu_name


def set_lighting_mode(night=False, exposure=0.0):
    scene = bpy.context.scene
    scene.view_settings.exposure = exposure
    sun = bpy.data.objects.get("Sun") or next((o for o in bpy.data.objects if o.type == "LIGHT" and o.data.type == "SUN"), None)
    if sun:
        sun.data.energy = 0.06 if night else 3.2
    world = scene.world
    if world and world.use_nodes and world.node_tree:
        bg = next((n for n in world.node_tree.nodes if n.type == "BACKGROUND"), None)
        if bg:
            bg.inputs["Strength"].default_value = 0.08 if night else 1.0
    m_diff = bpy.data.materials.get("MAT_luminaria_difusor")
    if m_diff and m_diff.use_nodes:
        bsdf = m_diff.node_tree.nodes.get("Principled BSDF")
        if bsdf and "Emission Strength" in bsdf.inputs:
            bsdf.inputs["Emission Color"].default_value = (1.0, 0.92, 0.76, 1.0)
            bsdf.inputs["Emission Strength"].default_value = 6.5 if night else 1.2


def main():
    root = Path(__file__).resolve().parent.parent
    blend_path = root / "models" / "HOME_PROJECT_HITO_08_4_3.blend"
    out_dir = root / "renders" / "hito_08_4_3" / "blender"
    out_dir.mkdir(parents=True, exist_ok=True)
    test_prev = out_dir / "_test_preview.png"
    if test_prev.exists():
        test_prev.unlink()

    bpy.ops.wm.open_mainfile(filepath=str(blend_path))
    builder = runpy.run_path(str(root / "scripts" / "build_hito_08_4_3.py"), run_name="presentation")
    builder["build_reusable_architectural_cameras"]()
    builder["configure_furnished_presentation"]()

    gate_door = bpy.data.objects.get("Fach_Porton_Peatonal_Puerta1")
    gate_fixed = [o for o in bpy.data.objects if o.type == "MESH" and o.name.startswith("Reja_Frontal_P1_")]
    gate_all = ([gate_door] if gate_door else []) + gate_fixed
    gate_boxes = [bbox_world(o) for o in gate_all]
    gate_min_x = min(b[0] for b in gate_boxes) if gate_boxes else 0.0
    gate_max_x = max(b[1] for b in gate_boxes) if gate_boxes else 0.0
    gate_min_y = min(b[2] for b in gate_boxes) if gate_boxes else 0.0
    gate_max_y = max(b[3] for b in gate_boxes) if gate_boxes else 0.0
    gate_max_z = max(b[5] for b in gate_boxes) if gate_boxes else 0.0

    hvac_ids = ("P1_01", "P1_02", "P2_01", "P2_02", "P2_03")
    evaps = [bpy.data.objects.get(f"HVAC_Indoor_AC_{k}") for k in hvac_ids]
    conds = [bpy.data.objects.get(f"HVAC_Outdoor_AC_{k}") for k in hvac_ids]
    ctrls = [bpy.data.objects.get(f"HVAC_Control_AC_{k}") for k in hvac_ids]
    flaps = [bpy.data.objects.get(f"HVAC_Indoor_AC_{k}_Aleta") for k in hvac_ids]
    disps = [bpy.data.objects.get(f"HVAC_Indoor_AC_{k}_Display") for k in hvac_ids]
    fans = [bpy.data.objects.get(f"HVAC_Outdoor_AC_{k}_Ventilador") for k in hvac_ids]

    lums = [o for o in bpy.data.objects if o.type == "MESH" and o.name.startswith("Lum_")]
    switches = [o for o in bpy.data.objects if o.type == "MESH" and o.name.startswith("Switch_")]
    panels = [o for o in bpy.data.objects if o.type == "MESH" and o.name.startswith("Solar_Panel_")]
    cams = [o for o in bpy.data.objects if o.type == "CAMERA" and o.name.startswith("Cam_H843_")]

    tree_areas = {}
    for tn in ("Arbol_Tropical_01_LOD0", "Arbol_Tropical_02_LOD0", "Arbol_Tropical_03_LOD0"):
        tobj = bpy.data.objects.get(tn)
        if tobj:
            area = sum(
                p.area for p in tobj.data.polygons
                if p.material_index < len(tobj.data.materials)
                and tobj.data.materials[p.material_index]
                and "leaves" in tobj.data.materials[p.material_index].name
            )
            tree_areas[tn] = round(area, 2)

    panel_boxes = {o.name: bbox_world(o) for o in panels}
    panel_dims = sorted({(round(b[1] - b[0], 2), round(b[3] - b[2], 2)) for b in panel_boxes.values()})
    panel_names = sorted(panel_boxes.keys())
    panel_overlaps = 0
    for i in range(len(panel_names)):
        for j in range(i + 1, len(panel_names)):
            a = panel_boxes[panel_names[i]]
            b = panel_boxes[panel_names[j]]
            if a[0] < b[1] - 0.005 and a[1] > b[0] + 0.005 and a[2] < b[3] - 0.005 and a[3] > b[2] + 0.005 and a[4] < b[5] - 0.005 and a[5] > b[4] + 0.005:
                panel_overlaps += 1
    p15 = bpy.data.objects.get("Solar_Panel_15")
    hatch_guards = [o for o in bpy.data.objects if o.type == "MESH" and (o.name.startswith("Baranda_Escotilla_") or o.name.startswith("Escotilla_Techo_"))]
    hatch_top = max(bbox_world(o)[5] for o in hatch_guards) if hatch_guards else 0.0
    p15_box = bbox_world(p15) if p15 else (0, 0, 0, 0, 0, 0)
    p15_clearance_over_hatch = round(p15_box[4] - hatch_top, 3)
    cond_objs = [bpy.data.objects.get(f"HVAC_Outdoor_AC_{k}") for k in hvac_ids]
    cond_boxes_w = [bbox_world(o) for o in cond_objs if o is not None]
    p15_hvac_conflict = any(
        p15_box[0] < c[1] and p15_box[1] > c[0] and p15_box[2] < c[3] and p15_box[3] > c[2] and p15_box[4] < c[5]
        for c in cond_boxes_w
    )
    p15_col = bpy.data.objects.get("Pergola_Columna_3_3")
    p15_col_box = bbox_world(p15_col) if p15_col else (0, 0, 0, 0, 0, 0)
    hatch_open = [o for o in bpy.data.objects if o.name in ("Escotilla_Techo_Marco", "Baranda_Escotilla_Este")]
    col_to_hatch_gap = min((p15_col_box[0] - bbox_world(o)[1]) for o in hatch_open) if hatch_open and p15_col else 0.0
    drain = bpy.data.objects.get("Cubierta_Canal_Drenaje")
    col_to_drain_gap = round(bbox_world(drain)[0] - p15_col_box[1], 3) if drain and p15_col else 0.0
    pv_checks = {
        "panel_count": len(panels),
        "module_wp": 550.0,
        "total_wp": 550.0 * len(panels),
        "total_kwp": round(0.55 * len(panels), 3),
        "matrix": "3x5",
        "unique_panel_footprints_m": [list(d) for d in panel_dims],
        "panel_overlaps": panel_overlaps,
        "panel_15_present": p15 is not None,
        "panel_15_clearance_above_hatch_guard_m": p15_clearance_over_hatch,
        "panel_15_hvac_condenser_conflict": p15_hvac_conflict,
        "new_column_to_hatch_guard_gap_m": round(col_to_hatch_gap, 3),
        "new_column_to_drain_channel_gap_m": col_to_drain_gap,
        "hatch_opening_unobstructed": p15_clearance_over_hatch >= 1.5,
    }

    checks = {
        "blend_file": "models/HOME_PROJECT_HITO_08_4_3.blend",
        "base_commit": BASE_COMMIT,
        "photovoltaic": pv_checks,
        "front_security_gate": {
            "door_present": gate_door is not None,
            "fixed_elements_count": len(gate_fixed),
            "x_span_m": [round(gate_min_x, 3), round(gate_max_x, 3)],
            "y_span_m": [round(gate_min_y, 3), round(gate_max_y, 3)],
            "max_height_z_m": round(gate_max_z, 3),
            "p1_only_verified": 1.80 <= gate_max_z <= 2.15,
            "within_property_limits": gate_min_y >= -0.02 and gate_max_x <= 4.40,
            "garage_clear": gate_max_x <= 4.40,
        },
        "hvac_system": {
            "evaporators_count": sum(1 for x in evaps if x is not None),
            "condensers_count": sum(1 for x in conds if x is not None),
            "wall_controllers_count": sum(1 for x in ctrls if x is not None),
            "animated_flaps_count": sum(1 for x in flaps if x is not None),
            "digital_displays_count": sum(1 for x in disps if x is not None),
            "animated_fans_count": sum(1 for x in fans if x is not None),
        },
        "smart_lighting_count": len(lums),
        "smart_switches_count": len(switches),
        "solar_panels_count": len(panels),
        "reusable_cameras_count": len(cams),
        "tropical_trees_leaf_area_m2": tree_areas,
        "all_passed": False,
    }
    checks["all_passed"] = (
        checks["front_security_gate"]["door_present"]
        and checks["front_security_gate"]["fixed_elements_count"] >= 9
        and checks["front_security_gate"]["p1_only_verified"]
        and checks["front_security_gate"]["within_property_limits"]
        and checks["front_security_gate"]["garage_clear"]
        and checks["hvac_system"]["evaporators_count"] == 5
        and checks["hvac_system"]["condensers_count"] == 5
        and checks["hvac_system"]["wall_controllers_count"] == 5
        and checks["hvac_system"]["animated_flaps_count"] == 5
        and checks["hvac_system"]["digital_displays_count"] == 5
        and checks["hvac_system"]["animated_fans_count"] == 5
        and checks["smart_lighting_count"] == 19
        and checks["smart_switches_count"] == 19
        and checks["solar_panels_count"] == 15
        and pv_checks["total_kwp"] == 8.25
        and len(panel_dims) == 1
        and pv_checks["panel_overlaps"] == 0
        and pv_checks["panel_15_present"]
        and not pv_checks["panel_15_hvac_condenser_conflict"]
        and pv_checks["hatch_opening_unobstructed"]
        and pv_checks["new_column_to_hatch_guard_gap_m"] >= 0.30
        and pv_checks["new_column_to_drain_channel_gap_m"] >= 0.10
        and checks["reusable_cameras_count"] == 25
        and all(a >= 40.0 for a in tree_areas.values())
    )

    for o in bpy.data.objects:
        if o.type == "MESH" and o.name.startswith("Arbol_Tropical_") and "_LOD" in o.name:
            o.hide_render = not o.name.endswith("_LOD0")
        elif o.name.startswith("Lindero_"):
            o.hide_render = True

    gpu_name = configure_cycles_gpu(3840, 2160, samples=24)

    render_plan = [
        ("01_EXT_FACHADA_FRONTAL_DIURNA.png", "Cam_H843_01_Fachada_Diurna", False, 0.0, "FULL"),
        ("02_EXT_FACHADA_FRONTAL_NOCTURNA.png", "Cam_H843_02_Fachada_Nocturna", True, 0.35, "FULL"),
        ("03_EXT_ESQUINA_DIURNA.png", "Cam_H843_03_Esquina_Diurna", False, 0.0, "FULL"),
        ("04_EXT_ESQUINA_NOCTURNA.png", "Cam_H843_04_Esquina_Nocturna", True, 0.35, "FULL"),
        ("05_EXT_AEREA_GENERAL.png", "Cam_H843_05_Aerea_General", False, 0.0, "FULL"),
        ("06_EXT_AEREA_PERGOLA_FV.png", "Cam_H843_06_Aerea_Pergola_FV", False, 0.0, "FULL"),
        ("07_EXT_TERRAZA_ROOF_GRILL.png", "Cam_H843_07_Terraza_Roof_Grill", False, 0.1, "FULL"),
        ("08_EXT_ZONA_TECNICA_HVAC.png", "Cam_H843_08_Zona_Tecnica_HVAC", False, 0.0, "FULL"),
        ("09_INT_SALA_HALL_BIENVENIDA.png", "Cam_H843_09_Sala_Hall", False, 0.35, "FULL"),
        ("10_INT_COCINA_COMEDOR.png", "Cam_H843_10_Cocina_Comedor", False, 0.35, "FULL"),
        ("11_INT_BANO_SOCIAL.png", "Cam_H843_11_Bano_Social", False, 0.45, "FULL"),
        ("12_INT_HABITACION_HUESPEDES.png", "Cam_H843_12_Hab_Huespedes", False, 0.40, "FULL"),
        ("13_INT_ALCOBA_PRINCIPAL.png", "Cam_H843_13_Alcoba_Principal", False, 0.35, "FULL"),
        ("14_INT_VESTIER_PASO.png", "Cam_H843_14_Vestier_Paso", False, 0.45, "FULL"),
        ("15_INT_BANO_PRINCIPAL.png", "Cam_H843_15_Bano_Principal", False, 0.45, "FULL"),
        ("16_INT_HABITACION_HIJA_1.png", "Cam_H843_16_Hab_Hija_1", False, 0.35, "FULL"),
        ("17_INT_HABITACION_HIJA_2.png", "Cam_H843_17_Hab_Hija_2", False, 0.35, "FULL"),
        ("18_INT_CORREDOR_SUPERIOR.png", "Cam_H843_18_Corredor_Superior", False, 0.35, "FULL"),
        ("19_INT_ESCALERA.png", "Cam_H843_19_Escalera", False, 0.35, "FULL"),
        ("20_ARQ_PLANTA_1_SIN_MOBILIARIO.png", "Cam_H843_20_Planta_1", False, 0.15, "PLAN_P1_NO_FURN"),
        ("21_ARQ_PLANTA_2_SIN_MOBILIARIO.png", "Cam_H843_21_Planta_2", False, 0.15, "PLAN_P2_NO_FURN"),
        ("22_ARQ_PLANTA_CUBIERTA.png", "Cam_H843_22_Planta_Cubierta", False, 0.0, "FULL"),
        ("23_ARQ_ISOMETRICA_P1.png", "Cam_H843_23_Isometrica_P1", False, 0.10, "ISO_P1"),
        ("24_ARQ_ISOMETRICA_P2.png", "Cam_H843_24_Isometrica_P2", False, 0.10, "ISO_P2"),
        ("25_ARQ_ISOMETRICA_GENERAL.png", "Cam_H843_25_Isometrica_General", False, 0.0, "FULL"),
    ]

    mesh_objs = [o for o in bpy.data.objects if o.type == "MESH"]
    base_hide = {o.name: o.hide_render for o in mesh_objs}
    obj_min_z = {o.name: bbox_world(o)[4] for o in mesh_objs}
    furn_names = set(
        o.name for c in ("11_Mobiliario", "10_Vehiculos")
        if c in bpy.data.collections
        for o in bpy.data.collections[c].objects
    )

    render_records = []
    scene = bpy.context.scene

    for fname, cam_name, is_night, exp, vis_mode in render_plan:
        for o in mesh_objs:
            hr = base_hide[o.name]
            if not hr:
                if vis_mode == "PLAN_P1_NO_FURN":
                    if o.name in furn_names or obj_min_z[o.name] >= 2.55:
                        hr = True
                elif vis_mode == "PLAN_P2_NO_FURN":
                    if o.name in furn_names or obj_min_z[o.name] >= 5.45:
                        hr = True
                elif vis_mode == "ISO_P1":
                    if obj_min_z[o.name] >= 2.55:
                        hr = True
                elif vis_mode == "ISO_P2":
                    if obj_min_z[o.name] >= 5.45:
                        hr = True
            o.hide_render = hr

        set_lighting_mode(night=is_night, exposure=exp)
        cam_obj = bpy.data.objects.get(cam_name)
        scene.camera = cam_obj
        out_path = out_dir / fname
        scene.render.filepath = str(out_path)
        t0 = time.time()
        bpy.ops.render.render(write_still=True)
        dt = round(time.time() - t0, 2)
        render_records.append({
            "file": f"renders/hito_08_4_3/blender/{fname}",
            "camera": cam_name,
            "resolution": "3840x2160",
            "width": 3840,
            "height": 2160,
            "engine": f"Blender Cycles ({gpu_name}, OPTIX, AgX)",
            "source_file": "models/HOME_PROJECT_HITO_08_4_3.blend",
            "reference_commit": BASE_COMMIT,
            "render_seconds": dt,
            "sha256": sha256_file(out_path),
        })

    for o in mesh_objs:
        o.hide_render = base_hide[o.name]
    set_lighting_mode(night=False, exposure=0.0)
    scene.camera = bpy.data.objects.get("Cam_H843_03_Esquina_Diurna")
    bpy.ops.wm.save_as_mainfile(filepath=str(blend_path))

    checks["blender_renders_count"] = len(render_records)
    checks["blender_renders"] = render_records
    (root / "validation" / "HITO_08_4_3_BLENDER_VALIDATION.json").write_text(json.dumps(checks, indent=2), encoding="utf-8")
    print("VALIDATE_08_4_3_OK:", checks["all_passed"], "RENDERS:", len(render_records))


if __name__ == "__main__":
    main()
