import {existsSync,readFileSync,writeFileSync} from "node:fs";

const id=process.argv[2]?.toLowerCase();
const options=process.argv.slice(3);
if(!id || !/^[a-z][a-z0-9_]*$/.test(id) || options.length>1 || options.some(option=>option!=="--verify"))
  throw Error("Usage: node tools/sprite/build.mjs <id> [--verify]");
const verify=options.includes("--verify");
const cfg=JSON.parse(readFileSync(new URL(`profiles/${id}.json`,import.meta.url)));
const {segment,armLength,footDepth,stride,soles,leftScale}=cfg;
const depth="depthStride" in cfg;
const {preserveKnee=false,squareSwingFoot=false}=cfg;
const kneeWeights=cfg.kneeWeights ?? {front:[0.85,0.6],rear:[0.62,0.25]};
const out=new URL(`../../game/assets/sprites/${id}/`,import.meta.url);
const invalid=field=>{throw Error(`${id}: invalid profile field '${field}'`)};
const {PI, sin, cos, acos, atan2, hypot} = Math;
const fmt = n => {
  if(!Number.isFinite(n)) throw Error(`${id}: non-finite value in generated rig or animation`);
  return +n.toFixed(5);
};
const vec = (x,y) => `Vector2(${fmt(x)}, ${fmt(y)})`;
// Reuse the approved demo layout for all rigs.
const idleResources="res://assets/sprites/bernard";
const expressionShader='[ext_resource type="Shader" path="res://assets/sprites/expression.gdshader" id="breath_shader"]';
if(typeof cfg.name!=="string" || !/^[A-Za-z][A-Za-z0-9_]*$/.test(cfg.name)) invalid("name");
if(cfg.morphology==="tentacle") {
  if(depth) invalid("depthStride");
  if("idleExpressions" in cfg) invalid("idleExpressions");
  buildTentacle();
  process.exit(0);
}
if("morphology" in cfg) invalid("morphology");
for(const field of ["preserveKnee","squareSwingFoot"])
  if(field in cfg && typeof cfg[field]!=="boolean") invalid(field);
const trouserEase=cfg.trouserEase ?? 0;
const calfVolume=cfg.calfVolume ?? 0;
finite(calfVolume,"calfVolume");
if(calfVolume<0 || (calfVolume && (!preserveKnee || trouserEase))) invalid("calfVolume");
finite(trouserEase,"trouserEase");
if(trouserEase<0 || (trouserEase && !preserveKnee)) invalid("trouserEase");
function finite(value,field,positive=false) {
  if(!Number.isFinite(value) || (positive && value<=0)) invalid(field);
}
function tuple(value,length,field) {
  if(!Array.isArray(value) || value.length!==length || !value.every(Number.isFinite)) invalid(field);
}
for(const side of ["front","rear"]) {
  tuple(kneeWeights[side],2,`kneeWeights.${side}`);
  const [inner,outer]=kneeWeights[side];
  if(inner>1 || outer<0 || outer>inner) invalid(`kneeWeights.${side}`);
}
for(const field of ["segment","armLength","footDepth","stride","scale","cycle","rest"]) finite(cfg[field],field,true);
for(const field of ["armSwing","lean","stance","breath","headLayer"]) finite(cfg[field],field);
const frontElbowFlex = cfg.frontElbowFlex ?? 0;
if(cfg.idleArmAngle!==undefined) finite(cfg.idleArmAngle,"idleArmAngle");
const walkArmAngle=cfg.walkArmAngle ?? 0.13;
finite(walkArmAngle,"walkArmAngle");
finite(frontElbowFlex,"frontElbowFlex");
const farHipOffset=cfg.farHipOffset ?? 0;
finite(farHipOffset,"farHipOffset");
if(farHipOffset<0) invalid("farHipOffset");
for(const field of ["head","headOffset","torso","waist"]) tuple(cfg[field],2,field);
if(!Array.isArray(cfg.torsoUV) || cfg.torsoUV.length<6 || cfg.torsoUV.length%2 || !cfg.torsoUV.every(Number.isFinite)) invalid("torsoUV");
tuple(cfg.leg,4,"leg");
for(const key of ["shoulderFade","neckFade"]) {
  if(cfg[key]===undefined) continue;
  tuple(cfg[key],2,key);
  const [start,end]=cfg[key];
  if(start<0 || end<=start) invalid(key);
}
function opacityAt(y,[start,end]) {
  return Math.max(0,Math.min(1,(y-start)/(end-start)));
}
if(cfg.leg.slice(0,2).some(value=>value<=0)) invalid("leg dimensions");
for(const side of ["R","L"]) {
  tuple(cfg.shoulders?.[side],2,`shoulders.${side}`);
  tuple(cfg.arms?.[side],4,`arms.${side}`);
  if(cfg.arms[side].slice(0,2).some(value=>value<=0)) invalid(`arms.${side} dimensions`);
  finite(cfg.hemLift?.[side],`hemLift.${side}`);
  if(!Array.isArray(soles?.[side]) || !soles[side].length) invalid(`soles.${side}`);
  soles[side].forEach((point,index)=>tuple(point,2,`soles.${side}[${index}]`));
  if(!cfg.integratedFeet) tuple(cfg.feet?.[side],2,`feet.${side}`);
}
if(!cfg.integratedFeet) {
  tuple(leftScale,2,"leftScale");
  if(leftScale.some(value=>value<=0)) invalid("leftScale");
}
if(!Array.isArray(cfg.hipProfile) || !cfg.hipProfile.length) invalid("hipProfile");
for(const [index,row] of cfg.hipProfile.entries()) {
  if(!Array.isArray(row) || row.length!==2) invalid(`hipProfile[${index}]`);
  finite(row[0],`hipProfile[${index}].y`);
  const rear=row[1]?.[2];
  tuple(row[1],rear===undefined?2:3,`hipProfile[${index}].weightWidth`);
  if(rear!==undefined && (rear<0 || rear>1)) invalid(`hipProfile[${index}].rear`);
}
if(!Array.isArray(cfg.ankleRows) || !cfg.ankleRows.length) invalid("ankleRows");
for(const [index,row] of cfg.ankleRows.entries()) {
  if(!Array.isArray(row) || ![5,6].includes(row.length)) invalid(`ankleRows[${index}]`);
  tuple(row.slice(0,5),5,`ankleRows[${index}]`);
  if(row.length===6) tuple(row[5],3,`ankleRows[${index}].light`);
}
for(const field of ["hipShift","sway","hipDrop"]) if(field in cfg) finite(cfg[field],field);
if(cfg.dropCurve!==undefined) tuple(cfg.dropCurve,12,"dropCurve");
if(cfg.longCoat && !cfg.skirt) invalid("longCoat requires skirt");
if(cfg.longDress && (!cfg.skirt || cfg.longCoat)) invalid("longDress requires skirt without longCoat");
if(cfg.recovery!==undefined) {
  if(!Array.isArray(cfg.recovery) || cfg.recovery.length!==10) invalid("recovery");
  cfg.recovery.forEach((point,index)=>tuple(point,3,`recovery[${index}]`));
}
if(cfg.toe) {
  tuple(cfg.toe.pivot,2,"toe.pivot");
  tuple(cfg.toe.roll,4,"toe.roll");
  tuple(cfg.toe.release,3,"toe.release");
  if(cfg.toe.flexLimit!==undefined) {
    finite(cfg.toe.flexLimit,"toe.flexLimit");
    if(cfg.toe.flexLimit<0) invalid("toe.flexLimit");
  }
}

