//////////////////////////////////////////
//
// NOTE: This is *not* a valid shader file
//
///////////////////////////////////////////
Shader "Retro/Dither Unlit" {
Properties {

_Color ("Color", Color) = (1,1,1,1)

_Alpha ("Alpha", Range(0, 1)) = 1.0

}
SubShader {
 Tags { "QUEUE" = "Geometry+10" "RenderType" = "Opaque" }
 Pass {
  Tags { "QUEUE" = "Geometry+10" "RenderType" = "Opaque" }
 Cull Off
  GpuProgramID 36340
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
uniform 	vec4 _ProjectionParams;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixInvV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	float _RetroSnap;
in highp vec4 in_POSITION0;
out highp vec4 vs_TEXCOORD0;
vec4 u_xlat0;
vec4 u_xlat1;
vec3 u_xlat2;
float u_xlat9;
bool u_xlatb9;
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
    u_xlat9 = max(abs(u_xlat1.z), 0.25);
    u_xlat9 = u_xlat9 * _RetroSnap;
    u_xlat1.xy = u_xlat1.xy / vec2(u_xlat9);
    u_xlat1.xy = roundEven(u_xlat1.xy);
    u_xlat1.xy = vec2(u_xlat9) * u_xlat1.xy;
    u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_MatrixInvV[1].xyz;
    u_xlat1.xyw = hlslcc_mtx4x4unity_MatrixInvV[0].xyz * u_xlat1.xxx + u_xlat2.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixInvV[2].xyz * u_xlat1.zzz + u_xlat1.xyw;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixInvV[3].xyz;
    u_xlatb9 = 0.0<_RetroSnap;
    u_xlat0.xyz = (bool(u_xlatb9)) ? u_xlat1.xyz : u_xlat0.xyz;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat0 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    u_xlat0 = u_xlat0 + hlslcc_mtx4x4unity_MatrixVP[3];
    gl_Position = u_xlat0;
    u_xlat0.y = u_xlat0.y * _ProjectionParams.x;
    u_xlat1.xzw = u_xlat0.xwy * vec3(0.5, 0.5, 0.5);
    vs_TEXCOORD0.zw = u_xlat0.zw;
    vs_TEXCOORD0.xy = u_xlat1.zz + u_xlat1.xw;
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
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 _Color;
uniform 	float _Alpha;
in highp  vec4 vs_TEXCOORD0;
layout(location = 0) out mediump vec4 SV_Target0;
vec2 u_xlat0;
ivec2 u_xlati0;
bool u_xlatb0;
vec4 u_xlat1;
bvec2 u_xlatb4;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat0.x = max(vs_TEXCOORD0.w, 9.99999975e-05);
    u_xlat0.xy = vs_TEXCOORD0.xy / u_xlat0.xx;
    u_xlat0.xy = u_xlat0.xy * _ScreenParams.xy;
    u_xlat0.xy = abs(u_xlat0.xy) * vec2(0.25, 0.25);
    u_xlatb4.xy = greaterThanEqual(u_xlat0.xyxy, (-u_xlat0.xyxy)).xy;
    u_xlat0.xy = fract(u_xlat0.xy);
    {
        vec2 hlslcc_movcTemp = u_xlat0;
        hlslcc_movcTemp.x = (u_xlatb4.x) ? u_xlat0.x : (-u_xlat0.x);
        hlslcc_movcTemp.y = (u_xlatb4.y) ? u_xlat0.y : (-u_xlat0.y);
        u_xlat0 = hlslcc_movcTemp;
    }
    u_xlat0.xy = u_xlat0.xy * vec2(4.0, 4.0);
    u_xlati0.xy = ivec2(u_xlat0.xy);
    u_xlat1.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati0.x].yzw);
    u_xlat1.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati0.x]);
    u_xlat1.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati0.x]);
    u_xlat1.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati0.x]);
    u_xlat0.x = dot(u_xlat1, ImmCB_0[u_xlati0.y]);
    u_xlat0.x = u_xlat0.x + 0.5;
    u_xlat0.x = (-u_xlat0.x) * 0.0625 + _Alpha;
    u_xlatb0 = u_xlat0.x<0.0;
    if(u_xlatb0){discard;}
    SV_Target0 = _Color;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
