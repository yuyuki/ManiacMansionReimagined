// MCP transport pattern adapted from Coding-Solo/godot-mcp 0.1.1 (MIT).
import { Server } from '@modelcontextprotocol/sdk/server/index.js';
import { StdioServerTransport } from '@modelcontextprotocol/sdk/server/stdio.js';
import { CallToolRequestSchema, ListToolsRequestSchema } from '@modelcontextprotocol/sdk/types.js';
import { execFile } from 'node:child_process';
import { promisify } from 'node:util';
import * as fs from 'node:fs/promises';
import { existsSync } from 'node:fs';
import { dirname, join, relative, resolve, isAbsolute } from 'node:path';
import { tmpdir } from 'node:os';
import { fileURLToPath } from 'node:url';
import { randomUUID } from 'node:crypto';
import { check, object, resource, validateRig, parseScene, scene, textures, layer, clip, number, name, bool, nodePath, captureRoot, type Rig } from './model.js';

const exec = promisify(execFile);
const toolDir = resolve(dirname(fileURLToPath(import.meta.url)), '..');
const root = await fs.realpath(process.env.GODOT_PROJECT_ROOT ?? resolve(toolDir,'../../game'));
const godot = process.env.GODOT_PATH ?? resolve(toolDir,'../../Godot/Godot_v4.8-stable_mono_win64_console.exe');
check(isAbsolute(godot), 'GODOT_PATH must be absolute');
check(existsSync(join(root,'project.godot')), 'Project root must contain project.godot');
const maxFile = 16 * 1024 * 1024;
const prefix = 'res://mcp_animation/';
const worker = join(toolDir,'src','worker.gd');

async function safePath(path: string, extension: string, output: boolean): Promise<string> {
  resource(path,extension);
  if (output) check(path.startsWith(prefix), 'Writes and scenes require '+prefix);
  let current = root;
  const parts = path.slice(6).split('/');
  for (let i=0;i<parts.length;i++) {
    current = join(current,parts[i]);
    let stat;
    try { stat = await fs.lstat(current); }
    catch (e) {
      if ((e as NodeJS.ErrnoException).code !== 'ENOENT') throw e;
      const createDirectory = i===0 || (i===1 && path.startsWith(captureRoot));
      check(output && (i === parts.length-1 || createDirectory), 'Missing resource directory');
      if (createDirectory && i<parts.length-1) {
        try { await fs.mkdir(current); } catch (error) {
          if ((error as NodeJS.ErrnoException).code !== 'EEXIST') throw error;
        }
        stat = await fs.lstat(current);
      } else continue;
    }
    check(!stat.isSymbolicLink(), 'Links and junctions are forbidden: '+path);
    const canonical = await fs.realpath(current);
    const rel = relative(root,canonical);
    check(rel && !rel.startsWith('..') && !isAbsolute(rel), 'Resource outside project root');
    if (i<parts.length-1) check(stat.isDirectory(), 'Expected directory');
    else check(stat.isFile() && stat.nlink===1 && stat.size<=maxFile, 'Invalid resource file');
  }
  return current;
}
async function read(path: string): Promise<Buffer | undefined> {
  try {
    const data = await fs.readFile(path);
    check(data.length<=maxFile,'Resource too large');
    return data;
  } catch(e) { if ((e as NodeJS.ErrnoException).code==='ENOENT') return undefined; throw e; }
}
async function commit(path: string, data: Buffer, original: Buffer | undefined, overwrite: boolean, ext: string) {
  check(data.length<=maxFile,'Output too large');
  const target = await safePath(path,ext,true);
  check(!original || overwrite, 'Destination exists; overwrite=true required');
  const temp = join(dirname(target),'.mcp-'+randomUUID()+'.tmp');
  try {
    await fs.writeFile(temp,data,{flag:'wx'});
    const current = await read(await safePath(path,ext,true));
    check(original ? current?.equals(original) : !current,'Destination changed concurrently');
    if (original) await fs.rename(temp,target);
    else await fs.link(temp,target); // Atomic create without clobbering.
  } finally { await fs.unlink(temp).catch(()=>{}); }
}
async function engine(args: string[]) {
  try {
    const result = await exec(godot,args,{timeout:60000,maxBuffer:2*1024*1024,windowsHide:true});
    if (result.stderr.trim()) console.error(result.stderr);
    check(!/\b(?:SCRIPT ERROR|ERROR):/.test(result.stdout+'\n'+result.stderr),'Godot reported errors: '+result.stderr.slice(-4000));
    return result.stdout;
  } catch(e) { throw new Error('Godot process failed: '+(e instanceof Error ? e.message : String(e))); }
}
async function runRig(rig: Rig, request: Record<string,unknown>) {
  const temp = await fs.mkdtemp(join(tmpdir(),'maniac-rig-'));
  try {
    await fs.writeFile(join(temp,'project.godot'),'config_version=5\n[application]\nconfig/name="MCP rig"\n[rendering]\nrenderer/rendering_method="gl_compatibility"\nrenderer/rendering_method.mobile="gl_compatibility"\n');
    for (const texture of textures(rig)) {
      const source = await safePath(texture,'.png',false);
      const data = await read(source);
      check(data && data.subarray(0,8).equals(Buffer.from([137,80,78,71,13,10,26,10])), 'Invalid PNG: '+texture);
      check(data.length>=24 && data.readUInt32BE(16)<=4096 && data.readUInt32BE(20)<=4096,'PNG dimensions too large');
      const target = join(temp,texture.slice(6));
      await fs.mkdir(dirname(target),{recursive:true});
      await fs.writeFile(target,data);
    }
    await fs.writeFile(join(temp,'rig.tscn'),scene(rig));
    await fs.copyFile(worker,join(temp,'worker.gd'));
    await engine(['--headless','--path',temp,'--editor','--import']);
    // Capture outside the staged resource tree; no source path can collide.
    const capturePath = join(temp,'.mcp-'+randomUUID()+'.png');
    const args = ['--path',temp,'--script','res://worker.gd','--',JSON.stringify({...request,capturePath})];
    if (!request.capture) args.unshift('--headless');
    const stdout = await engine(args);
    const results = stdout.split(/\r?\n/).filter(l=>l.startsWith('MCP_RESULT:'));
    check(results.length===1,'Godot returned no unique result');
    const result = object(JSON.parse(results[0].slice(11)));
    const png = request.capture ? await fs.readFile(capturePath) : undefined;
    if (png) check(png.length<=maxFile && png.readUInt32BE(16)===request.width && png.readUInt32BE(20)===request.height,'Invalid capture dimensions');
    return {result,png};
  } finally { await fs.rm(temp,{recursive:true,force:true}); }
}

