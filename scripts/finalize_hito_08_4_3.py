import hashlib
import json
import math
import struct
import zlib
from datetime import datetime, timezone
from pathlib import Path


ROOT = Path(__file__).resolve().parent.parent


def digest(path):
    with path.open('rb') as stream:
        return hashlib.file_digest(stream, 'sha256').hexdigest()


def png_size(path):
    with path.open('rb') as stream:
        assert stream.read(8) == b'\x89PNG\r\n\x1a\n', str(path)
        dimensions = None
        while True:
            length = struct.unpack('>I', stream.read(4))[0]
            kind = stream.read(4)
            data = stream.read(length)
            crc = struct.unpack('>I', stream.read(4))[0]
            assert zlib.crc32(kind + data) & 0xffffffff == crc, str(path)
            if kind == b'IHDR':
                dimensions = struct.unpack('>II', data[:8])
            if kind == b'IEND':
                return dimensions


def main():
    report = json.loads((ROOT / 'validation/HITO_08_4_3_BLENDER_VALIDATION.json').read_text())
    assert report['all_passed'] and report['solar_panels_count'] == 15
    records = []
    model_hash = digest(ROOT / report['blend_file'])
    for original in report['blender_renders']:
        record = dict(original)
        path = ROOT / record['file']
        assert digest(path) == record['sha256'], f'Stale render hash: {path}'
        assert png_size(path) == (3840, 2160)
        record['source_sha256'] = model_hash
        record['generated_at_utc'] = datetime.fromtimestamp(path.stat().st_mtime, timezone.utc).isoformat()
        record['samples'] = 24
        record['denoising'] = 'OPTIX'
        records.append(record)
    scene = ROOT / 'unity/Assets/HomeProject/Scenes/HomeProject_Main.unity'
    for path in sorted((ROOT / 'renders/hito_08_4_3/unity').rglob('*.png')):
        width, height = png_size(path)
        records.append({'file': path.relative_to(ROOT).as_posix(), 'engine': 'Unity URP',
                        'width': width, 'height': height, 'sha256': digest(path),
                        'source_file': scene.relative_to(ROOT).as_posix(), 'source_sha256': digest(scene),
                        'generated_at_utc': datetime.fromtimestamp(path.stat().st_mtime, timezone.utc).isoformat()})
    manifest = {'milestone': 'Hito 8.4.3', 'verified_at_utc': datetime.now(timezone.utc).isoformat(),
                'blender_count': len(report['blender_renders']), 'unity_count': len(records) - len(report['blender_renders']),
                'png_crc_verified': True, 'renders': records}
    (ROOT / 'docs/RENDER_MANIFEST.json').write_text(json.dumps(manifest, indent=2), encoding='utf-8')
    catalog = {'milestone': 'Hito 8.4.3', 'source_file': report['blend_file'], 'source_sha256': model_hash,
               'panel_count': 15, 'module_wp': 550, 'total_wp': 8250, 'total_kwp': 8.25, 'matrix': [3, 5],
               'frame_dimensions_m': [2.278, 1.134, 0.035], 'rotation_x_degrees': -11,
               'module_surface_area_m2': round(15 * 2.278 * 1.134, 6),
               'module_face_horizontal_projection_m2': round(15 * 2.278 * 1.134 * math.cos(math.radians(11)), 6),
               'full_energy_simulation': 'Not started; Hito 8.4.4',
               'panels': [{'id': f'Solar_Panel_{i:02d}', 'rated_power_wp': 550} for i in range(1, 16)]}
    (ROOT / 'docs/PHOTOVOLTAIC_CATALOG.json').write_text(json.dumps(catalog, indent=2), encoding='utf-8')
    print(json.dumps({'blender': manifest['blender_count'], 'unity': manifest['unity_count'], 'hashes_and_png_crc': 'PASS'}))


if __name__ == '__main__':
    main()