const clips=[{id:"idle",duration:cfg.rest,poses:16},{id:"walk",duration:cfg.cycle,poses:24}];

// Source pixels, origin on the floor below the hip. Local +Y along each limb.
const parts = ["head","torso","arm_right","arm_left","leg","leg_left","shoe","shoe_left"];
const requiredParts=parts.filter(p=>!cfg.integratedFeet || !p.startsWith("shoe"));
const expressions=cfg.idleExpressions;
const canBlink=expressions && !expressions.opaqueGlasses;
const blinkParts=canBlink ? ["head_blink","front_blink",...(cfg.oppositeHead?["head_reverse_blink"]:[])] : [];
function pngSize(part,field) {
  const path=new URL(`parts/${part}.png`,out);
  if(!existsSync(path)) invalid(field);
  const png=readFileSync(path);
  if(png.length<24 || png.toString("hex",0,8)!=="89504e470d0a1a0a" || png.toString("ascii",12,16)!=="IHDR")
    invalid(field);
  return [png.readUInt32BE(16),png.readUInt32BE(20)];
}
function orientationView(direction) {
  const field=`orientationViews.${direction}`;
  const view=cfg.orientationViews[direction];
  if(view?.part!==`${direction}_idle`) invalid(`${field}.part`);
  // Validate against the actual PNG, including direct Node scene rebuilds.
  const [width,height]=pngSize(view.part,`${field}.part`);
  tuple(view.ground,2,`${field}.ground`);
  const [x,y]=view.ground;
  if(!view.ground.every(Number.isInteger) || x<=0 || x>=width || y<=0 || y>height)
    invalid(`${field}.ground`);
  return view;
}
function buildTentacle() {
  finite(cfg.scale,"scale",true);
  for(const key of ["cycle","stride","depth","height"]) finite(cfg.hop?.[key],"hop."+key,true);
  if(!cfg.orientationViews || Object.keys(cfg.orientationViews).sort().join(",")!=="back,front,right")
    invalid("orientationViews");
  const views=Object.fromEntries(["front","right","back"].map(direction=>[direction,orientationView(direction)]));
  let demo=`[gd_scene format=3]

[ext_resource type="Script" path="res://assets/sprites/orientation_demo.gd" id="demo"]
`;
  for(const [direction,view] of Object.entries(views))
    demo+=`[ext_resource type="Texture2D" path="res://assets/sprites/${id}/parts/${view.part}.png" id="${direction}"]\n`;
  demo+=`
[node name="OrientationDemo" type="Node2D"]
script = ExtResource("demo")

[node name="Ground" type="Line2D" parent="."]
points = PackedVector2Array(100, 750, 1800, 750)
width = 2.0
default_color = Color(0.7, 0.7, 0.7, 1)
`;
  for(const [name,direction,x,sign] of [["Front","front",300,1],["Right","right",730,1],
      ["Back","back",1160,1],["Left","right",1590,-1]]) {
    const [groundX,groundY]=views[direction].ground;
    demo+=`
[node name="${name}" type="Sprite2D" parent="."]
position = ${vec(x-sign*groundX*cfg.scale,750-groundY*cfg.scale)}
scale = ${vec(sign*cfg.scale,cfg.scale)}
texture = ExtResource("${direction}")
centered = false
`;
  }
  for(const field of ["rest","breath","breathRow"]) finite(cfg[field],field,true);
  const directions=[["right","Right"],["front","Front"],["back","Back"]];
  let rig=`[gd_scene format=3]

${expressionShader}
`;
  let sprites=`[node name="${cfg.name}" type="Node2D"]\n`;
  sprites+=`metadata/walk_stride = ${fmt(cfg.hop.stride*cfg.scale)}
metadata/depth_stride = ${fmt(cfg.hop.depth*cfg.scale)}
metadata/hop = true
`;
  for(const [direction] of directions)
    rig+=`[ext_resource type="Texture2D" path="res://assets/sprites/${id}/parts/${direction}_idle.png" id="${direction}_idle"]\n`;
  for(const [direction,node] of directions) {
    const clip=direction==="right"?"idle":"idle_"+direction;
    rig+=`
[sub_resource type="Animation" id="${clip}"]
resource_name = "${clip}"
length = ${cfg.rest}
loop_mode = 1
`;
    directions.forEach(([,other],index)=>rig+=valueTrack(index,other+":visible",[0],[node===other],true));
    const view=breathingView(direction,node,cfg.breathRow,direction==="right");
    rig+=breathingTrack(node)+resetExpression(4,node)+hideHops(6)+view.material;
    sprites+=view.sprite;
  }
  const actions=actionClips(directions);
  // Keep the pivot on the ground during compression. Only the artwork
  // leaves the ground, so the room anchor always follows the requested path.
  for(const [direction,node] of directions) {
    const [x,y]=views[direction].ground;
    sprites+=`
[node name="Hop${node}" type="Sprite2D" parent="."]
visible = false
texture = ExtResource("${direction}_idle")
centered = false
offset = ${vec(-x,-y)}
scale = ${vec(cfg.scale,cfg.scale)}
`;
    const name=direction==="right"?"walk":"walk_"+direction;
    actions.entries+=`, &"${name}": SubResource("${name}")`;
    rig+=`
[sub_resource type="Animation" id="${name}"]
resource_name = "${name}"
length = ${cfg.hop.cycle}
loop_mode = 1
`;
    directions.forEach(([,other],index)=>{
      rig+=valueTrack(index,other+":visible",[0],[false],true);
    });
    // Godot deserializes tracks in order; an index beyond the next slot is discarded.
    directions.forEach(([,other],index)=>{
      rig+=valueTrack(index+3,"Hop"+other+":visible",[0],[node===other],true);
    });
    const phases=[0,.07,.12,.20,.30,.40,.50,.60,.70,.80,.88,.93,1];
    const times=phases.map(t=>t*cfg.hop.cycle);
    const stretch=[1,.89,1.08,1.05,1.02,1,1,1,1.02,1.05,1.08,.89,1];
    rig+=valueTrack(6,"Hop"+node+":scale",times,stretch.map(s=>vec(cfg.scale/Math.sqrt(s),cfg.scale*s)));
    rig+=valueTrack(7,"Hop"+node+":position",times,phases.map(t=>{
      const arc=Math.max(0,1-((t-.5)/.38)**2);
      return vec(0,-arc*cfg.hop.height*cfg.scale);
    }));
  }
  rig+=actions.resources+`
[sub_resource type="AnimationLibrary" id="clips"]
_data = {&"idle": SubResource("idle"), &"idle_front": SubResource("idle_front"), &"idle_back": SubResource("idle_back")${actions.entries}}

${sprites}
[node name="AnimationPlayer" type="AnimationPlayer" parent="."]
libraries = {&"": SubResource("clips")}
autoplay = "idle"
`;
  writeOutputs([["orientation_demo.tscn",demo],[id+".tscn",rig],["idle_demo.tscn",idleDemoScene()]],
    `OK: ${id} orientation and idle scenes reproducible; base ground=(0,0)`);
}
if("orientationViews" in cfg) {
  const views=cfg.orientationViews;
  if(!views || Object.keys(views).sort().join(",")!=="back,front") invalid("orientationViews");
  for(const direction of ["front","back"]) orientationView(direction);
}
if("idleExpressions" in cfg) {
  if(!expressions || typeof expressions!=="object" || Array.isArray(expressions) || !cfg.orientationViews ||
     ("opaqueGlasses" in expressions && typeof expressions.opaqueGlasses!=="boolean"))
    invalid("idleExpressions");
  const {blinkStart,blinkDuration,breathRow}=expressions;
  finite(breathRow,"idleExpressions.breathRow",true);
  if(canBlink) {
    finite(blinkStart,"idleExpressions.blinkStart",true);
    finite(blinkDuration,"idleExpressions.blinkDuration",true);
    if(blinkStart+blinkDuration>=cfg.rest || blinkDuration>0.25) invalid("idleExpressions.blinkDuration");
  } else if("blinkStart" in expressions || "blinkDuration" in expressions) invalid("idleExpressions.opaqueGlasses");
  for(const closed of blinkParts) {
    const open=closed==="front_blink"?"front_idle":closed.replace(/_blink$/,"");
    if(pngSize(open,open).join(",")!==pngSize(closed,closed).join(",")) invalid(closed);
  }
}
for(const part of [...requiredParts,...(cfg.oppositeLeg?["leg_reverse"]:[]),...(cfg.oppositeHead?["head_reverse"]:[]),...(cfg.oppositeTorso?["torso_reverse"]:[])])
  if(!existsSync(new URL(`parts/${part}.png`,out))) throw Error(`${id}: missing prepared part '${part}.png'`);
