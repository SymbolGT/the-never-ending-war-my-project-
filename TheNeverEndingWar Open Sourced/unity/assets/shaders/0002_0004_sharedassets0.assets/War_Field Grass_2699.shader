//////////////////////////////////////////
//
// NOTE: This is *not* a valid shader file
//
///////////////////////////////////////////
Shader "War/Field Grass" {
Properties {

_MainTex ("Tufts", 2D) = "white" { }

_MapTex ("Wear Map", 2D) = "black" { }

_HeightTex ("Heights", 2D) = "black" { }

_MapArea ("Map Area", Vector) = (1760,-330,480,660)

_Color ("Lush", Color) = (1,1,1,1)

_DryColor ("Dry", Color) = (1,1,1,1)

_Cutoff ("Cutoff", Range(0, 1)) = 0.4000000059604645

_Reach ("Reach", Float) = 26.0

_Sway ("Sway", Range(0, 0.2)) = 0.05000000074505806

}
SubShader {
 Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "AlphaTest" "RenderType" = "TransparentCutout" }
 Pass {
  Tags { "IGNOREPROJECTOR" = "true" "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "AlphaTest" "RenderType" = "TransparentCutout" }
 AlphaToMask On
 Cull Off
  GpuProgramID 37598
Program "vp" {
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
"#ifdef VERTEX
#version 300 es

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _Time;
uniform 	vec3 _WorldSpaceCameraPos;
uniform 	vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	mediump vec4 _LightColor0;
uniform 	vec4 _MapArea;
uniform 	mediump vec4 _Color;
uniform 	mediump vec4 _DryColor;
uniform 	float _Reach;
uniform 	float _Sway;
UNITY_LOCATION(1) uniform mediump sampler2D _MapTex;
UNITY_LOCATION(2) uniform mediump sampler2D _HeightTex;
in highp vec4 in_POSITION0;
in highp vec2 in_TEXCOORD0;
in highp vec4 in_TEXCOORD1;
out highp vec2 vs_TEXCOORD0;
out highp vec3 vs_TEXCOORD1;
vec4 u_xlat0;
vec3 u_xlat1;
vec4 u_xlat2;
bvec3 u_xlatb2;
vec4 u_xlat3;
mediump vec4 u_xlat16_3;
vec4 u_xlat4;
vec4 u_xlat5;
vec3 u_xlat6;
vec3 u_xlat7;
mediump vec3 u_xlat16_8;
mediump vec3 u_xlat16_9;
vec3 u_xlat10;
bool u_xlatb10;
float u_xlat11;
vec2 u_xlat20;
float u_xlat22;
float u_xlat30;
float u_xlat31;
void main()
{
    u_xlat0.xy = vec2(1.20000005, 1.20000005) / _MapArea.zw;
    u_xlat0.z = 0.0;
    u_xlat1.xy = in_TEXCOORD1.yy * hlslcc_mtx4x4unity_ObjectToWorld[2].xz;
    u_xlat1.xy = hlslcc_mtx4x4unity_ObjectToWorld[0].xz * in_TEXCOORD1.xx + u_xlat1.xy;
    u_xlat1.xz = u_xlat1.xy + hlslcc_mtx4x4unity_ObjectToWorld[3].xz;
    u_xlat2.xy = u_xlat1.xz + (-_MapArea.xy);
    u_xlat2.xy = u_xlat2.xy / _MapArea.zw;
    u_xlat0 = u_xlat0.xzzy + u_xlat2.xyxy;
    u_xlat0.x = textureLod(_HeightTex, u_xlat0.xy, 0.0).x;
    u_xlat10.x = textureLod(_HeightTex, u_xlat0.zw, 0.0).x;
    u_xlat20.x = textureLod(_HeightTex, u_xlat2.xy, 0.0).x;
    u_xlat2.xyz = textureLod(_MapTex, u_xlat2.xy, 1.0).yzw;
    u_xlat0.x = (-u_xlat20.x) + u_xlat0.x;
    u_xlat3.x = (-u_xlat0.x);
    u_xlat0.x = (-u_xlat20.x) + u_xlat10.x;
    u_xlat1.y = u_xlat20.x + -0.0199999996;
    u_xlat3.z = (-u_xlat0.x);
    u_xlat3.y = 1.20000005;
    u_xlat0.x = dot(u_xlat3.xyz, u_xlat3.xyz);
    u_xlat0.x = inversesqrt(u_xlat0.x);
    u_xlatb10 = 0.666666627<u_xlat0.x;
    u_xlat10.x = u_xlatb10 ? 1.0 : float(0.0);
    u_xlat20.x = dot(u_xlat1.xz, vec2(12.9898005, 78.2330017));
    u_xlat20.x = sin(u_xlat20.x);
    u_xlat20.x = u_xlat20.x * 43758.5469;
    u_xlat20.x = fract(u_xlat20.x);
    u_xlat20.x = u_xlat20.x * 0.649999976 + 0.550000012;
    u_xlat20.x = u_xlat2.y * 0.349999994 + u_xlat20.x;
    u_xlat10.x = u_xlat20.x * u_xlat10.x;
    u_xlat20.xy = u_xlat1.xz + (-_WorldSpaceCameraPos.xz);
    u_xlat20.x = dot(u_xlat20.xy, u_xlat20.xy);
    u_xlat20.x = sqrt(u_xlat20.x);
    u_xlat20.x = (-u_xlat20.x) + _Reach;
    u_xlat20.x = u_xlat20.x * 0.166666672;
    u_xlat20.x = clamp(u_xlat20.x, 0.0, 1.0);
    u_xlat30 = (-u_xlat2.x) * 3.20000005 + 1.25;
    u_xlat30 = (-u_xlat2.z) * 2.5 + u_xlat30;
    u_xlat30 = clamp(u_xlat30, 0.0, 1.0);
    u_xlat20.x = u_xlat20.x * u_xlat30;
    u_xlat10.x = u_xlat10.x * u_xlat20.x;
    u_xlat4.xz = in_TEXCOORD1.xy;
    u_xlat4.y = 0.0;
    u_xlat2.xzw = (-u_xlat4.xyz) + in_POSITION0.xyz;
    u_xlat4.xyz = u_xlat2.xzw * u_xlat10.xxx + u_xlat1.xyz;
    u_xlat5.xyz = u_xlat0.xxx * u_xlat3.xyz;
    u_xlat0.xzw = u_xlat3.xyz * u_xlat0.xxx + vec3(0.0, 0.400000006, 0.0);
    u_xlat11 = dot(u_xlat2.xw, u_xlat5.xz);
    u_xlat31 = max(u_xlat5.y, 0.300000012);
    u_xlat11 = u_xlat11 / u_xlat31;
    u_xlat3.y = (-u_xlat11) * u_xlat10.x + u_xlat4.y;
    u_xlat5 = u_xlat3.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat6.xyz = u_xlat1.xzx * vec3(7.30000019, 7.30000019, 0.349999994);
    u_xlat11 = _Time.y * 1.29999995 + u_xlat6.z;
    u_xlat2.xw = floor(u_xlat6.xy);
    u_xlat31 = dot(u_xlat2.xw, vec2(12.9898005, 78.2330017));
    u_xlat31 = sin(u_xlat31);
    u_xlat31 = u_xlat31 * 43758.5469;
    u_xlat31 = fract(u_xlat31);
    u_xlat11 = u_xlat1.z * 0.200000003 + u_xlat11;
    u_xlat6.x = sin(u_xlat11);
    u_xlat7.xyz = _Time.yyy * vec3(1.10000002, 2.70000005, 3.0999999);
    u_xlat1.xyz = u_xlat1.zzx * vec3(0.400000006, 1.70000005, 1.70000005) + u_xlat7.xyz;
    u_xlat6.z = cos(u_xlat1.x);
    u_xlat1.xy = sin(u_xlat1.yz);
    u_xlat1.xy = u_xlat1.xy * vec2(0.400000006, 0.400000006) + u_xlat6.xz;
    u_xlat1.xy = u_xlat1.xy * vec2(vec2(_Sway, _Sway));
    u_xlat1.xy = u_xlat2.zz * u_xlat1.xy;
    u_xlat3.xz = u_xlat1.xy * u_xlat10.xx + u_xlat4.xz;
    u_xlatb10 = u_xlat10.x<0.0799999982;
    u_xlat4 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat3.xxxx + u_xlat5;
    u_xlat4 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat3.zzzz + u_xlat4;
    u_xlat1.xyz = (-u_xlat3.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat3 = u_xlat4 + hlslcc_mtx4x4unity_MatrixVP[3];
    gl_Position = (bool(u_xlatb10)) ? vec4(0.0, 0.0, -10.0, 1.0) : u_xlat3;
    u_xlat10.x = u_xlat2.y * 0.550000012 + u_xlat31;
    u_xlatb10 = 1.01999998<u_xlat10.x;
    u_xlatb2.xz = lessThan(vec4(0.899999976, 0.0, 0.449999988, 0.0), vec4(u_xlat31)).xz;
    u_xlat31 = u_xlat31 * 0.349999994 + 0.800000012;
    u_xlat22 = u_xlatb2.z ? 3.0 : float(0.0);
    u_xlat2.x = (u_xlatb2.x) ? 2.0 : u_xlat22;
    u_xlat10.x = (u_xlatb10) ? 1.0 : u_xlat2.x;
    u_xlat2.x = u_xlat10.x * 0.5;
    u_xlatb10 = u_xlat10.x<1.5;
    u_xlat3.y = u_xlatb10 ? 0.5 : float(0.0);
    u_xlat3.x = fract(u_xlat2.x);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy * vec2(0.5, 0.5) + u_xlat3.xy;
    u_xlat10.x = dot(u_xlat0.xzw, u_xlat0.xzw);
    u_xlat10.x = inversesqrt(u_xlat10.x);
    u_xlat0.xyz = u_xlat10.xxx * u_xlat0.xzw;
    u_xlat16_8.x = u_xlat0.y * u_xlat0.y;
    u_xlat16_8.x = u_xlat0.x * u_xlat0.x + (-u_xlat16_8.x);
    u_xlat16_3 = u_xlat0.yzzx * u_xlat0.xyzz;
    u_xlat16_9.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_9.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_9.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_8.xyz = unity_SHC.xyz * u_xlat16_8.xxx + u_xlat16_9.xyz;
    u_xlat0.w = 1.0;
    u_xlat16_9.x = dot(unity_SHAr, u_xlat0);
    u_xlat16_9.y = dot(unity_SHAg, u_xlat0);
    u_xlat16_9.z = dot(unity_SHAb, u_xlat0);
    u_xlat0.x = dot(u_xlat0.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat16_8.xyz = u_xlat16_8.xyz + u_xlat16_9.xyz;
    u_xlat10.x = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat10.x = inversesqrt(u_xlat10.x);
    u_xlat10.xyz = u_xlat10.xxx * u_xlat1.xyz;
    u_xlat10.x = dot(u_xlat10.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat10.x = (-u_xlat10.x);
    u_xlat10.x = clamp(u_xlat10.x, 0.0, 1.0);
    u_xlat10.x = u_xlat10.x * in_TEXCOORD0.y;
    u_xlat0.x = u_xlat10.x * 0.400000006 + u_xlat0.x;
    u_xlat0.xyz = _LightColor0.xyz * u_xlat0.xxx + u_xlat16_8.xyz;
    u_xlat1.xyz = (-_Color.xyz) + _DryColor.xyz;
    u_xlat1.xyz = u_xlat2.yyy * u_xlat1.xyz + _Color.xyz;
    u_xlat0.xyz = u_xlat0.xyz * u_xlat1.xyz;
    vs_TEXCOORD1.xyz = vec3(u_xlat31) * u_xlat0.xyz;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	float _Cutoff;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in highp  vec2 vs_TEXCOORD0;
in highp  vec3 vs_TEXCOORD1;
layout(location = 0) out mediump vec4 SV_Target0;
float u_xlat0;
mediump vec4 u_xlat16_0;
vec4 u_xlat1;
bool u_xlatb1;
mediump float u_xlat16_2;
mediump float u_xlat16_5;
float u_xlat9;
void main()
{
    u_xlat16_0 = texture(_MainTex, vs_TEXCOORD0.xy);
    u_xlat1.x = (-_Cutoff) * 0.5 + u_xlat16_0.w;
    u_xlatb1 = u_xlat1.x<0.0;
    if(u_xlatb1){discard;}
    u_xlat16_2 = dFdx(u_xlat16_0.w);
    u_xlat16_5 = dFdy(u_xlat16_0.w);
    u_xlat16_2 = abs(u_xlat16_5) + abs(u_xlat16_2);
    u_xlat16_2 = max(u_xlat16_2, 9.99999975e-05);
    u_xlat9 = u_xlat16_0.w + (-_Cutoff);
    u_xlat1.xyz = u_xlat16_0.xyz * vs_TEXCOORD1.xyz;
    u_xlat0 = u_xlat9 / u_xlat16_2;
    u_xlat1.w = u_xlat0 + 0.5;
    u_xlat1.w = clamp(u_xlat1.w, 0.0, 1.0);
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
"// 6014 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "STEREO_MULTIVIEW_ON" }
"#ifdef VERTEX
#version 300 es
#extension GL_OVR_multiview2 : require

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _Time;
uniform 	vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	mediump vec4 _LightColor0;
uniform 	vec4 _MapArea;
uniform 	mediump vec4 _Color;
uniform 	mediump vec4 _DryColor;
uniform 	float _Reach;
uniform 	float _Sway;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixInvV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixVP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraInvProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoWorldToCamera[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraToWorld[8];
	UNITY_UNIFORM vec3                unity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
UNITY_LOCATION(1) uniform mediump sampler2D _MapTex;
UNITY_LOCATION(2) uniform mediump sampler2D _HeightTex;
in highp vec4 in_POSITION0;
in highp vec2 in_TEXCOORD0;
in highp vec4 in_TEXCOORD1;
out highp vec2 vs_TEXCOORD0;
out highp vec3 vs_TEXCOORD1;
flat out highp uint vs_BLENDINDICES0;
vec3 u_xlat0;
bool u_xlatb0;
vec3 u_xlat1;
vec4 u_xlat2;
vec2 u_xlat3;
mediump vec4 u_xlat16_3;
vec4 u_xlat4;
vec4 u_xlat5;
vec3 u_xlat6;
mediump vec3 u_xlat16_7;
mediump vec3 u_xlat16_8;
float u_xlat9;
int u_xlati9;
bvec2 u_xlatb9;
vec3 u_xlat10;
vec3 u_xlat12;
bool u_xlatb12;
float u_xlat18;
float u_xlat27;
uint u_xlatu27;
float u_xlat28;
float u_xlat29;
void main()
{
    u_xlat0.xy = in_TEXCOORD1.yy * hlslcc_mtx4x4unity_ObjectToWorld[2].xz;
    u_xlat0.xy = hlslcc_mtx4x4unity_ObjectToWorld[0].xz * in_TEXCOORD1.xx + u_xlat0.xy;
    u_xlat0.xz = u_xlat0.xy + hlslcc_mtx4x4unity_ObjectToWorld[3].xz;
    u_xlat1.xyz = u_xlat0.xzx * vec3(7.30000019, 7.30000019, 0.349999994);
    u_xlat27 = _Time.y * 1.29999995 + u_xlat1.z;
    u_xlat1.xy = floor(u_xlat1.xy);
    u_xlat1.x = dot(u_xlat1.xy, vec2(12.9898005, 78.2330017));
    u_xlat1.x = sin(u_xlat1.x);
    u_xlat1.x = u_xlat1.x * 43758.5469;
    u_xlat1.x = fract(u_xlat1.x);
    u_xlat27 = u_xlat0.z * 0.200000003 + u_xlat27;
    u_xlat2.x = sin(u_xlat27);
    u_xlat10.xyz = _Time.yyy * vec3(1.10000002, 2.70000005, 3.0999999);
    u_xlat10.xyz = u_xlat0.zzx * vec3(0.400000006, 1.70000005, 1.70000005) + u_xlat10.xyz;
    u_xlat2.z = cos(u_xlat10.x);
    u_xlat10.xy = sin(u_xlat10.yz);
    u_xlat10.xy = u_xlat10.xy * vec2(0.400000006, 0.400000006) + u_xlat2.xz;
    u_xlat10.xy = u_xlat10.xy * vec2(vec2(_Sway, _Sway));
    u_xlat2.xz = in_TEXCOORD1.xy;
    u_xlat2.y = 0.0;
    u_xlat2.xyz = (-u_xlat2.xyz) + in_POSITION0.xyz;
    u_xlatu27 = gl_ViewID_OVR;
    u_xlat3.xy = u_xlat0.xz + (-unity_StereoWorldSpaceCameraPos[int(u_xlatu27)].xz);
    u_xlat28 = dot(u_xlat3.xy, u_xlat3.xy);
    u_xlat28 = sqrt(u_xlat28);
    u_xlat28 = (-u_xlat28) + _Reach;
    u_xlat28 = u_xlat28 * 0.166666672;
    u_xlat28 = clamp(u_xlat28, 0.0, 1.0);
    u_xlat3.xy = u_xlat0.xz + (-_MapArea.xy);
    u_xlat3.xy = u_xlat3.xy / _MapArea.zw;
    u_xlat4.xyz = textureLod(_MapTex, u_xlat3.xy, 1.0).yzw;
    u_xlat29 = (-u_xlat4.x) * 3.20000005 + 1.25;
    u_xlat29 = (-u_xlat4.z) * 2.5 + u_xlat29;
    u_xlat29 = clamp(u_xlat29, 0.0, 1.0);
    u_xlat10.z = u_xlat28 * u_xlat29;
    u_xlat29 = dot(u_xlat0.xz, vec2(12.9898005, 78.2330017));
    u_xlat29 = sin(u_xlat29);
    u_xlat29 = u_xlat29 * 43758.5469;
    u_xlat29 = fract(u_xlat29);
    u_xlat29 = u_xlat29 * 0.649999976 + 0.550000012;
    u_xlat29 = u_xlat4.y * 0.349999994 + u_xlat29;
    u_xlat5.xy = vec2(1.20000005, 1.20000005) / _MapArea.zw;
    u_xlat5.z = 0.0;
    u_xlat5 = u_xlat3.xyxy + u_xlat5.xzzy;
    u_xlat3.x = textureLod(_HeightTex, u_xlat3.xy, 0.0).x;
    u_xlat12.x = textureLod(_HeightTex, u_xlat5.xy, 0.0).x;
    u_xlat12.y = textureLod(_HeightTex, u_xlat5.zw, 0.0).x;
    u_xlat12.xy = (-u_xlat3.xx) + u_xlat12.xy;
    u_xlat0.y = u_xlat3.x + -0.0199999996;
    u_xlat5.xz = (-u_xlat12.xy);
    u_xlat5.y = 1.20000005;
    u_xlat3.x = dot(u_xlat5.xyz, u_xlat5.xyz);
    u_xlat3.x = inversesqrt(u_xlat3.x);
    u_xlatb12 = 0.666666627<u_xlat3.x;
    u_xlat12.x = u_xlatb12 ? 1.0 : float(0.0);
    u_xlat2.w = u_xlat29 * u_xlat12.x;
    u_xlat10.xyz = u_xlat10.xyz * u_xlat2.yyw;
    u_xlat0.xyz = u_xlat2.xyz * u_xlat10.zzz + u_xlat0.xyz;
    u_xlat6.xz = u_xlat10.xy * u_xlat10.zz + u_xlat0.xz;
    u_xlat12.xyz = u_xlat3.xxx * u_xlat5.xyz;
    u_xlat4.xzw = u_xlat5.xyz * u_xlat3.xxx + vec3(0.0, 0.400000006, 0.0);
    u_xlat0.x = dot(u_xlat2.xz, u_xlat12.xz);
    u_xlat18 = max(u_xlat12.y, 0.300000012);
    u_xlat0.x = u_xlat0.x / u_xlat18;
    u_xlat6.y = (-u_xlat0.x) * u_xlat10.z + u_xlat0.y;
    u_xlatb0 = u_xlat10.z<0.0799999982;
    u_xlati9 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat2 = u_xlat6.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati9 + 1)];
    u_xlat10.xyz = (-u_xlat6.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu27)].xyz;
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati9] * u_xlat6.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati9 + 2)] * u_xlat6.zzzz + u_xlat2;
    u_xlat2 = u_xlat2 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati9 + 3)];
    gl_Position = (bool(u_xlatb0)) ? vec4(0.0, 0.0, -10.0, 1.0) : u_xlat2;
    u_xlat0.x = u_xlat4.y * 0.550000012 + u_xlat1.x;
    u_xlatb0 = 1.01999998<u_xlat0.x;
    u_xlatb9.xy = lessThan(vec4(0.899999976, 0.449999988, 0.0, 0.0), u_xlat1.xxxx).xy;
    u_xlat27 = u_xlat1.x * 0.349999994 + 0.800000012;
    u_xlat18 = u_xlatb9.y ? 3.0 : float(0.0);
    u_xlat9 = (u_xlatb9.x) ? 2.0 : u_xlat18;
    u_xlat0.x = (u_xlatb0) ? 1.0 : u_xlat9;
    u_xlat9 = u_xlat0.x * 0.5;
    u_xlatb0 = u_xlat0.x<1.5;
    u_xlat2.y = u_xlatb0 ? 0.5 : float(0.0);
    u_xlat2.x = fract(u_xlat9);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy * vec2(0.5, 0.5) + u_xlat2.xy;
    u_xlat0.x = dot(u_xlat4.xzw, u_xlat4.xzw);
    u_xlat0.x = inversesqrt(u_xlat0.x);
    u_xlat2.xyz = u_xlat0.xxx * u_xlat4.xzw;
    u_xlat16_7.x = u_xlat2.y * u_xlat2.y;
    u_xlat16_7.x = u_xlat2.x * u_xlat2.x + (-u_xlat16_7.x);
    u_xlat16_3 = u_xlat2.yzzx * u_xlat2.xyzz;
    u_xlat16_8.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_8.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_8.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_7.xyz = unity_SHC.xyz * u_xlat16_7.xxx + u_xlat16_8.xyz;
    u_xlat2.w = 1.0;
    u_xlat16_8.x = dot(unity_SHAr, u_xlat2);
    u_xlat16_8.y = dot(unity_SHAg, u_xlat2);
    u_xlat16_8.z = dot(unity_SHAb, u_xlat2);
    u_xlat0.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat16_7.xyz = u_xlat16_7.xyz + u_xlat16_8.xyz;
    u_xlat9 = dot(u_xlat10.xyz, u_xlat10.xyz);
    u_xlat9 = inversesqrt(u_xlat9);
    u_xlat1.xyz = vec3(u_xlat9) * u_xlat10.xyz;
    u_xlat9 = dot(u_xlat1.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat9 = (-u_xlat9);
    u_xlat9 = clamp(u_xlat9, 0.0, 1.0);
    u_xlat9 = u_xlat9 * in_TEXCOORD0.y;
    u_xlat0.x = u_xlat9 * 0.400000006 + u_xlat0.x;
    u_xlat0.xyz = _LightColor0.xyz * u_xlat0.xxx + u_xlat16_7.xyz;
    u_xlat1.xyz = (-_Color.xyz) + _DryColor.xyz;
    u_xlat1.xyz = u_xlat4.yyy * u_xlat1.xyz + _Color.xyz;
    u_xlat0.xyz = u_xlat0.xyz * u_xlat1.xyz;
    vs_TEXCOORD1.xyz = vec3(u_xlat27) * u_xlat0.xyz;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	float _Cutoff;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in highp  vec2 vs_TEXCOORD0;
in highp  vec3 vs_TEXCOORD1;
layout(location = 0) out mediump vec4 SV_Target0;
float u_xlat0;
mediump vec4 u_xlat16_0;
vec4 u_xlat1;
bool u_xlatb1;
mediump float u_xlat16_2;
mediump float u_xlat16_5;
float u_xlat9;
void main()
{
    u_xlat16_0 = texture(_MainTex, vs_TEXCOORD0.xy);
    u_xlat1.x = (-_Cutoff) * 0.5 + u_xlat16_0.w;
    u_xlatb1 = u_xlat1.x<0.0;
    if(u_xlatb1){discard;}
    u_xlat16_2 = dFdx(u_xlat16_0.w);
    u_xlat16_5 = dFdy(u_xlat16_0.w);
    u_xlat16_2 = abs(u_xlat16_5) + abs(u_xlat16_2);
    u_xlat16_2 = max(u_xlat16_2, 9.99999975e-05);
    u_xlat9 = u_xlat16_0.w + (-_Cutoff);
    u_xlat1.xyz = u_xlat16_0.xyz * vs_TEXCOORD1.xyz;
    u_xlat0 = u_xlat9 / u_xlat16_2;
    u_xlat1.w = u_xlat0 + 0.5;
    u_xlat1.w = clamp(u_xlat1.w, 0.0, 1.0);
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "STEREO_MULTIVIEW_ON" }
"// 5969 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "INSTANCING_ON" }
"#ifdef VERTEX
#version 300 es
#ifndef UNITY_RUNTIME_INSTANCING_ARRAY_SIZE
	#define UNITY_RUNTIME_INSTANCING_ARRAY_SIZE 2
#endif

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _Time;
uniform 	vec3 _WorldSpaceCameraPos;
uniform 	vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	int unity_BaseInstanceID;
uniform 	mediump vec4 _LightColor0;
uniform 	vec4 _MapArea;
uniform 	mediump vec4 _Color;
uniform 	mediump vec4 _DryColor;
uniform 	float _Reach;
uniform 	float _Sway;
struct unity_Builtins0Array_Type {
	vec4 hlslcc_mtx4x4unity_ObjectToWorldArray[4];
	vec4 hlslcc_mtx4x4unity_WorldToObjectArray[4];
};
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityInstancing_PerDraw0 {
#endif
	UNITY_UNIFORM unity_Builtins0Array_Type                unity_Builtins0Array[UNITY_RUNTIME_INSTANCING_ARRAY_SIZE];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
UNITY_LOCATION(1) uniform mediump sampler2D _MapTex;
UNITY_LOCATION(2) uniform mediump sampler2D _HeightTex;
in highp vec4 in_POSITION0;
in highp vec2 in_TEXCOORD0;
in highp vec4 in_TEXCOORD1;
out highp vec2 vs_TEXCOORD0;
out highp vec3 vs_TEXCOORD1;
vec4 u_xlat0;
vec3 u_xlat1;
vec4 u_xlat2;
bvec3 u_xlatb2;
vec4 u_xlat3;
mediump vec4 u_xlat16_3;
vec4 u_xlat4;
vec4 u_xlat5;
vec3 u_xlat6;
vec3 u_xlat7;
mediump vec3 u_xlat16_8;
mediump vec3 u_xlat16_9;
vec3 u_xlat10;
bool u_xlatb10;
float u_xlat11;
vec2 u_xlat20;
float u_xlat22;
float u_xlat30;
int u_xlati30;
float u_xlat31;
void main()
{
    u_xlat0.xy = vec2(1.20000005, 1.20000005) / _MapArea.zw;
    u_xlat0.z = 0.0;
    u_xlati30 = gl_InstanceID + unity_BaseInstanceID;
    u_xlati30 = int(u_xlati30 << (3 & int(0x1F)));
    u_xlat1.xy = in_TEXCOORD1.yy * unity_Builtins0Array[u_xlati30 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[2].xz;
    u_xlat1.xy = unity_Builtins0Array[u_xlati30 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[0].xz * in_TEXCOORD1.xx + u_xlat1.xy;
    u_xlat1.xz = u_xlat1.xy + unity_Builtins0Array[u_xlati30 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[3].xz;
    u_xlat2.xy = u_xlat1.xz + (-_MapArea.xy);
    u_xlat2.xy = u_xlat2.xy / _MapArea.zw;
    u_xlat0 = u_xlat0.xzzy + u_xlat2.xyxy;
    u_xlat0.x = textureLod(_HeightTex, u_xlat0.xy, 0.0).x;
    u_xlat10.x = textureLod(_HeightTex, u_xlat0.zw, 0.0).x;
    u_xlat20.x = textureLod(_HeightTex, u_xlat2.xy, 0.0).x;
    u_xlat2.xyz = textureLod(_MapTex, u_xlat2.xy, 1.0).yzw;
    u_xlat0.x = (-u_xlat20.x) + u_xlat0.x;
    u_xlat3.x = (-u_xlat0.x);
    u_xlat0.x = (-u_xlat20.x) + u_xlat10.x;
    u_xlat1.y = u_xlat20.x + -0.0199999996;
    u_xlat3.z = (-u_xlat0.x);
    u_xlat3.y = 1.20000005;
    u_xlat0.x = dot(u_xlat3.xyz, u_xlat3.xyz);
    u_xlat0.x = inversesqrt(u_xlat0.x);
    u_xlatb10 = 0.666666627<u_xlat0.x;
    u_xlat10.x = u_xlatb10 ? 1.0 : float(0.0);
    u_xlat20.x = dot(u_xlat1.xz, vec2(12.9898005, 78.2330017));
    u_xlat20.x = sin(u_xlat20.x);
    u_xlat20.x = u_xlat20.x * 43758.5469;
    u_xlat20.x = fract(u_xlat20.x);
    u_xlat20.x = u_xlat20.x * 0.649999976 + 0.550000012;
    u_xlat20.x = u_xlat2.y * 0.349999994 + u_xlat20.x;
    u_xlat10.x = u_xlat20.x * u_xlat10.x;
    u_xlat20.xy = u_xlat1.xz + (-_WorldSpaceCameraPos.xz);
    u_xlat20.x = dot(u_xlat20.xy, u_xlat20.xy);
    u_xlat20.x = sqrt(u_xlat20.x);
    u_xlat20.x = (-u_xlat20.x) + _Reach;
    u_xlat20.x = u_xlat20.x * 0.166666672;
    u_xlat20.x = clamp(u_xlat20.x, 0.0, 1.0);
    u_xlat30 = (-u_xlat2.x) * 3.20000005 + 1.25;
    u_xlat30 = (-u_xlat2.z) * 2.5 + u_xlat30;
    u_xlat30 = clamp(u_xlat30, 0.0, 1.0);
    u_xlat20.x = u_xlat20.x * u_xlat30;
    u_xlat10.x = u_xlat10.x * u_xlat20.x;
    u_xlat4.xz = in_TEXCOORD1.xy;
    u_xlat4.y = 0.0;
    u_xlat2.xzw = (-u_xlat4.xyz) + in_POSITION0.xyz;
    u_xlat4.xyz = u_xlat2.xzw * u_xlat10.xxx + u_xlat1.xyz;
    u_xlat5.xyz = u_xlat0.xxx * u_xlat3.xyz;
    u_xlat0.xzw = u_xlat3.xyz * u_xlat0.xxx + vec3(0.0, 0.400000006, 0.0);
    u_xlat11 = dot(u_xlat2.xw, u_xlat5.xz);
    u_xlat31 = max(u_xlat5.y, 0.300000012);
    u_xlat11 = u_xlat11 / u_xlat31;
    u_xlat3.y = (-u_xlat11) * u_xlat10.x + u_xlat4.y;
    u_xlat5 = u_xlat3.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat6.xyz = u_xlat1.xzx * vec3(7.30000019, 7.30000019, 0.349999994);
    u_xlat11 = _Time.y * 1.29999995 + u_xlat6.z;
    u_xlat2.xw = floor(u_xlat6.xy);
    u_xlat31 = dot(u_xlat2.xw, vec2(12.9898005, 78.2330017));
    u_xlat31 = sin(u_xlat31);
    u_xlat31 = u_xlat31 * 43758.5469;
    u_xlat31 = fract(u_xlat31);
    u_xlat11 = u_xlat1.z * 0.200000003 + u_xlat11;
    u_xlat6.x = sin(u_xlat11);
    u_xlat7.xyz = _Time.yyy * vec3(1.10000002, 2.70000005, 3.0999999);
    u_xlat1.xyz = u_xlat1.zzx * vec3(0.400000006, 1.70000005, 1.70000005) + u_xlat7.xyz;
    u_xlat6.z = cos(u_xlat1.x);
    u_xlat1.xy = sin(u_xlat1.yz);
    u_xlat1.xy = u_xlat1.xy * vec2(0.400000006, 0.400000006) + u_xlat6.xz;
    u_xlat1.xy = u_xlat1.xy * vec2(vec2(_Sway, _Sway));
    u_xlat1.xy = u_xlat2.zz * u_xlat1.xy;
    u_xlat3.xz = u_xlat1.xy * u_xlat10.xx + u_xlat4.xz;
    u_xlatb10 = u_xlat10.x<0.0799999982;
    u_xlat4 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat3.xxxx + u_xlat5;
    u_xlat4 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat3.zzzz + u_xlat4;
    u_xlat1.xyz = (-u_xlat3.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat3 = u_xlat4 + hlslcc_mtx4x4unity_MatrixVP[3];
    gl_Position = (bool(u_xlatb10)) ? vec4(0.0, 0.0, -10.0, 1.0) : u_xlat3;
    u_xlat10.x = u_xlat2.y * 0.550000012 + u_xlat31;
    u_xlatb10 = 1.01999998<u_xlat10.x;
    u_xlatb2.xz = lessThan(vec4(0.899999976, 0.0, 0.449999988, 0.0), vec4(u_xlat31)).xz;
    u_xlat31 = u_xlat31 * 0.349999994 + 0.800000012;
    u_xlat22 = u_xlatb2.z ? 3.0 : float(0.0);
    u_xlat2.x = (u_xlatb2.x) ? 2.0 : u_xlat22;
    u_xlat10.x = (u_xlatb10) ? 1.0 : u_xlat2.x;
    u_xlat2.x = u_xlat10.x * 0.5;
    u_xlatb10 = u_xlat10.x<1.5;
    u_xlat3.y = u_xlatb10 ? 0.5 : float(0.0);
    u_xlat3.x = fract(u_xlat2.x);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy * vec2(0.5, 0.5) + u_xlat3.xy;
    u_xlat10.x = dot(u_xlat0.xzw, u_xlat0.xzw);
    u_xlat10.x = inversesqrt(u_xlat10.x);
    u_xlat0.xyz = u_xlat10.xxx * u_xlat0.xzw;
    u_xlat16_8.x = u_xlat0.y * u_xlat0.y;
    u_xlat16_8.x = u_xlat0.x * u_xlat0.x + (-u_xlat16_8.x);
    u_xlat16_3 = u_xlat0.yzzx * u_xlat0.xyzz;
    u_xlat16_9.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_9.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_9.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_8.xyz = unity_SHC.xyz * u_xlat16_8.xxx + u_xlat16_9.xyz;
    u_xlat0.w = 1.0;
    u_xlat16_9.x = dot(unity_SHAr, u_xlat0);
    u_xlat16_9.y = dot(unity_SHAg, u_xlat0);
    u_xlat16_9.z = dot(unity_SHAb, u_xlat0);
    u_xlat0.x = dot(u_xlat0.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat16_8.xyz = u_xlat16_8.xyz + u_xlat16_9.xyz;
    u_xlat10.x = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat10.x = inversesqrt(u_xlat10.x);
    u_xlat10.xyz = u_xlat10.xxx * u_xlat1.xyz;
    u_xlat10.x = dot(u_xlat10.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat10.x = (-u_xlat10.x);
    u_xlat10.x = clamp(u_xlat10.x, 0.0, 1.0);
    u_xlat10.x = u_xlat10.x * in_TEXCOORD0.y;
    u_xlat0.x = u_xlat10.x * 0.400000006 + u_xlat0.x;
    u_xlat0.xyz = _LightColor0.xyz * u_xlat0.xxx + u_xlat16_8.xyz;
    u_xlat1.xyz = (-_Color.xyz) + _DryColor.xyz;
    u_xlat1.xyz = u_xlat2.yyy * u_xlat1.xyz + _Color.xyz;
    u_xlat0.xyz = u_xlat0.xyz * u_xlat1.xyz;
    vs_TEXCOORD1.xyz = vec3(u_xlat31) * u_xlat0.xyz;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	float _Cutoff;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in highp  vec2 vs_TEXCOORD0;
in highp  vec3 vs_TEXCOORD1;
layout(location = 0) out mediump vec4 SV_Target0;
float u_xlat0;
mediump vec4 u_xlat16_0;
vec4 u_xlat1;
bool u_xlatb1;
mediump float u_xlat16_2;
mediump float u_xlat16_5;
float u_xlat9;
void main()
{
    u_xlat16_0 = texture(_MainTex, vs_TEXCOORD0.xy);
    u_xlat1.x = (-_Cutoff) * 0.5 + u_xlat16_0.w;
    u_xlatb1 = u_xlat1.x<0.0;
    if(u_xlatb1){discard;}
    u_xlat16_2 = dFdx(u_xlat16_0.w);
    u_xlat16_5 = dFdy(u_xlat16_0.w);
    u_xlat16_2 = abs(u_xlat16_5) + abs(u_xlat16_2);
    u_xlat16_2 = max(u_xlat16_2, 9.99999975e-05);
    u_xlat9 = u_xlat16_0.w + (-_Cutoff);
    u_xlat1.xyz = u_xlat16_0.xyz * vs_TEXCOORD1.xyz;
    u_xlat0 = u_xlat9 / u_xlat16_2;
    u_xlat1.w = u_xlat0 + 0.5;
    u_xlat1.w = clamp(u_xlat1.w, 0.0, 1.0);
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "INSTANCING_ON" }
"// 6266 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "INSTANCING_ON" "STEREO_MULTIVIEW_ON" }
"#ifdef VERTEX
#version 300 es
#extension GL_OVR_multiview2 : require
#ifndef UNITY_RUNTIME_INSTANCING_ARRAY_SIZE
	#define UNITY_RUNTIME_INSTANCING_ARRAY_SIZE 2
#endif

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _Time;
uniform 	vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	int unity_BaseInstanceID;
uniform 	mediump vec4 _LightColor0;
uniform 	vec4 _MapArea;
uniform 	mediump vec4 _Color;
uniform 	mediump vec4 _DryColor;
uniform 	float _Reach;
uniform 	float _Sway;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixInvV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixVP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraInvProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoWorldToCamera[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraToWorld[8];
	UNITY_UNIFORM vec3                unity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
struct unity_Builtins0Array_Type {
	vec4 hlslcc_mtx4x4unity_ObjectToWorldArray[4];
	vec4 hlslcc_mtx4x4unity_WorldToObjectArray[4];
};
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(1) uniform UnityInstancing_PerDraw0 {
#endif
	UNITY_UNIFORM unity_Builtins0Array_Type                unity_Builtins0Array[UNITY_RUNTIME_INSTANCING_ARRAY_SIZE];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
UNITY_LOCATION(1) uniform mediump sampler2D _MapTex;
UNITY_LOCATION(2) uniform mediump sampler2D _HeightTex;
in highp vec4 in_POSITION0;
in highp vec2 in_TEXCOORD0;
in highp vec4 in_TEXCOORD1;
out highp vec2 vs_TEXCOORD0;
out highp vec3 vs_TEXCOORD1;
flat out highp uint vs_BLENDINDICES0;
vec3 u_xlat0;
int u_xlati0;
bool u_xlatb0;
vec3 u_xlat1;
vec4 u_xlat2;
vec2 u_xlat3;
mediump vec4 u_xlat16_3;
vec4 u_xlat4;
vec4 u_xlat5;
vec3 u_xlat6;
mediump vec3 u_xlat16_7;
mediump vec3 u_xlat16_8;
vec2 u_xlat9;
int u_xlati9;
bvec2 u_xlatb9;
vec3 u_xlat10;
vec3 u_xlat12;
bool u_xlatb12;
float u_xlat18;
float u_xlat27;
uint u_xlatu27;
float u_xlat28;
float u_xlat29;
void main()
{
    u_xlati0 = gl_InstanceID + unity_BaseInstanceID;
    u_xlati0 = int(u_xlati0 << (3 & int(0x1F)));
    u_xlat9.xy = in_TEXCOORD1.yy * unity_Builtins0Array[u_xlati0 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[2].xz;
    u_xlat9.xy = unity_Builtins0Array[u_xlati0 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[0].xz * in_TEXCOORD1.xx + u_xlat9.xy;
    u_xlat0.xz = u_xlat9.xy + unity_Builtins0Array[u_xlati0 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[3].xz;
    u_xlat1.xyz = u_xlat0.xzx * vec3(7.30000019, 7.30000019, 0.349999994);
    u_xlat27 = _Time.y * 1.29999995 + u_xlat1.z;
    u_xlat1.xy = floor(u_xlat1.xy);
    u_xlat1.x = dot(u_xlat1.xy, vec2(12.9898005, 78.2330017));
    u_xlat1.x = sin(u_xlat1.x);
    u_xlat1.x = u_xlat1.x * 43758.5469;
    u_xlat1.x = fract(u_xlat1.x);
    u_xlat27 = u_xlat0.z * 0.200000003 + u_xlat27;
    u_xlat2.x = sin(u_xlat27);
    u_xlat10.xyz = _Time.yyy * vec3(1.10000002, 2.70000005, 3.0999999);
    u_xlat10.xyz = u_xlat0.zzx * vec3(0.400000006, 1.70000005, 1.70000005) + u_xlat10.xyz;
    u_xlat2.z = cos(u_xlat10.x);
    u_xlat10.xy = sin(u_xlat10.yz);
    u_xlat10.xy = u_xlat10.xy * vec2(0.400000006, 0.400000006) + u_xlat2.xz;
    u_xlat10.xy = u_xlat10.xy * vec2(vec2(_Sway, _Sway));
    u_xlat2.xz = in_TEXCOORD1.xy;
    u_xlat2.y = 0.0;
    u_xlat2.xyz = (-u_xlat2.xyz) + in_POSITION0.xyz;
    u_xlatu27 = gl_ViewID_OVR;
    u_xlat3.xy = u_xlat0.xz + (-unity_StereoWorldSpaceCameraPos[int(u_xlatu27)].xz);
    u_xlat28 = dot(u_xlat3.xy, u_xlat3.xy);
    u_xlat28 = sqrt(u_xlat28);
    u_xlat28 = (-u_xlat28) + _Reach;
    u_xlat28 = u_xlat28 * 0.166666672;
    u_xlat28 = clamp(u_xlat28, 0.0, 1.0);
    u_xlat3.xy = u_xlat0.xz + (-_MapArea.xy);
    u_xlat3.xy = u_xlat3.xy / _MapArea.zw;
    u_xlat4.xyz = textureLod(_MapTex, u_xlat3.xy, 1.0).yzw;
    u_xlat29 = (-u_xlat4.x) * 3.20000005 + 1.25;
    u_xlat29 = (-u_xlat4.z) * 2.5 + u_xlat29;
    u_xlat29 = clamp(u_xlat29, 0.0, 1.0);
    u_xlat10.z = u_xlat28 * u_xlat29;
    u_xlat29 = dot(u_xlat0.xz, vec2(12.9898005, 78.2330017));
    u_xlat29 = sin(u_xlat29);
    u_xlat29 = u_xlat29 * 43758.5469;
    u_xlat29 = fract(u_xlat29);
    u_xlat29 = u_xlat29 * 0.649999976 + 0.550000012;
    u_xlat29 = u_xlat4.y * 0.349999994 + u_xlat29;
    u_xlat5.xy = vec2(1.20000005, 1.20000005) / _MapArea.zw;
    u_xlat5.z = 0.0;
    u_xlat5 = u_xlat3.xyxy + u_xlat5.xzzy;
    u_xlat3.x = textureLod(_HeightTex, u_xlat3.xy, 0.0).x;
    u_xlat12.x = textureLod(_HeightTex, u_xlat5.xy, 0.0).x;
    u_xlat12.y = textureLod(_HeightTex, u_xlat5.zw, 0.0).x;
    u_xlat12.xy = (-u_xlat3.xx) + u_xlat12.xy;
    u_xlat0.y = u_xlat3.x + -0.0199999996;
    u_xlat5.xz = (-u_xlat12.xy);
    u_xlat5.y = 1.20000005;
    u_xlat3.x = dot(u_xlat5.xyz, u_xlat5.xyz);
    u_xlat3.x = inversesqrt(u_xlat3.x);
    u_xlatb12 = 0.666666627<u_xlat3.x;
    u_xlat12.x = u_xlatb12 ? 1.0 : float(0.0);
    u_xlat2.w = u_xlat29 * u_xlat12.x;
    u_xlat10.xyz = u_xlat10.xyz * u_xlat2.yyw;
    u_xlat0.xyz = u_xlat2.xyz * u_xlat10.zzz + u_xlat0.xyz;
    u_xlat6.xz = u_xlat10.xy * u_xlat10.zz + u_xlat0.xz;
    u_xlat12.xyz = u_xlat3.xxx * u_xlat5.xyz;
    u_xlat4.xzw = u_xlat5.xyz * u_xlat3.xxx + vec3(0.0, 0.400000006, 0.0);
    u_xlat0.x = dot(u_xlat2.xz, u_xlat12.xz);
    u_xlat18 = max(u_xlat12.y, 0.300000012);
    u_xlat0.x = u_xlat0.x / u_xlat18;
    u_xlat6.y = (-u_xlat0.x) * u_xlat10.z + u_xlat0.y;
    u_xlatb0 = u_xlat10.z<0.0799999982;
    u_xlati9 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat2 = u_xlat6.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati9 + 1)];
    u_xlat10.xyz = (-u_xlat6.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu27)].xyz;
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati9] * u_xlat6.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati9 + 2)] * u_xlat6.zzzz + u_xlat2;
    u_xlat2 = u_xlat2 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati9 + 3)];
    gl_Position = (bool(u_xlatb0)) ? vec4(0.0, 0.0, -10.0, 1.0) : u_xlat2;
    u_xlat0.x = u_xlat4.y * 0.550000012 + u_xlat1.x;
    u_xlatb0 = 1.01999998<u_xlat0.x;
    u_xlatb9.xy = lessThan(vec4(0.899999976, 0.449999988, 0.0, 0.0), u_xlat1.xxxx).xy;
    u_xlat27 = u_xlat1.x * 0.349999994 + 0.800000012;
    u_xlat18 = u_xlatb9.y ? 3.0 : float(0.0);
    u_xlat9.x = (u_xlatb9.x) ? 2.0 : u_xlat18;
    u_xlat0.x = (u_xlatb0) ? 1.0 : u_xlat9.x;
    u_xlat9.x = u_xlat0.x * 0.5;
    u_xlatb0 = u_xlat0.x<1.5;
    u_xlat2.y = u_xlatb0 ? 0.5 : float(0.0);
    u_xlat2.x = fract(u_xlat9.x);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy * vec2(0.5, 0.5) + u_xlat2.xy;
    u_xlat0.x = dot(u_xlat4.xzw, u_xlat4.xzw);
    u_xlat0.x = inversesqrt(u_xlat0.x);
    u_xlat2.xyz = u_xlat0.xxx * u_xlat4.xzw;
    u_xlat16_7.x = u_xlat2.y * u_xlat2.y;
    u_xlat16_7.x = u_xlat2.x * u_xlat2.x + (-u_xlat16_7.x);
    u_xlat16_3 = u_xlat2.yzzx * u_xlat2.xyzz;
    u_xlat16_8.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_8.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_8.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_7.xyz = unity_SHC.xyz * u_xlat16_7.xxx + u_xlat16_8.xyz;
    u_xlat2.w = 1.0;
    u_xlat16_8.x = dot(unity_SHAr, u_xlat2);
    u_xlat16_8.y = dot(unity_SHAg, u_xlat2);
    u_xlat16_8.z = dot(unity_SHAb, u_xlat2);
    u_xlat0.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat16_7.xyz = u_xlat16_7.xyz + u_xlat16_8.xyz;
    u_xlat9.x = dot(u_xlat10.xyz, u_xlat10.xyz);
    u_xlat9.x = inversesqrt(u_xlat9.x);
    u_xlat1.xyz = u_xlat9.xxx * u_xlat10.xyz;
    u_xlat9.x = dot(u_xlat1.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat9.x = (-u_xlat9.x);
    u_xlat9.x = clamp(u_xlat9.x, 0.0, 1.0);
    u_xlat9.x = u_xlat9.x * in_TEXCOORD0.y;
    u_xlat0.x = u_xlat9.x * 0.400000006 + u_xlat0.x;
    u_xlat0.xyz = _LightColor0.xyz * u_xlat0.xxx + u_xlat16_7.xyz;
    u_xlat1.xyz = (-_Color.xyz) + _DryColor.xyz;
    u_xlat1.xyz = u_xlat4.yyy * u_xlat1.xyz + _Color.xyz;
    u_xlat0.xyz = u_xlat0.xyz * u_xlat1.xyz;
    vs_TEXCOORD1.xyz = vec3(u_xlat27) * u_xlat0.xyz;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	float _Cutoff;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in highp  vec2 vs_TEXCOORD0;
in highp  vec3 vs_TEXCOORD1;
layout(location = 0) out mediump vec4 SV_Target0;
float u_xlat0;
mediump vec4 u_xlat16_0;
vec4 u_xlat1;
bool u_xlatb1;
mediump float u_xlat16_2;
mediump float u_xlat16_5;
float u_xlat9;
void main()
{
    u_xlat16_0 = texture(_MainTex, vs_TEXCOORD0.xy);
    u_xlat1.x = (-_Cutoff) * 0.5 + u_xlat16_0.w;
    u_xlatb1 = u_xlat1.x<0.0;
    if(u_xlatb1){discard;}
    u_xlat16_2 = dFdx(u_xlat16_0.w);
    u_xlat16_5 = dFdy(u_xlat16_0.w);
    u_xlat16_2 = abs(u_xlat16_5) + abs(u_xlat16_2);
    u_xlat16_2 = max(u_xlat16_2, 9.99999975e-05);
    u_xlat9 = u_xlat16_0.w + (-_Cutoff);
    u_xlat1.xyz = u_xlat16_0.xyz * vs_TEXCOORD1.xyz;
    u_xlat0 = u_xlat9 / u_xlat16_2;
    u_xlat1.w = u_xlat0 + 0.5;
    u_xlat1.w = clamp(u_xlat1.w, 0.0, 1.0);
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "INSTANCING_ON" "STEREO_MULTIVIEW_ON" }
"// 6229 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "FOG_EXP2" }
"#ifdef VERTEX
#version 300 es

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _Time;
uniform 	vec3 _WorldSpaceCameraPos;
uniform 	vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 unity_FogParams;
uniform 	mediump vec4 _LightColor0;
uniform 	vec4 _MapArea;
uniform 	mediump vec4 _Color;
uniform 	mediump vec4 _DryColor;
uniform 	float _Reach;
uniform 	float _Sway;
UNITY_LOCATION(1) uniform mediump sampler2D _MapTex;
UNITY_LOCATION(2) uniform mediump sampler2D _HeightTex;
in highp vec4 in_POSITION0;
in highp vec2 in_TEXCOORD0;
in highp vec4 in_TEXCOORD1;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD2;
out highp vec3 vs_TEXCOORD1;
vec4 u_xlat0;
vec3 u_xlat1;
vec4 u_xlat2;
bvec3 u_xlatb2;
vec4 u_xlat3;
mediump vec4 u_xlat16_3;
vec4 u_xlat4;
vec4 u_xlat5;
vec3 u_xlat6;
vec3 u_xlat7;
mediump vec3 u_xlat16_8;
mediump vec3 u_xlat16_9;
vec3 u_xlat10;
bool u_xlatb10;
float u_xlat11;
vec2 u_xlat20;
float u_xlat22;
float u_xlat30;
float u_xlat31;
void main()
{
    u_xlat0.xy = vec2(1.20000005, 1.20000005) / _MapArea.zw;
    u_xlat0.z = 0.0;
    u_xlat1.xy = in_TEXCOORD1.yy * hlslcc_mtx4x4unity_ObjectToWorld[2].xz;
    u_xlat1.xy = hlslcc_mtx4x4unity_ObjectToWorld[0].xz * in_TEXCOORD1.xx + u_xlat1.xy;
    u_xlat1.xz = u_xlat1.xy + hlslcc_mtx4x4unity_ObjectToWorld[3].xz;
    u_xlat2.xy = u_xlat1.xz + (-_MapArea.xy);
    u_xlat2.xy = u_xlat2.xy / _MapArea.zw;
    u_xlat0 = u_xlat0.xzzy + u_xlat2.xyxy;
    u_xlat0.x = textureLod(_HeightTex, u_xlat0.xy, 0.0).x;
    u_xlat10.x = textureLod(_HeightTex, u_xlat0.zw, 0.0).x;
    u_xlat20.x = textureLod(_HeightTex, u_xlat2.xy, 0.0).x;
    u_xlat2.xyz = textureLod(_MapTex, u_xlat2.xy, 1.0).yzw;
    u_xlat0.x = (-u_xlat20.x) + u_xlat0.x;
    u_xlat3.x = (-u_xlat0.x);
    u_xlat0.x = (-u_xlat20.x) + u_xlat10.x;
    u_xlat1.y = u_xlat20.x + -0.0199999996;
    u_xlat3.z = (-u_xlat0.x);
    u_xlat3.y = 1.20000005;
    u_xlat0.x = dot(u_xlat3.xyz, u_xlat3.xyz);
    u_xlat0.x = inversesqrt(u_xlat0.x);
    u_xlatb10 = 0.666666627<u_xlat0.x;
    u_xlat10.x = u_xlatb10 ? 1.0 : float(0.0);
    u_xlat20.x = dot(u_xlat1.xz, vec2(12.9898005, 78.2330017));
    u_xlat20.x = sin(u_xlat20.x);
    u_xlat20.x = u_xlat20.x * 43758.5469;
    u_xlat20.x = fract(u_xlat20.x);
    u_xlat20.x = u_xlat20.x * 0.649999976 + 0.550000012;
    u_xlat20.x = u_xlat2.y * 0.349999994 + u_xlat20.x;
    u_xlat10.x = u_xlat20.x * u_xlat10.x;
    u_xlat20.xy = u_xlat1.xz + (-_WorldSpaceCameraPos.xz);
    u_xlat20.x = dot(u_xlat20.xy, u_xlat20.xy);
    u_xlat20.x = sqrt(u_xlat20.x);
    u_xlat20.x = (-u_xlat20.x) + _Reach;
    u_xlat20.x = u_xlat20.x * 0.166666672;
    u_xlat20.x = clamp(u_xlat20.x, 0.0, 1.0);
    u_xlat30 = (-u_xlat2.x) * 3.20000005 + 1.25;
    u_xlat30 = (-u_xlat2.z) * 2.5 + u_xlat30;
    u_xlat30 = clamp(u_xlat30, 0.0, 1.0);
    u_xlat20.x = u_xlat20.x * u_xlat30;
    u_xlat10.x = u_xlat10.x * u_xlat20.x;
    u_xlat4.xz = in_TEXCOORD1.xy;
    u_xlat4.y = 0.0;
    u_xlat2.xzw = (-u_xlat4.xyz) + in_POSITION0.xyz;
    u_xlat4.xyz = u_xlat2.xzw * u_xlat10.xxx + u_xlat1.xyz;
    u_xlat5.xyz = u_xlat0.xxx * u_xlat3.xyz;
    u_xlat0.xzw = u_xlat3.xyz * u_xlat0.xxx + vec3(0.0, 0.400000006, 0.0);
    u_xlat11 = dot(u_xlat2.xw, u_xlat5.xz);
    u_xlat31 = max(u_xlat5.y, 0.300000012);
    u_xlat11 = u_xlat11 / u_xlat31;
    u_xlat3.y = (-u_xlat11) * u_xlat10.x + u_xlat4.y;
    u_xlat5 = u_xlat3.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat6.xyz = u_xlat1.xzx * vec3(7.30000019, 7.30000019, 0.349999994);
    u_xlat11 = _Time.y * 1.29999995 + u_xlat6.z;
    u_xlat2.xw = floor(u_xlat6.xy);
    u_xlat31 = dot(u_xlat2.xw, vec2(12.9898005, 78.2330017));
    u_xlat31 = sin(u_xlat31);
    u_xlat31 = u_xlat31 * 43758.5469;
    u_xlat31 = fract(u_xlat31);
    u_xlat11 = u_xlat1.z * 0.200000003 + u_xlat11;
    u_xlat6.x = sin(u_xlat11);
    u_xlat7.xyz = _Time.yyy * vec3(1.10000002, 2.70000005, 3.0999999);
    u_xlat1.xyz = u_xlat1.zzx * vec3(0.400000006, 1.70000005, 1.70000005) + u_xlat7.xyz;
    u_xlat6.z = cos(u_xlat1.x);
    u_xlat1.xy = sin(u_xlat1.yz);
    u_xlat1.xy = u_xlat1.xy * vec2(0.400000006, 0.400000006) + u_xlat6.xz;
    u_xlat1.xy = u_xlat1.xy * vec2(vec2(_Sway, _Sway));
    u_xlat1.xy = u_xlat2.zz * u_xlat1.xy;
    u_xlat3.xz = u_xlat1.xy * u_xlat10.xx + u_xlat4.xz;
    u_xlatb10 = u_xlat10.x<0.0799999982;
    u_xlat4 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat3.xxxx + u_xlat5;
    u_xlat4 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat3.zzzz + u_xlat4;
    u_xlat1.xyz = (-u_xlat3.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat3 = u_xlat4 + hlslcc_mtx4x4unity_MatrixVP[3];
    u_xlat3 = (bool(u_xlatb10)) ? vec4(0.0, 0.0, -10.0, 1.0) : u_xlat3;
    gl_Position = u_xlat3;
    u_xlat10.x = u_xlat3.z * unity_FogParams.x;
    u_xlat10.x = u_xlat10.x * (-u_xlat10.x);
    vs_TEXCOORD2 = exp2(u_xlat10.x);
    u_xlat10.x = u_xlat2.y * 0.550000012 + u_xlat31;
    u_xlatb10 = 1.01999998<u_xlat10.x;
    u_xlatb2.xz = lessThan(vec4(0.899999976, 0.0, 0.449999988, 0.0), vec4(u_xlat31)).xz;
    u_xlat31 = u_xlat31 * 0.349999994 + 0.800000012;
    u_xlat22 = u_xlatb2.z ? 3.0 : float(0.0);
    u_xlat2.x = (u_xlatb2.x) ? 2.0 : u_xlat22;
    u_xlat10.x = (u_xlatb10) ? 1.0 : u_xlat2.x;
    u_xlat2.x = u_xlat10.x * 0.5;
    u_xlatb10 = u_xlat10.x<1.5;
    u_xlat3.y = u_xlatb10 ? 0.5 : float(0.0);
    u_xlat3.x = fract(u_xlat2.x);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy * vec2(0.5, 0.5) + u_xlat3.xy;
    u_xlat10.x = dot(u_xlat0.xzw, u_xlat0.xzw);
    u_xlat10.x = inversesqrt(u_xlat10.x);
    u_xlat0.xyz = u_xlat10.xxx * u_xlat0.xzw;
    u_xlat16_8.x = u_xlat0.y * u_xlat0.y;
    u_xlat16_8.x = u_xlat0.x * u_xlat0.x + (-u_xlat16_8.x);
    u_xlat16_3 = u_xlat0.yzzx * u_xlat0.xyzz;
    u_xlat16_9.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_9.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_9.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_8.xyz = unity_SHC.xyz * u_xlat16_8.xxx + u_xlat16_9.xyz;
    u_xlat0.w = 1.0;
    u_xlat16_9.x = dot(unity_SHAr, u_xlat0);
    u_xlat16_9.y = dot(unity_SHAg, u_xlat0);
    u_xlat16_9.z = dot(unity_SHAb, u_xlat0);
    u_xlat0.x = dot(u_xlat0.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat16_8.xyz = u_xlat16_8.xyz + u_xlat16_9.xyz;
    u_xlat10.x = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat10.x = inversesqrt(u_xlat10.x);
    u_xlat10.xyz = u_xlat10.xxx * u_xlat1.xyz;
    u_xlat10.x = dot(u_xlat10.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat10.x = (-u_xlat10.x);
    u_xlat10.x = clamp(u_xlat10.x, 0.0, 1.0);
    u_xlat10.x = u_xlat10.x * in_TEXCOORD0.y;
    u_xlat0.x = u_xlat10.x * 0.400000006 + u_xlat0.x;
    u_xlat0.xyz = _LightColor0.xyz * u_xlat0.xxx + u_xlat16_8.xyz;
    u_xlat1.xyz = (-_Color.xyz) + _DryColor.xyz;
    u_xlat1.xyz = u_xlat2.yyy * u_xlat1.xyz + _Color.xyz;
    u_xlat0.xyz = u_xlat0.xyz * u_xlat1.xyz;
    vs_TEXCOORD1.xyz = vec3(u_xlat31) * u_xlat0.xyz;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	mediump vec4 unity_FogColor;
uniform 	float _Cutoff;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in highp  vec2 vs_TEXCOORD0;
in highp  float vs_TEXCOORD2;
in highp  vec3 vs_TEXCOORD1;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
vec4 u_xlat1;
bool u_xlatb1;
mediump float u_xlat16_2;
mediump float u_xlat16_5;
float u_xlat9;
void main()
{
    u_xlat16_0 = texture(_MainTex, vs_TEXCOORD0.xy);
    u_xlat1.x = (-_Cutoff) * 0.5 + u_xlat16_0.w;
    u_xlatb1 = u_xlat1.x<0.0;
    if(u_xlatb1){discard;}
    u_xlat16_2 = dFdx(u_xlat16_0.w);
    u_xlat16_5 = dFdy(u_xlat16_0.w);
    u_xlat16_2 = abs(u_xlat16_5) + abs(u_xlat16_2);
    u_xlat16_2 = max(u_xlat16_2, 9.99999975e-05);
    u_xlat9 = u_xlat16_0.w + (-_Cutoff);
    u_xlat0.xyz = u_xlat16_0.xyz * vs_TEXCOORD1.xyz + (-unity_FogColor.xyz);
    u_xlat9 = u_xlat9 / u_xlat16_2;
    u_xlat1.w = u_xlat9 + 0.5;
    u_xlat1.w = clamp(u_xlat1.w, 0.0, 1.0);
    u_xlat9 = vs_TEXCOORD2;
    u_xlat9 = clamp(u_xlat9, 0.0, 1.0);
    u_xlat1.xyz = vec3(u_xlat9) * u_xlat0.xyz + unity_FogColor.xyz;
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "FOG_EXP2" }
"// 6446 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "FOG_EXP2" "STEREO_MULTIVIEW_ON" }
"#ifdef VERTEX
#version 300 es
#extension GL_OVR_multiview2 : require

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _Time;
uniform 	vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 unity_FogParams;
uniform 	mediump vec4 _LightColor0;
uniform 	vec4 _MapArea;
uniform 	mediump vec4 _Color;
uniform 	mediump vec4 _DryColor;
uniform 	float _Reach;
uniform 	float _Sway;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixInvV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixVP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraInvProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoWorldToCamera[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraToWorld[8];
	UNITY_UNIFORM vec3                unity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
UNITY_LOCATION(1) uniform mediump sampler2D _MapTex;
UNITY_LOCATION(2) uniform mediump sampler2D _HeightTex;
in highp vec4 in_POSITION0;
in highp vec2 in_TEXCOORD0;
in highp vec4 in_TEXCOORD1;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD2;
out highp vec3 vs_TEXCOORD1;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
bool u_xlatb0;
vec3 u_xlat1;
vec4 u_xlat2;
vec2 u_xlat3;
mediump vec4 u_xlat16_3;
vec4 u_xlat4;
vec4 u_xlat5;
vec3 u_xlat6;
mediump vec3 u_xlat16_7;
mediump vec3 u_xlat16_8;
float u_xlat9;
int u_xlati9;
bvec2 u_xlatb9;
vec3 u_xlat10;
vec3 u_xlat12;
bool u_xlatb12;
float u_xlat18;
float u_xlat27;
uint u_xlatu27;
float u_xlat28;
float u_xlat29;
void main()
{
    u_xlat0.xy = in_TEXCOORD1.yy * hlslcc_mtx4x4unity_ObjectToWorld[2].xz;
    u_xlat0.xy = hlslcc_mtx4x4unity_ObjectToWorld[0].xz * in_TEXCOORD1.xx + u_xlat0.xy;
    u_xlat0.xz = u_xlat0.xy + hlslcc_mtx4x4unity_ObjectToWorld[3].xz;
    u_xlat1.xyz = u_xlat0.xzx * vec3(7.30000019, 7.30000019, 0.349999994);
    u_xlat27 = _Time.y * 1.29999995 + u_xlat1.z;
    u_xlat1.xy = floor(u_xlat1.xy);
    u_xlat1.x = dot(u_xlat1.xy, vec2(12.9898005, 78.2330017));
    u_xlat1.x = sin(u_xlat1.x);
    u_xlat1.x = u_xlat1.x * 43758.5469;
    u_xlat1.x = fract(u_xlat1.x);
    u_xlat27 = u_xlat0.z * 0.200000003 + u_xlat27;
    u_xlat2.x = sin(u_xlat27);
    u_xlat10.xyz = _Time.yyy * vec3(1.10000002, 2.70000005, 3.0999999);
    u_xlat10.xyz = u_xlat0.zzx * vec3(0.400000006, 1.70000005, 1.70000005) + u_xlat10.xyz;
    u_xlat2.z = cos(u_xlat10.x);
    u_xlat10.xy = sin(u_xlat10.yz);
    u_xlat10.xy = u_xlat10.xy * vec2(0.400000006, 0.400000006) + u_xlat2.xz;
    u_xlat10.xy = u_xlat10.xy * vec2(vec2(_Sway, _Sway));
    u_xlat2.xz = in_TEXCOORD1.xy;
    u_xlat2.y = 0.0;
    u_xlat2.xyz = (-u_xlat2.xyz) + in_POSITION0.xyz;
    u_xlatu27 = gl_ViewID_OVR;
    u_xlat3.xy = u_xlat0.xz + (-unity_StereoWorldSpaceCameraPos[int(u_xlatu27)].xz);
    u_xlat28 = dot(u_xlat3.xy, u_xlat3.xy);
    u_xlat28 = sqrt(u_xlat28);
    u_xlat28 = (-u_xlat28) + _Reach;
    u_xlat28 = u_xlat28 * 0.166666672;
    u_xlat28 = clamp(u_xlat28, 0.0, 1.0);
    u_xlat3.xy = u_xlat0.xz + (-_MapArea.xy);
    u_xlat3.xy = u_xlat3.xy / _MapArea.zw;
    u_xlat4.xyz = textureLod(_MapTex, u_xlat3.xy, 1.0).yzw;
    u_xlat29 = (-u_xlat4.x) * 3.20000005 + 1.25;
    u_xlat29 = (-u_xlat4.z) * 2.5 + u_xlat29;
    u_xlat29 = clamp(u_xlat29, 0.0, 1.0);
    u_xlat10.z = u_xlat28 * u_xlat29;
    u_xlat29 = dot(u_xlat0.xz, vec2(12.9898005, 78.2330017));
    u_xlat29 = sin(u_xlat29);
    u_xlat29 = u_xlat29 * 43758.5469;
    u_xlat29 = fract(u_xlat29);
    u_xlat29 = u_xlat29 * 0.649999976 + 0.550000012;
    u_xlat29 = u_xlat4.y * 0.349999994 + u_xlat29;
    u_xlat5.xy = vec2(1.20000005, 1.20000005) / _MapArea.zw;
    u_xlat5.z = 0.0;
    u_xlat5 = u_xlat3.xyxy + u_xlat5.xzzy;
    u_xlat3.x = textureLod(_HeightTex, u_xlat3.xy, 0.0).x;
    u_xlat12.x = textureLod(_HeightTex, u_xlat5.xy, 0.0).x;
    u_xlat12.y = textureLod(_HeightTex, u_xlat5.zw, 0.0).x;
    u_xlat12.xy = (-u_xlat3.xx) + u_xlat12.xy;
    u_xlat0.y = u_xlat3.x + -0.0199999996;
    u_xlat5.xz = (-u_xlat12.xy);
    u_xlat5.y = 1.20000005;
    u_xlat3.x = dot(u_xlat5.xyz, u_xlat5.xyz);
    u_xlat3.x = inversesqrt(u_xlat3.x);
    u_xlatb12 = 0.666666627<u_xlat3.x;
    u_xlat12.x = u_xlatb12 ? 1.0 : float(0.0);
    u_xlat2.w = u_xlat29 * u_xlat12.x;
    u_xlat10.xyz = u_xlat10.xyz * u_xlat2.yyw;
    u_xlat0.xyz = u_xlat2.xyz * u_xlat10.zzz + u_xlat0.xyz;
    u_xlat6.xz = u_xlat10.xy * u_xlat10.zz + u_xlat0.xz;
    u_xlat12.xyz = u_xlat3.xxx * u_xlat5.xyz;
    u_xlat4.xzw = u_xlat5.xyz * u_xlat3.xxx + vec3(0.0, 0.400000006, 0.0);
    u_xlat0.x = dot(u_xlat2.xz, u_xlat12.xz);
    u_xlat18 = max(u_xlat12.y, 0.300000012);
    u_xlat0.x = u_xlat0.x / u_xlat18;
    u_xlat6.y = (-u_xlat0.x) * u_xlat10.z + u_xlat0.y;
    u_xlatb0 = u_xlat10.z<0.0799999982;
    u_xlati9 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat2 = u_xlat6.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati9 + 1)];
    u_xlat10.xyz = (-u_xlat6.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu27)].xyz;
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati9] * u_xlat6.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati9 + 2)] * u_xlat6.zzzz + u_xlat2;
    u_xlat2 = u_xlat2 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati9 + 3)];
    u_xlat0 = (bool(u_xlatb0)) ? vec4(0.0, 0.0, -10.0, 1.0) : u_xlat2;
    gl_Position = u_xlat0;
    u_xlat0.x = u_xlat0.z * unity_FogParams.x;
    u_xlat0.x = u_xlat0.x * (-u_xlat0.x);
    vs_TEXCOORD2 = exp2(u_xlat0.x);
    u_xlat0.x = u_xlat4.y * 0.550000012 + u_xlat1.x;
    u_xlatb0 = 1.01999998<u_xlat0.x;
    u_xlatb9.xy = lessThan(vec4(0.899999976, 0.449999988, 0.0, 0.0), u_xlat1.xxxx).xy;
    u_xlat27 = u_xlat1.x * 0.349999994 + 0.800000012;
    u_xlat18 = u_xlatb9.y ? 3.0 : float(0.0);
    u_xlat9 = (u_xlatb9.x) ? 2.0 : u_xlat18;
    u_xlat0.x = (u_xlatb0) ? 1.0 : u_xlat9;
    u_xlat9 = u_xlat0.x * 0.5;
    u_xlatb0 = u_xlat0.x<1.5;
    u_xlat2.y = u_xlatb0 ? 0.5 : float(0.0);
    u_xlat2.x = fract(u_xlat9);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy * vec2(0.5, 0.5) + u_xlat2.xy;
    u_xlat0.x = dot(u_xlat4.xzw, u_xlat4.xzw);
    u_xlat0.x = inversesqrt(u_xlat0.x);
    u_xlat2.xyz = u_xlat0.xxx * u_xlat4.xzw;
    u_xlat16_7.x = u_xlat2.y * u_xlat2.y;
    u_xlat16_7.x = u_xlat2.x * u_xlat2.x + (-u_xlat16_7.x);
    u_xlat16_3 = u_xlat2.yzzx * u_xlat2.xyzz;
    u_xlat16_8.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_8.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_8.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_7.xyz = unity_SHC.xyz * u_xlat16_7.xxx + u_xlat16_8.xyz;
    u_xlat2.w = 1.0;
    u_xlat16_8.x = dot(unity_SHAr, u_xlat2);
    u_xlat16_8.y = dot(unity_SHAg, u_xlat2);
    u_xlat16_8.z = dot(unity_SHAb, u_xlat2);
    u_xlat0.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat16_7.xyz = u_xlat16_7.xyz + u_xlat16_8.xyz;
    u_xlat9 = dot(u_xlat10.xyz, u_xlat10.xyz);
    u_xlat9 = inversesqrt(u_xlat9);
    u_xlat1.xyz = vec3(u_xlat9) * u_xlat10.xyz;
    u_xlat9 = dot(u_xlat1.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat9 = (-u_xlat9);
    u_xlat9 = clamp(u_xlat9, 0.0, 1.0);
    u_xlat9 = u_xlat9 * in_TEXCOORD0.y;
    u_xlat0.x = u_xlat9 * 0.400000006 + u_xlat0.x;
    u_xlat0.xyz = _LightColor0.xyz * u_xlat0.xxx + u_xlat16_7.xyz;
    u_xlat1.xyz = (-_Color.xyz) + _DryColor.xyz;
    u_xlat1.xyz = u_xlat4.yyy * u_xlat1.xyz + _Color.xyz;
    u_xlat0.xyz = u_xlat0.xyz * u_xlat1.xyz;
    vs_TEXCOORD1.xyz = vec3(u_xlat27) * u_xlat0.xyz;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	mediump vec4 unity_FogColor;
uniform 	float _Cutoff;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in highp  vec2 vs_TEXCOORD0;
in highp  float vs_TEXCOORD2;
in highp  vec3 vs_TEXCOORD1;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
vec4 u_xlat1;
bool u_xlatb1;
mediump float u_xlat16_2;
mediump float u_xlat16_5;
float u_xlat9;
void main()
{
    u_xlat16_0 = texture(_MainTex, vs_TEXCOORD0.xy);
    u_xlat1.x = (-_Cutoff) * 0.5 + u_xlat16_0.w;
    u_xlatb1 = u_xlat1.x<0.0;
    if(u_xlatb1){discard;}
    u_xlat16_2 = dFdx(u_xlat16_0.w);
    u_xlat16_5 = dFdy(u_xlat16_0.w);
    u_xlat16_2 = abs(u_xlat16_5) + abs(u_xlat16_2);
    u_xlat16_2 = max(u_xlat16_2, 9.99999975e-05);
    u_xlat9 = u_xlat16_0.w + (-_Cutoff);
    u_xlat0.xyz = u_xlat16_0.xyz * vs_TEXCOORD1.xyz + (-unity_FogColor.xyz);
    u_xlat9 = u_xlat9 / u_xlat16_2;
    u_xlat1.w = u_xlat9 + 0.5;
    u_xlat1.w = clamp(u_xlat1.w, 0.0, 1.0);
    u_xlat9 = vs_TEXCOORD2;
    u_xlat9 = clamp(u_xlat9, 0.0, 1.0);
    u_xlat1.xyz = vec3(u_xlat9) * u_xlat0.xyz + unity_FogColor.xyz;
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "FOG_EXP2" "STEREO_MULTIVIEW_ON" }
"// 6459 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "FOG_EXP2" "INSTANCING_ON" }
"#ifdef VERTEX
#version 300 es
#ifndef UNITY_RUNTIME_INSTANCING_ARRAY_SIZE
	#define UNITY_RUNTIME_INSTANCING_ARRAY_SIZE 2
#endif

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _Time;
uniform 	vec3 _WorldSpaceCameraPos;
uniform 	vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 unity_FogParams;
uniform 	int unity_BaseInstanceID;
uniform 	mediump vec4 _LightColor0;
uniform 	vec4 _MapArea;
uniform 	mediump vec4 _Color;
uniform 	mediump vec4 _DryColor;
uniform 	float _Reach;
uniform 	float _Sway;
struct unity_Builtins0Array_Type {
	vec4 hlslcc_mtx4x4unity_ObjectToWorldArray[4];
	vec4 hlslcc_mtx4x4unity_WorldToObjectArray[4];
};
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityInstancing_PerDraw0 {
#endif
	UNITY_UNIFORM unity_Builtins0Array_Type                unity_Builtins0Array[UNITY_RUNTIME_INSTANCING_ARRAY_SIZE];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
UNITY_LOCATION(1) uniform mediump sampler2D _MapTex;
UNITY_LOCATION(2) uniform mediump sampler2D _HeightTex;
in highp vec4 in_POSITION0;
in highp vec2 in_TEXCOORD0;
in highp vec4 in_TEXCOORD1;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD2;
out highp vec3 vs_TEXCOORD1;
vec4 u_xlat0;
vec3 u_xlat1;
vec4 u_xlat2;
bvec3 u_xlatb2;
vec4 u_xlat3;
mediump vec4 u_xlat16_3;
vec4 u_xlat4;
vec4 u_xlat5;
vec3 u_xlat6;
vec3 u_xlat7;
mediump vec3 u_xlat16_8;
mediump vec3 u_xlat16_9;
vec3 u_xlat10;
bool u_xlatb10;
float u_xlat11;
vec2 u_xlat20;
float u_xlat22;
float u_xlat30;
int u_xlati30;
float u_xlat31;
void main()
{
    u_xlat0.xy = vec2(1.20000005, 1.20000005) / _MapArea.zw;
    u_xlat0.z = 0.0;
    u_xlati30 = gl_InstanceID + unity_BaseInstanceID;
    u_xlati30 = int(u_xlati30 << (3 & int(0x1F)));
    u_xlat1.xy = in_TEXCOORD1.yy * unity_Builtins0Array[u_xlati30 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[2].xz;
    u_xlat1.xy = unity_Builtins0Array[u_xlati30 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[0].xz * in_TEXCOORD1.xx + u_xlat1.xy;
    u_xlat1.xz = u_xlat1.xy + unity_Builtins0Array[u_xlati30 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[3].xz;
    u_xlat2.xy = u_xlat1.xz + (-_MapArea.xy);
    u_xlat2.xy = u_xlat2.xy / _MapArea.zw;
    u_xlat0 = u_xlat0.xzzy + u_xlat2.xyxy;
    u_xlat0.x = textureLod(_HeightTex, u_xlat0.xy, 0.0).x;
    u_xlat10.x = textureLod(_HeightTex, u_xlat0.zw, 0.0).x;
    u_xlat20.x = textureLod(_HeightTex, u_xlat2.xy, 0.0).x;
    u_xlat2.xyz = textureLod(_MapTex, u_xlat2.xy, 1.0).yzw;
    u_xlat0.x = (-u_xlat20.x) + u_xlat0.x;
    u_xlat3.x = (-u_xlat0.x);
    u_xlat0.x = (-u_xlat20.x) + u_xlat10.x;
    u_xlat1.y = u_xlat20.x + -0.0199999996;
    u_xlat3.z = (-u_xlat0.x);
    u_xlat3.y = 1.20000005;
    u_xlat0.x = dot(u_xlat3.xyz, u_xlat3.xyz);
    u_xlat0.x = inversesqrt(u_xlat0.x);
    u_xlatb10 = 0.666666627<u_xlat0.x;
    u_xlat10.x = u_xlatb10 ? 1.0 : float(0.0);
    u_xlat20.x = dot(u_xlat1.xz, vec2(12.9898005, 78.2330017));
    u_xlat20.x = sin(u_xlat20.x);
    u_xlat20.x = u_xlat20.x * 43758.5469;
    u_xlat20.x = fract(u_xlat20.x);
    u_xlat20.x = u_xlat20.x * 0.649999976 + 0.550000012;
    u_xlat20.x = u_xlat2.y * 0.349999994 + u_xlat20.x;
    u_xlat10.x = u_xlat20.x * u_xlat10.x;
    u_xlat20.xy = u_xlat1.xz + (-_WorldSpaceCameraPos.xz);
    u_xlat20.x = dot(u_xlat20.xy, u_xlat20.xy);
    u_xlat20.x = sqrt(u_xlat20.x);
    u_xlat20.x = (-u_xlat20.x) + _Reach;
    u_xlat20.x = u_xlat20.x * 0.166666672;
    u_xlat20.x = clamp(u_xlat20.x, 0.0, 1.0);
    u_xlat30 = (-u_xlat2.x) * 3.20000005 + 1.25;
    u_xlat30 = (-u_xlat2.z) * 2.5 + u_xlat30;
    u_xlat30 = clamp(u_xlat30, 0.0, 1.0);
    u_xlat20.x = u_xlat20.x * u_xlat30;
    u_xlat10.x = u_xlat10.x * u_xlat20.x;
    u_xlat4.xz = in_TEXCOORD1.xy;
    u_xlat4.y = 0.0;
    u_xlat2.xzw = (-u_xlat4.xyz) + in_POSITION0.xyz;
    u_xlat4.xyz = u_xlat2.xzw * u_xlat10.xxx + u_xlat1.xyz;
    u_xlat5.xyz = u_xlat0.xxx * u_xlat3.xyz;
    u_xlat0.xzw = u_xlat3.xyz * u_xlat0.xxx + vec3(0.0, 0.400000006, 0.0);
    u_xlat11 = dot(u_xlat2.xw, u_xlat5.xz);
    u_xlat31 = max(u_xlat5.y, 0.300000012);
    u_xlat11 = u_xlat11 / u_xlat31;
    u_xlat3.y = (-u_xlat11) * u_xlat10.x + u_xlat4.y;
    u_xlat5 = u_xlat3.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat6.xyz = u_xlat1.xzx * vec3(7.30000019, 7.30000019, 0.349999994);
    u_xlat11 = _Time.y * 1.29999995 + u_xlat6.z;
    u_xlat2.xw = floor(u_xlat6.xy);
    u_xlat31 = dot(u_xlat2.xw, vec2(12.9898005, 78.2330017));
    u_xlat31 = sin(u_xlat31);
    u_xlat31 = u_xlat31 * 43758.5469;
    u_xlat31 = fract(u_xlat31);
    u_xlat11 = u_xlat1.z * 0.200000003 + u_xlat11;
    u_xlat6.x = sin(u_xlat11);
    u_xlat7.xyz = _Time.yyy * vec3(1.10000002, 2.70000005, 3.0999999);
    u_xlat1.xyz = u_xlat1.zzx * vec3(0.400000006, 1.70000005, 1.70000005) + u_xlat7.xyz;
    u_xlat6.z = cos(u_xlat1.x);
    u_xlat1.xy = sin(u_xlat1.yz);
    u_xlat1.xy = u_xlat1.xy * vec2(0.400000006, 0.400000006) + u_xlat6.xz;
    u_xlat1.xy = u_xlat1.xy * vec2(vec2(_Sway, _Sway));
    u_xlat1.xy = u_xlat2.zz * u_xlat1.xy;
    u_xlat3.xz = u_xlat1.xy * u_xlat10.xx + u_xlat4.xz;
    u_xlatb10 = u_xlat10.x<0.0799999982;
    u_xlat4 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat3.xxxx + u_xlat5;
    u_xlat4 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat3.zzzz + u_xlat4;
    u_xlat1.xyz = (-u_xlat3.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat3 = u_xlat4 + hlslcc_mtx4x4unity_MatrixVP[3];
    u_xlat3 = (bool(u_xlatb10)) ? vec4(0.0, 0.0, -10.0, 1.0) : u_xlat3;
    gl_Position = u_xlat3;
    u_xlat10.x = u_xlat3.z * unity_FogParams.x;
    u_xlat10.x = u_xlat10.x * (-u_xlat10.x);
    vs_TEXCOORD2 = exp2(u_xlat10.x);
    u_xlat10.x = u_xlat2.y * 0.550000012 + u_xlat31;
    u_xlatb10 = 1.01999998<u_xlat10.x;
    u_xlatb2.xz = lessThan(vec4(0.899999976, 0.0, 0.449999988, 0.0), vec4(u_xlat31)).xz;
    u_xlat31 = u_xlat31 * 0.349999994 + 0.800000012;
    u_xlat22 = u_xlatb2.z ? 3.0 : float(0.0);
    u_xlat2.x = (u_xlatb2.x) ? 2.0 : u_xlat22;
    u_xlat10.x = (u_xlatb10) ? 1.0 : u_xlat2.x;
    u_xlat2.x = u_xlat10.x * 0.5;
    u_xlatb10 = u_xlat10.x<1.5;
    u_xlat3.y = u_xlatb10 ? 0.5 : float(0.0);
    u_xlat3.x = fract(u_xlat2.x);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy * vec2(0.5, 0.5) + u_xlat3.xy;
    u_xlat10.x = dot(u_xlat0.xzw, u_xlat0.xzw);
    u_xlat10.x = inversesqrt(u_xlat10.x);
    u_xlat0.xyz = u_xlat10.xxx * u_xlat0.xzw;
    u_xlat16_8.x = u_xlat0.y * u_xlat0.y;
    u_xlat16_8.x = u_xlat0.x * u_xlat0.x + (-u_xlat16_8.x);
    u_xlat16_3 = u_xlat0.yzzx * u_xlat0.xyzz;
    u_xlat16_9.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_9.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_9.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_8.xyz = unity_SHC.xyz * u_xlat16_8.xxx + u_xlat16_9.xyz;
    u_xlat0.w = 1.0;
    u_xlat16_9.x = dot(unity_SHAr, u_xlat0);
    u_xlat16_9.y = dot(unity_SHAg, u_xlat0);
    u_xlat16_9.z = dot(unity_SHAb, u_xlat0);
    u_xlat0.x = dot(u_xlat0.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat16_8.xyz = u_xlat16_8.xyz + u_xlat16_9.xyz;
    u_xlat10.x = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat10.x = inversesqrt(u_xlat10.x);
    u_xlat10.xyz = u_xlat10.xxx * u_xlat1.xyz;
    u_xlat10.x = dot(u_xlat10.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat10.x = (-u_xlat10.x);
    u_xlat10.x = clamp(u_xlat10.x, 0.0, 1.0);
    u_xlat10.x = u_xlat10.x * in_TEXCOORD0.y;
    u_xlat0.x = u_xlat10.x * 0.400000006 + u_xlat0.x;
    u_xlat0.xyz = _LightColor0.xyz * u_xlat0.xxx + u_xlat16_8.xyz;
    u_xlat1.xyz = (-_Color.xyz) + _DryColor.xyz;
    u_xlat1.xyz = u_xlat2.yyy * u_xlat1.xyz + _Color.xyz;
    u_xlat0.xyz = u_xlat0.xyz * u_xlat1.xyz;
    vs_TEXCOORD1.xyz = vec3(u_xlat31) * u_xlat0.xyz;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	mediump vec4 unity_FogColor;
uniform 	float _Cutoff;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in highp  vec2 vs_TEXCOORD0;
in highp  float vs_TEXCOORD2;
in highp  vec3 vs_TEXCOORD1;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
vec4 u_xlat1;
bool u_xlatb1;
mediump float u_xlat16_2;
mediump float u_xlat16_5;
float u_xlat9;
void main()
{
    u_xlat16_0 = texture(_MainTex, vs_TEXCOORD0.xy);
    u_xlat1.x = (-_Cutoff) * 0.5 + u_xlat16_0.w;
    u_xlatb1 = u_xlat1.x<0.0;
    if(u_xlatb1){discard;}
    u_xlat16_2 = dFdx(u_xlat16_0.w);
    u_xlat16_5 = dFdy(u_xlat16_0.w);
    u_xlat16_2 = abs(u_xlat16_5) + abs(u_xlat16_2);
    u_xlat16_2 = max(u_xlat16_2, 9.99999975e-05);
    u_xlat9 = u_xlat16_0.w + (-_Cutoff);
    u_xlat0.xyz = u_xlat16_0.xyz * vs_TEXCOORD1.xyz + (-unity_FogColor.xyz);
    u_xlat9 = u_xlat9 / u_xlat16_2;
    u_xlat1.w = u_xlat9 + 0.5;
    u_xlat1.w = clamp(u_xlat1.w, 0.0, 1.0);
    u_xlat9 = vs_TEXCOORD2;
    u_xlat9 = clamp(u_xlat9, 0.0, 1.0);
    u_xlat1.xyz = vec3(u_xlat9) * u_xlat0.xyz + unity_FogColor.xyz;
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "FOG_EXP2" "INSTANCING_ON" }
"// 6711 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "FOG_EXP2" "INSTANCING_ON" "STEREO_MULTIVIEW_ON" }
"#ifdef VERTEX
#version 300 es
#extension GL_OVR_multiview2 : require
#ifndef UNITY_RUNTIME_INSTANCING_ARRAY_SIZE
	#define UNITY_RUNTIME_INSTANCING_ARRAY_SIZE 2
#endif

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _Time;
uniform 	vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 unity_FogParams;
uniform 	int unity_BaseInstanceID;
uniform 	mediump vec4 _LightColor0;
uniform 	vec4 _MapArea;
uniform 	mediump vec4 _Color;
uniform 	mediump vec4 _DryColor;
uniform 	float _Reach;
uniform 	float _Sway;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixInvV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixVP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraInvProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoWorldToCamera[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraToWorld[8];
	UNITY_UNIFORM vec3                unity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
struct unity_Builtins0Array_Type {
	vec4 hlslcc_mtx4x4unity_ObjectToWorldArray[4];
	vec4 hlslcc_mtx4x4unity_WorldToObjectArray[4];
};
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(1) uniform UnityInstancing_PerDraw0 {
#endif
	UNITY_UNIFORM unity_Builtins0Array_Type                unity_Builtins0Array[UNITY_RUNTIME_INSTANCING_ARRAY_SIZE];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
UNITY_LOCATION(1) uniform mediump sampler2D _MapTex;
UNITY_LOCATION(2) uniform mediump sampler2D _HeightTex;
in highp vec4 in_POSITION0;
in highp vec2 in_TEXCOORD0;
in highp vec4 in_TEXCOORD1;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD2;
out highp vec3 vs_TEXCOORD1;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
int u_xlati0;
bool u_xlatb0;
vec3 u_xlat1;
vec4 u_xlat2;
vec2 u_xlat3;
mediump vec4 u_xlat16_3;
vec4 u_xlat4;
vec4 u_xlat5;
vec3 u_xlat6;
mediump vec3 u_xlat16_7;
mediump vec3 u_xlat16_8;
vec2 u_xlat9;
int u_xlati9;
bvec2 u_xlatb9;
vec3 u_xlat10;
vec3 u_xlat12;
bool u_xlatb12;
float u_xlat18;
float u_xlat27;
uint u_xlatu27;
float u_xlat28;
float u_xlat29;
void main()
{
    u_xlati0 = gl_InstanceID + unity_BaseInstanceID;
    u_xlati0 = int(u_xlati0 << (3 & int(0x1F)));
    u_xlat9.xy = in_TEXCOORD1.yy * unity_Builtins0Array[u_xlati0 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[2].xz;
    u_xlat9.xy = unity_Builtins0Array[u_xlati0 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[0].xz * in_TEXCOORD1.xx + u_xlat9.xy;
    u_xlat0.xz = u_xlat9.xy + unity_Builtins0Array[u_xlati0 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[3].xz;
    u_xlat1.xyz = u_xlat0.xzx * vec3(7.30000019, 7.30000019, 0.349999994);
    u_xlat27 = _Time.y * 1.29999995 + u_xlat1.z;
    u_xlat1.xy = floor(u_xlat1.xy);
    u_xlat1.x = dot(u_xlat1.xy, vec2(12.9898005, 78.2330017));
    u_xlat1.x = sin(u_xlat1.x);
    u_xlat1.x = u_xlat1.x * 43758.5469;
    u_xlat1.x = fract(u_xlat1.x);
    u_xlat27 = u_xlat0.z * 0.200000003 + u_xlat27;
    u_xlat2.x = sin(u_xlat27);
    u_xlat10.xyz = _Time.yyy * vec3(1.10000002, 2.70000005, 3.0999999);
    u_xlat10.xyz = u_xlat0.zzx * vec3(0.400000006, 1.70000005, 1.70000005) + u_xlat10.xyz;
    u_xlat2.z = cos(u_xlat10.x);
    u_xlat10.xy = sin(u_xlat10.yz);
    u_xlat10.xy = u_xlat10.xy * vec2(0.400000006, 0.400000006) + u_xlat2.xz;
    u_xlat10.xy = u_xlat10.xy * vec2(vec2(_Sway, _Sway));
    u_xlat2.xz = in_TEXCOORD1.xy;
    u_xlat2.y = 0.0;
    u_xlat2.xyz = (-u_xlat2.xyz) + in_POSITION0.xyz;
    u_xlatu27 = gl_ViewID_OVR;
    u_xlat3.xy = u_xlat0.xz + (-unity_StereoWorldSpaceCameraPos[int(u_xlatu27)].xz);
    u_xlat28 = dot(u_xlat3.xy, u_xlat3.xy);
    u_xlat28 = sqrt(u_xlat28);
    u_xlat28 = (-u_xlat28) + _Reach;
    u_xlat28 = u_xlat28 * 0.166666672;
    u_xlat28 = clamp(u_xlat28, 0.0, 1.0);
    u_xlat3.xy = u_xlat0.xz + (-_MapArea.xy);
    u_xlat3.xy = u_xlat3.xy / _MapArea.zw;
    u_xlat4.xyz = textureLod(_MapTex, u_xlat3.xy, 1.0).yzw;
    u_xlat29 = (-u_xlat4.x) * 3.20000005 + 1.25;
    u_xlat29 = (-u_xlat4.z) * 2.5 + u_xlat29;
    u_xlat29 = clamp(u_xlat29, 0.0, 1.0);
    u_xlat10.z = u_xlat28 * u_xlat29;
    u_xlat29 = dot(u_xlat0.xz, vec2(12.9898005, 78.2330017));
    u_xlat29 = sin(u_xlat29);
    u_xlat29 = u_xlat29 * 43758.5469;
    u_xlat29 = fract(u_xlat29);
    u_xlat29 = u_xlat29 * 0.649999976 + 0.550000012;
    u_xlat29 = u_xlat4.y * 0.349999994 + u_xlat29;
    u_xlat5.xy = vec2(1.20000005, 1.20000005) / _MapArea.zw;
    u_xlat5.z = 0.0;
    u_xlat5 = u_xlat3.xyxy + u_xlat5.xzzy;
    u_xlat3.x = textureLod(_HeightTex, u_xlat3.xy, 0.0).x;
    u_xlat12.x = textureLod(_HeightTex, u_xlat5.xy, 0.0).x;
    u_xlat12.y = textureLod(_HeightTex, u_xlat5.zw, 0.0).x;
    u_xlat12.xy = (-u_xlat3.xx) + u_xlat12.xy;
    u_xlat0.y = u_xlat3.x + -0.0199999996;
    u_xlat5.xz = (-u_xlat12.xy);
    u_xlat5.y = 1.20000005;
    u_xlat3.x = dot(u_xlat5.xyz, u_xlat5.xyz);
    u_xlat3.x = inversesqrt(u_xlat3.x);
    u_xlatb12 = 0.666666627<u_xlat3.x;
    u_xlat12.x = u_xlatb12 ? 1.0 : float(0.0);
    u_xlat2.w = u_xlat29 * u_xlat12.x;
    u_xlat10.xyz = u_xlat10.xyz * u_xlat2.yyw;
    u_xlat0.xyz = u_xlat2.xyz * u_xlat10.zzz + u_xlat0.xyz;
    u_xlat6.xz = u_xlat10.xy * u_xlat10.zz + u_xlat0.xz;
    u_xlat12.xyz = u_xlat3.xxx * u_xlat5.xyz;
    u_xlat4.xzw = u_xlat5.xyz * u_xlat3.xxx + vec3(0.0, 0.400000006, 0.0);
    u_xlat0.x = dot(u_xlat2.xz, u_xlat12.xz);
    u_xlat18 = max(u_xlat12.y, 0.300000012);
    u_xlat0.x = u_xlat0.x / u_xlat18;
    u_xlat6.y = (-u_xlat0.x) * u_xlat10.z + u_xlat0.y;
    u_xlatb0 = u_xlat10.z<0.0799999982;
    u_xlati9 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat2 = u_xlat6.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati9 + 1)];
    u_xlat10.xyz = (-u_xlat6.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu27)].xyz;
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati9] * u_xlat6.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati9 + 2)] * u_xlat6.zzzz + u_xlat2;
    u_xlat2 = u_xlat2 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati9 + 3)];
    u_xlat0 = (bool(u_xlatb0)) ? vec4(0.0, 0.0, -10.0, 1.0) : u_xlat2;
    gl_Position = u_xlat0;
    u_xlat0.x = u_xlat0.z * unity_FogParams.x;
    u_xlat0.x = u_xlat0.x * (-u_xlat0.x);
    vs_TEXCOORD2 = exp2(u_xlat0.x);
    u_xlat0.x = u_xlat4.y * 0.550000012 + u_xlat1.x;
    u_xlatb0 = 1.01999998<u_xlat0.x;
    u_xlatb9.xy = lessThan(vec4(0.899999976, 0.449999988, 0.0, 0.0), u_xlat1.xxxx).xy;
    u_xlat27 = u_xlat1.x * 0.349999994 + 0.800000012;
    u_xlat18 = u_xlatb9.y ? 3.0 : float(0.0);
    u_xlat9.x = (u_xlatb9.x) ? 2.0 : u_xlat18;
    u_xlat0.x = (u_xlatb0) ? 1.0 : u_xlat9.x;
    u_xlat9.x = u_xlat0.x * 0.5;
    u_xlatb0 = u_xlat0.x<1.5;
    u_xlat2.y = u_xlatb0 ? 0.5 : float(0.0);
    u_xlat2.x = fract(u_xlat9.x);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy * vec2(0.5, 0.5) + u_xlat2.xy;
    u_xlat0.x = dot(u_xlat4.xzw, u_xlat4.xzw);
    u_xlat0.x = inversesqrt(u_xlat0.x);
    u_xlat2.xyz = u_xlat0.xxx * u_xlat4.xzw;
    u_xlat16_7.x = u_xlat2.y * u_xlat2.y;
    u_xlat16_7.x = u_xlat2.x * u_xlat2.x + (-u_xlat16_7.x);
    u_xlat16_3 = u_xlat2.yzzx * u_xlat2.xyzz;
    u_xlat16_8.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_8.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_8.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_7.xyz = unity_SHC.xyz * u_xlat16_7.xxx + u_xlat16_8.xyz;
    u_xlat2.w = 1.0;
    u_xlat16_8.x = dot(unity_SHAr, u_xlat2);
    u_xlat16_8.y = dot(unity_SHAg, u_xlat2);
    u_xlat16_8.z = dot(unity_SHAb, u_xlat2);
    u_xlat0.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat16_7.xyz = u_xlat16_7.xyz + u_xlat16_8.xyz;
    u_xlat9.x = dot(u_xlat10.xyz, u_xlat10.xyz);
    u_xlat9.x = inversesqrt(u_xlat9.x);
    u_xlat1.xyz = u_xlat9.xxx * u_xlat10.xyz;
    u_xlat9.x = dot(u_xlat1.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat9.x = (-u_xlat9.x);
    u_xlat9.x = clamp(u_xlat9.x, 0.0, 1.0);
    u_xlat9.x = u_xlat9.x * in_TEXCOORD0.y;
    u_xlat0.x = u_xlat9.x * 0.400000006 + u_xlat0.x;
    u_xlat0.xyz = _LightColor0.xyz * u_xlat0.xxx + u_xlat16_7.xyz;
    u_xlat1.xyz = (-_Color.xyz) + _DryColor.xyz;
    u_xlat1.xyz = u_xlat4.yyy * u_xlat1.xyz + _Color.xyz;
    u_xlat0.xyz = u_xlat0.xyz * u_xlat1.xyz;
    vs_TEXCOORD1.xyz = vec3(u_xlat27) * u_xlat0.xyz;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	mediump vec4 unity_FogColor;
uniform 	float _Cutoff;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in highp  vec2 vs_TEXCOORD0;
in highp  float vs_TEXCOORD2;
in highp  vec3 vs_TEXCOORD1;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
vec4 u_xlat1;
bool u_xlatb1;
mediump float u_xlat16_2;
mediump float u_xlat16_5;
float u_xlat9;
void main()
{
    u_xlat16_0 = texture(_MainTex, vs_TEXCOORD0.xy);
    u_xlat1.x = (-_Cutoff) * 0.5 + u_xlat16_0.w;
    u_xlatb1 = u_xlat1.x<0.0;
    if(u_xlatb1){discard;}
    u_xlat16_2 = dFdx(u_xlat16_0.w);
    u_xlat16_5 = dFdy(u_xlat16_0.w);
    u_xlat16_2 = abs(u_xlat16_5) + abs(u_xlat16_2);
    u_xlat16_2 = max(u_xlat16_2, 9.99999975e-05);
    u_xlat9 = u_xlat16_0.w + (-_Cutoff);
    u_xlat0.xyz = u_xlat16_0.xyz * vs_TEXCOORD1.xyz + (-unity_FogColor.xyz);
    u_xlat9 = u_xlat9 / u_xlat16_2;
    u_xlat1.w = u_xlat9 + 0.5;
    u_xlat1.w = clamp(u_xlat1.w, 0.0, 1.0);
    u_xlat9 = vs_TEXCOORD2;
    u_xlat9 = clamp(u_xlat9, 0.0, 1.0);
    u_xlat1.xyz = vec3(u_xlat9) * u_xlat0.xyz + unity_FogColor.xyz;
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "FOG_EXP2" "INSTANCING_ON" "STEREO_MULTIVIEW_ON" }
"// 6718 bytes of SPIR-V for Vulkan, which is not text"
}
}
}
}
}