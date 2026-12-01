"""Convert a GLB (from an image-to-3D tool) into a Unity-ready FBX with Blender, headless.

Usage (from the repo root):
  "/Volumes/OS/Blender.app/Contents/MacOS/Blender" --background --factory-startup \
      --python tools/asset-pipeline/glb_to_fbx.py -- <input.glb> <output.fbx> [--height METERS]

What it does:
  1. Imports the GLB into an empty scene.
  2. Optionally scales the whole model so its height is --height metres (1 unit = 1 m,
     art bible section 8), then moves it so the pivot sits at the feet: lowest point on
     the ground (z = 0), centred on x/y.
  3. Writes every embedded image out as a PNG in a `textures/` folder beside the FBX,
     named `<fbx name>_<image name>.png`, so textures can be repainted (art bible section 6).
  4. Exports an FBX with the axis and scale settings Unity expects (Y up, -Z forward,
     no leaf bones), textures referenced from that folder rather than embedded.

It never overwrites the input file. It exits 1 with a message when the input is
missing, the GLB imports no mesh, or the export fails.
"""
import os
import sys

import bpy
from mathutils import Vector


def parse_args():
    argv = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
    if len(argv) < 2:
        fail("usage: ... -- <input.glb> <output.fbx> [--height METERS]")
    src, dst, height = argv[0], argv[1], None
    if "--height" in argv:
        i = argv.index("--height")
        try:
            height = float(argv[i + 1])
        except (IndexError, ValueError):
            fail("--height needs a number of metres, e.g. --height 1.75")
        if height <= 0:
            fail("--height must be greater than 0")
    return os.path.abspath(src), os.path.abspath(dst), height


def fail(msg):
    print(f"glb_to_fbx: ERROR: {msg}")
    sys.exit(1)


def world_bounds(objs):
    lo = Vector((float("inf"),) * 3)
    hi = Vector((float("-inf"),) * 3)
    for ob in objs:
        for corner in ob.bound_box:
            p = ob.matrix_world @ Vector(corner)
            lo = Vector(map(min, lo, p))
            hi = Vector(map(max, hi, p))
    return lo, hi


def main():
    src, dst, height = parse_args()
    if not os.path.isfile(src):
        fail(f"input not found: {src}")
    if os.path.abspath(src) == os.path.abspath(dst):
        fail("output must differ from input")

    # Empty scene (--factory-startup gives the default cube, camera and light).
    bpy.ops.object.select_all(action="SELECT")
    bpy.ops.object.delete()

    bpy.ops.import_scene.gltf(filepath=src)
    meshes = [ob for ob in bpy.context.scene.objects if ob.type == "MESH"]
    if not meshes:
        fail("the GLB contains no mesh")

    # One parent so scale and offset apply to the whole model.
    roots = [ob for ob in bpy.context.scene.objects if ob.parent is None]
    pivot = bpy.data.objects.new("pivot", None)
    bpy.context.scene.collection.objects.link(pivot)
    for ob in roots:
        ob.parent = pivot
    bpy.context.view_layer.update()

    lo, hi = world_bounds(meshes)
    size = hi - lo
    if height:
        if size.z <= 0:
            fail("model has no height to scale")
        k = height / size.z
        pivot.scale = (k, k, k)
        bpy.context.view_layer.update()
        lo, hi = world_bounds(meshes)
    centre = (lo + hi) / 2
    pivot.location -= Vector((centre.x, centre.y, lo.z))
    bpy.context.view_layer.update()

    # Bake the pivot's transform into the children, then drop the pivot.
    for ob in list(pivot.children):
        mw = ob.matrix_world.copy()
        ob.parent = None
        ob.matrix_world = mw
    bpy.data.objects.remove(pivot)
    bpy.ops.object.select_all(action="DESELECT")
    for ob in meshes:
        ob.select_set(True)
    bpy.context.view_layer.objects.active = meshes[0]
    bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)

    # Textures out as PNG files beside the FBX.
    out_dir = os.path.dirname(dst)
    tex_dir = os.path.join(out_dir, "textures")
    os.makedirs(tex_dir, exist_ok=True)
    base = os.path.splitext(os.path.basename(dst))[0]
    written = []
    for img in bpy.data.images:
        if img.type != "IMAGE" or img.size[0] == 0:
            continue
        name = "".join(c if c.isalnum() or c in "-_" else "_" for c in img.name.rsplit(".", 1)[0])
        path = os.path.join(tex_dir, f"{base}_{name}.png")
        img.filepath_raw = path
        img.file_format = "PNG"
        img.save()
        written.append(path)

    bpy.ops.export_scene.fbx(
        filepath=dst,
        use_selection=False,
        apply_unit_scale=True,
        apply_scale_options="FBX_SCALE_ALL",
        axis_forward="-Z",
        axis_up="Y",
        add_leaf_bones=False,
        path_mode="RELATIVE",
        embed_textures=False,
        bake_anim=bool(bpy.data.actions),
    )
    if not os.path.isfile(dst):
        fail(f"export did not produce {dst}")

    lo, hi = world_bounds(meshes)
    size = hi - lo
    tris = sum(sum(len(p.vertices) - 2 for p in ob.data.polygons) for ob in meshes)
    print(f"glb_to_fbx: OK {dst}")
    print(f"glb_to_fbx: meshes {len(meshes)} · triangles {tris} · size x{size.x:.2f} y{size.y:.2f} z{size.z:.2f} m")
    for p in written:
        print(f"glb_to_fbx: texture {p}")
    if not written:
        print("glb_to_fbx: no textures found in the GLB")


main()
