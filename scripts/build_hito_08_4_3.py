from pathlib import Path
import math
import random
import bpy
import bmesh
from mathutils import Vector, Matrix


def get_mat(name, color, metallic=0.0, roughness=0.5, alpha=1.0, emission_color=None, emission_strength=0.0):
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
        if emission_color is not None and "Emission Color" in bsdf.inputs:
            bsdf.inputs["Emission Color"].default_value = emission_color
            bsdf.inputs["Emission Strength"].default_value = emission_strength
    return mat


def remove_obj(name):
    obj = bpy.data.objects.get(name)
    if obj is not None:
        mesh = obj.data if obj.type == "MESH" else None
        cam = obj.data if obj.type == "CAMERA" else None
        bpy.data.objects.remove(obj, do_unlink=True)
        if mesh is not None and mesh.users == 0:
            bpy.data.meshes.remove(mesh)
        if cam is not None and cam.users == 0:
            bpy.data.cameras.remove(cam)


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


def add_bm_box(bm, x0, x1, y0, y1, z0, z1, mat_idx=0):
    v = [
        bm.verts.new((x0, y0, z0)),
        bm.verts.new((x1, y0, z0)),
        bm.verts.new((x1, y1, z0)),
        bm.verts.new((x0, y1, z0)),
        bm.verts.new((x0, y0, z1)),
        bm.verts.new((x1, y0, z1)),
        bm.verts.new((x1, y1, z1)),
        bm.verts.new((x0, y1, z1)),
    ]
    for f in [(0, 3, 2, 1), (4, 5, 6, 7), (0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7)]:
        face = bm.faces.new([v[i] for i in f])
        face.material_index = mat_idx