"// 3630 bytes of SPIR-V for Vulkan, which is not text"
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
uniform 	vec4 _ProjectionParams;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	float _RetroSnap;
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
out highp vec4 vs_TEXCOORD0;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec4 u_xlat1;
vec3 u_xlat2;
float u_xlat4;
int u_xlati9;
bool u_xlatb9;
float u_xlat10;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlatb9 = 0.0<_RetroSnap;
    if(u_xlatb9){
        u_xlati9 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
        u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati9 + 1)].xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati9].xyz * u_xlat0.xxx + u_xlat1.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati9 + 2)].xyz * u_xlat0.zzz + u_xlat1.xyz;
        u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati9 + 3)].xyz;
        u_xlat10 = max(abs(u_xlat1.z), 0.25);
        u_xlat10 = u_xlat10 * _RetroSnap;
        u_xlat1.xy = u_xlat1.xy / vec2(u_xlat10);
        u_xlat1.xy = roundEven(u_xlat1.xy);
        u_xlat1.xy = vec2(u_xlat10) * u_xlat1.xy;
        u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati9 + 1)].xyz;
        u_xlat1.xyw = hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati9].xyz * u_xlat1.xxx + u_xlat2.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati9 + 2)].xyz * u_xlat1.zzz + u_xlat1.xyw;
        u_xlat0.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati9 + 3)].xyz;
    }
    u_xlati9 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati9 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati9] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati9 + 2)] * u_xlat0.zzzz + u_xlat1;
    u_xlat0 = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati9 + 3)];
    u_xlat1.xz = u_xlat0.xw * vec2(0.5, 0.5);
    u_xlat4 = u_xlat0.y * _ProjectionParams.x;
    u_xlat1.w = u_xlat4 * 0.5;
    vs_TEXCOORD0.xy = u_xlat1.zz + u_xlat1.xw;
    gl_Position = u_xlat0;
    vs_TEXCOORD0.zw = u_xlat0.zw;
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
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 _Color;
uniform 	float _Alpha;
in highp  vec4 vs_TEXCOORD0;
layout(location = 0) out mediump vec4 SV_Target0;
vec2 u_xlat0;
ivec2 u_xlati0;
bool u_xlatb0;
vec4 u_xlat1;
bvec2 u_xlatb4;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat0.x = max(vs_TEXCOORD0.w, 9.99999975e-05);
    u_xlat0.xy = vs_TEXCOORD0.xy / u_xlat0.xx;
    u_xlat0.xy = u_xlat0.xy * _ScreenParams.xy;
    u_xlat0.xy = abs(u_xlat0.xy) * vec2(0.25, 0.25);
    u_xlatb4.xy = greaterThanEqual(u_xlat0.xyxy, (-u_xlat0.xyxy)).xy;
    u_xlat0.xy = fract(u_xlat0.xy);
    {
        vec2 hlslcc_movcTemp = u_xlat0;
        hlslcc_movcTemp.x = (u_xlatb4.x) ? u_xlat0.x : (-u_xlat0.x);
        hlslcc_movcTemp.y = (u_xlatb4.y) ? u_xlat0.y : (-u_xlat0.y);
        u_xlat0 = hlslcc_movcTemp;
    }
    u_xlat0.xy = u_xlat0.xy * vec2(4.0, 4.0);
    u_xlati0.xy = ivec2(u_xlat0.xy);
    u_xlat1.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati0.x].yzw);
    u_xlat1.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati0.x]);
    u_xlat1.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati0.x]);
    u_xlat1.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati0.x]);
    u_xlat0.x = dot(u_xlat1, ImmCB_0[u_xlati0.y]);
    u_xlat0.x = u_xlat0.x + 0.5;
    u_xlat0.x = (-u_xlat0.x) * 0.0625 + _Alpha;
    u_xlatb0 = u_xlat0.x<0.0;
    if(u_xlatb0){discard;}
    SV_Target0 = _Color;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "STEREO_MULTIVIEW_ON" }
