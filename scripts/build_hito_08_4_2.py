from pathlib import Path
import bpy
import bmesh


def get_mat(name, color, metallic=0.0, roughness=0.5):
    mat = bpy.data.materials.get(name)
    if mat is None:
        mat = bpy.data.materials.new(name)
    mat.use_nodes = True
    bsdf = mat.node_tree.nodes.get("Principled BSDF")
    if bsdf:
        bsdf.inputs["Base Color"].default_value = color
        bsdf.inputs["Metallic"].default_value = metallic
        bsdf.inputs["Roughness"].default_value = roughness
    return mat


def remove_obj(name):
    obj = bpy.data.objects.get(name)
    if obj is not None:
        mesh = obj.data if obj.type == "MESH" else None
        bpy.data.objects.remove(obj, do_unlink=True)
        if mesh is not None and mesh.users == 0:
            bpy.data.meshes.remove(mesh)


def make_box(name, x0, x1, y0, y1, z0, z1, mat, collections):
    remove_obj(name)
    mesh = bpy.data.meshes.new(name)
    bm = bmesh.new()
    cx = (x0 + x1) * 0.5
    cy = (y0 + y1) * 0.5
    cz = (z0 + z1) * 0.5
    hx = (x1 - x0) * 0.5
    hy = (y1 - y0) * 0.5
    hz = (z1 - z0) * 0.5
    v = [
        bm.verts.new((-hx, -hy, -hz)),
        bm.verts.new((hx, -hy, -hz)),
        bm.verts.new((hx, hy, -hz)),
        bm.verts.new((-hx, hy, -hz)),
        bm.verts.new((-hx, -hy, hz)),
        bm.verts.new((hx, -hy, hz)),
        bm.verts.new((hx, hy, hz)),
        bm.verts.new((-hx, hy, hz)),
    ]
    for f in [(0, 3, 2, 1), (4, 5, 6, 7), (0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7)]:
        bm.faces.new([v[i] for i in f])
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(mesh)
    bm.free()
    obj = bpy.data.objects.new(name, mesh)
    obj.location = (cx, cy, cz)
    for col in collections:
        if col is not None and obj.name not in col.objects:
            col.objects.link(obj)
    if mat is not None:
        obj.data.materials.append(mat)
    return obj


