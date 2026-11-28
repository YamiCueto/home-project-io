from pathlib import Path
import math
import bpy
import bmesh
from mathutils import Vector, Euler


def get_mat(name, color, metallic=0.0, roughness=0.5, alpha=1.0):
    mat = bpy.data.materials.get(name)
    if mat is None:
        mat = bpy.data.materials.new(name)
    mat.use_nodes = True
    bsdf = mat.node_tree.nodes.get("Principled BSDF")
    if bsdf:
        bsdf.inputs["Base Color"].default_value = color
        bsdf.inputs["Metallic"].default_value = metallic
        bsdf.inputs["Roughness"].default_value = roughness
        if "Alpha" in bsdf.inputs:
            bsdf.inputs["Alpha"].default_value = alpha
    return mat


def remove_obj(name):
    obj = bpy.data.objects.get(name)
    if obj is not None:
        mesh = obj.data if obj.type == "MESH" else None
        bpy.data.objects.remove(obj, do_unlink=True)
        if mesh is not None and mesh.users == 0:
            bpy.data.meshes.remove(mesh)


def make_box(name, x0, x1, y0, y1, z0, z1, mat, collections, rot_euler=(0.0, 0.0, 0.0)):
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
    obj.rotation_euler = rot_euler
    for col in collections:
        if col is not None and obj.name not in col.objects:
            col.objects.link(obj)
    if mat is not None:
        obj.data.materials.append(mat)
    return obj