"// 3942 bytes of SPIR-V for Vulkan, which is not text"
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
uniform 	vec4 _ProjectionParams;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixInvV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 unity_FogParams;
uniform 	float _RetroSnap;
in highp vec4 in_POSITION0;
out highp vec4 vs_TEXCOORD0;
out highp float vs_TEXCOORD1;
vec4 u_xlat0;
vec4 u_xlat1;
vec3 u_xlat2;
float u_xlat9;
bool u_xlatb9;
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
    u_xlat9 = max(abs(u_xlat1.z), 0.25);
    u_xlat9 = u_xlat9 * _RetroSnap;
    u_xlat1.xy = u_xlat1.xy / vec2(u_xlat9);
    u_xlat1.xy = roundEven(u_xlat1.xy);
    u_xlat1.xy = vec2(u_xlat9) * u_xlat1.xy;
    u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_MatrixInvV[1].xyz;
    u_xlat1.xyw = hlslcc_mtx4x4unity_MatrixInvV[0].xyz * u_xlat1.xxx + u_xlat2.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixInvV[2].xyz * u_xlat1.zzz + u_xlat1.xyw;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixInvV[3].xyz;
    u_xlatb9 = 0.0<_RetroSnap;
    u_xlat0.xyz = (bool(u_xlatb9)) ? u_xlat1.xyz : u_xlat0.xyz;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat0 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    u_xlat0 = u_xlat0 + hlslcc_mtx4x4unity_MatrixVP[3];
    gl_Position = u_xlat0;
    u_xlat0.y = u_xlat0.y * _ProjectionParams.x;
    u_xlat1.xzw = u_xlat0.xwy * vec3(0.5, 0.5, 0.5);
    vs_TEXCOORD0.xy = u_xlat1.zz + u_xlat1.xw;
    vs_TEXCOORD0.zw = u_xlat0.zw;
    u_xlat0.x = u_xlat0.z * unity_FogParams.x;
    u_xlat0.x = u_xlat0.x * (-u_xlat0.x);
    vs_TEXCOORD1 = exp2(u_xlat0.x);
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
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 unity_FogColor;
uniform 	mediump vec4 _Color;
uniform 	float _Alpha;
in highp  vec4 vs_TEXCOORD0;
in highp  float vs_TEXCOORD1;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
ivec2 u_xlati0;
bool u_xlatb0;
vec4 u_xlat1;
vec3 u_xlat2;
bvec2 u_xlatb4;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat0.x = max(vs_TEXCOORD0.w, 9.99999975e-05);
    u_xlat0.xy = vs_TEXCOORD0.xy / u_xlat0.xx;
    u_xlat0.xy = u_xlat0.xy * _ScreenParams.xy;
    u_xlat0.xy = abs(u_xlat0.xy) * vec2(0.25, 0.25);
    u_xlatb4.xy = greaterThanEqual(u_xlat0.xyxy, (-u_xlat0.xyxy)).xy;
    u_xlat0.xy = fract(u_xlat0.xy);
    {
        vec3 hlslcc_movcTemp = u_xlat0;
        hlslcc_movcTemp.x = (u_xlatb4.x) ? u_xlat0.x : (-u_xlat0.x);
        hlslcc_movcTemp.y = (u_xlatb4.y) ? u_xlat0.y : (-u_xlat0.y);
        u_xlat0 = hlslcc_movcTemp;
    }
    u_xlat0.xy = u_xlat0.xy * vec2(4.0, 4.0);
    u_xlati0.xy = ivec2(u_xlat0.xy);
    u_xlat1.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati0.x].yzw);
    u_xlat1.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati0.x]);
    u_xlat1.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati0.x]);
    u_xlat1.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati0.x]);
    u_xlat0.x = dot(u_xlat1, ImmCB_0[u_xlati0.y]);
    u_xlat0.x = u_xlat0.x + 0.5;
    u_xlat0.x = (-u_xlat0.x) * 0.0625 + _Alpha;
    u_xlatb0 = u_xlat0.x<0.0;
    if(u_xlatb0){discard;}
    u_xlat0.x = vs_TEXCOORD1;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat2.xyz = (-unity_FogColor.xyz) + _Color.xyz;
    u_xlat0.xyz = u_xlat0.xxx * u_xlat2.xyz + unity_FogColor.xyz;
    SV_Target0.xyz = u_xlat0.xyz;
    SV_Target0.w = _Color.w;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "FOG_EXP2" }