def build_smart_lighting(c_inst):
    for o in list(bpy.data.objects):
        if o.name.startswith(("Lum_", "Switch_")):
            remove_obj(o.name)

    m_diffuser = get_mat("MAT_luminaria_difusor", (0.98, 0.95, 0.88, 1.0), metallic=0.0, roughness=0.22)
    m_switch = get_mat("MAT_switch_placa", (0.92, 0.93, 0.95, 1.0), metallic=0.10, roughness=0.30)

    cols = [c_inst]

    luminaires = [
        ("Lum_P1_Acceso_Peatonal", 1.12, 1.45, 2.66, 0.24, 0.24, 0.04),
        ("Lum_P1_Hall_Bienvenida", 1.25, 2.25, 2.67, 0.28, 0.28, 0.04),
        ("Lum_P1_Sala", 2.45, 3.35, 2.67, 0.45, 0.45, 0.04),
        ("Lum_P1_Garaje", 6.22, 2.40, 2.67, 0.30, 0.90, 0.04),
        ("Lum_P1_Comedor", 4.38, 6.93, 2.67, 0.40, 0.40, 0.04),
        ("Lum_P1_Cocina", 6.75, 6.93, 2.67, 0.35, 0.65, 0.04),
        ("Lum_P1_Bano_Social", 1.10, 6.40, 2.67, 0.26, 0.26, 0.04),
        ("Lum_P1_Habitacion_Huespedes", 2.33, 9.62, 2.67, 0.36, 0.36, 0.04),
        ("Lum_P1_Lavanderia_Patio", 6.22, 9.20, 2.67, 0.30, 0.60, 0.04),
        ("Lum_P1_P2_Escalera", 5.00, 5.22, 4.35, 0.28, 0.28, 0.05),
        ("Lum_P2_Corredor_Superior", 4.20, 6.15, 5.57, 0.32, 0.32, 0.04),
        ("Lum_P2_Habitacion_Principal", 2.33, 2.40, 5.57, 0.42, 0.42, 0.04),
        ("Lum_P2_Vestier", 5.32, 2.40, 5.57, 0.28, 0.28, 0.04),
        ("Lum_P2_Bano_Principal", 7.00, 2.40, 5.57, 0.30, 0.30, 0.04),
        ("Lum_P2_Habitacion_Hija_1", 2.05, 8.30, 5.57, 0.36, 0.36, 0.04),
        ("Lum_P2_Habitacion_Hija_2", 5.95, 8.30, 5.57, 0.36, 0.36, 0.04),
        ("Lum_P2_Bano_Compartido", 1.10, 5.70, 5.57, 0.26, 0.26, 0.04),
        ("Lum_P3_Terraza_Roof_Grill", 2.70, 3.25, 8.58, 0.35, 0.90, 0.04),
        ("Lum_P3_Zona_Tecnica", 2.60, 7.50, 7.18, 0.36, 0.14, 0.08),
    ]

    for name, cx, cy, cz, sx, sy, sz in luminaires:
        make_box(name, cx - sx * 0.5, cx + sx * 0.5, cy - sy * 0.5, cy + sy * 0.5, cz - sz * 0.5, cz + sz * 0.5, m_diffuser, cols)

    switches = [
        ("Switch_P1_Acceso_Peatonal", 1.78, 1.63, 1.20, 0.08, 0.03, 0.12),
        ("Switch_P1_Hall_Bienvenida", 1.78, 1.77, 1.20, 0.08, 0.03, 0.12),
        ("Switch_P1_Sala", 2.05, 1.77, 1.20, 0.08, 0.03, 0.12),
        ("Switch_P1_Garaje", 4.62, 3.42, 1.20, 0.03, 0.08, 0.12),
        ("Switch_P1_Comedor", 3.35, 5.75, 1.20, 0.08, 0.03, 0.12),
        ("Switch_P1_Cocina", 5.98, 8.03, 1.20, 0.08, 0.03, 0.12),
        ("Switch_P1_Bano_Social", 2.03, 6.25, 1.20, 0.03, 0.08, 0.12),
        ("Switch_P1_Habitacion_Huespedes", 3.25, 8.17, 1.20, 0.08, 0.03, 0.12),
        ("Switch_P1_Lavanderia_Patio", 6.02, 8.17, 1.20, 0.08, 0.03, 0.12),
        ("Switch_P1_Escalera", 3.05, 4.82, 1.20, 0.03, 0.08, 0.12),
        ("Switch_P2_Corredor_Superior", 3.98, 6.63, 4.10, 0.08, 0.03, 0.12),
        ("Switch_P2_Habitacion_Principal", 3.20, 4.63, 4.10, 0.08, 0.03, 0.12),
        ("Switch_P2_Vestier", 4.62, 3.70, 4.10, 0.03, 0.08, 0.12),
        ("Switch_P2_Bano_Principal", 6.17, 3.60, 4.10, 0.03, 0.08, 0.12),
        ("Switch_P2_Habitacion_Hija_1", 2.75, 6.77, 4.10, 0.08, 0.03, 0.12),
        ("Switch_P2_Habitacion_Hija_2", 5.20, 6.77, 4.10, 0.08, 0.03, 0.12),
        ("Switch_P2_Bano_Compartido", 2.03, 5.42, 4.10, 0.03, 0.08, 0.12),
        ("Switch_P3_Terraza_Roof_Grill", 5.03, 4.90, 7.05, 0.08, 0.04, 0.12),
        ("Switch_P3_Zona_Tecnica", 4.88, 7.42, 7.05, 0.08, 0.04, 0.12),
    ]

    for name, cx, cy, cz, sx, sy, sz in switches:
        make_box(name, cx - sx * 0.5, cx + sx * 0.5, cy - sy * 0.5, cy + sy * 0.5, cz - sz * 0.5, cz + sz * 0.5, m_switch, cols)


def main():
    root = Path(__file__).resolve().parent.parent
    src_blend = root / "models" / "HOME_PROJECT_HITO_08_3_4.blend"
    dst_blend = root / "models" / "HOME_PROJECT_HITO_08_4_2.blend"
    bpy.ops.wm.open_mainfile(filepath=str(src_blend))

    c_inst = bpy.data.collections.get("16_Instalaciones_Domotica")
    build_smart_lighting(c_inst)

    bpy.ops.wm.save_as_mainfile(filepath=str(dst_blend))
    print(f"HITO_08_4_2_SAVED: {dst_blend}")


if __name__ == "__main__":
    main()