def build_pergola_and_solar(c_p2, c_arch, c_inst):
    for o in list(bpy.data.objects):
        if o.name.startswith(("Solar_", "Pergola_", "Luz_Pergola_", "Inst_Zona_Ampliacion_Solar", "Zona_Paneles_Solares_Base")):
            remove_obj(o.name)

    m_steel = get_mat("MAT_pergola_antracita", (0.09, 0.10, 0.12, 1.0), metallic=0.80, roughness=0.35)
    m_alum = bpy.data.materials.get("MAT_aluminio") or get_mat("MAT_aluminio", (0.76, 0.78, 0.80, 1.0), 0.85, 0.25)
    m_cell = get_mat("MAT_solar_celda", (0.04, 0.08, 0.18, 1.0), metallic=0.35, roughness=0.18)
    m_glass = get_mat("MAT_solar_vidrio", (0.08, 0.14, 0.24, 1.0), metallic=0.15, roughness=0.08)
    m_epdm = get_mat("MAT_epdm_junta", (0.05, 0.05, 0.06, 1.0), metallic=0.0, roughness=0.85)
    m_led = get_mat("MAT_led_calido", (1.0, 0.92, 0.75, 1.0), metallic=0.0, roughness=0.20)
    m_pvc = get_mat("MAT_tuberia_electrica", (0.35, 0.37, 0.40, 1.0), metallic=0.2, roughness=0.45)

    cols_arch = [c_p2, c_arch]

    col_xs = [0.35, 2.67, 5.03, 7.35]
    col_ys = [0.35, 3.25, 6.15]
    for xi, x in enumerate(col_xs):
        for yi, y in enumerate(col_ys):
            if xi == 3 and yi == 2:
                y_pos = 5.00
            else:
                y_pos = y
            make_box(f"Pergola_Columna_{xi}_{yi}", x - 0.07, x + 0.07, y_pos - 0.07, y_pos + 0.07, 5.90, 8.75, m_steel, cols_arch)
            make_box(f"Pergola_Placa_Base_{xi}_{yi}", x - 0.12, x + 0.12, y_pos - 0.12, y_pos + 0.12, 5.88, 5.91, m_steel, cols_arch)

    for xi, x in enumerate(col_xs):
        y_end = 5.05 if xi == 3 else 6.22
        make_box(f"Pergola_Viga_NS_{xi}", x - 0.06, x + 0.06, 0.28, y_end, 8.65, 8.81, m_steel, cols_arch)

    make_box("Pergola_Viga_EO_Sur", 0.28, 7.42, 0.29, 0.41, 8.60, 8.76, m_steel, cols_arch)
    make_box("Pergola_Viga_EO_Centro", 0.28, 7.42, 3.19, 3.31, 8.60, 8.76, m_steel, cols_arch)
    make_box("Pergola_Viga_EO_Norte_Oeste", 0.28, 5.10, 6.09, 6.21, 8.60, 8.76, m_steel, cols_arch)
    make_box("Pergola_Viga_EO_Norte_Este", 4.96, 7.42, 4.94, 5.06, 8.60, 8.76, m_steel, cols_arch)

    make_box("Pergola_Canal_Lluvia_Sur", 0.28, 7.42, 0.16, 0.28, 8.56, 8.66, m_alum, cols_arch)
    make_box("Pergola_Bajante_Lluvia_SE", 7.36, 7.44, 0.18, 0.26, 5.88, 8.60, m_pvc, cols_arch)

    for li, lx in enumerate([1.50, 3.85]):
        make_box(f"Luz_Pergola_Lineal_{li}", lx - 0.03, lx + 0.03, 0.70, 5.50, 8.57, 8.60, m_led, cols_arch)

    bay_xs = [(0.35, 2.628), (2.71, 4.988), (5.07, 7.348)]
    row_ys = [(0.35, 1.484), (1.514, 2.648), (2.678, 3.812), (3.842, 4.976), (5.006, 6.140)]

    tilt_rad = math.radians(-11.0)
    idx = 0
    for ci, (x0, x1) in enumerate(bay_xs):
        for ri, (y0, y1) in enumerate(row_ys):
            if ci == 2 and ri == 4:
                continue
            idx += 1
            z_base = 8.81 + ri * 0.04
            make_box(
                f"Solar_Marco_{idx:02d}",
                x0, x1, y0, y1, z_base, z_base + 0.035,
                m_alum, cols_arch, rot_euler=(tilt_rad, 0.0, 0.0)
            )
            make_box(
                f"Solar_Panel_{idx:02d}",
                x0 + 0.025, x1 - 0.025, y0 + 0.025, y1 - 0.025, z_base + 0.015, z_base + 0.038,
                m_cell, cols_arch, rot_euler=(tilt_rad, 0.0, 0.0)
            )
            if ri < 4 and not (ci == 2 and ri == 3):
                make_box(
                    f"Solar_Sello_EPDM_{idx:02d}",
                    x0, x1, y1, y1 + 0.03, z_base + 0.01, z_base + 0.03,
                    m_epdm, cols_arch
                )

    make_box("Solar_Canalizacion_Pergola", 4.94, 5.02, 0.45, 7.80, 8.58, 8.64, m_pvc, [c_inst])
    make_box("Solar_Bajante_DC_Cubierta", 4.70, 4.78, 7.80, 8.15, 5.90, 8.64, m_pvc, [c_inst])


