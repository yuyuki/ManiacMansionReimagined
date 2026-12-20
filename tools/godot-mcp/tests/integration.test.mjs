import { test } from 'node:test';
import assert from 'node:assert/strict';
import * as fs from 'node:fs/promises';
import { join, resolve } from 'node:path';
import { tmpdir } from 'node:os';
import { deflateSync, inflateSync } from 'node:zlib';
import { execFile } from 'node:child_process';
import { promisify } from 'node:util';
import { setTimeout as delay } from 'node:timers/promises';
import { Client } from '@modelcontextprotocol/sdk/client/index.js';
import { StdioClientTransport } from '@modelcontextprotocol/sdk/client/stdio.js';

function chunk(name,data) {
  const type=Buffer.from(name);
  let crc=0xffffffff;
  for(const byte of Buffer.concat([type,data])) {
    crc^=byte;
    for(let i=0;i<8;i++) crc=(crc>>>1)^((crc&1)?0xedb88320:0);
  }
  const header=Buffer.alloc(4), footer=Buffer.alloc(4);
  header.writeUInt32BE(data.length); footer.writeUInt32BE((crc^0xffffffff)>>>0);
  return Buffer.concat([header,type,data,footer]);
}
function fixture(color) {
  const header=Buffer.alloc(13);
  header.writeUInt32BE(16,0); header.writeUInt32BE(16,4);
  header[8]=8; header[9]=6;
  const row=Buffer.concat([Buffer.alloc(1),...Array.from({length:16},()=>Buffer.from(color))]);
  return Buffer.concat([Buffer.from([137,80,78,71,13,10,26,10]),chunk('IHDR',header),
    chunk('IDAT',deflateSync(Buffer.concat(Array(16).fill(row)))),chunk('IEND',Buffer.alloc(0))]);
}
function decodeRGBA(png) {
  const w=png.readUInt32BE(16),h=png.readUInt32BE(20);
  assert.equal(png[24],8); assert.equal(png[25],6);
  const blocks=[];
  for(let i=8;i<png.length;) {
    const length=png.readUInt32BE(i);
    if(png.toString('ascii',i+4,i+8)==='IDAT') blocks.push(png.subarray(i+8,i+8+length));
    i+=12+length;
  }
  const raw=inflateSync(Buffer.concat(blocks)), pixels=Buffer.alloc(w*h*4);
  function paeth(a,b,c) {
    const p=a+b-c,pa=Math.abs(p-a),pb=Math.abs(p-b),pc=Math.abs(p-c);
    return pa<=pb && pa<=pc ? a : pb<=pc ? b : c;
  }
  for(let y=0;y<h;y++) {
    const filter=raw[y*(w*4+1)];
    for(let x=0;x<w*4;x++) {
      const i=y*w*4+x, a=x>=4?pixels[i-4]:0,b=y?pixels[i-w*4]:0,c=y&&x>=4?pixels[i-w*4-4]:0;
      const predictor=[0,a,b,Math.floor((a+b)/2),paeth(a,b,c)][filter];
      assert.notEqual(predictor,undefined);
      pixels[i]=(raw[y*(w*4+1)+x+1]+predictor)&255;
    }
  }
  return (x,y)=>[...pixels.subarray((y*w+x)*4,(y*w+x)*4+4)];
}
test('real Godot MCP rig, pose, face, render and refusal', {timeout:600000}, async()=>{
  const root=await fs.mkdtemp(join(tmpdir(),'mcp-rig-test-'));
  const external=await fs.mkdtemp(join(tmpdir(),'mcp-rig-external-'));
  const client=new Client({name:'rig-integration',version:'1.0.0'},{capabilities:{}});
  const transport=new StdioClientTransport({command:process.execPath,args:[resolve('build/index.js')],
    env:{...process.env,GODOT_PROJECT_ROOT:root}});
  try {
    await fs.copyFile('tests/fixtures/project.godot',join(root,'project.godot'));
    const red=fixture([255,0,0,255]),green=fixture([0,255,0,255]);
    await fs.writeFile(join(root,'red.png'),red);
    await fs.writeFile(join(root,'green.png'),green);
    await fs.writeFile(join(external,'outside.png'),green);
    await fs.symlink(external,join(root,'outside'),process.platform==='win32'?'junction':'dir');
    await client.connect(transport);
    const list=await client.listTools();
    assert.equal(list.tools.length,8);
    async function call(tool,args={},failure=false) {
      const response=await client.callTool({name:tool,arguments:args},undefined,{timeout:150000});
      assert.equal(!!response.isError,failure,response.content[0].text);
      if(failure) return response.content[0].text;
      return {data:JSON.parse(response.content[0].text),image:response.content.find(c=>c.type==='image')};
    }
    assert.match((await call('get_project_info')).data.version,/4\./);
    const scene='res://mcp_animation/rig.tscn', overwrite=true;
    const mutate=(tool,args)=>call(tool,{scene,overwrite,...args});
    await call('create_rig',{scene});
    await mutate('upsert_bone',{path:'Torso',position:[100,100]});
    await mutate('upsert_bone',{path:'Torso/Arm',position:[50,0]});
    await mutate('upsert_sprite',{path:'Torso/Arm/Hand',position:[50,0],texture:'res://red.png',pivot:[2,0],zIndex:3});
    await mutate('upsert_sprite',{path:'Torso/Mouth',texture:'res://red.png'});
    await mutate('upsert_animation',{name:'pose',duration:1,loop:false,tracks:[
      {node:'Torso/Arm',property:'rotation',keys:[{time:0,value:0},{time:1,value:90}]},
      {node:'Torso/Mouth',property:'texture',keys:[{time:0,value:'res://red.png'},{time:0.5,value:'res://green.png'}]},
      {node:'Torso/Arm/Hand',property:'visible',keys:[{time:0,value:true},{time:0.75,value:false}]}
    ]});
    const snapshot=await fs.readFile(join(root,'mcp_animation','rig.tscn'));
    const godot=process.env.GODOT_PATH ?? resolve('../../Godot/Godot_v4.8-stable_mono_win64_console.exe');
    await fs.copyFile('tests/fixtures/reopen.gd',join(root,'reopen.gd'));
    const run=promisify(execFile);
    await run(godot,['--headless','--path',root,'--editor','--import'],{timeout:60000});
    const reopened=await run(godot,['--headless','--path',root,'--script','res://reopen.gd'],{timeout:60000});
    assert.match(reopened.stdout,/RIG_REOPENED/);
    const inspect=(await call('inspect_scene',{scene})).data;
    assert.equal(inspect.rig.layers.find(l=>l.path.endsWith('Hand')).zIndex,3);
    const getNode=(result,n)=>result.nodes.find(node=>node.path.endsWith('/'+n));
    const sample=async time=>(await call('sample_animation',{scene,clip:'pose',time})).data;
    const half=await sample(0.5);
    assert.ok(Math.abs(getNode(half,'Arm').rotation-45)<0.1);
    assert.ok(Math.abs(getNode(half,'Hand').globalPosition[0]-(150+50/Math.sqrt(2)))<0.1);
    assert.equal(getNode(half,'Mouth').texture,'res://green.png');
    const beforeFace=await sample(0.49);
    assert.equal(getNode(beforeFace,'Mouth').texture,'res://red.png');
    assert.equal(getNode(beforeFace,'Hand').visible,true);
    const afterFace=await sample(0.8);
    assert.equal(getNode(afterFace,'Mouth').texture,'res://green.png');
    assert.equal(getNode(afterFace,'Hand').visible,false);
    for(const time of [0,0.5]) {
      const output='res://mcp_animation/captures/pose'+time+'.png';
      const capture=await call('capture_animation',{scene,clip:'pose',time,width:400,height:400,output});
      const png=Buffer.from(capture.image.data,'base64');
      assert.equal(png.readUInt32BE(16),400); assert.equal(png.readUInt32BE(20),400);
      assert.deepEqual(png,await fs.readFile(join(root,output.slice(6))));
      const pixel=decodeRGBA(png);
      assert.equal(pixel(0,0)[3],0);
      assert.ok(pixel(100,100)[3]>0);
      if(time===0) assert.ok(pixel(198,100)[0]>200);
      else {
        assert.ok(pixel(184,134)[0]>200);
        assert.equal(pixel(198,100)[3],0);
        assert.ok(pixel(100,100)[1]>200);
      }
    }
    await call('create_rig',{scene},true);
    await call('create_rig',{scene:'res://mcp_animation/../bad.tscn'},true);
    await call('create_rig',{scene:join(external,'bad.tscn')},true);
    await call('inspect_scene',{scene:'res://main.tscn'},true);
    await call('upsert_sprite',{scene,overwrite,path:'Torso/Bad',texture:'res://outside/outside.png'},true);
    await call('upsert_animation',{scene,overwrite,name:'bad',duration:1,tracks:[
      {node:'Torso',property:'rotation',keys:[{time:2,value:10}]}
    ]},true);
    assert.match(await call('upsert_animation',{scene,overwrite,name:'bad',duration:1,tracks:[
      {node:'Torso',property:['rotation'],keys:[{time:0,value:[10,20]}]}
    ]},true),/Invalid property/);
    const captureArgs={scene,clip:'pose',time:0,width:400,height:400};
    await call('capture_animation',{...captureArgs,output:'res://mcp_animation/captures/pose0.png'},true);
    await fs.writeFile(join(root,'mcp_animation','source.png'),red);
    const second='res://mcp_animation/second.tscn';
    await call('create_rig',{scene:second});
    await call('upsert_bone',{scene:second,path:'Bone',overwrite});
    await call('upsert_sprite',{scene:second,path:'Bone/Source',texture:'res://mcp_animation/source.png',overwrite});
    await call('capture_animation',{...captureArgs,output:'res://mcp_animation/SOURCE.png',overwrite},true);
    assert.deepEqual(await fs.readFile(join(root,'mcp_animation','source.png')),red);
    await call('upsert_sprite',{scene,overwrite,path:'Torso/Bad',texture:'res://mcp_animation/CAPTURES/pose0.png'},true);
    await fs.symlink(external,join(root,'mcp_animation','linked'),process.platform==='win32'?'junction':'dir');
    await call('create_rig',{scene:'res://mcp_animation/linked/escape.tscn'},true);
    const captureDirectory=join(root,'mcp_animation','captures');
    await fs.rename(captureDirectory,captureDirectory+'-saved');
    await fs.symlink(external,captureDirectory,process.platform==='win32'?'junction':'dir');
    await call('capture_animation',{...captureArgs,output:'res://mcp_animation/captures/escape.png'},true);
    await fs.unlink(captureDirectory).catch(()=>fs.rmdir(captureDirectory));
    await fs.rename(captureDirectory+'-saved',captureDirectory);
    // Change the destination after the server stages the operation but before Godot returns.
    const oldTemp=new Set(await fs.readdir(tmpdir()));
    const collision=join(root,'mcp_animation','collision.tscn');
    const pending=call('create_rig',{scene:'res://mcp_animation/collision.tscn'},true);
    let injected=false;
    for(let i=0;i<200 && !injected;i++) {
      for(const entry of await fs.readdir(tmpdir())) {
        if(oldTemp.has(entry) || !entry.startsWith('maniac-rig-')) continue;
        try {
          await fs.access(join(tmpdir(),entry,'rig.tscn'));
          await fs.writeFile(collision,'concurrent writer',{flag:'wx'});
          injected=true;
        } catch(error) {
          if(error.code!=='ENOENT') throw error;
        }
      }
      if(!injected) await delay(25);
    }
    assert.equal(injected,true,'Concurrent writer must act during Godot staging');
    assert.match(await pending,/changed concurrently|EEXIST/);
    assert.equal(await fs.readFile(collision,'utf8'),'concurrent writer');
    assert.deepEqual(await fs.readFile(join(root,'mcp_animation','rig.tscn')),snapshot);
    assert.deepEqual(await fs.readFile(join(root,'red.png')),red);
    // A changed scene cannot be loaded, including injected script references.
    await fs.writeFile(join(root,'mcp_animation','rig.tscn'),Buffer.concat([snapshot,Buffer.from('\nscript = ExtResource("evil")\n')]));
    await call('inspect_scene',{scene},true);
    await fs.writeFile(join(root,'mcp_animation','rig.tscn'),snapshot);
    await client.close();
    const failing=new Client({name:'rig-failed-process',version:'1.0.0'},{capabilities:{}});
    try {
      await failing.connect(new StdioClientTransport({command:process.execPath,args:[resolve('build/index.js')],
        env:{...process.env,GODOT_PROJECT_ROOT:root,GODOT_PATH:join(external,'missing-executable')}}));
      const response=await failing.callTool({name:'upsert_bone',arguments:{scene,path:'Torso',rotation:10,overwrite:true}});
      assert.equal(response.isError,true);
      assert.deepEqual(await fs.readFile(join(root,'mcp_animation','rig.tscn')),snapshot);
    } finally { await failing.close(); }
  } finally {
    await client.close().catch(()=>{});
    await fs.rm(root,{recursive:true,force:true});
    await fs.rm(external,{recursive:true,force:true});
  }
});
