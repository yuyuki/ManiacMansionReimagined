import {writeFileSync} from "node:fs";

// Source pixels, origin on the floor below the hip. Local +Y along each limb.
const {PI, sin, cos, acos, atan2, hypot} = Math;
const fmt = n => +n.toFixed(5);
const vec = (x,y) => `Vector2(${fmt(x)}, ${fmt(y)})`;
const parts = ["head","torso","arm_right","arm_left","leg","leg_left","shoe","shoe_left"];
let scene = "[gd_scene format=3]\n";
for (const part of parts)
  scene += `\n[ext_resource type="Texture2D" path="res://assets/sprites/bernard/parts/${part}.png" id="${part}"]\n`;

let nodes = `
[node name="Bernard" type="Node2D"]

[node name="Skeleton" type="Skeleton2D" parent="."]
scale = Vector2(0.32, 0.32)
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
// Match the opaque bounds of the two drawings, keeping the soles level.
const leftScale=[274/245,117/106];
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

// Horizontal strips, blended across the joint. Rest vertices in skeleton space.
function skin(upper,lower,part,w,h,px,py,z,foot=null) {
  const [x,y] = origins[upper], joint = origins[lower][1]-y+py;
  const points=[], uv=[], strips=[], weights=[], footWeights=[], colors=[], waistWeights=[];
  const front=foot==="FootR";
  const columns=foot?[0,42,94,146,w]:[0,w];
  const rows=[0,joint-80,joint-40,joint,joint+40,joint+80].map(dy=>[dy]);
  // The top of the visible thigh follows the belt, then blends into the swinging leg.
  // Texture row -> belt weight and width relative to the original thigh.
  const hipProfile=new Map([
    [35,[1,1.35]], [48,[.96,1.32]], [60,[.86,1.32]], [74,[.73,1.31]],
    [88,[.57,1.29]], [105,[.39,1.24]], [125,[.20,1.18]], [148,[.06,1.1]],
    [170,[0,1.04]], [205,[0,1]]
  ]);
  if(front) rows.splice(0,1,...Array.from(hipProfile.keys(),v=>[v]));
  // UV row, foot influence, side shift, flare, slope, rear/centre/front light.
  // The opaque hem ends at texture row 591, 12 px below the ankle.
  // Match each shoe's collar at the ankle (-25 R, -19 L) in foot space.
  const hemLift=foot==="FootR"?37:31;
  if(foot) rows.push(
    [450,0.12,0,1,0],
    [480,0.32,1,1.02,3, [1,1.04,1.12]],
    [498,0.49,3,1.07,4, [1,1.16,1.25]],
    [514,0.63,1,1.03,0, [1,0.78,0.56]],
    [528,0.76,2,1.07,-4, [0.85,0.96,1.05]],
    [542,0.87,3,1.1,-9, [1.12,1.18,1.08]],
    [554,0.95,2,1.06,-14, [0.9,0.82,0.88]],
    [h,1,0,1.13,-17, [1,1,1]]
  );
  else rows.push([h]);
  for(const [dy,influence=0,shift=0,flare=1,slope=0,light=[1,1,1]] of rows) {
    const start=weights.length;
    const [waist,width]=front && hipProfile.has(dy)?hipProfile.get(dy):[0,flare];
    for(const dx of columns) {
      const side=Math.max(-1,Math.min(1,(dx-px)/52));
      const shade=light[1+Math.sign(side)];
      const lift=foot?hemLift*Math.max(0,Math.min(1,(dy-394)/160)):0;
      const instep=slope*Math.max(0,side);
      const offsetX=shift+(dx-px)*width-waist*6;
      const offsetY=dy-py-lift+instep-waist*41;
      points.push(fmt(x+offsetX),fmt(y+offsetY));
      waistWeights.push(waist);
      uv.push(dx,dy);
      colors.push(shade,shade,shade,1);
      footWeights.push(influence);
      weights.push(Math.max(0,Math.min(1,0.5+(dy-joint)/120)));
      const i=weights.length-1, prev=i-columns.length;
      if(start && i>start) strips.push(`PackedInt32Array(${prev-1},${prev},${i},${i-1})`);
    }
  }
  const bind=(name,ws)=>`NodePath("${paths[name].slice(9)}"), PackedFloat32Array(${ws.map(fmt)})`;
  const bindings=[bind(upper,weights.map((v,i)=>1-v-waistWeights[i])),bind(lower,weights.map((v,i)=>v-footWeights[i]))];
  if(front) bindings.push(bind("Chest",waistWeights));
  if(foot) bindings.push(bind(foot,footWeights));
  nodes += `
