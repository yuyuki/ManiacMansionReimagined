// Run from the repository root with Node and FFmpeg.
import { execFileSync } from 'node:child_process'
const dir = 'assets/bernard/walk_v4'
const target = 'game/assets/sprites/bernard/bernard_walk_right_v4.png'
const ff = (args,input) => execFileSync('ffmpeg',['-v','error','-y',...args],{input,maxBuffer:32e6})
const pixels = ff(['-i',dir+'/parts.png','-f','rawvideo','-pix_fmt','rgba','-'])
const {sin,cos,atan2,acos,hypot,PI,min,max,round} = Math
const W=768,H=1088, count=24, scale=.66, stride=960
const frame=Buffer.alloc(W*H*4)
const red=[244,72,48], blue=[35,162,255]

// Map a straight texture onto two bones. Both halves meet at the angle bisector.
function paint(box, joint, uv, a, b=a, sx=1, sy=sx, shade=1, tint=null) {
  const [left,top,right,bottom]=box, [cx,cy]=joint, [u,v]=uv
  const ca=cos(a),sa=sin(a),cb=cos(b),sb=sin(b)
  const radius=hypot(max(u-left,right-u)*sx,max(v-top,bottom-v)*sy)
  const ox=W/2-24+cx*scale, oy=H-28+cy*scale
  for(let y=max(0,Math.floor(oy-radius*scale));y<min(H,oy+radius*scale);y++)
    for(let x=max(0,Math.floor(ox-radius*scale));x<min(W,ox+radius*scale);x++){
      const dx=(x-ox)/scale, dy=(y-oy)/scale
      const distance=dy*(ca+cb)-dx*(sa+sb)
      const mix=max(0,min(1,.5+distance/180))
      const c=ca+(cb-ca)*mix,s=sa+(sb-sa)*mix
      const i=round(u+(dx*c+dy*s)/sx), j=round(v+(dy*c-dx*s)/sy)
      if(i<left||i>=right||j<top||j>=bottom)continue
      const k=(j*2172+i)*4, p=(y*W+x)*4, alpha=pixels[k+3]/255
      if(alpha<.04)continue
      const under=(1-alpha)*frame[p+3]/255, total=alpha+under
      for(let channel=0;channel<3;channel++){
        const color=tint ? .35*pixels[k+channel]+.65*tint[channel] : pixels[k+channel]
        frame[p+channel]=round((color*shade*alpha+under*frame[p+channel])/total)
      }
      frame[p+3]=round(total*255)
    }
}

// Shoe height is measured against its actual outline at each roll angle.
function sole(angle){
  let low=0
  for(let j=336;j<457;j++)for(let i=1808;i<2090;i++)
    if(pixels[(j*2172+i)*4+3]>127)low=max(low,.86*((i-1874)*sin(angle)+(j-371)*cos(angle)))
  return low
}
function pose(n,guide){
  frame.fill(0)
  const phase=n*2*PI/count
  const hip=-[641,637,634,637,646,659,670,674,673,665,655,646][n%12]
  function limb(near){
    const t=(n+(near?0:12))%24
    const shade=near?1:.74, tint=guide?(near?red:blue):null
    // Ankle x, clearance above ground, foot pitch. Heel strike to toe-off, then swing.
    const swing=[[-264,0,.42],[-272,9,.60],[-262,30,.74],[-222,55,.82],
      [-150,79,.73],[-59,89,.54],[43,82,.34],[140,62,.13],[218,44,-.10],
      [262,28,-.26],[266,13,-.31]]
    const [x,lift,roll]=t<13?[240-stride*t/count,0,[-.27,-.13,0,0,0,0,0,0,0,0,.02,.10,.26][t]]:swing[t-13]
    const y=-sole(roll)-lift, dy=y-hip
    const length=hypot(x,dy), mid=atan2(-x,dy)
    const bend=acos(min(.9998,length/606)), a=mid-bend,b=mid+bend
    const size=max(303,length/2)
    const knee=[-sin(a)*size,hip+cos(a)*size]
    const swingArm=cos((t-.55)*PI/12)
    const upper=.10+.60*swingArm, lower=upper-.29+.17*swingArm
    return {
      leg(){
        paint([1807,334,2093,460],[x,y],[1874,371],roll,roll,.86,.86,shade,tint)
        paint([1440,73,1630,677],knee,[1534,406],a,b,1.08,size/242,shade,tint)
      },
      arm(){
        const elbow=[(near?-49:22)-sin(upper)*164,hip-348+cos(upper)*164]
        paint([1040,115,1210,657],elbow,[1119,350],upper,lower,1,1,shade,tint)
      }
    }
  }
  const far=limb(false),near=limb(true)
  far.arm()
  far.leg()
  paint([82,101,500,583],[-26,hip-425],[290,550],.018*sin(phase*2))
  paint([600,120,840,640],[0,hip],[730,580],-.018+.018*cos(phase*2))
  near.leg()
  near.arm()
}
for(const guide of [true,false]){
  const sheet=Buffer.alloc(frame.length*count)
  for(let n=0;n<count;n++){
    pose(n,guide)
    for(let y=0;y<H;y++){
      const dst=((Math.floor(n/6)*H+y)*6+n%6)*W*4
      frame.copy(sheet,dst,y*W*4,(y+1)*W*4)
    }
  }
  const out=guide?dir+'/sides.png':target
  ff(['-f','rawvideo','-pix_fmt','rgba','-s',W*6+'x'+H*4,'-i','-','-vf','scale=2304:2176:flags=lanczos','-frames:v','1',out],sheet)
  ff(['-i',out,'-vf','untile=6x4,settb=1/24,setpts=N,scale=288:408:flags=lanczos','-r','24','-loop','0','-lossless','1',dir+(guide?'/sides.webp':'/walk.webp')])
}