def build_roof_grill_and_terrace(c_p2, c_arch, c_furn):
    for o in list(bpy.data.objects):
        if o.name.startswith(("Terraza_", "Meson_Terraza", "Lavaplatos_Terraza", "Parrilla_Roof", "Mesa_Terraza", "Silla_Terraza", "Sofa_Terraza", "Mesa_Centro_Terraza", "Sillon_Terraza", "Maceta_Terraza", "Tomacorriente_Terraza")):
            remove_obj(o.name)

    m_deck = get_mat("MAT_terraza_antideslizante", (0.46, 0.43, 0.39, 1.0), metallic=0.0, roughness=0.88)
    m_concrete = get_mat("MAT_meson_concreto", (0.58, 0.57, 0.55, 1.0), metallic=0.0, roughness=0.65)
    m_granite = get_mat("MAT_granito_oscuro", (0.14, 0.14, 0.15, 1.0), metallic=0.05, roughness=0.30)
    m_inox = get_mat("MAT_acero_inox", (0.78, 0.80, 0.82, 1.0), metallic=0.90, roughness=0.22)
    m_wood = get_mat("MAT_madera_exterior", (0.42, 0.26, 0.14, 1.0), metallic=0.0, roughness=0.60)
    m_fabric = get_mat("MAT_textil_exterior", (0.82, 0.80, 0.75, 1.0), metallic=0.0, roughness=0.85)
    m_pot = get_mat("MAT_maceta_terracota", (0.55, 0.28, 0.18, 1.0), metallic=0.0, roughness=0.78)
    m_leaf = get_mat("MAT_vegetacion_decorativa", (0.14, 0.38, 0.15, 1.0), metallic=0.0, roughness=0.65)
    m_outlet = get_mat("MAT_tomacorriente_ip65", (0.22, 0.24, 0.26, 1.0), metallic=0.1, roughness=0.45)

    cols_arch = [c_p2, c_arch]
    cols_furn = [c_furn]

    make_box("Terraza_Piso_Antideslizante", 0.25, 5.25, 0.25, 5.65, 5.88, 5.91, m_deck, cols_arch)

    make_box("Meson_Terraza_Fijo", 0.35, 1.00, 2.85, 5.20, 5.91, 6.76, m_concrete, cols_arch)
    make_box("Meson_Terraza_Cubierta", 0.33, 1.03, 2.83, 5.22, 6.76, 6.81, m_granite, cols_arch)
    make_box("Lavaplatos_Terraza_Poceta", 0.45, 0.90, 4.35, 4.95, 6.75, 6.82, m_inox, cols_arch)
    make_box("Lavaplatos_Terraza_Grifo", 0.42, 0.48, 4.62, 4.68, 6.82, 7.12, m_inox, cols_arch)

    make_box("Tomacorriente_Terraza_01", 0.34, 0.38, 3.00, 3.12, 6.95, 7.05, m_outlet, cols_arch)
    make_box("Tomacorriente_Terraza_02", 0.34, 0.38, 1.50, 1.62, 6.20, 6.30, m_outlet, cols_arch)

    make_box("Parrilla_Roof_Grill_Base", 0.40, 0.95, 2.95, 3.85, 6.81, 7.05, m_inox, cols_furn)
    make_box("Parrilla_Roof_Grill_Tapa", 0.42, 0.92, 2.97, 3.83, 7.05, 7.35, m_inox, cols_furn)

    make_box("Mesa_Terraza_Comedor_Top", 2.15, 3.65, 3.25, 4.25, 6.63, 6.68, m_wood, cols_furn)
    for px, py in [(2.22, 3.32), (3.58, 3.32), (2.22, 4.18), (3.58, 4.18)]:
        make_box(f"Mesa_Terraza_Pata_{px:.2f}_{py:.2f}", px - 0.03, px + 0.03, py - 0.03, py + 0.03, 5.91, 6.63, m_granite, cols_furn)

    chair_spots = [
        (2.45, 3.00, 0.0), (2.90, 3.00, 0.0), (3.35, 3.00, 0.0),
        (2.45, 4.50, math.pi), (2.90, 4.50, math.pi), (3.35, 4.50, math.pi),
    ]
    for i, (cx, cy, rz) in enumerate(chair_spots, 1):
        make_box(f"Silla_Terraza_{i:02d}", cx - 0.21, cx + 0.21, cy - 0.21, cy + 0.21, 5.91, 6.36, m_fabric, cols_furn, rot_euler=(0.0, 0.0, rz))

    make_box("Sofa_Terraza_Base", 1.50, 3.50, 0.80, 1.55, 5.91, 6.26, m_wood, cols_furn)
    make_box("Sofa_Terraza_Cojines", 1.54, 3.46, 0.88, 1.53, 6.26, 6.40, m_fabric, cols_furn)
    make_box("Sofa_Terraza_Respaldo", 1.50, 3.50, 0.78, 0.94, 6.26, 6.72, m_fabric, cols_furn)
    make_box("Mesa_Centro_Terraza", 2.00, 3.00, 1.85, 2.40, 5.91, 6.30, m_wood, cols_furn)
    make_box("Sillon_Terraza_01", 3.85, 4.55, 1.15, 1.85, 5.91, 6.42, m_fabric, cols_furn)

    for i, (mx, my) in enumerate([(0.55, 0.55), (4.85, 0.55), (4.85, 5.25), (0.55, 5.35)], 1):
        make_box(f"Maceta_Terraza_{i:02d}", mx - 0.22, mx + 0.22, my - 0.22, my + 0.22, 5.91, 6.35, m_pot, cols_furn)
        make_box(f"Maceta_Terraza_Planta_{i:02d}", mx - 0.26, mx + 0.26, my - 0.26, my + 0.26, 6.35, 7.05, m_leaf, cols_furn)