def build_front_security_gate(c_fach, c_arch, c_doors):
    for o in list(bpy.data.objects):
        if o.name.startswith("Reja_Frontal_P1_"):
            remove_obj(o.name)

    m_gate = get_mat("MAT_reja_antracita", (0.10, 0.11, 0.13, 1.0), metallic=0.82, roughness=0.32)
    m_lock = get_mat("MAT_hvac_display", (0.05, 0.07, 0.10, 1.0), metallic=0.25, roughness=0.14)
    cols_fixed = [c_fach, c_arch]

    make_box("Reja_Frontal_P1_Poste_Izq", 0.56, 0.62, 0.01, 0.09, 0.00, 2.10, m_gate, cols_fixed)
    make_box("Reja_Frontal_P1_Poste_Jamba_Der", 1.60, 1.66, 0.01, 0.09, 0.00, 2.10, m_gate, cols_fixed)
    make_box("Reja_Frontal_P1_Poste_Intermedio_1", 2.52, 2.58, 0.01, 0.09, 1.01, 2.10, m_gate, cols_fixed)
    make_box("Reja_Frontal_P1_Poste_Intermedio_2", 3.44, 3.50, 0.01, 0.09, 1.01, 2.10, m_gate, cols_fixed)
    make_box("Reja_Frontal_P1_Poste_Der", 4.32, 4.38, 0.01, 0.09, 1.01, 2.10, m_gate, cols_fixed)
    make_box("Reja_Frontal_P1_Dintel_Superior", 0.42, 4.38, 0.01, 0.09, 2.04, 2.10, m_gate, cols_fixed)
    make_box("Reja_Frontal_P1_Cerradura_Smart", 1.605, 1.655, -0.005, 0.105, 1.02, 1.24, m_lock, cols_fixed)

    remove_obj("Reja_Frontal_P1_Anclajes")
    mesh_anc = bpy.data.meshes.new("Reja_Frontal_P1_Anclajes")
    bm_anc = bmesh.new()
    anc_cx, anc_cy, anc_cz = 2.40, 0.05, 1.50
    for px in [0.44, 0.59, 1.63, 2.55, 3.47, 4.35]:
        add_bm_box(bm_anc, px - 0.045 - anc_cx, px + 0.045 - anc_cx, 0.00 - anc_cy, 0.10 - anc_cy, 1.00 - anc_cz, 1.03 - anc_cz, 0)
    for px in [0.44, 4.35]:
        add_bm_box(bm_anc, px - 0.04 - anc_cx, px + 0.04 - anc_cx, 0.00 - anc_cy, 0.10 - anc_cy, 1.50 - anc_cz, 1.56 - anc_cz, 0)
        add_bm_box(bm_anc, px - 0.04 - anc_cx, px + 0.04 - anc_cx, 0.00 - anc_cy, 0.10 - anc_cy, 2.00 - anc_cz, 2.06 - anc_cz, 0)
    bmesh.ops.recalc_face_normals(bm_anc, faces=bm_anc.faces)
    bm_anc.to_mesh(mesh_anc)
    bm_anc.free()
    obj_anc = bpy.data.objects.new("Reja_Frontal_P1_Anclajes", mesh_anc)
    obj_anc.location = (anc_cx, anc_cy, anc_cz)
    for col in cols_fixed:
        if col and obj_anc.name not in col.objects:
            col.objects.link(obj_anc)
    obj_anc.data.materials.append(m_gate)

    remove_obj("Reja_Frontal_P1_Lamas_Izq")
    mesh_li = bpy.data.meshes.new("Reja_Frontal_P1_Lamas_Izq")
    bm_li = bmesh.new()
    li_cx, li_cy, li_cz = 0.49, 0.05, 1.53
    for k in range(11):
        z0 = 1.05 + k * 0.088
        z1 = z0 + 0.052
        add_bm_box(bm_li, 0.42 - li_cx, 0.56 - li_cx, 0.02 - li_cy, 0.08 - li_cy, z0 - li_cz, z1 - li_cz, 0)
    bmesh.ops.recalc_face_normals(bm_li, faces=bm_li.faces)
    bm_li.to_mesh(mesh_li)
    bm_li.free()
    obj_li = bpy.data.objects.new("Reja_Frontal_P1_Lamas_Izq", mesh_li)
    obj_li.location = (li_cx, li_cy, li_cz)
    for col in cols_fixed:
        if col and obj_li.name not in col.objects:
            col.objects.link(obj_li)
    obj_li.data.materials.append(m_gate)

    remove_obj("Reja_Frontal_P1_Lamas_Der")
    mesh_ld = bpy.data.meshes.new("Reja_Frontal_P1_Lamas_Der")
    bm_ld = bmesh.new()
    ld_cx, ld_cy, ld_cz = 2.99, 0.05, 1.53
    add_bm_box(bm_ld, 1.66 - ld_cx, 4.32 - ld_cx, 0.02 - ld_cy, 0.08 - ld_cy, 1.01 - ld_cz, 1.045 - ld_cz, 0)
    for bx0, bx1 in [(1.66, 2.52), (2.58, 3.44), (3.50, 4.32)]:
        for k in range(11):
            z0 = 1.06 + k * 0.086
            z1 = z0 + 0.052
            add_bm_box(bm_ld, bx0 - ld_cx, bx1 - ld_cx, 0.02 - ld_cy, 0.08 - ld_cy, z0 - ld_cz, z1 - ld_cz, 0)
    bmesh.ops.recalc_face_normals(bm_ld, faces=bm_ld.faces)
    bm_ld.to_mesh(mesh_ld)
    bm_ld.free()
    obj_ld = bpy.data.objects.new("Reja_Frontal_P1_Lamas_Der", mesh_ld)
    obj_ld.location = (ld_cx, ld_cy, ld_cz)
    for col in cols_fixed:
        if col and obj_ld.name not in col.objects:
            col.objects.link(obj_ld)
    obj_ld.data.materials.append(m_gate)

    remove_obj("Fach_Porton_Peatonal_Puerta1")
    mesh_door = bpy.data.meshes.new("Fach_Porton_Peatonal_Puerta1")
    bm_d = bmesh.new()
    w = 0.98
    h = 2.02
    add_bm_box(bm_d, 0.00, 0.045, -0.025, 0.025, 0.00, h, 0)
    add_bm_box(bm_d, w - 0.045, w, -0.025, 0.025, 0.00, h, 0)
    add_bm_box(bm_d, 0.045, w - 0.045, -0.025, 0.025, 0.00, 0.05, 0)
    add_bm_box(bm_d, 0.045, w - 0.045, -0.025, 0.025, h - 0.05, h, 0)
    add_bm_box(bm_d, 0.045, w - 0.045, -0.025, 0.025, 0.96, 1.01, 0)
    add_bm_box(bm_d, w * 0.5 - 0.018, w * 0.5 + 0.018, -0.020, 0.020, 0.05, h - 0.05, 0)
    for k in range(21):
        lz0 = 0.07 + k * 0.090
        if 0.94 <= lz0 <= 1.00:
            continue
        lz1 = min(h - 0.06, lz0 + 0.054)
        add_bm_box(bm_d, 0.045, w - 0.045, -0.018, 0.018, lz0, lz1, 0)
    add_bm_box(bm_d, w - 0.09, w - 0.01, -0.035, 0.035, 0.98, 1.22, 1)
    bmesh.ops.recalc_face_normals(bm_d, faces=bm_d.faces)
    bm_d.to_mesh(mesh_door)
    bm_d.free()
    door_obj = bpy.data.objects.new("Fach_Porton_Peatonal_Puerta1", mesh_door)
    door_obj.location = (0.62, 0.05, 0.02)
    for col in [c_fach, c_doors]:
        if col and door_obj.name not in col.objects:
            col.objects.link(door_obj)
    door_obj.data.materials.append(m_gate)
    door_obj.data.materials.append(m_lock)


