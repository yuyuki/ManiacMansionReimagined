// Native scene restricted to a reproducible, declarative rig format.
export type Vec = [number, number];
export type Property = 'position' | 'rotation' | 'scale' | 'visible' | 'texture';
export type Value = Vec | number | boolean | string;
export interface Layer {
  path: string; kind: 'Bone2D' | 'Sprite2D'; position: Vec; rotation: number;
  scale: Vec; pivot: Vec; zIndex: number; visible: boolean; texture?: string;
}
export interface Track { node: string; property: Property; keys: {time: number; value: Value}[] }
export interface Clip { name: string; duration: number; loop: boolean; tracks: Track[] }
export interface Rig { layers: Layer[]; clips: Clip[] }
export function check(ok: unknown, message: string): asserts ok {
  if (!ok) throw new Error(message);
}
export function object(x: unknown): Record<string, unknown> {
  check(x && typeof x === 'object' && !Array.isArray(x), 'Expected object');
  return x as Record<string, unknown>;
}
export function name(x: unknown): string {
  check(typeof x === 'string' && /^[A-Za-z][A-Za-z0-9_]{0,63}$/.test(x), 'Invalid name');
  return x;
}
export function nodePath(x: unknown): string {
  check(typeof x === 'string' && x.length <= 512, 'Invalid node path');
  return x.split('/').map(name).join('/');
}
export function number(x: unknown, min = -1e6, max = 1e6): number {
  check(typeof x === 'number' && Number.isFinite(x) && x >= min && x <= max, 'Invalid numeric value');
  return x;
}
export function bool(x: unknown): boolean {
  check(typeof x === 'boolean', 'Expected boolean');
  return x;
}
export function vec(x: unknown): Vec {
  check(Array.isArray(x) && x.length === 2, 'Expected [x,y]');
  return [number(x[0]), number(x[1])];
}
export function resource(x: unknown, ext: string): string {
  check(typeof x === 'string' && x.startsWith('res://') && x.length <= 512, 'Expected res:// path');
  const parts = x.slice(6).split('/');
  check(parts.every(p => /^[A-Za-z0-9_][A-Za-z0-9_. -]*$/.test(p) && !/[. ]$/.test(p) &&
    !/^(con|prn|aux|nul|com[1-9]|lpt[1-9])(?:\.|$)/i.test(p)), 'Invalid resource path');
  check(x.endsWith(ext), 'Expected '+ext+' resource');
  return x;
}
export const captureRoot = 'res://mcp_animation/captures/';
export function sourceTexture(x: unknown): string {
  const path = resource(x,'.png');
  check(!path.toLowerCase().startsWith(captureRoot), 'Capture directory is reserved for output');
  return path;
}
export function layer(raw: unknown, kind: Layer['kind'], previous?: Layer): Layer {
  const a = object(raw);
  const result: Layer = {path: nodePath(a.path), kind,
    position: vec(a.position ?? previous?.position ?? [0,0]),
    rotation: number(a.rotation ?? previous?.rotation ?? 0),
    scale: vec(a.scale ?? previous?.scale ?? [1,1]),
    pivot: vec(a.pivot ?? previous?.pivot ?? [0,0]),
    zIndex: number(a.zIndex ?? previous?.zIndex ?? 0,-4096,4096),
    visible: bool(a.visible ?? previous?.visible ?? true)};
  check(Number.isInteger(result.zIndex), 'zIndex must be an integer');
  if (kind === 'Sprite2D') result.texture = sourceTexture(a.texture ?? previous?.texture);
  else check(result.pivot.every(v => v === 0), 'Bone pivot is its local origin');
  return result;
}
export function clip(raw: unknown, layers: Layer[]): Clip {
  const a = object(raw);
  const duration = number(a.duration,0.001,3600);
  check(Array.isArray(a.tracks) && a.tracks.length <= 256, 'Invalid tracks');
  const tracks: Track[] = a.tracks.map(rawTrack => {
    const t = object(rawTrack);
    const node = nodePath(t.node);
    const target = layers.find(l => l.path === node);
    check(target, 'Unknown track node '+node);
    check(typeof t.property === 'string' && ['position','rotation','scale','visible','texture'].includes(t.property), 'Invalid property');
    const property = t.property as Property;
    check(property !== 'texture' || target.kind === 'Sprite2D', 'Texture requires Sprite2D');
    check(Array.isArray(t.keys) && t.keys.length > 0 && t.keys.length <= 1024, 'Invalid keys');
    let last = -1;
    const keys = t.keys.map(rawKey => {
      const k = object(rawKey);
      const time = number(k.time,0,duration);
      check(time > last, 'Key times must increase strictly'); last = time;
      const value = property === 'rotation' ? number(k.value) : property === 'visible' ? bool(k.value) :
        property === 'texture' ? sourceTexture(k.value) : vec(k.value);
      return {time,value};
    });
    return {node,property,keys};
  });
  check(new Set(tracks.map(t => t.node+':'+t.property)).size === tracks.length, 'Duplicate track');
  return {name:name(a.name),duration,loop:bool(a.loop ?? false),tracks};
}
export function validateRig(raw: unknown): Rig {
  const a = object(raw);
  check(Array.isArray(a.layers) && a.layers.length <= 256 && Array.isArray(a.clips) && a.clips.length <= 64,'Invalid rig size');
  const layers: Layer[] = [];
  for (const rawLayer of a.layers) {
    const l = object(rawLayer);
    check(l.kind === 'Bone2D' || l.kind === 'Sprite2D','Invalid node class');
    const item = layer(l,l.kind);
    const parent = item.path.includes('/') ? item.path.slice(0,item.path.lastIndexOf('/')) : '';
    check(!layers.some(x => x.path === item.path), 'Duplicate node');
    check(parent ? layers.some(x => x.path === parent && x.kind === 'Bone2D') : item.kind === 'Bone2D',
      'Nodes must attach to Skeleton2D or a parent bone; sprites require a bone');
    layers.push(item);
  }
  const clips = a.clips.map(c => clip(c,layers));
  check(new Set(clips.map(c => c.name)).size === clips.length,'Duplicate clip');
  return {layers,clips};
}
export function textures(rig: Rig): string[] {
  return [...new Set([...rig.layers.flatMap(l => l.texture ? [l.texture] : []),
    ...rig.clips.flatMap(c => c.tracks.filter(t => t.property === 'texture').flatMap(t => t.keys.map(k => k.value as string)))])].sort();
}
const quote = JSON.stringify;
const v2 = (v: Vec) => 'Vector2('+v.join(', ')+')';
const radians = (v: number) => v * Math.PI / 180;
export function scene(rig: Rig): string {
  const paths = textures(rig);
  const ref = (p: string) => 'ExtResource("'+(paths.indexOf(p)+1)+'")';
  const lines = ['[gd_scene load_steps='+ (paths.length+rig.clips.length+2)+' format=3]',
    '; mcp_rig '+JSON.stringify(rig),''];
  for (const [i,p] of paths.entries()) lines.push('[ext_resource type="Texture2D" path='+quote(p)+' id="'+(i+1)+'"]');
  for (const [i,c] of rig.clips.entries()) {
    lines.push('', '[sub_resource type="Animation" id="clip_'+i+'"]',
      'resource_name = '+quote(c.name),'length = '+c.duration,'loop_mode = '+Number(c.loop));
    for (const [j,t] of c.tracks.entries()) {
      const prefix = 'tracks/'+j+'/';
      const discrete = t.property === 'visible' || t.property === 'texture';
      const values = t.keys.map(k => t.property === 'texture' ? ref(k.value as string) :
        t.property === 'rotation' ? radians(k.value as number) : Array.isArray(k.value) ? v2(k.value) : String(k.value));
      lines.push(prefix+'type = "value"',prefix+'imported = false',prefix+'enabled = true',
        prefix+'path = NodePath('+quote('Skeleton/'+t.node+':'+t.property)+')',
        prefix+'interp = '+(discrete ? 0 : 1),prefix+'loop_wrap = false',
        prefix+'keys = { "times": PackedFloat32Array('+t.keys.map(k=>k.time).join(', ')+
        '), "transitions": PackedFloat32Array('+t.keys.map(()=>1).join(', ')+
        '), "update": '+Number(discrete)+', "values": ['+values.join(', ')+'] }');
    }
  }
  lines.push('', '[sub_resource type="AnimationLibrary" id="library"]',
    '_data = { '+rig.clips.map((c,i)=>quote(c.name)+': SubResource("clip_'+i+'")').join(', ')+' }',
    '', '[node name="Rig" type="Node2D"]','', '[node name="Skeleton" type="Skeleton2D" parent="."]');
  for (const l of rig.layers) {
    const parts = l.path.split('/');
    const n = parts.pop()!;
    lines.push('', '[node name='+quote(n)+' type='+quote(l.kind)+' parent='+quote(['Skeleton',...parts].join('/'))+']',
      'position = '+v2(l.position),'rotation = '+radians(l.rotation),'scale = '+v2(l.scale),
      'z_index = '+l.zIndex,'visible = '+l.visible);
    if (l.kind === 'Bone2D') {
      // Rest transform is the local bind pose (rotation and scale included).
      const r = radians(l.rotation), c = Math.cos(r), s = Math.sin(r);
      lines.push('rest = Transform2D('+[c*l.scale[0],s*l.scale[0],-s*l.scale[1],c*l.scale[1],...l.position].join(', ')+')',
        'auto_calculate_length_and_angle = false','length = 32.0');
    } else lines.push('texture = '+ref(l.texture!),'offset = '+v2([-l.pivot[0],-l.pivot[1]]));
  }
  lines.push('', '[node name="AnimationPlayer" type="AnimationPlayer" parent="."]','libraries = { &"": SubResource("library") }','');
  return lines.join('\n');
}
export function parseScene(content: string): Rig {
  const metadata = content.split('\n')[1];
  check(metadata?.startsWith('; mcp_rig '), 'Scene is outside supported rig format');
  const rig = validateRig(JSON.parse(metadata.slice(10)));
  check(scene(rig) === content, 'Scene differs from supported declarative rig; refusing to load');
  return rig;
}