let scene = "[gd_scene format=3]\n";
if(depth) {
  finite(cfg.depthStride,"depthStride",true);
  if(!expressions || cfg.depthStride>400) invalid("depthStride");
  if(id!=="bernard") {
    for(const direction of ["front","back"]) {
      const field="legSplit."+direction;
      const split=cfg.legSplit?.[direction];
      tuple(split,2,field);
      const [w,h]=pngSize(direction+"_idle",field);
      if(split[0]<w*.4 || split[0]>w*.6 || split[1]<h*.55 || split[1]>h*.86) invalid(field);
    }
  }
  const folder=id==="bernard"?"bernard/":"";
  scene+='\n[ext_resource type="Script" path="res://assets/sprites/'+folder+'depth_walk.gd" id="depth"]\n';
}
for (const part of requiredParts)
  scene += `\n[ext_resource type="Texture2D" path="res://assets/sprites/${id}/parts/${part}.png" id="${part}"]\n`;
if(expressions) {
  for(const part of ["front_idle","back_idle",...blinkParts])
    scene+=`[ext_resource type="Texture2D" path="res://assets/sprites/${id}/parts/${part}.png" id="${part}"]\n`;
  scene+=expressionShader+"\n";
}

if(cfg.oppositeLeg) scene+=`
[ext_resource type="Texture2D" path="res://assets/sprites/${id}/parts/leg_reverse.png" id="reverse"]
`;
if(cfg.oppositeHead) scene+='[ext_resource type="Texture2D" path="res://assets/sprites/'+id+'/parts/head_reverse.png" id="reverse_head"]\n';
if(cfg.oppositeTorso) scene+='[ext_resource type="Texture2D" path="res://assets/sprites/'+id+'/parts/torso_reverse.png" id="reverse_torso"]\n';
if(cfg.oppositeHead || cfg.oppositeLeg || (cfg.oppositeTorso && !cfg.skirt)) scene+='[ext_resource type="Script" path="res://assets/sprites/side_texture.gd" id="side"]\n';
if(cfg.skirt) scene+='[ext_resource type="Script" path="res://assets/sprites/skirt.gd" id="skirt"]\n';

let nodes = `
[node name="${cfg.name}" type="Node2D"]
${depth?"metadata/depth_stride = "+fmt(cfg.depthStride*cfg.scale)+"\n":""}${depth && id!=="bernard"?"metadata/walk_stride = "+fmt(stride*cfg.scale)+"\n":""}
[node name="Skeleton" type="Skeleton2D" parent="."]
scale = ${vec(cfg.scale,cfg.scale)}
`;
const paths = {}, origins = {Skeleton:[0,0]};
function bone(name,parent,x,y,length) {
  const path = paths[parent] ?? "Skeleton";
  paths[name] = path+"/"+name;
  origins[name] = [origins[parent][0]+x,origins[parent][1]+y];
  nodes += `
[node name="${name}" type="Bone2D" parent="${path}"]
position = ${vec(x,y)}
rest = Transform2D(1, 0, 0, 1, ${x}, ${y})
auto_calculate_length_and_angle = false
bone_angle = ${length<0?-1.570796:1.570796}
length = ${Math.abs(length)}
`;
}
function sprite(parent,part,x,y,z,scale=[1,1]) {
  nodes += `
[node name="Art" type="Sprite2D" parent="${paths[parent]}"]
z_index = ${z+4}
texture = ExtResource("${part}")
centered = false
scale = ${vec(...scale)}
position = ${vec(-x*scale[0],-y*scale[1])}
`;
}

