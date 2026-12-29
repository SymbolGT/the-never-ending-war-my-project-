//////////////////////////////////////////
//
// NOTE: This is *not* a valid shader file
//
///////////////////////////////////////////
Shader "Retro/PS1 Cutout" {
Properties {

_MainTex ("Texture", 2D) = "white" { }

_Color ("Color", Color) = (1,1,1,1)

_Cutoff ("Cutoff", Range(0, 1)) = 0.4000000059604645

}
SubShader {
 Tags { "QUEUE" = "AlphaTest" "RenderType" = "TransparentCutout" }
 Pass {
  Tags { "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "AlphaTest" "RenderType" = "TransparentCutout" }
 AlphaToMask On
 Cull Off
  GpuProgramID 21051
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
uniform 	vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixInvV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	vec4 _MainTex_ST;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out mediump vec3 vs_TEXCOORD1;
vec4 u_xlat0;
vec4 u_xlat1;
mediump vec4 u_xlat16_1;
vec3 u_xlat2;
mediump vec3 u_xlat16_3;
mediump vec3 u_xlat16_4;
float u_xlat15;
bool u_xlatb15;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixV[3].xyz;
    u_xlat15 = max(abs(u_xlat1.z), 0.25);
    u_xlat15 = u_xlat15 * _RetroSnap;
    u_xlat1.xy = u_xlat1.xy / vec2(u_xlat15);
    u_xlat1.xy = roundEven(u_xlat1.xy);
    u_xlat1.xy = vec2(u_xlat15) * u_xlat1.xy;
    u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_MatrixInvV[1].xyz;
    u_xlat1.xyw = hlslcc_mtx4x4unity_MatrixInvV[0].xyz * u_xlat1.xxx + u_xlat2.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixInvV[2].xyz * u_xlat1.zzz + u_xlat1.xyw;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixInvV[3].xyz;
    u_xlatb15 = 0.0<_RetroSnap;
    u_xlat0.xyz = (bool(u_xlatb15)) ? u_xlat1.xyz : u_xlat0.xyz;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat0 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    gl_Position = u_xlat0 + hlslcc_mtx4x4unity_MatrixVP[3];
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    u_xlat0.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat0.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat0.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat15 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat15 = inversesqrt(u_xlat15);
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz;
    u_xlat16_3.x = u_xlat0.y * u_xlat0.y;
    u_xlat16_3.x = u_xlat0.x * u_xlat0.x + (-u_xlat16_3.x);
    u_xlat16_1 = u_xlat0.yzzx * u_xlat0.xyzz;
    u_xlat16_4.x = dot(unity_SHBr, u_xlat16_1);
    u_xlat16_4.y = dot(unity_SHBg, u_xlat16_1);
    u_xlat16_4.z = dot(unity_SHBb, u_xlat16_1);
    u_xlat16_3.xyz = unity_SHC.xyz * u_xlat16_3.xxx + u_xlat16_4.xyz;
    u_xlat0.w = 1.0;
    u_xlat16_4.x = dot(unity_SHAr, u_xlat0);
    u_xlat16_4.y = dot(unity_SHAg, u_xlat0);
    u_xlat16_4.z = dot(unity_SHAb, u_xlat0);
    u_xlat0.x = dot(u_xlat0.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.x = u_xlat0.x * 0.649999976 + 0.349999994;
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_4.xyz;
    u_xlat0.xyz = _LightColor0.xyz * u_xlat0.xxx + u_xlat16_3.xyz;
    u_xlat0.xyz = u_xlat0.xyz * in_COLOR0.xyz;
    vs_TEXCOORD1.xyz = u_xlat0.xyz;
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
uniform 	mediump vec4 _Color;
uniform 	float _Cutoff;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in highp  vec2 vs_TEXCOORD0;
in mediump  vec3 vs_TEXCOORD1;
layout(location = 0) out mediump vec4 SV_Target0;
float u_xlat0;
mediump vec4 u_xlat16_0;
vec4 u_xlat1;
mediump float u_xlat16_2;
float u_xlat3;
bool u_xlatb3;
mediump float u_xlat16_5;
void main()
{
    u_xlat16_0 = texture(_MainTex, vs_TEXCOORD0.xy);
    u_xlat1 = u_xlat16_0 * _Color;
    u_xlat0 = u_xlat16_0.w * _Color.w + (-_Cutoff);
    u_xlat3 = (-_Cutoff) * 0.5 + u_xlat1.w;
    u_xlatb3 = u_xlat3<0.0;
    if(u_xlatb3){discard;}
    u_xlat16_2 = dFdx(u_xlat1.w);
    u_xlat16_5 = dFdy(u_xlat1.w);
    SV_Target0.xyz = u_xlat1.xyz * vs_TEXCOORD1.xyz;
    u_xlat16_2 = abs(u_xlat16_5) + abs(u_xlat16_2);
    u_xlat16_2 = max(u_xlat16_2, 9.99999975e-05);
    u_xlat0 = u_xlat0 / u_xlat16_2;
    u_xlat0 = u_xlat0 + 0.5;
    u_xlat0 = clamp(u_xlat0, 0.0, 1.0);
    SV_Target0.w = u_xlat0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
"// 3841 bytes of SPIR-V for Vulkan, which is not text"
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
uniform 	vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	vec4 _MainTex_ST;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixInvV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixVP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraInvProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoWorldToCamera[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraToWorld[8];
	UNITY_UNIFORM vec3 Xhlslcc_UnusedXunity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out mediump vec3 vs_TEXCOORD1;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec4 u_xlat1;
vec3 u_xlat2;
mediump vec4 u_xlat16_2;
mediump vec3 u_xlat16_3;
mediump vec3 u_xlat16_4;
float u_xlat15;
int u_xlati15;
bool u_xlatb15;
float u_xlat16;
mediump float u_xlat16_18;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlatb15 = 0.0<_RetroSnap;
    if(u_xlatb15){
        u_xlati15 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
        u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati15 + 1)].xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati15].xyz * u_xlat0.xxx + u_xlat1.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati15 + 2)].xyz * u_xlat0.zzz + u_xlat1.xyz;
        u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati15 + 3)].xyz;
        u_xlat16 = max(abs(u_xlat1.z), 0.25);
        u_xlat16 = u_xlat16 * _RetroSnap;
        u_xlat1.xy = u_xlat1.xy / vec2(u_xlat16);
        u_xlat1.xy = roundEven(u_xlat1.xy);
        u_xlat1.xy = vec2(u_xlat16) * u_xlat1.xy;
        u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati15 + 1)].xyz;
        u_xlat1.xyw = hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati15].xyz * u_xlat1.xxx + u_xlat2.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati15 + 2)].xyz * u_xlat1.zzz + u_xlat1.xyw;
        u_xlat0.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati15 + 3)].xyz;
    }
    u_xlati15 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati15 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati15] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati15 + 2)] * u_xlat0.zzzz + u_xlat1;
    gl_Position = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati15 + 3)];
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    u_xlat0.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat0.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat0.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat15 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat15 = inversesqrt(u_xlat15);
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz;
    u_xlat1.x = dot(u_xlat0.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat1.x = u_xlat1.x * 0.649999976 + 0.349999994;
    u_xlat0.w = 1.0;
    u_xlat16_3.x = dot(unity_SHAr, u_xlat0);
    u_xlat16_3.y = dot(unity_SHAg, u_xlat0);
    u_xlat16_3.z = dot(unity_SHAb, u_xlat0);
    u_xlat16_2 = u_xlat0.yzzx * u_xlat0.xyzz;
    u_xlat16_4.x = dot(unity_SHBr, u_xlat16_2);
    u_xlat16_4.y = dot(unity_SHBg, u_xlat16_2);
    u_xlat16_4.z = dot(unity_SHBb, u_xlat16_2);
    u_xlat16_18 = u_xlat0.y * u_xlat0.y;
    u_xlat16_18 = u_xlat0.x * u_xlat0.x + (-u_xlat16_18);
    u_xlat16_4.xyz = unity_SHC.xyz * vec3(u_xlat16_18) + u_xlat16_4.xyz;
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_4.xyz;
    u_xlat0.xyz = _LightColor0.xyz * u_xlat1.xxx + u_xlat16_3.xyz;
    u_xlat0.xyz = u_xlat0.xyz * in_COLOR0.xyz;
    vs_TEXCOORD1.xyz = u_xlat0.xyz;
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
uniform 	mediump vec4 _Color;
uniform 	float _Cutoff;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in highp  vec2 vs_TEXCOORD0;
in mediump  vec3 vs_TEXCOORD1;
layout(location = 0) out mediump vec4 SV_Target0;
float u_xlat0;
mediump vec4 u_xlat16_0;
vec4 u_xlat1;
mediump float u_xlat16_2;
float u_xlat3;
bool u_xlatb3;
mediump float u_xlat16_5;
void main()
{
    u_xlat16_0 = texture(_MainTex, vs_TEXCOORD0.xy);
    u_xlat1 = u_xlat16_0 * _Color;
    u_xlat0 = u_xlat16_0.w * _Color.w + (-_Cutoff);
    u_xlat3 = (-_Cutoff) * 0.5 + u_xlat1.w;
    u_xlatb3 = u_xlat3<0.0;
    if(u_xlatb3){discard;}
    u_xlat16_2 = dFdx(u_xlat1.w);
    u_xlat16_5 = dFdy(u_xlat1.w);
    SV_Target0.xyz = u_xlat1.xyz * vs_TEXCOORD1.xyz;
    u_xlat16_2 = abs(u_xlat16_5) + abs(u_xlat16_2);
    u_xlat16_2 = max(u_xlat16_2, 9.99999975e-05);
    u_xlat0 = u_xlat0 / u_xlat16_2;
    u_xlat0 = u_xlat0 + 0.5;
    u_xlat0 = clamp(u_xlat0, 0.0, 1.0);
    SV_Target0.w = u_xlat0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "STEREO_MULTIVIEW_ON" }
"// 4146 bytes of SPIR-V for Vulkan, which is not text"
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
uniform 	vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixInvV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 unity_FogParams;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	vec4 _MainTex_ST;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD2;
out mediump vec3 vs_TEXCOORD1;
vec4 u_xlat0;
vec4 u_xlat1;
mediump vec4 u_xlat16_1;
vec3 u_xlat2;
mediump vec3 u_xlat16_3;
mediump vec3 u_xlat16_4;
float u_xlat15;
bool u_xlatb15;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixV[3].xyz;
    u_xlat15 = max(abs(u_xlat1.z), 0.25);
    u_xlat15 = u_xlat15 * _RetroSnap;
    u_xlat1.xy = u_xlat1.xy / vec2(u_xlat15);
    u_xlat1.xy = roundEven(u_xlat1.xy);
    u_xlat1.xy = vec2(u_xlat15) * u_xlat1.xy;
    u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_MatrixInvV[1].xyz;
    u_xlat1.xyw = hlslcc_mtx4x4unity_MatrixInvV[0].xyz * u_xlat1.xxx + u_xlat2.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixInvV[2].xyz * u_xlat1.zzz + u_xlat1.xyw;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixInvV[3].xyz;
    u_xlatb15 = 0.0<_RetroSnap;
    u_xlat0.xyz = (bool(u_xlatb15)) ? u_xlat1.xyz : u_xlat0.xyz;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat0 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    u_xlat0 = u_xlat0 + hlslcc_mtx4x4unity_MatrixVP[3];
    gl_Position = u_xlat0;
    u_xlat0.x = u_xlat0.z * unity_FogParams.x;
    u_xlat0.x = u_xlat0.x * (-u_xlat0.x);
    vs_TEXCOORD2 = exp2(u_xlat0.x);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    u_xlat0.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat0.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat0.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat15 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat15 = inversesqrt(u_xlat15);
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz;
    u_xlat16_3.x = u_xlat0.y * u_xlat0.y;
    u_xlat16_3.x = u_xlat0.x * u_xlat0.x + (-u_xlat16_3.x);
    u_xlat16_1 = u_xlat0.yzzx * u_xlat0.xyzz;
    u_xlat16_4.x = dot(unity_SHBr, u_xlat16_1);
    u_xlat16_4.y = dot(unity_SHBg, u_xlat16_1);
    u_xlat16_4.z = dot(unity_SHBb, u_xlat16_1);
    u_xlat16_3.xyz = unity_SHC.xyz * u_xlat16_3.xxx + u_xlat16_4.xyz;
    u_xlat0.w = 1.0;
    u_xlat16_4.x = dot(unity_SHAr, u_xlat0);
    u_xlat16_4.y = dot(unity_SHAg, u_xlat0);
    u_xlat16_4.z = dot(unity_SHAb, u_xlat0);
    u_xlat0.x = dot(u_xlat0.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.x = u_xlat0.x * 0.649999976 + 0.349999994;
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_4.xyz;
    u_xlat0.xyz = _LightColor0.xyz * u_xlat0.xxx + u_xlat16_3.xyz;
    u_xlat0.xyz = u_xlat0.xyz * in_COLOR0.xyz;
    vs_TEXCOORD1.xyz = u_xlat0.xyz;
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
uniform 	mediump vec4 _Color;
uniform 	float _Cutoff;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in highp  vec2 vs_TEXCOORD0;
in highp  float vs_TEXCOORD2;
in mediump  vec3 vs_TEXCOORD1;
layout(location = 0) out mediump vec4 SV_Target0;
float u_xlat0;
mediump vec4 u_xlat16_0;
vec4 u_xlat1;
mediump float u_xlat16_2;
vec3 u_xlat3;
bool u_xlatb3;
mediump float u_xlat16_5;
void main()
{
    u_xlat16_0 = texture(_MainTex, vs_TEXCOORD0.xy);
    u_xlat1 = u_xlat16_0 * _Color;
    u_xlat0 = u_xlat16_0.w * _Color.w + (-_Cutoff);
    u_xlat3.x = (-_Cutoff) * 0.5 + u_xlat1.w;
    u_xlatb3 = u_xlat3.x<0.0;
    if(u_xlatb3){discard;}
    u_xlat16_2 = dFdx(u_xlat1.w);
    u_xlat16_5 = dFdy(u_xlat1.w);
    u_xlat3.xyz = u_xlat1.xyz * vs_TEXCOORD1.xyz + (-unity_FogColor.xyz);
    u_xlat16_2 = abs(u_xlat16_5) + abs(u_xlat16_2);
    u_xlat16_2 = max(u_xlat16_2, 9.99999975e-05);
    u_xlat0 = u_xlat0 / u_xlat16_2;
    u_xlat1.w = u_xlat0 + 0.5;
    u_xlat1.w = clamp(u_xlat1.w, 0.0, 1.0);
    u_xlat0 = vs_TEXCOORD2;
    u_xlat0 = clamp(u_xlat0, 0.0, 1.0);
    u_xlat1.xyz = vec3(u_xlat0) * u_xlat3.xyz + unity_FogColor.xyz;
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "FOG_EXP2" }
"// 4320 bytes of SPIR-V for Vulkan, which is not text"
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
uniform 	vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 unity_FogParams;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	vec4 _MainTex_ST;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixInvV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixVP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraInvProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoWorldToCamera[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraToWorld[8];
	UNITY_UNIFORM vec3 Xhlslcc_UnusedXunity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD2;
out mediump vec3 vs_TEXCOORD1;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec4 u_xlat1;
vec3 u_xlat2;
mediump vec3 u_xlat16_3;
mediump vec4 u_xlat16_4;
mediump vec3 u_xlat16_5;
int u_xlati18;
bool u_xlatb18;
float u_xlat19;
mediump float u_xlat16_21;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlatb18 = 0.0<_RetroSnap;
    if(u_xlatb18){
        u_xlati18 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
        u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati18 + 1)].xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati18].xyz * u_xlat0.xxx + u_xlat1.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati18 + 2)].xyz * u_xlat0.zzz + u_xlat1.xyz;
        u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati18 + 3)].xyz;
        u_xlat19 = max(abs(u_xlat1.z), 0.25);
        u_xlat19 = u_xlat19 * _RetroSnap;
        u_xlat1.xy = u_xlat1.xy / vec2(u_xlat19);
        u_xlat1.xy = roundEven(u_xlat1.xy);
        u_xlat1.xy = vec2(u_xlat19) * u_xlat1.xy;
        u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati18 + 1)].xyz;
        u_xlat1.xyw = hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati18].xyz * u_xlat1.xxx + u_xlat2.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati18 + 2)].xyz * u_xlat1.zzz + u_xlat1.xyw;
        u_xlat0.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati18 + 3)].xyz;
    }
    u_xlati18 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati18 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati18] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati18 + 2)] * u_xlat0.zzzz + u_xlat1;
    u_xlat0 = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati18 + 3)];
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    u_xlat1.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat1.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat1.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat19 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat19 = inversesqrt(u_xlat19);
    u_xlat1.xyz = vec3(u_xlat19) * u_xlat1.xyz;
    u_xlat2.x = dot(u_xlat1.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat2.x = clamp(u_xlat2.x, 0.0, 1.0);
    u_xlat2.x = u_xlat2.x * 0.649999976 + 0.349999994;
    u_xlat1.w = 1.0;
    u_xlat16_3.x = dot(unity_SHAr, u_xlat1);
    u_xlat16_3.y = dot(unity_SHAg, u_xlat1);
    u_xlat16_3.z = dot(unity_SHAb, u_xlat1);
    u_xlat16_4 = u_xlat1.yzzx * u_xlat1.xyzz;
    u_xlat16_5.x = dot(unity_SHBr, u_xlat16_4);
    u_xlat16_5.y = dot(unity_SHBg, u_xlat16_4);
    u_xlat16_5.z = dot(unity_SHBb, u_xlat16_4);
    u_xlat16_21 = u_xlat1.y * u_xlat1.y;
    u_xlat16_21 = u_xlat1.x * u_xlat1.x + (-u_xlat16_21);
    u_xlat16_4.xyz = unity_SHC.xyz * vec3(u_xlat16_21) + u_xlat16_5.xyz;
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_4.xyz;
    u_xlat1.xyz = _LightColor0.xyz * u_xlat2.xxx + u_xlat16_3.xyz;
    u_xlat1.xyz = u_xlat1.xyz * in_COLOR0.xyz;
    u_xlat19 = u_xlat0.z * unity_FogParams.x;
    u_xlat19 = u_xlat19 * (-u_xlat19);
    vs_TEXCOORD2 = exp2(u_xlat19);
    gl_Position = u_xlat0;
    vs_TEXCOORD1.xyz = u_xlat1.xyz;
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
uniform 	mediump vec4 _Color;
uniform 	float _Cutoff;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in highp  vec2 vs_TEXCOORD0;
in highp  float vs_TEXCOORD2;
in mediump  vec3 vs_TEXCOORD1;
layout(location = 0) out mediump vec4 SV_Target0;
float u_xlat0;
mediump vec4 u_xlat16_0;
vec4 u_xlat1;
mediump float u_xlat16_2;
vec3 u_xlat3;
bool u_xlatb3;
mediump float u_xlat16_5;
void main()
{
    u_xlat16_0 = texture(_MainTex, vs_TEXCOORD0.xy);
    u_xlat1 = u_xlat16_0 * _Color;
    u_xlat0 = u_xlat16_0.w * _Color.w + (-_Cutoff);
    u_xlat3.x = (-_Cutoff) * 0.5 + u_xlat1.w;
    u_xlatb3 = u_xlat3.x<0.0;
    if(u_xlatb3){discard;}
    u_xlat16_2 = dFdx(u_xlat1.w);
    u_xlat16_5 = dFdy(u_xlat1.w);
    u_xlat3.xyz = u_xlat1.xyz * vs_TEXCOORD1.xyz + (-unity_FogColor.xyz);
    u_xlat16_2 = abs(u_xlat16_5) + abs(u_xlat16_2);
    u_xlat16_2 = max(u_xlat16_2, 9.99999975e-05);
    u_xlat0 = u_xlat0 / u_xlat16_2;
    u_xlat1.w = u_xlat0 + 0.5;
    u_xlat1.w = clamp(u_xlat1.w, 0.0, 1.0);
    u_xlat0 = vs_TEXCOORD2;
    u_xlat0 = clamp(u_xlat0, 0.0, 1.0);
    u_xlat1.xyz = vec3(u_xlat0) * u_xlat3.xyz + unity_FogColor.xyz;
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "FOG_EXP2" "STEREO_MULTIVIEW_ON" }
"// 4587 bytes of SPIR-V for Vulkan, which is not text"
}
}
}
}
}