def build_enhanced_hvac(c_inst):
    for o in list(bpy.data.objects):
        if any(o.name.endswith(sfx) for sfx in ("_Aleta", "_Display", "_LED", "_Rejilla_Prot")) or o.name.startswith("HVAC_Control_AC_"):
            remove_obj(o.name)

    m_hvac = get_mat("MAT_hvac_carcasa", (0.90, 0.91, 0.93, 1.0), metallic=0.12, roughness=0.26)
    m_grille = get_mat("MAT_hvac_rejilla", (0.16, 0.17, 0.19, 1.0), metallic=0.45, roughness=0.45)
    m_disp = get_mat("MAT_hvac_display", (0.04, 0.06, 0.09, 1.0), metallic=0.20, roughness=0.12)
    m_led = get_mat("MAT_hvac_led", (0.0, 0.85, 1.0, 1.0), metallic=0.0, roughness=0.15, emission_color=(0.0, 0.85, 1.0, 1.0), emission_strength=1.8)
    m_ctrl = get_mat("MAT_hvac_control", (0.94, 0.95, 0.96, 1.0), metallic=0.08, roughness=0.24)

    cols = [c_inst]

    evaporators = [
        ("HVAC_Indoor_AC_P1_01", 0.16, 0.38, 2.80, 3.75, 2.28, 2.56, "EAST"),
        ("HVAC_Indoor_AC_P1_02", 0.16, 0.36, 8.20, 9.00, 2.28, 2.54, "EAST"),
        ("HVAC_Indoor_AC_P2_01", 0.16, 0.36, 2.20, 3.00, 5.18, 5.44, "EAST"),
        ("HVAC_Indoor_AC_P2_02", 3.74, 3.94, 7.80, 8.60, 5.18, 5.44, "WEST"),
        ("HVAC_Indoor_AC_P2_03", 7.60, 7.80, 7.60, 8.40, 5.18, 5.44, "WEST"),
    ]

    for eid, x0, x1, y0, y1, z0, z1, face_dir in evaporators:
        if face_dir == "EAST":
            fx0, fx1 = x1 - 0.015, x1 + 0.005
            dx0, dx1 = x1 - 0.004, x1 + 0.006
        else:
            fx0, fx1 = x0 - 0.005, x0 + 0.015
            dx0, dx1 = x0 - 0.006, x0 + 0.004

        make_box(f"{eid}_Aleta", fx0, fx1, y0 + 0.04, y1 - 0.04, z0 - 0.018, z0 + 0.012, m_hvac, cols)
        ym = (y0 + y1) * 0.5
        make_box(f"{eid}_Display", dx0, dx1, ym + 0.12, ym + 0.28, z0 + 0.06, z0 + 0.13, m_disp, cols)
        make_box(f"{eid}_LED", dx0, dx1, ym + 0.30, ym + 0.33, z0 + 0.08, z0 + 0.11, m_led, cols)

    controllers = [
        ("HVAC_Control_AC_P1_01", 0.16, 0.19, 3.22, 3.33, 1.32, 1.46),
        ("HVAC_Control_AC_P1_02", 0.16, 0.19, 8.55, 8.66, 1.32, 1.46),
        ("HVAC_Control_AC_P2_01", 0.16, 0.19, 2.55, 2.66, 4.22, 4.36),
        ("HVAC_Control_AC_P2_02", 3.72, 3.75, 8.15, 8.26, 4.22, 4.36),
        ("HVAC_Control_AC_P2_03", 7.77, 7.80, 7.95, 8.06, 4.22, 4.36),
    ]
    for cname, x0, x1, y0, y1, z0, z1 in controllers:
        remove_obj(cname)
        mesh_c = bpy.data.meshes.new(cname)
        bm_c = bmesh.new()
        cx, cy, cz = (x0 + x1) * 0.5, (y0 + y1) * 0.5, (z0 + z1) * 0.5
        hx, hy, hz = (x1 - x0) * 0.5, (y1 - y0) * 0.5, (z1 - z0) * 0.5
        add_bm_box(bm_c, -hx, hx, -hy, hy, -hz, hz, 0)
        add_bm_box(bm_c, -hx - 0.003, hx + 0.003, -hy * 0.72, hy * 0.72, -hz * 0.15, hz * 0.75, 1)
        bmesh.ops.recalc_face_normals(bm_c, faces=bm_c.faces)
        bm_c.to_mesh(mesh_c)
        bm_c.free()
        obj_c = bpy.data.objects.new(cname, mesh_c)
        obj_c.location = (cx, cy, cz)
        for col in cols:
            if col and obj_c.name not in col.objects:
                col.objects.link(obj_c)
        obj_c.data.materials.append(m_ctrl)
        obj_c.data.materials.append(m_disp)

    condenser_ids = [
        ("HVAC_Outdoor_AC_P1_01", 0.75),
        ("HVAC_Outdoor_AC_P1_02", 1.65),
        ("HVAC_Outdoor_AC_P2_01", 2.55),
        ("HVAC_Outdoor_AC_P2_02", 3.45),
        ("HVAC_Outdoor_AC_P2_03", 4.35),
    ]
    cy = 8.70
    for cid, cx in condenser_ids:
        fan_name = f"{cid}_Ventilador"
        remove_obj(fan_name)
        mesh_f = bpy.data.meshes.new(fan_name)
        bm_f = bmesh.new()
        add_bm_box(bm_f, -0.045, 0.045, -0.015, 0.015, -0.045, 0.045, 0)
        add_bm_box(bm_f, -0.18, 0.18, -0.010, 0.010, -0.032, 0.032, 0)
        add_bm_box(bm_f, -0.032, 0.032, -0.010, 0.010, -0.18, 0.18, 0)
        bmesh.ops.recalc_face_normals(bm_f, faces=bm_f.faces)
        bm_f.to_mesh(mesh_f)
        bm_f.free()
        obj_f = bpy.data.objects.new(fan_name, mesh_f)
        obj_f.location = (cx - 0.06, cy + 0.175, 6.33)
        for col in cols:
            if col and obj_f.name not in col.objects:
                col.objects.link(obj_f)
        obj_f.data.materials.append(m_grille)

        make_box(f"{cid}_LED", cx + 0.20, cx + 0.25, cy + 0.165, cy + 0.185, 6.52, 6.56, m_led, cols)