// Blend across the ball of the foot, keeping the toe box rigid.
const toe = cfg.toe;
const toeWeight = x => Math.max(0,Math.min(1,0.5+(x-toe.pivot[0])/88));
const toeColumns = () => [-44,-22,0,22,44].map(d=>toe.pivot[0]+d);
const bind=(name,ws)=>`NodePath("${paths[name].slice(9)}"), PackedFloat32Array(${ws.map(fmt)})`;
function shoeMesh(s,part,z) {
  const [x,y]=origins["Foot"+s], [px,py]=cfg.feet[s];
  const [sx,sy]=s==="R"?[1,1]:leftScale;
  const [l,t,r,b]=cfg.crops[part] ?? [0,0,...cfg.variants[part].size];
  const points=[],uv=[],strips=[],weights=[];
  for(const u of [-px*sx,...toeColumns(),(r-l-px)*sx]) {
    const i=weights.length;
    for(const v of [0,b-t]) {
      points.push(fmt(x+u),fmt(y+(v-py)*sy));
      uv.push(fmt(px+u/sx),v);
      weights.push(toeWeight(u));
    }
    if(i) strips.push(`PackedInt32Array(${i-2},${i},${i+1},${i-1})`);
  }
  nodes+=`
[node name="${part}" type="Polygon2D" parent="Skeleton"]
z_index = ${z+4}
texture = ExtResource("${part}")
skeleton = NodePath("..")
polygon = PackedVector2Array(${points})
uv = PackedVector2Array(${uv})
polygons = [${strips}]
bones = [${bind("Foot"+s,weights.map(w=>1-w))}, ${bind("Toe"+s,weights)}]
`;
}

// Horizontal strips, blended across the joint. Rest vertices in skeleton space.
// Mesh rows in drawing pixels from the knee. The calf tapers towards the shorts.
const fabricWeights={0:0.5,40:0.41,80:0.18};
const calfWeights={"-40":0.23,"-20":0.5,0:1,20:0.76,40:0.48,80:0.12};
if(cfg.calfBlend!==undefined) {
  tuple(cfg.calfBlend,3,"calfBlend");
  const [inner,middle,outer]=cfg.calfBlend;
  if(!calfVolume || inner>1 || middle>inner || outer>middle || outer<0) invalid("calfBlend");
  // Spread the extra volume across both sides of the knee crease.
  for(const sign of [-1,1]) {
    calfWeights[sign*20]=inner;
    calfWeights[sign*40]=middle;
    calfWeights[sign*80]=outer;
  }
}
function skin(upper,lower,part,w,h,px,py,z,foot=null) {
  const [x,y] = origins[upper], joint = origins[lower][1]-y+py;
  const points=[], uv=[], strips=[], weights=[], footWeights=[], colors=[], waistWeights=[];
  const front=foot==="FootR";
  const farHip=foot==="FootL" && farHipOffset>0;
  const followWaist=front || farHip;
  const columns=foot?[0,px-52,px,px+52,w]:[0,w];
  const bareToes=foot && cfg.integratedFeet && toe;
  if(bareToes) {
    columns.push(...toeColumns().map(u=>px+u-cfg.ankleRows.at(-1)[2]));
    columns.sort((a,b)=>a-b);
  }
  // Extra rows round the exposed kneecap without filling its natural fold.
  const exposed=foot && preserveKnee && !trouserEase;
  const offsets=exposed ? [-80,-40,-20,0,20,40,80] : [-80,-40,0,40,80];
  const rows=[0,...offsets.map(offset=>joint+offset)].map(dy=>[dy]);
  const fade=part==="arm_right" && cfg.shoulderFade;
  if(fade) {
    if(fade[1]>=rows[1][0]) invalid("shoulderFade");
    rows.splice(1,0,...fade.filter(v=>v>0).map(v=>[v]));
  }
  // The top of the visible thigh follows the belt, then blends into the swinging leg.
  // Texture row -> belt weight and width relative to the original thigh.
  const hipProfile=new Map(cfg.hipProfile);
  if(followWaist) rows.splice(0,1,...Array.from(hipProfile.keys(),v=>[v]));
  // UV row, foot influence, side shift, flare, slope, rear/centre/front light.
  const hemLift=foot?cfg.hemLift[foot.at(-1)]:0;
  if(foot) rows.push(...cfg.ankleRows);
  else rows.push([h]);
  const knee=[], rearWeights=[];
  let previousY=-1;
  for(const [dy,influence=0,shift=0,flare=1,slope=0,light=[1,1,1]] of rows) {
    // Align the painted kneecap to the joint without moving the ankle.
    const [v,center]=(foot ? cfg.legUV?.[dy] : null) ?? [dy,px];
    const start=weights.length;
    if(dy<=previousY || dy>h || v<0 || v>h || (start && v<=uv.at(-1)))
      throw Error("Invalid mesh row "+part+" "+dy);
    previousY=dy;
    const [waist,width,rearWaist=waist]=followWaist && hipProfile.has(dy)?hipProfile.get(dy):[0,flare];
    for(const dx of columns) {
      const side=Math.max(-1,Math.min(1,(dx-px)/52));
      const shade=light[1+Math.sign(side)];
      const lift=foot?hemLift*Math.max(0,Math.min(1,(dy-394)/160)):0;
      const instep=slope*Math.max(0,side);
      const offsetX=shift+(dx-center)*width-waist*cfg.waist[0];
      const offsetY=dy-py-lift+instep-waist*cfg.waist[1];
      points.push(fmt(x+offsetX),fmt(y+offsetY));
      // Stabilize the back of the shorts without pinning the front hem to the pelvis.
      waistWeights.push(side<0 ? waist+(rearWaist-waist)*(-side) : waist);
      uv.push(dx,v);
      colors.push(shade,shade,shade,fade ? opacityAt(dy,fade) : 1);
      footWeights.push(influence);
      // Rotate the central row at half bend to keep its width. Round the
      // kneecap more than the fabric folding behind the joint.
      if(foot && preserveKnee) {
        const distance=Math.abs(dy-joint);
        const rear=side<0;
        // Spread the fold over the rows 40 and 80 px either side of the knee.
        const clothWeight=rear && trouserEase ? (fabricWeights[distance] ?? 0) : 0;
        const calfWeight=rear && calfVolume ? (calfWeights[dy-joint] ?? 0) : 0;
        const [inner,outer]=side>0 ? kneeWeights.front : kneeWeights.rear;
        const jointWeight=distance===20 ? inner : distance===40 ? outer : 0;
        knee.push(distance===0 ? 1 : clothWeight || calfWeight || jointWeight);
        rearWeights.push(clothWeight || calfWeight);
        weights.push(dy>joint ? 1-knee.at(-1) : 0);
      } else {
        weights.push(Math.max(0,Math.min(1,0.5+(dy-joint)/120)));
      }
      const i=weights.length-1, prev=i-columns.length;
      if(start && i>start) strips.push(`PackedInt32Array(${prev-1},${prev},${i},${i-1})`);
    }
  }
  if(weights.some((v,i)=>v<footWeights[i] || v+waistWeights[i]>1))
    throw Error("Overlapping joint weights: "+part);
  const bindings=[bind(upper,weights.map((v,i)=>1-v-waistWeights[i]-(knee[i]??0))),
    bind(lower,weights.map((v,i)=>v-footWeights[i]))];
  if(foot && preserveKnee) bindings.push(bind("Knee"+foot.at(-1),knee.map((v,i)=>v-rearWeights[i])));
  if(foot && trouserEase) bindings.push(bind("Fabric"+foot.at(-1),rearWeights));
  if(foot && calfVolume) bindings.push(bind("Calf"+foot.at(-1),rearWeights));
  if(followWaist) bindings.push(bind(farHip?"FarHip":"Chest",waistWeights));
  if(bareToes) {
    const toes=footWeights.map((v,i)=>v*toeWeight(points[2*i]-x));
    bindings.push(bind(foot,footWeights.map((v,i)=>v-toes[i])),bind("Toe"+foot.at(-1),toes));
  } else if(foot) bindings.push(bind(foot,footWeights));
  nodes += `
[node name="${part}" type="Polygon2D" parent="Skeleton"]
z_index = ${z+4}
texture = ExtResource("${part}")
skeleton = NodePath("..")
polygon = PackedVector2Array(${points})
uv = PackedVector2Array(${uv})
polygons = [${strips}]
bones = [${bindings}]
${front && cfg.oppositeLeg?'script = ExtResource("side")\nleft_facing = ExtResource("reverse")\n':""}${foot || fade?`vertex_colors = PackedColorArray(${colors})`:""}
`;
}
bone("Hip","Skeleton",0,-(2*segment+footDepth-7),80);
bone("Chest","Hip",0,-55,-355);
if(farHipOffset) bone("FarHip","Chest",0,55,40);
bone("Head","Chest",...cfg.headOffset,-300);
// Follow the slanted lower edge of the belt. The thigh supplies the pocket.
nodes+=`
[node name="Art" type="Polygon2D" parent="${paths.Chest}"]
z_index = 7
texture = ExtResource("torso")
polygon = PackedVector2Array(${cfg.torsoUV.map((v,i)=>v-cfg.torso[i%2])})
uv = PackedVector2Array(${cfg.torsoUV})
`;
if(cfg.neckFade) {
  const colors=cfg.torsoUV.filter((_,i)=>i%2).flatMap(y=>[1,1,1,opacityAt(y,cfg.neckFade)]);
  nodes+=`vertex_colors = PackedColorArray(${colors})\n`;
}
if(cfg.skirt) nodes+='script = ExtResource("skirt")\n';
if(cfg.longCoat) nodes+='long_coat = true\n';
if(cfg.longDress) nodes+='long_dress = true\n';
if(cfg.oppositeTorso) {
  if(!cfg.skirt) nodes+='script = ExtResource("side")\n';
  nodes+='left_facing = ExtResource("reverse_torso")\n';
}
sprite("Head","head",...cfg.head,cfg.headLayer);
if(expressions) {
  scene+=`
[sub_resource type="ShaderMaterial" id="face"]
resource_local_to_scene = true
shader = ExtResource("breath_shader")
${mouthParameters("head")}`;
  nodes+='material = SubResource("face")\n';
}
if(cfg.oppositeHead) nodes+='script = ExtResource("side")\nleft_facing = ExtResource("reverse_head")\n';
if(cfg.oppositeHead && canBlink) nodes+='right_blink = ExtResource("head_blink")\nleft_blink = ExtResource("head_reverse_blink")\n';
for(const near of [false,true]) {
  const s=near?"R":"L";
  bone("Thigh"+s,"Hip",0,0,segment);
  bone("Shin"+s,"Thigh"+s,0,segment,segment);
  if(preserveKnee) bone("Knee"+s,"Thigh"+s,0,segment,40);
  if(trouserEase) bone("Fabric"+s,"Knee"+s,0,0,40);
  if(calfVolume) bone("Calf"+s,"Knee"+s,0,0,40);
  bone("Foot"+s,"Shin"+s,0,segment,footDepth);
  if(toe) bone("Toe"+s,"Foot"+s,...toe.pivot,48);
  if(!cfg.integratedFeet) {
    if(toe) shoeMesh(s,near?"shoe":"shoe_left",near?1:-3);
    else if(near) sprite("FootR","shoe",...cfg.feet.R,1);
    else sprite("FootL","shoe_left",...cfg.feet.L,-3,leftScale);
  }
  skin("Thigh"+s,"Shin"+s,near?"leg":"leg_left",...cfg.leg,near?2:-2,"Foot"+s);
  bone("Arm"+s,"Chest",...cfg.shoulders[s],armLength);
  bone("Forearm"+s,"Arm"+s,0,armLength,220);
  skin("Arm"+s,"Forearm"+s,near?"arm_right":"arm_left",...cfg.arms[s],near?5:-4);
}