const s = (description:string) => ({type:'string',description});
const n = (description:string) => ({type:'number',description});
const b = (description:string) => ({type:'boolean',description});
const vector = {type:'array',items:{type:'number'},minItems:2,maxItems:2};
const sceneArg = s('res://mcp_animation/name.tscn');
const overwrite = b('Explicitly replace existing destination');
const layerArgs = {scene:sceneArg,path:s('Bone-relative path, e.g. Torso/Arm'),position:vector,rotation:n('Degrees'),scale:vector,pivot:vector,zIndex:n('Integer depth'),visible:b('Layer visibility'),overwrite};
const sampleArgs = {scene:sceneArg,clip:s('Clip name'),time:n('Seconds')};
const definitions = [
  ['get_project_info','Godot version and authorized root',{},[]],
  ['inspect_scene','Inspect rig, resources, nodes and animation tracks',{scene:sceneArg},['scene']],
  ['create_rig','Create an empty native rig',{scene:sceneArg,overwrite},['scene']],
  ['upsert_bone','Add or edit a bone',layerArgs,['scene','path','overwrite']],
  ['upsert_sprite','Add or edit a sprite',{...layerArgs,texture:s('res:// path to PNG')},['scene','path','overwrite']],
  ['upsert_animation','Add or replace a named clip',{scene:sceneArg,name:s('Clip name'),duration:n('Seconds'),loop:b('Loop'),tracks:{type:'array',items:{type:'object',properties:{node:s('Bone-relative path'),property:{enum:['position','rotation','scale','visible','texture']},keys:{type:'array',items:{type:'object',properties:{time:n('Seconds'),value:{}},required:['time','value']}}},required:['node','property','keys']}},overwrite},['scene','name','duration','tracks','overwrite']],
  ['sample_animation','Evaluate a clip at an explicit time',sampleArgs,['scene','clip','time']],
  ['capture_animation','Render an evaluated pose to PNG',{...sampleArgs,output:s('res://mcp_animation/captures/name.png'),width:n('Pixels, 1–2048'),height:n('Pixels, 1–2048'),overwrite},['scene','clip','time','output','width','height']]
] as const;
const tools = definitions.map(([name,description,properties,required])=>({name,description,inputSchema:{type:'object' as const,properties,required:[...required],additionalProperties:false}}));

