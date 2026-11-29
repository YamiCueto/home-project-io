import json
import math
import shutil
from pathlib import Path
import bpy
import bmesh
from mathutils import Vector


def get_root():
    if bpy.data.filepath:
        p = Path(bpy.data.filepath).resolve()
        if p.parent.name == "models":
            return p.parent.parent
    return Path.cwd()


def remove_obj(name):
    obj = bpy.data.objects.get(name)
    if obj is not None:
        mesh = obj.data if obj.type == "MESH" else None
        bpy.data.objects.remove(obj, do_unlink=True)
        if mesh is not None and mesh.users == 0:
            bpy.data.meshes.remove(mesh)


def scene_stats(objs):
    meshes = [o for o in objs if o.type == "MESH"]
    tris = 0
    mats = set()
    xs, ys, zs = [], [], []
    for o in meshes:
        for p in o.data.polygons:
            tris += max(1, len(p.vertices) - 2)
        for m in o.data.materials:
            if m:
                mats.add(m.name)
        for c in o.bound_box:
            wc = o.matrix_world @ Vector(c)
            xs.append(wc.x)
            ys.append(wc.y)
            zs.append(wc.z)
    dims = [round(max(xs) - min(xs), 3), round(max(ys) - min(ys), 3), round(max(zs) - min(zs), 3)] if xs else [0, 0, 0]
    return {"meshes": len(meshes), "triangles": tris, "materials": len(mats), "dims_m": dims}


def export_fbx_group(filepath, objs):
    if not objs:
        return
    prev = [(o, o.hide_viewport) for o in objs]
    for o, _ in prev:
        o.hide_viewport = False
    with bpy.context.temp_override(selected_objects=objs, active_object=objs[0]):
        bpy.ops.export_scene.fbx(
            filepath=str(filepath),
            use_selection=True,
            apply_scale_options="FBX_SCALE_UNITS",
            axis_forward="-Z",
            axis_up="Y",
            object_types={"MESH"},
            mesh_smooth_type="FACE",
            path_mode="COPY",
            embed_textures=True,
        )
    for o, hv in prev:
        o.hide_viewport = hv


def update_materials_detail_json(out_dir, unity_home, used_mat_names):
    settings_mat_path = unity_home / "Settings" / "blender_materials_detail.json"
    existing = []
    if settings_mat_path.exists():
        existing = json.loads(settings_mat_path.read_text(encoding="utf-8"))
    by_name = {item["name"]: item for item in existing}

    for mname in sorted(used_mat_names):
        if not mname:
            continue
        mat = bpy.data.materials.get(mname)
        if mat is None:
            continue
        base_color = [0.8, 0.8, 0.8, 1.0]
        metallic = 0.0
        roughness = 0.5
        alpha = 1.0
        transmission = 0.0
        em_color = [1.0, 1.0, 1.0, 1.0]
        em_strength = 0.0
        if mat.use_nodes and mat.node_tree:
            bsdf = mat.node_tree.nodes.get("Principled BSDF")
            if bsdf:
                bc = bsdf.inputs["Base Color"].default_value
                base_color = [round(float(bc[0]), 4), round(float(bc[1]), 4), round(float(bc[2]), 4), round(float(bc[3]), 4)]
                metallic = round(float(bsdf.inputs["Metallic"].default_value), 4)
                roughness = round(float(bsdf.inputs["Roughness"].default_value), 4)
                if "Alpha" in bsdf.inputs:
                    alpha = round(float(bsdf.inputs["Alpha"].default_value), 4)
                if "Transmission Weight" in bsdf.inputs:
                    transmission = round(float(bsdf.inputs["Transmission Weight"].default_value), 4)
                if "Emission Color" in bsdf.inputs:
                    ec = bsdf.inputs["Emission Color"].default_value
                    em_color = [round(float(ec[0]), 4), round(float(ec[1]), 4), round(float(ec[2]), 4), round(float(ec[3]), 4)]
                if "Emission Strength" in bsdf.inputs:
                    em_strength = round(float(bsdf.inputs["Emission Strength"].default_value), 4)

        if mname not in by_name:
            by_name[mname] = {
                "name": mname,
                "textures": {},
                "base_color": base_color,
                "metallic": metallic,
                "roughness": roughness,
                "ior": 1.5,
                "alpha": alpha,
                "transmission": transmission,
                "emission_color": em_color,
                "emission_strength": em_strength,
            }
        else:
            if not by_name[mname].get("textures"):
                by_name[mname]["base_color"] = base_color
                by_name[mname]["metallic"] = metallic
                by_name[mname]["roughness"] = roughness
                by_name[mname]["emission_color"] = em_color
                by_name[mname]["emission_strength"] = em_strength

    updated_list = [by_name[k] for k in sorted(by_name.keys())]
    json_text = json.dumps(updated_list, indent=2)
    (out_dir / "blender_materials_detail.json").write_text(json_text, encoding="utf-8")
    settings_mat_path.write_text(json_text, encoding="utf-8")