def configure_tropical_leaf_materials():
    root = Path(__file__).resolve().parent.parent
    foliage_dir = root / "unity" / "Assets" / "HomeProject" / "Textures" / "Foliage"

    configs = [
        (
            "tree_small_02_leaves",
            foliage_dir / "tree_small_02_leaves_diff.png",
            foliage_dir / "tree_small_02_leaves_rough.png",
            foliage_dir / "tree_small_02_leaves_nor_gl.png",
            foliage_dir / "tree_small_02_leaves_alpha.png",
            0.525,
            1.35,
            1.08,
        ),
        (
            "island_tree_02_leaves",
            foliage_dir / "island_tree_02_leaves_diff.png",
            foliage_dir / "island_tree_02_leaves_rough.png",
            foliage_dir / "island_tree_02_leaves_nor_gl.png",
            foliage_dir / "island_tree_02_leaves_alpha.png",
            0.520,
            1.32,
            1.06,
        ),
    ]

    for mat_name, diff_p, rough_p, nor_p, alpha_p, hue, sat, val in configs:
        mat = bpy.data.materials.get(mat_name)
        if mat is None:
            mat = bpy.data.materials.new(mat_name)
        mat.use_nodes = True
        mat.use_backface_culling = False
        nt = mat.node_tree
        nt.nodes.clear()

        out = nt.nodes.new("ShaderNodeOutputMaterial")
        bsdf = nt.nodes.new("ShaderNodeBsdfPrincipled")
        bsdf.inputs["Base Color"].default_value = (0.16, 0.48, 0.14, 1.0)
        bsdf.inputs["Roughness"].default_value = 0.42
        if "Subsurface Weight" in bsdf.inputs:
            bsdf.inputs["Subsurface Weight"].default_value = 0.25

        tex_diff = nt.nodes.new("ShaderNodeTexImage")
        tex_diff.image = bpy.data.images.load(str(diff_p), check_existing=True)
        tex_diff.image.colorspace_settings.name = "sRGB"

        hsv = nt.nodes.new("ShaderNodeHueSaturation")
        hsv.inputs["Hue"].default_value = hue
        hsv.inputs["Saturation"].default_value = sat
        hsv.inputs["Value"].default_value = val

        tex_rough = nt.nodes.new("ShaderNodeTexImage")
        tex_rough.image = bpy.data.images.load(str(rough_p), check_existing=True)
        tex_rough.image.colorspace_settings.name = "Non-Color"

        tex_nor = nt.nodes.new("ShaderNodeTexImage")
        tex_nor.image = bpy.data.images.load(str(nor_p), check_existing=True)
        tex_nor.image.colorspace_settings.name = "Non-Color"
        nor_map = nt.nodes.new("ShaderNodeNormalMap")
        nor_map.inputs["Strength"].default_value = 0.85

        tex_alpha = nt.nodes.new("ShaderNodeTexImage")
        tex_alpha.image = bpy.data.images.load(str(alpha_p), check_existing=True)
        tex_alpha.image.colorspace_settings.name = "Non-Color"

        math_clip = nt.nodes.new("ShaderNodeMath")
        math_clip.operation = "GREATER_THAN"
        math_clip.inputs[1].default_value = 0.30

        nt.links.new(tex_diff.outputs["Color"], hsv.inputs["Color"])
        nt.links.new(hsv.outputs["Color"], bsdf.inputs["Base Color"])
        nt.links.new(tex_rough.outputs["Color"], bsdf.inputs["Roughness"])
        nt.links.new(tex_nor.outputs["Color"], nor_map.inputs["Color"])
        nt.links.new(nor_map.outputs["Normal"], bsdf.inputs["Normal"])
        nt.links.new(tex_alpha.outputs["Color"], math_clip.inputs[0])
        nt.links.new(math_clip.outputs["Value"], bsdf.inputs["Alpha"])
        nt.links.new(bsdf.outputs["BSDF"], out.inputs["Surface"])