def build_hvac_system(c_p1, c_p2, c_arch, c_inst):
    for o in list(bpy.data.objects):
        if o.name.startswith(("HVAC_", "Pantalla_HVAC_", "P1_Inst_AC_", "P2_Inst_AC_", "Inst_Protecciones_FV", "Inst_Puesta_Tierra", "Inst_Shaft_", "Inst_Canalizacion_", "Inst_Drenaje_")):
            remove_obj(o.name)

    m_hvac = get_mat("MAT_hvac_carcasa", (0.86, 0.87, 0.89, 1.0), metallic=0.15, roughness=0.32)
    m_grille = get_mat("MAT_hvac_rejilla", (0.16, 0.17, 0.19, 1.0), metallic=0.45, roughness=0.50)
    m_steel = bpy.data.materials.get("MAT_pergola_antracita") or get_mat("MAT_pergola_antracita", (0.09, 0.10, 0.12, 1.0), 0.80, 0.35)
    m_screen = get_mat("MAT_celosia_aluminio", (0.28, 0.30, 0.33, 1.0), metallic=0.75, roughness=0.38)
    m_copper = get_mat("MAT_tuberia_aislada", (0.14, 0.14, 0.15, 1.0), metallic=0.05, roughness=0.70)
    m_pvc = bpy.data.materials.get("MAT_tuberia_electrica") or get_mat("MAT_tuberia_electrica", (0.35, 0.37, 0.40, 1.0), 0.2, 0.45)

    cols_inst_p2 = [c_inst]
    cols_inst_p1 = [c_inst]
    cols_arch_p2 = [c_p2, c_arch]

    condenser_ids = [
        ("HVAC_Outdoor_AC_P1_01", 0.75),
        ("HVAC_Outdoor_AC_P1_02", 1.65),
        ("HVAC_Outdoor_AC_P2_01", 2.55),
        ("HVAC_Outdoor_AC_P2_02", 3.45),
        ("HVAC_Outdoor_AC_P2_03", 4.35),
    ]
    cy = 8.70
    for cid, cx in condenser_ids:
        make_box(f"{cid}_Soporte", cx - 0.34, cx + 0.34, cy - 0.20, cy + 0.20, 5.88, 6.00, m_steel, cols_inst_p2)
        make_box(cid, cx - 0.32, cx + 0.32, cy - 0.17, cy + 0.17, 6.00, 6.66, m_hvac, cols_inst_p2)
        make_box(f"{cid}_Ventilador", cx - 0.24, cx + 0.12, cy + 0.16, cy + 0.19, 6.08, 6.58, m_grille, cols_inst_p2)

    for li in range(5):
        lz0 = 5.98 + li * 0.24
        make_box(f"Pantalla_HVAC_Sur_Lama_{li}", 0.35, 4.90, 7.45, 7.51, lz0, lz0 + 0.12, m_screen, cols_arch_p2)
        make_box(f"Pantalla_HVAC_Este_Lama_{li}", 4.86, 4.92, 7.45, 9.65, lz0, lz0 + 0.12, m_screen, cols_arch_p2)
    for px in [0.35, 1.85, 3.35, 4.88]:
        make_box(f"Pantalla_HVAC_Poste_S_{px:.2f}", px - 0.03, px + 0.03, 7.44, 7.52, 5.88, 7.22, m_steel, cols_arch_p2)
    make_box("Pantalla_HVAC_Poste_NE", 4.85, 4.93, 9.60, 9.68, 5.88, 7.22, m_steel, cols_arch_p2)

    evaporators = [
        ("HVAC_Indoor_AC_P1_01", 0.16, 0.38, 2.80, 3.75, 2.28, 2.56, cols_inst_p1),
        ("HVAC_Indoor_AC_P1_02", 0.16, 0.36, 8.20, 9.00, 2.28, 2.54, cols_inst_p1),
        ("HVAC_Indoor_AC_P2_01", 0.16, 0.36, 2.20, 3.00, 5.18, 5.44, cols_inst_p2),
        ("HVAC_Indoor_AC_P2_02", 3.74, 3.94, 7.80, 8.60, 5.18, 5.44, cols_inst_p2),
        ("HVAC_Indoor_AC_P2_03", 7.60, 7.80, 7.60, 8.40, 5.18, 5.44, cols_inst_p2),
    ]
    for eid, x0, x1, y0, y1, z0, z1, cols in evaporators:
        make_box(eid, x0, x1, y0, y1, z0, z1, m_hvac, cols)
        make_box(f"{eid}_Rejilla", x0 + 0.02, x1 - 0.02, y0 + 0.05, y1 - 0.05, z0 - 0.01, z0 + 0.03, m_grille, cols)

    make_box("Inst_Shaft_Vertical_Oeste", 0.18, 0.28, 8.05, 8.20, 0.10, 5.95, m_pvc, cols_inst_p1)
    make_box("Inst_Shaft_Vertical_Este", 4.64, 4.74, 8.10, 8.25, 0.10, 5.95, m_pvc, cols_inst_p1)
    make_box("Inst_Canalizacion_HVAC_Cubierta", 0.25, 4.75, 8.12, 8.26, 5.90, 5.96, m_copper, cols_inst_p2)
    make_box("Inst_Drenaje_Condensados_Oeste", 0.20, 0.24, 2.20, 8.15, 5.10, 5.16, m_pvc, cols_inst_p2)
    make_box("Inst_Protecciones_FV", 4.64, 4.82, 8.88, 9.08, 1.35, 1.75, m_steel, cols_inst_p1)
    make_box("Inst_Puesta_Tierra", 4.64, 4.72, 9.60, 9.75, 0.08, 1.30, m_copper, cols_inst_p1)


def main():
    root = Path(__file__).resolve().parent.parent
    src_blend = root / "models" / "HOME_PROJECT_HITO_08_3_3.blend"
    dst_blend = root / "models" / "HOME_PROJECT_HITO_08_3_4.blend"
    bpy.ops.wm.open_mainfile(filepath=str(src_blend))

    c_p1 = bpy.data.collections.get("07_Propuesta_Primera_Planta")
    c_p2 = bpy.data.collections.get("08_Propuesta_Segunda_Planta")
    c_arch = bpy.data.collections.get("Arquitectura")
    c_furn = bpy.data.collections.get("11_Mobiliario")
    c_inst = bpy.data.collections.get("16_Instalaciones_Domotica")

    build_pergola_and_solar(c_p2, c_arch, c_inst)
    build_roof_grill_and_terrace(c_p2, c_arch, c_furn)
    build_hvac_system(c_p1, c_p2, c_arch, c_inst)

    bpy.ops.wm.save_as_mainfile(filepath=str(dst_blend))
    print(f"HITO_08_3_4_SAVED: {dst_blend}")


if __name__ == "__main__":
    main()