def main():
    root = get_root()
    out_dir = root / "exports" / "unity"
    unity_home = root / "unity" / "Assets" / "HomeProject"
    out_dir.mkdir(parents=True, exist_ok=True)
    blend_path = root / "models" / "HOME_PROJECT_HITO_08_4_3.blend"
    bpy.ops.wm.open_mainfile(filepath=str(blend_path))

    for cname in ("Mobiliario", "Vehiculos", "Equipamiento", "Decoracion", "Instalaciones"):
        c = bpy.data.collections.get(cname)
        if c:
            c.hide_viewport = False

    arch_objs = []
    for cname in ("07_Propuesta_Primera_Planta", "08_Propuesta_Segunda_Planta", "09_Estructura_Conceptual", "14_Fachadas_Y_Vegetacion"):
        arch_objs.extend([o for o in bpy.data.collections[cname].objects if o.type == "MESH" and "_Puerta" not in o.name and "_Porton1" not in o.name])

    furn_objs = [o for o in list(bpy.data.collections["11_Mobiliario"].objects) + list(bpy.data.collections["10_Vehiculos"].objects) if o.type == "MESH"]
    door_objs = [o for o in bpy.data.objects if o.type == "MESH" and ("_Puerta" in o.name or "_Porton1" in o.name) and not o.name.startswith("Veh_")]
    inst_objs = [o for o in bpy.data.collections["16_Instalaciones_Domotica"].objects if o.type == "MESH"]
    urb_objs = []
    for cname in ("05_Andenes_Publicos", "06_Calles", "17_Contexto_Urbano"):
        urb_objs.extend([o for o in bpy.data.collections[cname].objects if o.type == "MESH"])

    door_pivots = []
    for d in sorted(door_objs, key=lambda x: x.name):
        pts = [d.matrix_world @ Vector(c) for c in d.bound_box]
        dims = [
            round(max(p.x for p in pts) - min(p.x for p in pts), 4),
            round(max(p.y for p in pts) - min(p.y for p in pts), 4),
            round(max(p.z for p in pts) - min(p.z for p in pts), 4),
        ]
        door_pivots.append({
            "name": d.name,
            "pivot_location_m": [round(d.location.x, 4), round(d.location.y, 4), round(d.location.z, 4)],
            "dimensions_m": dims,
        })
    (out_dir / "doors_pivots_manifest.json").write_text(json.dumps(door_pivots, indent=2), encoding="utf-8")

    exported_names = set(o.name for o in arch_objs + furn_objs + door_objs + inst_objs + urb_objs)
    used_mat_names = set()
    obj_records = []
    for obj in bpy.data.objects:
        if obj.type != "MESH" or obj.name not in exported_names:
            continue
        bbox_world = [obj.matrix_world @ Vector(c) for c in obj.bound_box]
        xs = [v.x for v in bbox_world]
        ys = [v.y for v in bbox_world]
        zs = [v.z for v in bbox_world]
        center_w = [(min(xs)+max(xs))*0.5, (min(ys)+max(ys))*0.5, (min(zs)+max(zs))*0.5]
        loc, rot, scale = obj.matrix_world.decompose()
        rot_euler_deg = [round(math.degrees(a), 3) for a in rot.to_euler("XYZ")]
        cols = [c.name for c in obj.users_collection]
        mats = [m.name if m else None for m in obj.data.materials]
        for mn in mats:
            if mn:
                used_mat_names.add(mn)
        tri_count = sum(max(0, len(p.vertices) - 2) for p in obj.data.polygons)
        obj_records.append({
            "name": obj.name,
            "collections": cols,
            "location_blender": [round(loc.x, 5), round(loc.y, 5), round(loc.z, 5)],
            "rotation_euler_deg_blender": rot_euler_deg,
            "scale_blender": [round(scale.x, 5), round(scale.y, 5), round(scale.z, 5)],
            "world_center_blender": [round(center_w[0], 5), round(center_w[1], 5), round(center_w[2], 5)],
            "world_min_blender": [round(min(xs), 5), round(min(ys), 5), round(min(zs), 5)],
            "world_max_blender": [round(max(xs), 5), round(max(ys), 5), round(max(zs), 5)],
            "size_blender": [round(max(xs)-min(xs), 5), round(max(ys)-min(ys), 5), round(max(zs)-min(zs), 5)],
            "triangles": tri_count,
            "materials": mats,
            "visible_viewport": not obj.hide_viewport,
            "visible_render": not obj.hide_render,
        })
    (out_dir / "blender_reference_manifest.json").write_text(json.dumps({"blend_file": str(blend_path), "objects": obj_records}, indent=2), encoding="utf-8")
    update_materials_detail_json(out_dir, unity_home, used_mat_names)

    col_temp = bpy.data.collections.new("_Temp_Colliders")
    bpy.context.scene.collection.children.link(col_temp)
    collider_objs = []
    for o in arch_objs:
        if "Esc_Techo_" not in o.name and "Escotilla_Techo_Compuerta" not in o.name and "Escotilla_Techo_Cordel" not in o.name and "Escotilla_Techo_Tirador" not in o.name and "Escotilla_Techo_Junta" not in o.name and any(k in o.name for k in ("_Piso_", "_S0", "_S2", "_S4", "_Sill", "P2_Losa_", "Cubierta_", "Fach_Murete_", "Reja_Frontal_P1_Poste_", "Reja_Frontal_P1_Dintel_", "Reja_Frontal_P1_Lamas_", "Esc_Baranda_", "Baranda_", "Pergola_Columna_", "Pantalla_HVAC_", "Meson_Terraza_", "Terraza_Piso_")):
            pts = [o.matrix_world @ Vector(c) for c in o.bound_box]
            x0, y0, z0 = min(p.x for p in pts), min(p.y for p in pts), min(p.z for p in pts)
            x1, y1, z1 = max(p.x for p in pts), max(p.y for p in pts), max(p.z for p in pts)
            mesh = bpy.data.meshes.new(f"COL_{o.name}")
            co = bpy.data.objects.new(f"COL_{o.name}", mesh)
            col_temp.objects.link(co)
            bm = bmesh.new()
            bmesh.ops.create_cube(bm, size=1.0)
            for v in bm.verts:
                v.co.x = v.co.x * (x1 - x0) + (x0 + x1) * 0.5
                v.co.y = v.co.y * (y1 - y0) + (y0 + y1) * 0.5
                v.co.z = v.co.z * (z1 - z0) + (z0 + z1) * 0.5
            bm.to_mesh(mesh)
            bm.free()
            collider_objs.append(co)

    packages = {
        "colliders.fbx": ([o.name for o in collider_objs], unity_home / "Colliders" / "colliders.fbx"),
        "architecture.fbx": ([o.name for o in arch_objs], unity_home / "Architecture" / "architecture.fbx"),
        "furniture.fbx": ([o.name for o in furn_objs], unity_home / "Furniture" / "furniture.fbx"),
        "interactive_doors.fbx": ([o.name for o in door_objs], unity_home / "Architecture" / "interactive_doors.fbx"),
        "installations.fbx": ([o.name for o in inst_objs], unity_home / "Installations" / "installations.fbx"),
        "urban_context.fbx": ([o.name for o in urb_objs], unity_home / "Environment" / "urban_context.fbx"),
    }

    verification = {}
    for fname, (obj_names, unity_dst) in packages.items():
        objs = [bpy.data.objects[n] for n in obj_names if n in bpy.data.objects]
        fbx_path = out_dir / fname
        export_fbx_group(fbx_path, objs)
        src_stats = scene_stats(objs)
        before_objs = set(bpy.data.objects)
        bpy.ops.import_scene.fbx(filepath=str(fbx_path))
        imp_all = [o for o in bpy.data.objects if o not in before_objs]
        imp_meshes = [o for o in imp_all if o.type == "MESH"]
        imp_stats = scene_stats(imp_meshes)
        verification[fname] = {
            "mesh_match": src_stats["meshes"] == imp_stats["meshes"],
            "dims_match": all(abs(src_stats["dims_m"][i] - imp_stats["dims_m"][i]) < 0.02 for i in range(3)),
            "meshes": src_stats["meshes"],
            "triangles": src_stats["triangles"],
        }
        for o in imp_all:
            remove_obj(o.name)
        unity_dst.parent.mkdir(parents=True, exist_ok=True)
        shutil.copy2(fbx_path, unity_dst)

    for o in collider_objs:
        remove_obj(o.name)
    if col_temp.name in bpy.data.collections:
        bpy.data.collections.remove(col_temp)

    shutil.copy2(out_dir / "doors_pivots_manifest.json", unity_home / "Settings" / "doors_pivots_manifest.json")
    shutil.copy2(out_dir / "blender_reference_manifest.json", unity_home / "Settings" / "blender_reference_manifest.json")
    (out_dir / "fbx_reimport_verification_08_4_3.json").write_text(json.dumps(verification, indent=2), encoding="utf-8")
    print("UNITY_08_4_3_EXPORT_OK:", json.dumps(verification))


if __name__ == "__main__":
    main()
