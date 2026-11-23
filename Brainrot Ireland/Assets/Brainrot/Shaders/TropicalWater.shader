Shader "Brainrot/TropicalWater"
{
 Properties
 {
  _BaseColor("Глубокая вода",Color)=(.015,.49,.73,1)
  _ShallowColor("Мелководье",Color)=(.04,.83,.78,1)
  _WaveSpeed("Скорость волн",Range(0,3))=.6
  _WaveScale("Масштаб волн",Range(.05,2))=.45
  _WaveStrength("Сила ряби",Range(0,.4))=.12
  _SwellHeight("Высота объёмных волн",Range(0,3))=.7
  _SwellLength("Длина зыби",Range(.5,2))=1
  _Choppiness("Острота гребней",Range(0,1))=.45
  _ReflectionStrength("Отражение неба",Range(0,1))=.8
  _Smoothness("Гладкость",Range(.3,.98))=.82
  _FoamStrength("Количество пены",Range(0,2))=1
  _FoamColor("Мягкая морская пена",Color)=(.94,.995,.97,1)
  _CausticStrength("Свет на мелководье",Range(0,.5))=.23
  _Shoreline("Радиус берега и ширина лагуны",Vector)=(22.58,.30,.17,16)
 }
 SubShader
 {
  Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
  Pass
  {
   Tags { "LightMode"="UniversalForward" }
   HLSLPROGRAM
   #pragma target 3.0
   #pragma vertex Vert
   #pragma fragment Frag
   #pragma multi_compile_fog
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
   struct Attributes {float4 positionOS:POSITION;};
   struct Varyings {float4 positionCS:SV_POSITION;float3 world:TEXCOORD0;half fog:TEXCOORD1;half3 swellNormal:TEXCOORD2;half crest:TEXCOORD3;};
   CBUFFER_START(UnityPerMaterial)
    half4 _BaseColor,_ShallowColor,_FoamColor;
    float4 _Shoreline;
    float _WaveSpeed,_WaveScale,_WaveStrength,_CausticStrength;
    float _SwellHeight,_SwellLength,_Choppiness,_ReflectionStrength,_Smoothness,_FoamStrength;
   CBUFFER_END
   // Arithmetic hash avoids a transcendental per noise corner. Use full precision here:
   // half precision loses the small world-locked water cells on a wide ocean plane.
   float Hash(float2 p){float3 h=frac(float3(p.x,p.y,p.x)*.1031);h+=dot(h,h.yzx+33.33);return frac((h.x+h.y)*h.z);}
   float Noise(float2 p){float2 i=floor(p),f=frac(p);f=f*f*(3-2*f);return lerp(lerp(Hash(i),Hash(i+float2(1,0)),f.x),lerp(Hash(i+float2(0,1)),Hash(i+1),f.x),f.y);}
   // Value and analytic derivatives share four hash samples. Avoids three height evaluations
   // per pixel and removes the coherent parallel slopes that looked like horizon stripes.
   float3 NoiseSlope(float2 p){
    float2 cell=floor(p),f=frac(p),u=f*f*(3-2*f),du=6*f*(1-f);
    float a=Hash(cell),b=Hash(cell+float2(1,0)),c=Hash(cell+float2(0,1)),d=Hash(cell+1);
    float cross=a-b-c+d;
    return float3(a+(b-a)*u.x+(c-a)*u.y+cross*u.x*u.y,
                  du.x*(b-a+cross*u.y),du.y*(c-a+cross*u.x));
   }
   // Four bounded Gerstner components. The short waves fade before the radial mesh
   // becomes sparse; the coastline stays fixed rather than exposing the island foundation.
   void Swell(float2 position,float2 direction,float k,float amplitude,float phaseOffset,float time,float chop,
              inout float3 offset,inout float3 tangent,inout float3 binormal,inout float crest){
    float phase=dot(position,direction)*k-time*sqrt(9.81*k)+phaseOffset;
    float s,c;sincos(phase,s,c);
    float q=chop;
    offset+=amplitude*float3(q*direction.x*c,s,q*direction.y*c);
    float3 derivative=amplitude*k*float3(-q*direction.x*s,c,-q*direction.y*s);
    tangent+=derivative*direction.x;binormal+=derivative*direction.y;
    crest+=s*amplitude;
   }
   Varyings Vert(Attributes v){
    Varyings o;float3 world=TransformObjectToWorld(v.positionOS.xyz);float2 p=world.xz;
    float radius=length(p),angle=atan2(p.y,p.x);
    float coast=_Shoreline.x+sin(angle*5)*_Shoreline.y+cos(angle*9)*_Shoreline.z;
    float shoreFade=smoothstep(.3,8,radius-coast);
    float distanceFade=1-smoothstep(110,400,radius);
    float height=_SwellHeight*shoreFade*distanceFade;
    float shortFade=1-smoothstep(60,140,radius);
    float time=_Time.y*_WaveSpeed,scale=1/max(.5,_SwellLength);
    // Bound aggregate steepness even with maximum height and minimum wavelength.
    // The surface must never fold or turn its normal below the horizon.
    float chop=min(_Choppiness*.65,.65/max(.001,_SwellHeight*scale*.55));
    float3 offset=0,tangent=float3(1,0,0),binormal=float3(0,0,1);float crest=0;
    Swell(p,float2(.9285,.3714),.34*scale,height*.48,0,time,chop,offset,tangent,binormal,crest);
    Swell(p,float2(-.6,.8),.53*scale,height*.28,2.1,time,chop,offset,tangent,binormal,crest);
    Swell(p,float2(.2425,-.9701),.83*scale,height*.15*shortFade,4.3,time,chop,offset,tangent,binormal,crest);
    Swell(p,float2(.8,.6),1.17*scale,height*.09*shortFade,1.2,time,chop,offset,tangent,binormal,crest);
    o.world=world+offset;o.swellNormal=normalize(cross(binormal,tangent));
    o.crest=crest/max(.001,_SwellHeight);o.positionCS=TransformWorldToHClip(o.world);
    o.fog=ComputeFogFactor(o.positionCS.z);return o;
   }
   half4 Frag(Varyings i):SV_Target
   {
    float2 p=i.world.xz*max(.05,_WaveScale);float t=_Time.y*_WaveSpeed;
    // Domain warping breaks the former parallel sine bands into long organic water cells.
    float2 warpPhase=float2(p.y*.36+t*.12,p.x*.29-t*.16);
    float2 warped=p+sin(warpPhase)*1.15;
    // Average sub-pixel ripples towards their mean before lighting. Specular-only
    // filtering cannot stop unresolved normal slopes flickering at grazing angles.
    float footprint=max(length(ddx(warped)),length(ddy(warped)));
    float largeWeight=.64*(1-smoothstep(.8,3.6,footprint));
    float smallWeight=.36*(1-smoothstep(.4,1.8,footprint));
    // Pixel-footprint LOD skips noise that would already be filtered to its average.
    float3 large=float3(.5,0,0),small=float3(.5,0,0);
    UNITY_BRANCH if(largeWeight>.001)large=NoiseSlope(warped*.76+float2(t*.15,-t*.11));
    float2 crossDirection=float2(warped.x*.83+warped.y*.55,-warped.x*.55+warped.y*.83);
    UNITY_BRANCH if(smallWeight>.001)small=NoiseSlope(crossDirection*1.73+float2(-t*.22,t*.17)+19.3);
    float broad=Noise(p*.26+float2(t*.035,-t*.028));
    float wave=((large.x-.5)*largeWeight+(small.x-.5)*smallWeight)*2;
    float2 smallSlope=float2(small.y*.83-small.z*.55,small.y*.55+small.z*.83)*1.73;
    float2 warpedSlope=large.yz*(.76*largeWeight)+smallSlope*smallWeight;
    // Chain rule keeps light moving with the warped height instead of sliding across it.
    float2 slope=float2(warpedSlope.x+warpedSlope.y*cos(warpPhase.y)*(.29*1.15),
                        warpedSlope.y+warpedSlope.x*cos(warpPhase.x)*(.36*1.15));
    float2 swellPhase=float2(dot(p,float2(.37,.15))-t*.45,dot(p,float2(-.19,.31))+t*.33);
    float2 swell=cos(swellPhase);
    slope+=float2(swell.x*.37-swell.y*.19,swell.x*.15+swell.y*.31)*.18;
    // Calm long swell plus smaller crossed ripples: no single sine direction spans the sea.
    float3 normal=normalize(float3(i.swellNormal.x-slope.x*_WaveStrength*2.4,i.swellNormal.y,i.swellNormal.z-slope.y*_WaveStrength*2.4));
    float3 view=SafeNormalize(GetWorldSpaceViewDir(i.world));
    Light sun=GetMainLight();float3 halfVector=SafeNormalize(view+sun.direction);
    float angle=atan2(i.world.z,i.world.x);
    // Same coastline as the playable island; no depth/opaque texture dependency or extra render passes.
    float coast=_Shoreline.x+sin(angle*5)*_Shoreline.y+cos(angle*9)*_Shoreline.z;
    float shore=max(0,length(i.world.xz)-coast);
    half shallow=1-smoothstep(.2,max(.21,_Shoreline.w),shore);
    // Colour controls remain authoritative; the editor supplies the bright default palette.
    half3 deep=_BaseColor.rgb;
    half3 lagoon=_ShallowColor.rgb;
    half3 color=lerp(deep,lagoon,shallow*.96);
    half fresnel=.02+.98*pow(1-saturate(dot(normal,view)),5);
    // Use the scene's existing environment cubemap. One sample, no planar reflection
    // pass, no depth copy and no full-screen refraction buffer on mobile/WebGL.
    float3 reflected=reflect(-view,normal);
    half3 sky=lerp(half3(.42,.72,.87),half3(.08,.35,.66),saturate(reflected.y));
    half4 probe=SAMPLE_TEXTURECUBE_LOD(unity_SpecCube0,samplerunity_SpecCube0,reflected,(1-_Smoothness)*6);
    half3 environment=DecodeHDREnvironment(probe,unity_SpecCube0_HDR);
    half probePresent=smoothstep(.001,.04,max(environment.r,max(environment.g,environment.b)));
    sky=lerp(sky,environment,probePresent);
    color=lerp(color,sky,saturate(fresnel*_ReflectionStrength));
    // Sunlit sand under the first metre of lagoon makes the wet beach join feel translucent.
    half sandScatter=(1-smoothstep(.05,2.1,shore))*.14;
    color=lerp(color,half3(.55,.86,.69),sandScatter);
    color*=.97+.03*saturate(dot(normal,sun.direction));
    color+=wave*_WaveStrength*.28;
    color*=.91+broad*.16;
    // Soft broad sunlight rather than a clipped white spotlight; distance fades small details.
    // Fade sub-pixel caustics and sparkles before they flicker at the horizon or on a small Android viewport.
    float detail=saturate(view.y*4)*(1-smoothstep(.18,.9,footprint));
    float sunFacing=saturate(dot(normal,halfVector));
    float gloss=lerp(40,260,_Smoothness);
    half spec=pow(saturate(sunFacing-fwidth(sunFacing)*.65),gloss)*.48;
    half sheen=pow(sunFacing,20)*.055;
    color+=sun.color*(spec+sheen);
    // Soft transmission behind a raised crest, strongest in shallow tropical water.
    half transmission=pow(saturate(dot(view,-sun.direction+normal*.32)),4)*saturate(i.crest)*.12;
    color+=_ShallowColor.rgb*sun.color*transmission;
    UNITY_BRANCH if(shallow*detail>.001){
    float2 causticFlow=warped+float2(large.x,small.x)*.42;
    float cells=abs(sin(causticFlow.x*2.9+sin(causticFlow.y*2.1)+t*.13)*sin(causticFlow.y*2.6+sin(causticFlow.x*1.7)-t*.18));
    // Footprint was differentiated before any divergent branch.
    float cellsAA=max(.004,footprint*2.5);
    half caustic=1-smoothstep(.025-cellsAA*.35,.10+cellsAA,cells);
    color+=half3(.22,.45,.36)*caustic*shallow*detail*_CausticStrength;
    }
    // Advancing and dissolving surf. The irregular front is confined to the shore, not
    // repeated concentric stripes across the ocean. A second band is only a faint trailing wash.
    float along=angle*19;
    float surfPhase=t*.65+sin(angle*4)*.23;
    float front=1.35+sin(surfPhase)*.72+sin(along+t*.13)*.22+sin(angle*34-t*.21)*.12;
    float foamDistance=abs(shore-front);
    float surfAA=max(.025,fwidth(shore));
    float crestBand=1-smoothstep(.08,.28+surfAA,foamDistance);
    float trailing=(1-smoothstep(.15,.48+surfAA,abs(shore-front-1.0)))*.26;
    float lace=.5;
    UNITY_BRANCH if(crestBand+trailing>.001)lace=Noise(warped*3.2+float2(-t*.09,t*.12));
    half broken=.50+.50*smoothstep(.16,.76,large.x*.6+small.x*.4);
    half holes=smoothstep(.20,.64,lace);
    float retreat=.68+.32*sin(surfPhase+1.2);
    half foam=saturate((crestBand+trailing)*broken*lerp(.24,1,holes)*retreat);
    // Tiny rings follow the surf, never a full-screen tiled foam layer. Analytic AA
    // dissolves sub-pixel bubbles smoothly rather than making the shore sparkle.
    UNITY_BRANCH if((crestBand+trailing)*detail>.001){
    float2 bubblePoint=warped*3.2+float2(-t*.09,t*.12);
    float2 bubbleCell=floor(bubblePoint),bubbleLocal=frac(bubblePoint)-.5;
    float2 bubbleOffset=float2(Hash(bubbleCell+7.1),Hash(bubbleCell+23.7))*.24-.12;
    float bubbleRadius=.18+Hash(bubbleCell+41.3)*.13;
    float bubbleEdge=abs(length(bubbleLocal-bubbleOffset)-bubbleRadius);
    float bubbleAA=max(.008,footprint*3.2);
    half bubbles=1-smoothstep(.018,.035+bubbleAA,bubbleEdge);
    foam=saturate(foam+bubbles*(crestBand+trailing)*holes*detail*.22);
    }
    // The very thin permanent contact line plus irregular bubbles prevents a hard beach cutoff.
    foam=max(foam,(1-smoothstep(.025,.30,shore))*lerp(.45,.88,holes));
    // Small broken whitecaps beyond the beach make the ocean feel lively without stripe bands.
    float crest=smoothstep(.69,.87,large.x*.56+small.x*.44);
    float whitecap=crest*smoothstep(.45,.76,small.x)*smoothstep(3,12,shore)*detail*.60;
    foam=max(foam,whitecap);
    // Tiny warm translucent-looking gaps keep the surf like bubbly lace, not opaque white ribbons.
    foam=max(foam,smoothstep(.56,.78,i.crest)*smoothstep(3,12,shore)*holes*detail*.35);
    color=lerp(color,_FoamColor.rgb,saturate(foam*_FoamStrength));
    float spark=pow(saturate(sin(warped.x*6.1+t)*sin(warped.y*7.3-t*.7)),28);
    color+=half3(.92,.97,1)*spark*spec*detail*.30;
    return half4(MixFog(saturate(color),i.fog),1);
   }
   ENDHLSL
  }
 }
}