// 24 poses adapted from bernard_walk_right_v4.png for 265 px leg segments.
// The pelvis drops after impact and rises over the supporting leg.
const pelvis=[571,568,565,567,575,584,590,592,589,582,576,573];
const contact=[-.27,-.13,0,0,0,0,0,0,0,0,.03,.11,.25,.42];
// Ankle X, sole clearance and pitch during recovery.
const recovery=[
  [-209,7,.58],[-201,21,.70],[-168,38,.74],[-111,55,.63],
  [-38,64,.46],[45,58,.28],[122,43,.08],[181,29,-.10],
  [213,18,-.23],[207,10,-.30]
];
function step(frame,s,hip,shift) {
  let [x,lift,pitch]=(cfg.recovery ?? recovery)[frame-contact.length] ?? [stride*(.25-frame/24),0,contact[frame]];
  if(frame>=contact.length && !cfg.recovery) x*=stride/816;
  if(toe && frame>=10 && frame<14) pitch=toe.roll[frame-10];
  const flex=toe && frame>=10 ? (frame<14 ? Math.min(pitch,toe.flexLimit??pitch) : toe.release[frame-14]??0) : 0;
  const depth=()=>Math.max(...soles[s].map(([u,v])=>{
    const rigid=u*sin(pitch)+v*cos(pitch);
    if(!flex) return rigid;
    const [a,b]=toe.pivot;
    const bent=a*sin(pitch)+b*cos(pitch)+(u-a)*sin(pitch-flex)+(v-b)*cos(pitch-flex);
    return rigid+toeWeight(u)*(bent-rigid);
  }));
  // Integrate the rolling radius while the sole is planted.
  if(flex && frame<contact.length) {
    const [a,b]=toe.pivot;
    x+=a*(1-cos(pitch))+b*sin(pitch);
  } else if(frame<contact.length) x+=pitch*(footDepth+Math.abs(pitch)*(pitch<0?30:82));
  // The toe clearance changes the ankle height, which changes the shin angle.
  // Ease out of toe-off and back into the forward heel strike.
  if(squareSwingFoot && frame>=contact.length && frame<=20) {
    const blend=frame===14 || frame===19 ? 0.7 : frame===20 ? 0.45 : 1;
    const original=pitch;
    for(let i=0;i<16;i++) {
      const shin=legAngles(x-shift,-depth()-lift-hip).shin;
      const next=original+blend*(shin-original);
      if(Math.abs(next-pitch)<1e-6) break;
      pitch=next;
    }
  }
  return [x,-depth()-lift,pitch,flex];
}