def extract_connected_leaf_islands(bm, leaf_mat_indices):
    leaf_faces = [f for f in bm.faces if f.material_index in leaf_mat_indices]
    visited = set()
    islands = []
    for f in leaf_faces:
        if f in visited:
            continue
        comp_faces = []
        comp_verts = set()
        stack = [f]
        visited.add(f)
        while stack:
            curr = stack.pop()
            comp_faces.append(curr)
            for v in curr.verts:
                comp_verts.add(v)
                for lf in v.link_faces:
                    if lf not in visited and lf.material_index in leaf_mat_indices:
                        visited.add(lf)
                        stack.append(lf)
        islands.append((comp_faces, list(comp_verts)))
    return islands


def build_lush_tree_lods(src, base_name, c_urb, c_sem, loc, scl, rot_deg):
    rng = random.Random(42)
    bm_full = bmesh.new()
    bm_full.from_mesh(src.data)
    mat_names = [m.name if m else "" for m in src.data.materials]
    leaf_mat_indices = {i for i, mn in enumerate(mat_names) if "leaves" in mn.lower()}

    is_small_tree = "tree_small" in src.name.lower()
    if is_small_tree:
        lod_configs = [
            ("_LOD0", 0.145, 3.85, 0.10),
            ("_LOD1", 0.065, 4.80, 0.04),
            ("_LOD2", 0.028, 6.20, 0.02),
        ]
    else:
        lod_configs = [
            ("_LOD0", 0.310, 2.95, 0.14),
            ("_LOD1", 0.135, 3.85, 0.06),
            ("_LOD2", 0.055, 5.10, 0.025),
        ]

    for suffix, island_keep_prob, leaf_scale, bark_ratio in lod_configs:
        bm_bark = bm_full.copy()
        del_leaves = [f for f in bm_bark.faces if f.material_index in leaf_mat_indices]
        if del_leaves:
            bmesh.ops.delete(bm_bark, geom=del_leaves, context="FACES")
        m_bark = bpy.data.meshes.new(f"_TMP_B_{base_name}{suffix}")
        bm_bark.to_mesh(m_bark)
        bm_bark.free()
        for uvl in list(m_bark.uv_layers):
            if uvl.name != "UVMap":
                m_bark.uv_layers.remove(uvl)

        o_bark = bpy.data.objects.new(f"_TMP_B_{base_name}{suffix}", m_bark)
        for m in src.data.materials:
            o_bark.data.materials.append(m)
        c_urb.objects.link(o_bark)
        mod = o_bark.modifiers.new("Decimate", "DECIMATE")
        mod.ratio = bark_ratio
        with bpy.context.temp_override(object=o_bark, active_object=o_bark, selected_objects=[o_bark]):
            bpy.ops.object.modifier_apply(modifier="Decimate")

        bm_leaf = bm_full.copy()
        del_non_leaf = [f for f in bm_leaf.faces if f.material_index not in leaf_mat_indices]
        if del_non_leaf:
            bmesh.ops.delete(bm_leaf, geom=del_non_leaf, context="FACES")

        islands = extract_connected_leaf_islands(bm_leaf, leaf_mat_indices)
        drop_faces = []
        for comp_faces, comp_verts in islands:
            if rng.random() > island_keep_prob:
                drop_faces.extend(comp_faces)
            else:
                cx = sum(v.co.x for v in comp_verts) / len(comp_verts)
                cy = sum(v.co.y for v in comp_verts) / len(comp_verts)
                cz = sum(v.co.z for v in comp_verts) / len(comp_verts)
                center = Vector((cx, cy, cz))
                s_var = leaf_scale * rng.uniform(0.88, 1.16)
                for v in comp_verts:
                    v.co = center + (v.co - center) * s_var

        if drop_faces:
            bmesh.ops.delete(bm_leaf, geom=drop_faces, context="FACES")

        m_leaf_tmp = bpy.data.meshes.new(f"_TMP_L_{base_name}{suffix}")
        bm_leaf.to_mesh(m_leaf_tmp)
        bm_leaf.free()
        for uvl in list(m_leaf_tmp.uv_layers):
            if uvl.name != "UVMap":
                m_leaf_tmp.uv_layers.remove(uvl)

        bm_join = bmesh.new()
        bm_join.from_mesh(o_bark.data)
        bm_join.from_mesh(m_leaf_tmp)
        bpy.data.meshes.remove(m_leaf_tmp)

        remove_obj(base_name + suffix)
        m_final = bpy.data.meshes.new(base_name + suffix)
        bm_join.to_mesh(m_final)
        bm_join.free()
        for uvl in list(m_final.uv_layers):
            if uvl.name != "UVMap":
                m_final.uv_layers.remove(uvl)

        obj = bpy.data.objects.new(base_name + suffix, m_final)
        for m in src.data.materials:
            obj.data.materials.append(m)
        c_urb.objects.link(obj)
        if c_sem and obj.name not in c_sem.objects:
            c_sem.objects.link(obj)
        obj.location = Vector(loc)
        obj.scale = Vector((scl, scl, scl))
        obj.rotation_euler = (0.0, 0.0, math.radians(rot_deg))
        obj.hide_render = (suffix != "_LOD0")
        remove_obj(o_bark.name)

    bm_full.free()