[node name="${part}" type="Polygon2D" parent="Skeleton"]
z_index = ${z+4}
texture = ExtResource("${part}")
skeleton = NodePath("..")
polygon = PackedVector2Array(${points})
uv = PackedVector2Array(${uv})
polygons = [${strips}]
bones = [${bindings}]
${foot?`vertex_colors = PackedColorArray(${colors})`:""}
`;
}
bone("Hip","Skeleton",0,-588,80);
bone("Chest","Hip",0,-55,-355);
bone("Head","Chest",-14,-375,-300);
// Follow the slanted lower edge of the belt. The thigh supplies the pocket.
nodes+=`
[node name="Art" type="Polygon2D" parent="${paths.Chest}"]
z_index = 7
texture = ExtResource("torso")
polygon = PackedVector2Array(-126,-394,114,-394,114,19,40,18,-65,9,-126,5)
uv = PackedVector2Array(0,0,240,0,240,413,166,412,61,403,0,399)
`;
sprite("Head","head",206,440,4);
for(const near of [false,true]) {
  const s=near?"R":"L";
  bone("Thigh"+s,"Hip",0,0,265);
  bone("Shin"+s,"Thigh"+s,0,265,265);
  bone("Foot"+s,"Shin"+s,0,265,65);
  if(near) sprite("FootR","shoe",78,55,1);
  else sprite("FootL","shoe_left",85,58,-3,leftScale);
  skin("Thigh"+s,"Shin"+s,near?"leg":"leg_left",190,604,94,49,near?2:-2,"Foot"+s);
  bone("Arm"+s,"Chest",near?-56:10,near?-243:-269,203);
  bone("Forearm"+s,"Arm"+s,0,203,220);
  skin("Arm"+s,"Forearm"+s,near?"arm_right":"arm_left",near?170:190,542,near?85:98,90,near?5:-4);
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
// Lower contours measured relative to each ankle pivot. Rotate the sole
// before solving the knee so that heel and toe cannot sink into the floor.
const soles={
  R:[[-72,59],[-68,61],[-58,63],[-26,65],[102,65],[142,62],[166,58],[190,53],[198,49]],
  L:[[-64,59],[-61,62],[-49,64],[93,65],[124,63],[148,60],[167,56],[177,52]]
    .map(([u,v])=>[u*leftScale[0],(v-6)*leftScale[1]])
};
function step(frame,s) {
  let [x,lift,pitch]=recovery[frame-contact.length] ?? [204-34*frame,0,contact[frame]];
  const depth=Math.max(...soles[s].map(([u,v])=>u*sin(pitch)+v*cos(pitch)));
  // Integrate the rolling radius while the sole is planted.
  if(frame<contact.length) x+=pitch*(65+Math.abs(pitch)*(pitch<0?30:82));
  return [x,-depth-lift,pitch];
}

function pose(t,walk) {
  const a=2*PI*t, breath=sin(a);
  const frame=Math.round(t*24);
  const hip=walk?-pelvis[frame%12]:-593;
  const chest=walk?0.055+0.016*sin(2*a):0.012*breath;
  const p={"Hip:position":vec(0,hip),"Chest:position":vec(0,-55+(walk?0:-5*breath)),
    "Chest:rotation":chest,"Head:rotation":walk?-0.045+0.023*sin(2*a-1):0.022*sin(a-0.8)};
  for(const s of ["R","L"]) {
    const side=s==="R"?1:-1;
    const phase=(frame+(side<0?12:0))%24;
    const [x,y,pitch]=walk?step(phase,s):[-side*18,-65,0];
    if(hypot(x,y-hip)>530) throw Error(`Unreachable ankle: ${s} frame ${phase}`);
    const dy=y-hip, bend=acos(Math.min(1,hypot(x,dy)/530));
    const thigh=-atan2(x,dy)-bend;
    p["Thigh"+s+":rotation"]=thigh;
    p["Shin"+s+":rotation"]=2*bend;
    p["Foot"+s+":rotation"]=pitch-thigh-2*bend;
    p["Arm"+s+":rotation"]=(walk?0.13+side*0.48*cos(a-0.15):0.075+side*0.068+0.02*breath)-chest;
    p["Forearm"+s+":rotation"]=walk?-0.24+side*0.15*cos(a-0.58):-0.14-0.03*breath;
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
    const values=frames.map(f=>typeof f[key]==="string"?f[key]:fmt(f[key]));
    scene+=`${tr}/type = "value"
${tr}/path = NodePath("${paths[bone]}:${prop}")
${tr}/interp = 1
${tr}/keys = {"times": PackedFloat32Array(${times}), "transitions": PackedFloat32Array(${frames.map(()=>1)}), "update": 0, "values": [${values}]}
`;
  });
}
clip("idle",3,16,false);
clip("walk",1,24,true);
scene+=`
[sub_resource type="AnimationLibrary" id="clips"]
_data = {&"idle": SubResource("idle"), &"walk": SubResource("walk")}
`+nodes+`
[node name="AnimationPlayer" type="AnimationPlayer" parent="."]
libraries = {&"": SubResource("clips")}
autoplay = "idle"
playback_default_blend_time = 0.15
`;
writeFileSync(new URL("../../game/assets/sprites/bernard/bernard.tscn",import.meta.url),scene);