async function call(operation:string, raw:unknown) {
  const a = object(raw ?? {});
  const definition = tools.find(t=>t.name===operation);
  check(definition,'Unknown tool');
  check(Object.keys(a).every(k=>Object.hasOwn(definition.inputSchema.properties,k)),'Unknown argument');
  check(definition.inputSchema.required.every(k=>Object.hasOwn(a,k)), 'Missing argument');
  const mayOverwrite = a.overwrite===undefined ? false : bool(a.overwrite);
  if (operation==='get_project_info') return {result:{root,writeRoot:prefix,captureRoot,version:(await engine(['--version'])).trim()}};
  const path = resource(a.scene,'.tscn');
  const original = await read(await safePath(path,'.tscn',true));
  let rig: Rig;
  if (operation==='create_rig') {
    check(!original || mayOverwrite,'Scene exists; overwrite=true required');
    if (original) parseScene(original.toString());
    rig={layers:[],clips:[]};
  } else {
    check(original,'Scene does not exist');
    rig=parseScene(original.toString());
  }
  if (operation==='upsert_bone' || operation==='upsert_sprite') {
    const kind = operation==='upsert_bone' ? 'Bone2D' : 'Sprite2D';
    const node = nodePath(a.path);
    const index = rig.layers.findIndex(l=>l.path===node);
    const previous = rig.layers[index];
    check(!previous || previous.kind===kind,'Cannot change node class');
    const entry = layer(a,kind,previous);
    if (previous) rig.layers[index]=entry; else rig.layers.push(entry);
  } else if (operation==='upsert_animation') {
    const entry=clip(a,rig.layers);
    const index=rig.clips.findIndex(c=>c.name===entry.name);
    if(index>=0) rig.clips[index]=entry; else rig.clips.push(entry);
  }
  rig=validateRig(rig);
  const request: Record<string,unknown> = {};
  if (operation==='sample_animation' || operation==='capture_animation') {
    const selected=rig.clips.find(c=>c.name===name(a.clip));
    check(selected,'Unknown clip');
    request.clip=selected.name;
    request.time=number(a.time,0,selected.duration);
  }
  let output: string | undefined, before: Buffer | undefined;
  if (operation==='capture_animation') {
    output=resource(a.output,'.png');
    check(output.startsWith(captureRoot) && !output.slice(captureRoot.length).includes('/'), 'Capture destination must be a PNG directly in '+captureRoot);
    before=await read(await safePath(output,'.png',true));
    check(!before || mayOverwrite,'Capture exists; overwrite=true required');
    request.capture=true;
    request.width=number(a.width,1,2048);
    request.height=number(a.height,1,2048);
    check(Number.isInteger(request.width) && Number.isInteger(request.height),'Dimensions must be integers');
  }
  const mutation = operation==='create_rig' || operation.startsWith('upsert_');
  if (mutation) check(!original || mayOverwrite,'Scene exists; overwrite=true required');
  const {result,png}=await runRig(rig,request);
  if (mutation) await commit(path,Buffer.from(scene(rig)),original,mayOverwrite,'.tscn');
  if (output && png) await commit(output,png,before,mayOverwrite,'.png');
  return {result:{scene:path,...result,rig,resources:textures(rig),...(output ? {output} : {})},png};
}
const server=new Server({name:'maniac-godot-mcp',version:'1.0.0'},{capabilities:{tools:{}}});
server.setRequestHandler(ListToolsRequestSchema,async()=>({tools}));
let queue: Promise<unknown>=Promise.resolve();
server.setRequestHandler(CallToolRequestSchema,async request=>{
  const task=queue.then(()=>call(request.params.name,request.params.arguments));
  queue=task.catch(()=>{});
  try {
    const {result,png}=await task;
    return {content:[{type:'text' as const,text:JSON.stringify(result)},...(png ? [{type:'image' as const,mimeType:'image/png',data:png.toString('base64')}] : [])]};
  } catch(e) {
    return {isError:true,content:[{type:'text' as const,text:e instanceof Error ? e.message : String(e)}]};
  }
});
await server.connect(new StdioServerTransport());