def rebuild_tropical_trees(root):
    for o in list(bpy.data.objects):
        if o.name.startswith("Arbol_Tropical_"):
            remove_obj(o.name)

    cache = root / "models" / "_polyhaven_trees_cache.blend"
    with bpy.data.libraries.load(str(cache), link=False) as (data_from, data_to):
        data_to.objects = [n for n in data_from.objects if n in ("tree_small_02_LOD0", "island_tree_02_LOD0")]

    c_urb = bpy.data.collections.get("17_Contexto_Urbano") or bpy.context.scene.collection
    c_sem = bpy.data.collections.get("Contexto_Urbano") or bpy.context.scene.collection

    specs = [
        ("Arbol_Tropical_01", "tree_small_02_LOD0", (-2.05, -1.15, 0.0), 0.96, 18.0),
        ("Arbol_Tropical_02", "island_tree_02_LOD0", (10.25, 10.95, 0.0), 0.94, 135.0),
        ("Arbol_Tropical_03", "tree_small_02_LOD0", (9.15, 4.40, 0.0), 0.78, -72.0),
    ]

    for base_name, src_name, loc, scl, rot_deg in specs:
        src = bpy.data.objects.get(src_name)
        if src:
            build_lush_tree_lods(src, base_name, c_urb, c_sem, loc, scl, rot_deg)

    for o in list(bpy.data.objects):
        if o.name.startswith("_TMP_") or o.name in ("tree_small_02_LOD0", "island_tree_02_LOD0"):
            remove_obj(o.name)

    configure_tropical_leaf_materials()