function legAngles(x,dy) {
  const bend=acos(Math.min(1,hypot(x,dy)/(2*segment)));
  const axis=-atan2(x,dy);
  return {thigh:axis-bend,shin:axis+bend,bend};
}

function pose(t,walk) {
  const a=2*PI*t, breath=sin(a);
  const frame=Math.round(t*24);
  const drop=cfg.dropCurve?.[frame%12] ?? (595-pelvis[frame%12]+(cfg.hipDrop??0));
  const hip=-(2*segment+footDepth)+(walk?drop:2);
  const shift=walk?(cfg.hipShift??0)*sin(a-0.6):0;
  const chest=walk?cfg.lean+0.016*sin(2*a)+(cfg.sway??0)*sin(a-0.6):0.012*breath;
  const p={"Hip:position":vec(shift,hip),"Chest:position":vec(0,-55+(walk?0:-cfg.breath*breath)),
    "Chest:rotation":chest,"Head:rotation":walk?-0.045+0.023*sin(2*a-1):0.022*sin(a-0.8)};
  for(const s of ["R","L"]) {
    const side=s==="R"?1:-1;
    const phase=(frame+(side<0?12:0))%24;
    const [target,y,pitch,flex=0]=walk?step(phase,s,hip,shift):[-side*cfg.stance,-footDepth,0];
    const x=target-shift;
    if(toe) p["Toe"+s+":rotation"]=-flex;
    if(hypot(x,y-hip)>2*segment) throw Error(`Unreachable ankle: ${s} frame ${phase}`);
    const {thigh,bend}=legAngles(x,y-hip);
    if(preserveKnee) p["Knee"+s+":rotation"]=bend;
    // Stiff trousers bridge the hollow behind the bent knee. Only the
    // rear edge moves along the bisector. The centre row takes half the offset.
    if(trouserEase) p["Fabric"+s+":position"]=vec(walk ? -2*trouserEase*sin(bend)**2 : 0,0);
    if(calfVolume) p["Calf"+s+":scale"]=vec(1+calfVolume*sin(bend)**2,1);
    p["Thigh"+s+":rotation"]=thigh;
    p["Shin"+s+":rotation"]=2*bend;
    p["Foot"+s+":rotation"]=pitch-thigh-2*bend;
    const restAngle=cfg.idleArmAngle ?? (0.075+side*0.068);
    p["Arm"+s+":rotation"]=(walk?walkArmAngle+side*cfg.armSwing*cos(a-0.15):restAngle+0.02*breath)-chest;
    const forward = Math.max(0,-side*cos(a-0.15));
    p["Forearm"+s+":rotation"]=walk
      ? -0.24+side*0.15*cos(a-0.58)-frontElbowFlex*forward**2
      : -0.14-0.03*breath;
  }
  if(farHipOffset) {
    // Reveal the far hip only as the near thigh swings ahead. The waist
    // weights taper to zero along the thigh, leaving the foot target intact.
    const lead=sin(p["ThighL:rotation"])-sin(p["ThighR:rotation"]);
    p["FarHip:position"]=vec(walk ? -farHipOffset*Math.max(0,lead) : 0,55);
  }
  return p;
}
function clip(name,duration,count,walk) {
  const frames=Array.from({length:count+1},(_,i)=>pose((i%count)/count,walk));
  scene+=`
[sub_resource type="Animation" id="${name}"]
resource_name = "${name}"
length = ${duration}
loop_mode = 1
`;
  Object.keys(frames[0]).forEach((key,i)=>{
    const [bone,prop]=key.split(":");
    const tr="tracks/"+i;
    const times=frames.map((_,j)=>fmt(j*duration/count));
    // An integer zero would quantize the toe rotation to whole radians in Godot.
    const values=frames.map(f=>bone.startsWith("Toe") ? f[key].toFixed(5) :
      typeof f[key]==="string"?f[key]:fmt(f[key]));
    scene+=`${tr}/type = "value"
${tr}/path = NodePath("${paths[bone]}:${prop}")
${tr}/interp = 1
${tr}/keys = {"times": PackedFloat32Array(${times}), "transitions": PackedFloat32Array(${frames.map(()=>1)}), "update": 0, "values": [${values}]}
`;
  });
  if(expressions) {
    let index=Object.keys(frames[0]).length;
    for(const [path,value] of [["Skeleton:visible",true],["Front:visible",false],["Back:visible",false]])
      scene+=valueTrack(index++,path,[0],[value],true);
    if(canBlink) scene+=blinkTrack(index++,paths.Head+"/Art","head",name==="idle");
    scene+=resetExpression(index,paths.Head+"/Art");
    if(depth) scene+=hideDepth(index+2);
  }
}
function valueTrack(index,path,times,values,discrete=false) {
  const tr="tracks/"+index;
  return `${tr}/type = "value"
${tr}/path = NodePath("${path}")
${tr}/interp = 1
${tr}/keys = {"times": PackedFloat32Array(${times.map(fmt)}), "transitions": PackedFloat32Array(${times.map(()=>1)}), "update": ${discrete?1:0}, "values": [${values}]}
`;
}
function hideDepth(index) {
  return valueTrack(index,"WalkFront:visible",[0],[false],true)
    +valueTrack(index+1,"WalkBack:visible",[0],[false],true);
}
function hideHops(index) {
  return ["Right","Front","Back"].map((node,i)=>valueTrack(index+i,"Hop"+node+":visible",[0],[false],true)).join("");
}
function blinkTrack(index,path,part,enabled) {
  // A mirrored head selects both its open and closed texture in side_texture.gd.
  const asymmetric=part==="head" && cfg.oppositeHead;
  const open=asymmetric?false:`ExtResource("${part}")`;
  const closed=asymmetric?true:`ExtResource("${part==="head"?"head_blink":"front_blink"}")`;
  const {blinkStart,blinkDuration}=expressions;
  return valueTrack(index,path+(asymmetric?":blinking":":texture"),enabled?[0,blinkStart,blinkStart+blinkDuration]:[0],
    enabled?[open,closed,open]:[open],true);
}
for(const definition of clips) clip(definition.id,definition.duration,definition.poses,definition.id==="walk");
if(expressions) {
  for(const [direction,node] of [["front","Front"],["back","Back"]]) {
    const name="idle_"+direction;
    scene+=`
[sub_resource type="Animation" id="${name}"]
resource_name = "${name}"
length = ${cfg.rest}
loop_mode = 1
`;
    scene+=valueTrack(0,"Skeleton:visible",[0],[false],true);
    scene+=valueTrack(1,"Front:visible",[0],[direction==="front"],true);
    scene+=valueTrack(2,"Back:visible",[0],[direction==="back"],true);
    scene+=breathingTrack(node);
    if(direction==="front" && canBlink) scene+=blinkTrack(4,"Front","front_idle",true);
    scene+=resetExpression(direction==="front" && canBlink?5:4,node);
    if(depth) scene+=hideDepth(direction==="front" && canBlink?7:6);
    const view=breathingView(direction,node,expressions.breathRow);
    scene+=view.material;
    nodes+=view.sprite;
  }
}
// Coordinates in the original PNG: left corner, right corner and centre Y.
function mouthParameters(part) {
  function read(name) {
    const points=cfg.mouth?.[name];
    tuple(points,5,"mouth."+name);
    const [w,h]=pngSize(name==="front"?"front_idle":name,name);
    const [x,y,right,otherY,center]=points;
    if(x<=0 || right<=x || right>=w || [y,otherY,center].some(v=>v<=0 || v>=h))
      invalid("mouth."+name);
    return points;
  }
  const normal=read(part);
  const reversed=part==="head" && cfg.oppositeHead?read("head_reverse"):normal;
  return `shader_parameter/corners = Vector4(${normal.slice(0,4)})
shader_parameter/other_corners = Vector4(${reversed.slice(0,4)})
shader_parameter/lip_centers = ${vec(normal[4],reversed[4])}
`;
}
function resetExpression(index,node) {
  const target=node+":material:shader_parameter/";
  return valueTrack(index,target+"jaw",[0],["0.0"])+valueTrack(index+1,target+"reaction",[0],["0.0"]);
}
function actionClips(directions) {
  // Speech loops while a line is displayed. The two reactions end on the idle pose.
  const gestures={
    speak:{times:[0,.09,.16,.24,.31,.43,.50,.62],jaw:[.66,.15,.82,0,.45,.08,0,.66],
      motion:[.15,.06,.24,.12,.17,.04,0,.15],loop:true},
    fear:{times:[0,.12,.18,.24,.30,.36,.44,.53,.62,.75,.9,1.12],jaw:[0,.61,.52,.62,.53,.6,.54,.6,.5,.5,.4,0],
      motion:[0,-1,-.77,-1,-.75,-.96,-.73,-.92,-.71,-.84,-.63,0]},
    surprise:{times:[0,.055,.14,.24,.43,.6,.82],jaw:[0,.35,1,.95,.9,.52,0],
      motion:[0,-.16,1,.85,.82,.51,0]}
  };
  let resources="", entries="";
  for(const [direction,node] of directions) {
    const profile=node==="Skeleton";
    const face=profile?paths.Head+"/Art":node;
    const faceVisible=cfg.morphology!=="tentacle" && direction!=="back";
    for(const [id,{times,jaw,motion,loop}] of Object.entries(gestures)) {
      const name=id+(direction==="right"?"":"_"+direction);
      entries+=`, &"${name}": SubResource("${name}")`;
      resources+=`
[sub_resource type="Animation" id="${name}"]
resource_name = "${name}"
length = ${times.at(-1)}
loop_mode = ${loop?1:0}
`;
      let index=0;
      function curve(path,values) {
        resources+=valueTrack(index++,path,times,values.map(v=>v.toFixed(5)));
      }
      for(const [,other] of directions) resources+=valueTrack(index++,other+":visible",[0],[node===other],true);
      if(depth) {
        resources+=hideDepth(index);
        index+=2;
      } else if(cfg.morphology==="tentacle") {
        resources+=hideHops(index);
        index+=3;
      }
      // Force open eyes even when an action interrupts the closed frame.
      if(faceVisible && canBlink) resources+=blinkTrack(index++,face,profile?"head":"front_idle",false);
      const target=face+":material:shader_parameter/";
      curve(target+"jaw",faceVisible?jaw:times.map(()=>0));
      curve(target+"reaction",loop && faceVisible?times.map(()=>0):motion);
      if(!profile) {
        curve(target+"breath_pixels",motion.map(v=>loop && faceVisible?-cfg.breath*v*3:0));
        continue;
      }
      // Establish every bone at rest before posing the upper body, including
      // interrupted walking poses. Hip, leg and foot anchors remain at rest.
      const rest=pose(0,false);
      for(const [key,value] of Object.entries(rest)) {
        const [bone,prop]=key.split(":");
        const path=paths[bone]+":"+prop;
        if(key==="Chest:rotation") curve(path,motion.map(v=>-v*(loop ? .055 : .115)));
        else if(key==="Head:rotation") curve(path,motion.map(v=>value-v*(loop ? .11 : .14)));
        else if(key==="Chest:position") resources+=valueTrack(index++,path,times,
          motion.map(v=>vec(0,-55-v*(loop?8:16))));
        else if(bone.startsWith("Forearm")) curve(path,motion.map(v=>value-Math.abs(v)*(loop ? .12 : 1.04)));
        else if(bone.startsWith("Arm")) curve(path,motion.map(v=>value-Math.abs(v)*(loop ? .05 : .28)));
        else resources+=valueTrack(index++,path,[0],[typeof value==="string"?value:value.toFixed(5)]);
      }
    }
  }
  return {resources,entries};
}
function breathingTrack(node) {
  const times=Array.from({length:17},(_,i)=>i*cfg.rest/16);
  const displacement=times.map(t=>(cfg.breath*(1-cos(2*PI*t/cfg.rest))/2).toFixed(5));
  return valueTrack(3,node+":material:shader_parameter/breath_pixels",times,displacement);
}
function breathingView(direction,node,fixedRow,visible=false) {
  const [groundX,groundY]=cfg.orientationViews[direction].ground;
  const [,height]=pngSize(direction+"_idle",direction);
  if(fixedRow>=groundY) invalid(cfg.morphology==="tentacle"?"breathRow":"idleExpressions.breathRow");
  const material=`
[sub_resource type="ShaderMaterial" id="breath_${direction}"]
resource_local_to_scene = true
shader = ExtResource("breath_shader")
shader_parameter/full_body = true
${direction==="front" && cfg.morphology!=="tentacle"?mouthParameters("front"):""}shader_parameter/jaw = 0.0
shader_parameter/reaction = 0.0
shader_parameter/breath_pixels = 0.0
shader_parameter/fixed_row = ${fmt(fixedRow/height)}
`;
  const sprite=`
[node name="${node}" type="Sprite2D" parent="."]
visible = ${visible}
material = SubResource("breath_${direction}")
position = ${vec(-groundX*cfg.scale,-groundY*cfg.scale)}
scale = ${vec(cfg.scale,cfg.scale)}
texture = ExtResource("${direction}_idle")
centered = false
`;
  return {material,sprite};
}
const actions=expressions?actionClips([["right","Skeleton"],["front","Front"],["back","Back"]]):{resources:"",entries:""};
if(depth) {
  for(const [direction,node,sign] of [["front","WalkFront",1],["back","WalkBack",-1]]) {
    const [x,y]=cfg.orientationViews[direction].ground;
    const name="walk_"+direction;
    nodes+=`
[node name="${node}" type="Polygon2D" parent="."]
visible = false
position = ${vec(-x*cfg.scale,-y*cfg.scale)}
scale = ${vec(cfg.scale,cfg.scale)}
texture = ExtResource("${direction}_idle")
script = ExtResource("depth")
${id==="bernard"?"":"leg_split = "+vec(...cfg.legSplit[direction])+"\n"}stride = ${cfg.depthStride}
facing = ${sign}
`;
    actions.resources+=`
[sub_resource type="Animation" id="${name}"]
resource_name = "${name}"
length = ${cfg.cycle}
loop_mode = 1
`;
    for(const [index,other] of ["Skeleton","Front","Back","WalkFront","WalkBack"].entries())
      actions.resources+=valueTrack(index,other+":visible",[0],[node===other],true);
    actions.resources+=valueTrack(5,node+":phase",[0,cfg.cycle],["0.0","1.0"]);
    actions.entries+=`, &"${name}": SubResource("${name}")`;
  }
}
scene+=actions.resources+`
[sub_resource type="AnimationLibrary" id="clips"]
_data = {&"idle": SubResource("idle"), &"walk": SubResource("walk")${expressions?', &"idle_front": SubResource("idle_front"), &"idle_back": SubResource("idle_back")':""}${actions.entries}}
`+nodes+`
[node name="AnimationPlayer" type="AnimationPlayer" parent="."]
libraries = {&"": SubResource("clips")}
autoplay = "idle"
playback_default_blend_time = 0.15
`;
const demo=`[gd_scene format=3]

[ext_resource type="PackedScene" path="res://assets/sprites/${id}/${id}.tscn" id="1"]
[ext_resource type="Script" path="res://assets/sprites/demo.gd" id="2"]

[node name="Demo" type="Node2D"]
script = ExtResource("2")
stride = ${fmt(stride*cfg.scale)}

[node name="Actor" parent="." instance=ExtResource("1")]
`;
const outputs=[[id+".tscn",scene],["demo.tscn",demo]];
if("orientationViews" in cfg) {
  const views=cfg.orientationViews;
  const orientationDemo=`[gd_scene format=3]

[ext_resource type="PackedScene" path="res://assets/sprites/${id}/${id}.tscn" id="rig"]
[ext_resource type="Texture2D" path="res://assets/sprites/${id}/parts/front_idle.png" id="front"]
[ext_resource type="Texture2D" path="res://assets/sprites/${id}/parts/back_idle.png" id="back"]
[ext_resource type="Script" path="res://assets/sprites/orientation_demo.gd" id="demo"]

[node name="OrientationDemo" type="Node2D"]
script = ExtResource("demo")

[node name="Ground" type="Line2D" parent="."]
points = PackedVector2Array(100, 750, 1800, 750)
width = 2.0
default_color = Color(0.7, 0.7, 0.7, 1)

[node name="Front" type="Sprite2D" parent="."]
position = ${vec(300-views.front.ground[0]*cfg.scale,750-views.front.ground[1]*cfg.scale)}
scale = ${vec(cfg.scale,cfg.scale)}
texture = ExtResource("front")
centered = false

[node name="Right" parent="." instance=ExtResource("rig")]
position = Vector2(730, 750)

[node name="Back" type="Sprite2D" parent="."]
position = ${vec(1160-views.back.ground[0]*cfg.scale,750-views.back.ground[1]*cfg.scale)}
scale = ${vec(cfg.scale,cfg.scale)}
texture = ExtResource("back")
centered = false

[node name="Left" parent="." instance=ExtResource("rig")]
position = Vector2(1590, 750)
scale = Vector2(-1, 1)
`;
  outputs.push(["orientation_demo.tscn",orientationDemo]);
  if(expressions) outputs.push(["idle_demo.tscn",idleDemoScene()]);
}
function idleDemoScene() {
  return `[gd_scene format=3]

[ext_resource type="PackedScene" path="res://assets/sprites/${id}/${id}.tscn" id="rig"]
[ext_resource type="Script" path="${idleResources}/idle_demo.gd" id="demo"]

[node name="IdleDemo" type="Node2D"]
script = ExtResource("demo")

[node name="Ground" type="Line2D" parent="."]
points = PackedVector2Array(100, 750, 1800, 750)
width = 2.0
default_color = Color(0.7, 0.7, 0.7, 1)

[node name="Front" parent="." instance=ExtResource("rig")]
position = Vector2(300, 750)

[node name="Right" parent="." instance=ExtResource("rig")]
position = Vector2(730, 750)

[node name="Back" parent="." instance=ExtResource("rig")]
position = Vector2(1160, 750)

[node name="Left" parent="." instance=ExtResource("rig")]
position = Vector2(1590, 750)
scale = Vector2(-1, 1)
`;
}
function writeOutputs(files,message) {
  if(verify) {
    for(const [name,content] of files) {
      const path=new URL(name,out);
      if(!existsSync(path) || readFileSync(path,"utf8").replace(/\r\n/g,"\n")!==content)
        throw Error(`${id}: generated scene '${name}' differs or is missing; review local changes before rebuilding`);
    }
    console.log(message);
  } else {
    for(const [name,content] of files) writeFileSync(new URL(name,out),content);
  }
}
writeOutputs(outputs,`OK: ${id} scenes reproducible; idle=${cfg.rest}s, walk=${cfg.cycle}s, loop, right/left mirror, ground=(0,0), no markers`);
