//////////////////////////////////////////
//
// NOTE: This is *not* a valid shader file
//
///////////////////////////////////////////
Shader "War/Reticle" {
Properties {

_MainTex ("Texture", 2D) = "white" { }

_Color ("Color", Color) = (1,0.12,0.08,1)

_Target ("Target", Vector) = (0,0,40,0)

_Window ("Window", Vector) = (0.013,0.009,0.0175,0)

}
SubShader {
 Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Overlay+10" "RenderType" = "Transparent" }
 Pass {
  Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Overlay+10" "RenderType" = "Transparent" }
 ZTest Always
 ZWrite Off
 Cull Off
  GpuProgramID 35836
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
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 _Target;
uniform 	vec4 _Window;
in highp vec4 in_POSITION0;
in highp vec2 in_TEXCOORD0;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD1;
vec3 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
bool u_xlatb3;
vec2 u_xlat6;
vec2 u_xlat7;
float u_xlat9;
void main()
{
    u_xlat0.x = dot(hlslcc_mtx4x4unity_MatrixV[1].xyz, hlslcc_mtx4x4unity_MatrixV[3].xyz);
    u_xlat0.xyz = (-u_xlat0.xxx) * hlslcc_mtx4x4unity_WorldToObject[1].xyz;
    u_xlat9 = dot(hlslcc_mtx4x4unity_MatrixV[0].xyz, hlslcc_mtx4x4unity_MatrixV[3].xyz);
    u_xlat0.xyz = hlslcc_mtx4x4unity_WorldToObject[0].xyz * (-vec3(u_xlat9)) + u_xlat0.xyz;
    u_xlat9 = dot(hlslcc_mtx4x4unity_MatrixV[2].xyz, hlslcc_mtx4x4unity_MatrixV[3].xyz);
    u_xlat0.xyz = hlslcc_mtx4x4unity_WorldToObject[2].xyz * (-vec3(u_xlat9)) + u_xlat0.xyz;
    u_xlat0.xyz = u_xlat0.xyz + hlslcc_mtx4x4unity_WorldToObject[3].xyz;
    u_xlat1.xyz = (-u_xlat0.zxy) + _Target.zxy;
    u_xlat9 = max(u_xlat1.x, 0.00100000005);
    u_xlat9 = (-u_xlat0.z) / u_xlat9;
    u_xlat1.xy = vec2(u_xlat9) * u_xlat1.yz + u_xlat0.xy;
    u_xlat0.x = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlatb3 = u_xlat0.z<0.0;
    u_xlat0.x = sqrt(u_xlat0.x);
    u_xlat0.x = u_xlat0.x * _Window.z;
    u_xlat6.xy = (-u_xlat0.xx) * vec2(0.899999976, 0.899999976) + _Window.xy;
    u_xlat7.xy = u_xlat0.xx * in_POSITION0.xy;
    u_xlat0.xz = max(u_xlat6.xy, vec2(0.0, 0.0));
    u_xlat2.xy = max((-u_xlat0.xz), u_xlat1.xy);
    u_xlat0.xz = min(u_xlat0.xz, u_xlat2.xy);
    u_xlat7.xy = u_xlat7.xy * vec2(2.0, 2.0) + u_xlat0.xz;
    u_xlat0.xz = (-u_xlat0.xz) + u_xlat1.xy;
    u_xlat0.x = dot(u_xlat0.xz, u_xlat0.xz);
    u_xlat0.x = sqrt(u_xlat0.x);
    u_xlat0.x = u_xlat0.x + -0.0240000002;
    u_xlat0.x = u_xlat0.x * 62.5000038;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat2 = u_xlat7.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat7.xxxx + u_xlat2;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat1.zzzz + u_xlat2;
    gl_Position = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat1.wwww + u_xlat2;
    u_xlat6.x = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = (-u_xlat6.x) * u_xlat0.x + 1.0;
    vs_TEXCOORD1 = u_xlatb3 ? u_xlat0.x : float(0.0);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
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
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in highp  vec2 vs_TEXCOORD0;
in highp  float vs_TEXCOORD1;
layout(location = 0) out mediump vec4 SV_Target0;
float u_xlat0;
mediump float u_xlat16_0;
mediump float u_xlat16_1;
void main()
{
    u_xlat16_0 = texture(_MainTex, vs_TEXCOORD0.xy).w;
    u_xlat16_1 = u_xlat16_0 * _Color.w;
    u_xlat0 = u_xlat16_1 * vs_TEXCOORD1;
    SV_Target0.w = u_xlat0;
    SV_Target0.xyz = _Color.xyz;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
"// 2697 bytes of SPIR-V for Vulkan, which is not text"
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
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 _Target;
uniform 	vec4 _Window;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixInvV[8];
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
in highp vec2 in_TEXCOORD0;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD1;
flat out highp uint vs_BLENDINDICES0;
float u_xlat0;
int u_xlati0;
vec3 u_xlat1;
vec4 u_xlat2;
vec4 u_xlat3;
vec3 u_xlat4;
bool u_xlatb8;
vec2 u_xlat9;
void main()
{
    u_xlati0 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat4.x = dot(hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 1)].xyz, hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 3)].xyz);
    u_xlat4.xyz = (-u_xlat4.xxx) * hlslcc_mtx4x4unity_WorldToObject[1].xyz;
    u_xlat1.x = dot(hlslcc_mtx4x4unity_StereoMatrixV[u_xlati0].xyz, hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 3)].xyz);
    u_xlat4.xyz = hlslcc_mtx4x4unity_WorldToObject[0].xyz * (-u_xlat1.xxx) + u_xlat4.xyz;
    u_xlat1.x = dot(hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 2)].xyz, hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 3)].xyz);
    u_xlat4.xyz = hlslcc_mtx4x4unity_WorldToObject[2].xyz * (-u_xlat1.xxx) + u_xlat4.xyz;
    u_xlat4.xyz = u_xlat4.xyz + hlslcc_mtx4x4unity_WorldToObject[3].xyz;
    u_xlat1.xyz = (-u_xlat4.zxy) + _Target.zxy;
    u_xlat1.x = max(u_xlat1.x, 0.00100000005);
    u_xlat1.x = (-u_xlat4.z) / u_xlat1.x;
    u_xlat1.xy = u_xlat1.xx * u_xlat1.yz + u_xlat4.xy;
    u_xlat4.x = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlatb8 = u_xlat4.z<0.0;
    u_xlat4.x = sqrt(u_xlat4.x);
    u_xlat4.x = u_xlat4.x * _Window.z;
    u_xlat9.xy = (-u_xlat4.xx) * vec2(0.899999976, 0.899999976) + _Window.xy;
    u_xlat4.xz = u_xlat4.xx * in_POSITION0.xy;
    u_xlat9.xy = max(u_xlat9.xy, vec2(0.0, 0.0));
    u_xlat2.xy = max((-u_xlat9.xy), u_xlat1.xy);
    u_xlat9.xy = min(u_xlat9.xy, u_xlat2.xy);
    u_xlat4.xz = u_xlat4.xz * vec2(2.0, 2.0) + u_xlat9.xy;
    u_xlat1.xy = (-u_xlat9.xy) + u_xlat1.xy;
    u_xlat1.x = dot(u_xlat1.xy, u_xlat1.xy);
    u_xlat1.x = sqrt(u_xlat1.x);
    u_xlat1.x = u_xlat1.x + -0.0240000002;
    u_xlat1.x = u_xlat1.x * 62.5000038;
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat2 = u_xlat4.zzzz * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat2 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat4.xxxx + u_xlat2;
    u_xlat2 = u_xlat2 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat3 = u_xlat2.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati0 + 1)];
    u_xlat3 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati0] * u_xlat2.xxxx + u_xlat3;
    u_xlat3 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati0 + 2)] * u_xlat2.zzzz + u_xlat3;
    gl_Position = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati0 + 3)] * u_xlat2.wwww + u_xlat3;
    u_xlat0 = u_xlat1.x * -2.0 + 3.0;
    u_xlat4.x = u_xlat1.x * u_xlat1.x;
    u_xlat0 = (-u_xlat0) * u_xlat4.x + 1.0;
    vs_TEXCOORD1 = u_xlatb8 ? u_xlat0 : float(0.0);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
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
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in highp  vec2 vs_TEXCOORD0;
in highp  float vs_TEXCOORD1;
layout(location = 0) out mediump vec4 SV_Target0;
float u_xlat0;
mediump float u_xlat16_0;
mediump float u_xlat16_1;
void main()
{
    u_xlat16_0 = texture(_MainTex, vs_TEXCOORD0.xy).w;
    u_xlat16_1 = u_xlat16_0 * _Color.w;
    u_xlat0 = u_xlat16_1 * vs_TEXCOORD1;
    SV_Target0.w = u_xlat0;
    SV_Target0.xyz = _Color.xyz;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "STEREO_MULTIVIEW_ON" }
"// 2997 bytes of SPIR-V for Vulkan, which is not text"
}
}
}
}
}