def build_reusable_architectural_cameras():
    col_name = "18_Camaras_Arquitectonicas"
    c_cam = bpy.data.collections.get(col_name)
    if c_cam is None:
        c_cam = bpy.data.collections.new(col_name)
        bpy.context.scene.collection.children.link(c_cam)

    for o in list(bpy.data.objects):
        if o.name.startswith("Cam_H843_"):
            remove_obj(o.name)

    cam_specs = [
        ("Cam_H843_01_Fachada_Diurna", (3.95, -13.40, 3.90), (3.95, 2.00, 4.15), 25.0, False, 14.0),
        ("Cam_H843_02_Fachada_Nocturna", (3.95, -13.40, 3.90), (3.95, 2.00, 4.15), 25.0, False, 14.0),
        ("Cam_H843_03_Esquina_Diurna", (15.40, -11.40, 4.20), (3.80, 4.20, 4.25), 25.0, False, 14.0),
        ("Cam_H843_04_Esquina_Nocturna", (15.40, -11.40, 4.20), (3.80, 4.20, 4.25), 25.0, False, 14.0),
        ("Cam_H843_05_Aerea_General", (16.80, -11.80, 14.60), (4.00, 5.00, 4.10), 28.0, False, 14.0),
        ("Cam_H843_06_Aerea_Pergola_FV", (4.00, -3.50, 13.40), (3.85, 3.50, 8.40), 28.0, False, 14.0),
        ("Cam_H843_07_Terraza_Roof_Grill", (4.85, 0.65, 7.35), (1.80, 3.85, 6.65), 22.0, False, 14.0),
        ("Cam_H843_08_Zona_Tecnica_HVAC", (2.55, 6.25, 7.20), (2.55, 8.75, 6.35), 24.0, False, 14.0),
        ("Cam_H843_09_Sala_Hall", (3.95, 4.30, 1.55), (1.40, 2.10, 1.35), 21.0, False, 14.0),
        ("Cam_H843_10_Cocina_Comedor", (3.35, 5.95, 1.55), (6.60, 7.10, 1.15), 21.0, False, 14.0),
        ("Cam_H843_11_Bano_Social", (1.85, 7.80, 1.55), (0.65, 5.60, 0.90), 20.0, False, 14.0),
        ("Cam_H843_12_Hab_Huespedes", (3.85, 8.20, 1.55), (1.20, 9.80, 1.15), 21.0, False, 14.0),
        ("Cam_H843_13_Alcoba_Principal", (3.95, 4.15, 4.45), (1.40, 1.65, 4.05), 21.0, False, 14.0),
        ("Cam_H843_14_Vestier_Paso", (5.25, 3.85, 4.45), (5.25, 0.55, 4.00), 20.0, False, 14.0),
        ("Cam_H843_15_Bano_Principal", (6.20, 3.65, 4.45), (7.35, 1.85, 4.05), 20.0, False, 14.0),
        ("Cam_H843_16_Hab_Hija_1", (3.50, 6.85, 4.45), (1.25, 9.20, 4.05), 21.0, False, 14.0),
        ("Cam_H843_17_Hab_Hija_2", (4.55, 6.85, 4.45), (6.85, 9.20, 4.05), 21.0, False, 14.0),
        ("Cam_H843_18_Corredor_Superior", (7.25, 5.95, 4.45), (2.50, 6.00, 4.15), 22.0, False, 14.0),
        ("Cam_H843_19_Escalera", (2.65, 5.22, 1.55), (6.20, 5.22, 3.10), 22.0, False, 14.0),
        ("Cam_H843_20_Planta_1", (4.00, 5.00, 18.00), (4.00, 5.00, 0.00), 35.0, True, 12.2),
        ("Cam_H843_21_Planta_2", (4.00, 5.00, 18.00), (4.00, 5.00, 2.90), 35.0, True, 12.2),
        ("Cam_H843_22_Planta_Cubierta", (4.00, 5.00, 20.00), (4.00, 5.00, 5.90), 35.0, True, 12.8),
        ("Cam_H843_23_Isometrica_P1", (15.50, -8.50, 14.50), (4.00, 5.00, 1.20), 35.0, True, 13.5),
        ("Cam_H843_24_Isometrica_P2", (15.50, -8.50, 16.50), (4.00, 5.00, 4.10), 35.0, True, 13.5),
        ("Cam_H843_25_Isometrica_General", (16.50, -9.50, 17.50), (4.00, 5.00, 3.80), 35.0, True, 15.0),
    ]

    for cname, loc, tgt, lens, is_ortho, ortho_scale in cam_specs:
        cd = bpy.data.cameras.new(cname)
        cd.type = "ORTHO" if is_ortho else "PERSP"
        if is_ortho:
            cd.ortho_scale = ortho_scale
        else:
            cd.lens = lens
        co = bpy.data.objects.new(cname, cd)
        c_cam.objects.link(co)
        co.location = Vector(loc)
        direction = Vector(tgt) - co.location
        up_axis = "Y"
        if abs(direction.normalized().z) > 0.98:
            co.rotation_euler = (0.0, 0.0, 0.0)
        else:
            co.rotation_euler = direction.to_track_quat("-Z", up_axis).to_euler()