"// 4248 bytes of SPIR-V for Vulkan, which is not text"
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
uniform 	vec4 _ProjectionParams;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 unity_FogParams;
uniform 	float _RetroSnap;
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
out highp vec4 vs_TEXCOORD0;
out highp float vs_TEXCOORD1;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec4 u_xlat1;
vec3 u_xlat2;
float u_xlat4;
int u_xlati9;
bool u_xlatb9;
float u_xlat10;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlatb9 = 0.0<_RetroSnap;
    if(u_xlatb9){
        u_xlati9 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
        u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati9 + 1)].xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati9].xyz * u_xlat0.xxx + u_xlat1.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati9 + 2)].xyz * u_xlat0.zzz + u_xlat1.xyz;
        u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati9 + 3)].xyz;
        u_xlat10 = max(abs(u_xlat1.z), 0.25);
        u_xlat10 = u_xlat10 * _RetroSnap;
        u_xlat1.xy = u_xlat1.xy / vec2(u_xlat10);
        u_xlat1.xy = roundEven(u_xlat1.xy);
        u_xlat1.xy = vec2(u_xlat10) * u_xlat1.xy;
        u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati9 + 1)].xyz;
        u_xlat1.xyw = hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati9].xyz * u_xlat1.xxx + u_xlat2.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati9 + 2)].xyz * u_xlat1.zzz + u_xlat1.xyw;
        u_xlat0.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati9 + 3)].xyz;
    }
    u_xlati9 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati9 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati9] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati9 + 2)] * u_xlat0.zzzz + u_xlat1;
    u_xlat0 = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati9 + 3)];
    u_xlat1.xz = u_xlat0.xw * vec2(0.5, 0.5);
    u_xlat4 = u_xlat0.y * _ProjectionParams.x;
    u_xlat1.w = u_xlat4 * 0.5;
    vs_TEXCOORD0.xy = u_xlat1.zz + u_xlat1.xw;
    u_xlat1.x = u_xlat0.z * unity_FogParams.x;
    u_xlat1.x = u_xlat1.x * (-u_xlat1.x);
    vs_TEXCOORD1 = exp2(u_xlat1.x);
    gl_Position = u_xlat0;
    vs_TEXCOORD0.zw = u_xlat0.zw;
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
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 unity_FogColor;
uniform 	mediump vec4 _Color;
uniform 	float _Alpha;
in highp  vec4 vs_TEXCOORD0;
in highp  float vs_TEXCOORD1;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
ivec2 u_xlati0;
bool u_xlatb0;
vec4 u_xlat1;
vec3 u_xlat2;
bvec2 u_xlatb4;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat0.x = max(vs_TEXCOORD0.w, 9.99999975e-05);
    u_xlat0.xy = vs_TEXCOORD0.xy / u_xlat0.xx;
    u_xlat0.xy = u_xlat0.xy * _ScreenParams.xy;
    u_xlat0.xy = abs(u_xlat0.xy) * vec2(0.25, 0.25);
    u_xlatb4.xy = greaterThanEqual(u_xlat0.xyxy, (-u_xlat0.xyxy)).xy;
    u_xlat0.xy = fract(u_xlat0.xy);
    {
        vec3 hlslcc_movcTemp = u_xlat0;
        hlslcc_movcTemp.x = (u_xlatb4.x) ? u_xlat0.x : (-u_xlat0.x);
        hlslcc_movcTemp.y = (u_xlatb4.y) ? u_xlat0.y : (-u_xlat0.y);
        u_xlat0 = hlslcc_movcTemp;
    }
    u_xlat0.xy = u_xlat0.xy * vec2(4.0, 4.0);
    u_xlati0.xy = ivec2(u_xlat0.xy);
    u_xlat1.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati0.x].yzw);
    u_xlat1.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati0.x]);
    u_xlat1.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati0.x]);
    u_xlat1.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati0.x]);
    u_xlat0.x = dot(u_xlat1, ImmCB_0[u_xlati0.y]);
    u_xlat0.x = u_xlat0.x + 0.5;
    u_xlat0.x = (-u_xlat0.x) * 0.0625 + _Alpha;
    u_xlatb0 = u_xlat0.x<0.0;
    if(u_xlatb0){discard;}
    u_xlat0.x = vs_TEXCOORD1;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat2.xyz = (-unity_FogColor.xyz) + _Color.xyz;
    u_xlat0.xyz = u_xlat0.xxx * u_xlat2.xyz + unity_FogColor.xyz;
    SV_Target0.xyz = u_xlat0.xyz;
    SV_Target0.w = _Color.w;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "FOG_EXP2" "STEREO_MULTIVIEW_ON" }
"// 4565 bytes of SPIR-V for Vulkan, which is not text"
}
}
}
}
}