def build_solar_panel_15():
    c_inst = bpy.data.collections.get("16_Instalaciones_Domotica")
    ref_beam = bpy.data.objects.get("Pergola_Viga_NS_3")
    ref_col = bpy.data.objects.get("Pergola_Columna_3_2")
    ref_panel = bpy.data.objects.get("Solar_Panel_14")
    ref_frame = bpy.data.objects.get("Solar_Marco_14")
    if ref_beam is None or ref_col is None or ref_panel is None or ref_frame is None:
        raise RuntimeError("Pergola/solar reference objects missing")

    cols_arch = list(ref_beam.users_collection)
    m_steel = ref_beam.data.materials[0]
    m_alum = ref_frame.data.materials[0]
    m_cell = ref_panel.data.materials[0]
    m_epdm = get_mat("MAT_epdm_junta", (0.05, 0.05, 0.06, 1.0), metallic=0.0, roughness=0.85)

    make_box("Pergola_Viga_NS_3", 7.29, 7.41, 0.28, 6.22, 8.65, 8.81, m_steel, cols_arch)
    make_box("Pergola_Viga_EO_Norte_Este_2", 5.10, 7.42, 6.09, 6.21, 8.60, 8.76, m_steel, cols_arch)
    make_box("Pergola_Columna_3_3", 7.28, 7.42, 6.08, 6.22, 5.90, 8.75, m_steel, cols_arch)
    make_box("Pergola_Placa_Base_3_3", 7.23, 7.47, 6.03, 6.27, 5.88, 5.91, m_steel, cols_arch)

    tilt_rad = math.radians(-11.0)
    x0, x1 = 5.07, 7.348
    y0, y1 = 5.006, 6.14
    ri = 4
    z_base = 8.81 + ri * 0.04
    make_box("Solar_Marco_15", x0, x1, y0, y1, z_base, z_base + 0.035, m_alum, cols_arch, rot_euler=(tilt_rad, 0.0, 0.0))
    make_box("Solar_Panel_15", x0 + 0.025, x1 - 0.025, y0 + 0.025, y1 - 0.025, z_base + 0.015, z_base + 0.038, m_cell, cols_arch, rot_euler=(tilt_rad, 0.0, 0.0))

    z_seal = 8.81 + 3 * 0.04
    make_box("Solar_Sello_EPDM_14", x0, x1, 4.976, 5.006, z_seal + 0.01, z_seal + 0.03, m_epdm, cols_arch)

    for o in bpy.data.objects:
        if o.name.startswith("Solar_Panel_"):
            o["rated_power_wp"] = 550.0
    scene = bpy.context.scene
    panels = [o for o in bpy.data.objects if o.name.startswith("Solar_Panel_") and o.type == "MESH"]
    scene["pv_panel_count"] = len(panels)
    scene["pv_module_wp"] = 550.0
    scene["pv_total_wp"] = 550.0 * len(panels)
    scene["pv_total_kwp"] = 0.55 * len(panels)


def configure_furnished_presentation():
    for name in ("11_Mobiliario", "10_Vehiculos", "Mobiliario", "Vehiculos", "Equipamiento", "Decoracion", "Instalaciones"):
        collection = bpy.data.collections.get(name)
        if collection:
            collection.hide_render = False
            for obj in collection.all_objects:
                if obj is not None:
                    obj.hide_render = False


def main():
    root = Path(__file__).resolve().parent.parent
    src_blend = root / "models" / "HOME_PROJECT_HITO_08_4_2.blend"
    dst_blend = root / "models" / "HOME_PROJECT_HITO_08_4_3.blend"
    bpy.ops.wm.open_mainfile(filepath=str(src_blend))

    c_fach = bpy.data.collections.get("14_Fachadas_Y_Vegetacion")
    c_arch = bpy.data.collections.get("Arquitectura")
    c_doors = bpy.data.collections.get("Puertas_Y_Ventanas")
    c_inst = bpy.data.collections.get("16_Instalaciones_Domotica")

    build_front_security_gate(c_fach, c_arch, c_doors)
    build_enhanced_hvac(c_inst)
    build_solar_panel_15()
    rebuild_tropical_trees(root)
    build_reusable_architectural_cameras()
    configure_furnished_presentation()

    for o in bpy.data.objects:
        if o.name.startswith("Lindero_"):
            o.hide_render = True

    bpy.ops.wm.save_as_mainfile(filepath=str(dst_blend))
    print(f"HITO_08_4_3_SAVED: {dst_blend}")


if __name__ == "__main__":
    main()
