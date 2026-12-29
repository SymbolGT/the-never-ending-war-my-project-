//////////////////////////////////////////
//
// NOTE: This is *not* a valid shader file
//
///////////////////////////////////////////
Shader "War/Tank Sight" {
Properties {

_MainTex ("View", 2D) = "black" { }

_Sight ("Marks (red: ink, green: glow behind it)", 2D) = "black" { }

_Ink ("Ink", Color) = (0.02,0.02,0.02,1)

_Glow ("Glow", Range(0, 1)) = 0.4000000059604645

_Wide ("How wide the picture looks (tangent of half the angle)", Range(0.1, 1)) = 0.36000001430511475

_Relief ("Best eye distance (meters)", Range(0.02, 0.3)) = 0.07999999821186066

_Pupil ("How far the eye can be off (meters)", Range(0.002, 0.05)) = 0.017000000923871994

_Ready ("Gun (below 0: no lamp, 0: empty, 0.5: open, 1: loaded)", Range(-1, 1)) = -1.0

}
SubShader {
 Tags { "QUEUE" = "Geometry" "RenderType" = "Opaque" }
 Pass {
  Tags { "QUEUE" = "Geometry" "RenderType" = "Opaque" }
  GpuProgramID 17180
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
uniform 	vec3 _WorldSpaceCameraPos;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
in highp vec4 in_POSITION0;
out highp vec2 vs_TEXCOORD0;
out highp vec3 vs_TEXCOORD1;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
float u_xlat9;
void main()
{
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat1 = u_xlat0 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat1.zzzz + u_xlat2;
    gl_Position = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat1.wwww + u_xlat2;
    u_xlat9 = dot(hlslcc_mtx4x4unity_ObjectToWorld[0].xyz, hlslcc_mtx4x4unity_ObjectToWorld[0].xyz);
    u_xlat9 = inversesqrt(u_xlat9);
    u_xlat1.xyz = vec3(u_xlat9) * hlslcc_mtx4x4unity_ObjectToWorld[0].xyz;
    vs_TEXCOORD0.x = dot(u_xlat0.xyz, u_xlat1.xyz);
    u_xlat9 = dot(hlslcc_mtx4x4unity_ObjectToWorld[1].xyz, hlslcc_mtx4x4unity_ObjectToWorld[1].xyz);
    u_xlat9 = inversesqrt(u_xlat9);
    u_xlat2.xyz = vec3(u_xlat9) * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    vs_TEXCOORD0.y = dot(u_xlat0.xyz, u_xlat2.xyz);
    u_xlat0.xyz = _WorldSpaceCameraPos.xyz + (-hlslcc_mtx4x4unity_ObjectToWorld[3].xyz);
    vs_TEXCOORD1.x = dot(u_xlat0.xyz, u_xlat1.xyz);
    vs_TEXCOORD1.y = dot(u_xlat0.xyz, u_xlat2.xyz);
    u_xlat9 = dot(hlslcc_mtx4x4unity_ObjectToWorld[2].xyz, hlslcc_mtx4x4unity_ObjectToWorld[2].xyz);
    u_xlat9 = inversesqrt(u_xlat9);
    u_xlat1.xyz = vec3(u_xlat9) * hlslcc_mtx4x4unity_ObjectToWorld[2].xyz;
    u_xlat0.x = dot(u_xlat0.xyz, u_xlat1.xyz);
    vs_TEXCOORD1.z = max(abs(u_xlat0.x), 0.00499999989);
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
uniform 	mediump vec4 _Ink;
uniform 	mediump float _Glow;
uniform 	float _Wide;
uniform 	float _Relief;
uniform 	float _Pupil;
uniform 	mediump float _Ready;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _Sight;
in highp  vec2 vs_TEXCOORD0;
in highp  vec3 vs_TEXCOORD1;
layout(location = 0) out mediump vec4 SV_Target0;
vec2 u_xlat0;
vec2 u_xlat1;
mediump vec3 u_xlat16_1;
mediump vec3 u_xlat16_2;
mediump vec3 u_xlat16_3;
vec2 u_xlat4;
mediump vec3 u_xlat16_4;
bvec3 u_xlatb4;
mediump vec3 u_xlat16_6;
vec2 u_xlat8;
float u_xlat12;
bool u_xlatb12;
mediump float u_xlat16_14;
void main()
{
    u_xlat0.xy = vs_TEXCOORD0.xy + (-vs_TEXCOORD1.xy);
    u_xlat8.x = vs_TEXCOORD1.z * _Wide;
    u_xlat0.xy = u_xlat0.xy / u_xlat8.xx;
    u_xlat8.xy = u_xlat0.xy + vec2(-0.0, 0.800000012);
    u_xlat8.x = dot(u_xlat8.xy, u_xlat8.xy);
    u_xlat8.x = sqrt(u_xlat8.x);
    u_xlat8.x = u_xlat8.x + -0.0299999993;
    u_xlat8.x = u_xlat8.x * 66.6666565;
    u_xlat8.x = clamp(u_xlat8.x, 0.0, 1.0);
    u_xlat12 = u_xlat8.x * -2.0 + 3.0;
    u_xlat8.x = u_xlat8.x * u_xlat8.x;
    u_xlat8.x = (-u_xlat12) * u_xlat8.x + 1.0;
    u_xlatb12 = _Ready>=0.0;
    u_xlat8.x = u_xlatb12 ? u_xlat8.x : float(0.0);
    u_xlat1.xy = u_xlat0.xy * vec2(0.5, 0.5) + vec2(0.5, 0.5);
    u_xlat0.x = dot(u_xlat0.xy, u_xlat0.xy);
    u_xlat0.x = sqrt(u_xlat0.x);
    u_xlat0.x = u_xlat0.x + -0.939999998;
    u_xlat0.x = u_xlat0.x * 16.666666;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat16_4.xz = texture(_Sight, u_xlat1.xy).xy;
    u_xlat16_1.xyz = texture(_MainTex, u_xlat1.xy).xyz;
    u_xlat16_2.x = u_xlat16_4.z * _Glow;
    u_xlat16_6.xyz = (-u_xlat16_1.xyz) + vec3(0.800000012, 0.800000012, 0.800000012);
    u_xlat16_2.xyz = u_xlat16_2.xxx * u_xlat16_6.xyz + u_xlat16_1.xyz;
    u_xlat16_3.xyz = (-u_xlat16_2.xyz) + _Ink.xyz;
    u_xlat16_2.xyz = u_xlat16_4.xxx * u_xlat16_3.xyz + u_xlat16_2.xyz;
    u_xlatb4.xz = lessThan(vec4(0.75, 0.0, 0.25, 0.25), vec4(_Ready)).xz;
    u_xlat16_3.xyz = (u_xlatb4.z) ? vec3(1.0, 0.649999976, 0.100000001) : vec3(1.0, 0.119999997, 0.0799999982);
    u_xlat16_3.xyz = (u_xlatb4.x) ? vec3(0.25, 1.0, 0.300000012) : u_xlat16_3.xyz;
    u_xlat16_3.xyz = (-u_xlat16_2.xyz) + u_xlat16_3.xyz;
    u_xlat16_2.xyz = u_xlat8.xxx * u_xlat16_3.xyz + u_xlat16_2.xyz;
    u_xlat4.x = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = (-u_xlat4.x) * u_xlat0.x + 1.0;
    u_xlat4.x = _Relief / vs_TEXCOORD1.z;
    u_xlat8.xy = (-vs_TEXCOORD0.xy) + vs_TEXCOORD1.xy;
    u_xlat4.xy = u_xlat4.xx * u_xlat8.xy + vs_TEXCOORD0.xy;
    u_xlat4.x = dot(u_xlat4.xy, u_xlat4.xy);
    u_xlat4.x = sqrt(u_xlat4.x);
    u_xlat4.x = (-_Pupil) * 0.75 + u_xlat4.x;
    u_xlat8.x = _Pupil * 0.399999976;
    u_xlat8.x = float(1.0) / u_xlat8.x;
    u_xlat4.x = u_xlat8.x * u_xlat4.x;
    u_xlat4.x = clamp(u_xlat4.x, 0.0, 1.0);
    u_xlat8.x = u_xlat4.x * -2.0 + 3.0;
    u_xlat4.x = u_xlat4.x * u_xlat4.x;
    u_xlat4.x = (-u_xlat8.x) * u_xlat4.x + 1.0;
    u_xlat16_14 = u_xlat4.x * u_xlat0.x;
    SV_Target0.xyz = vec3(u_xlat16_14) * u_xlat16_2.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
"// 3895 bytes of SPIR-V for Vulkan, which is not text"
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
in highp vec4 in_POSITION0;
out highp vec2 vs_TEXCOORD0;
out highp vec3 vs_TEXCOORD1;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
uint u_xlatu0;
vec4 u_xlat1;
vec4 u_xlat2;
float u_xlat9;
int u_xlati9;
void main()
{
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat1 = u_xlat0 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlati9 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati9 + 1)];
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati9] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati9 + 2)] * u_xlat1.zzzz + u_xlat2;
    gl_Position = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati9 + 3)] * u_xlat1.wwww + u_xlat2;
    u_xlat9 = dot(hlslcc_mtx4x4unity_ObjectToWorld[0].xyz, hlslcc_mtx4x4unity_ObjectToWorld[0].xyz);
    u_xlat9 = inversesqrt(u_xlat9);
    u_xlat1.xyz = vec3(u_xlat9) * hlslcc_mtx4x4unity_ObjectToWorld[0].xyz;
    vs_TEXCOORD0.x = dot(u_xlat0.xyz, u_xlat1.xyz);
    u_xlat9 = dot(hlslcc_mtx4x4unity_ObjectToWorld[1].xyz, hlslcc_mtx4x4unity_ObjectToWorld[1].xyz);
    u_xlat9 = inversesqrt(u_xlat9);
    u_xlat2.xyz = vec3(u_xlat9) * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    vs_TEXCOORD0.y = dot(u_xlat0.xyz, u_xlat2.xyz);
    u_xlatu0 = gl_ViewID_OVR;
    u_xlat0.xyz = (-hlslcc_mtx4x4unity_ObjectToWorld[3].xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu0)].xyz;
    vs_TEXCOORD1.x = dot(u_xlat0.xyz, u_xlat1.xyz);
    vs_TEXCOORD1.y = dot(u_xlat0.xyz, u_xlat2.xyz);
    u_xlat9 = dot(hlslcc_mtx4x4unity_ObjectToWorld[2].xyz, hlslcc_mtx4x4unity_ObjectToWorld[2].xyz);
    u_xlat9 = inversesqrt(u_xlat9);
    u_xlat1.xyz = vec3(u_xlat9) * hlslcc_mtx4x4unity_ObjectToWorld[2].xyz;
    u_xlat0.x = dot(u_xlat0.xyz, u_xlat1.xyz);
    vs_TEXCOORD1.z = max(abs(u_xlat0.x), 0.00499999989);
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
uniform 	mediump vec4 _Ink;
uniform 	mediump float _Glow;
uniform 	float _Wide;
uniform 	float _Relief;
uniform 	float _Pupil;
uniform 	mediump float _Ready;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _Sight;
in highp  vec2 vs_TEXCOORD0;
in highp  vec3 vs_TEXCOORD1;
layout(location = 0) out mediump vec4 SV_Target0;
vec2 u_xlat0;
vec2 u_xlat1;
mediump vec3 u_xlat16_1;
mediump vec3 u_xlat16_2;
mediump vec3 u_xlat16_3;
vec2 u_xlat4;
mediump vec3 u_xlat16_4;
bvec3 u_xlatb4;
mediump vec3 u_xlat16_6;
vec2 u_xlat8;
float u_xlat12;
bool u_xlatb12;
mediump float u_xlat16_14;
void main()
{
    u_xlat0.xy = vs_TEXCOORD0.xy + (-vs_TEXCOORD1.xy);
    u_xlat8.x = vs_TEXCOORD1.z * _Wide;
    u_xlat0.xy = u_xlat0.xy / u_xlat8.xx;
    u_xlat8.xy = u_xlat0.xy + vec2(-0.0, 0.800000012);
    u_xlat8.x = dot(u_xlat8.xy, u_xlat8.xy);
    u_xlat8.x = sqrt(u_xlat8.x);
    u_xlat8.x = u_xlat8.x + -0.0299999993;
    u_xlat8.x = u_xlat8.x * 66.6666565;
    u_xlat8.x = clamp(u_xlat8.x, 0.0, 1.0);
    u_xlat12 = u_xlat8.x * -2.0 + 3.0;
    u_xlat8.x = u_xlat8.x * u_xlat8.x;
    u_xlat8.x = (-u_xlat12) * u_xlat8.x + 1.0;
    u_xlatb12 = _Ready>=0.0;
    u_xlat8.x = u_xlatb12 ? u_xlat8.x : float(0.0);
    u_xlat1.xy = u_xlat0.xy * vec2(0.5, 0.5) + vec2(0.5, 0.5);
    u_xlat0.x = dot(u_xlat0.xy, u_xlat0.xy);
    u_xlat0.x = sqrt(u_xlat0.x);
    u_xlat0.x = u_xlat0.x + -0.939999998;
    u_xlat0.x = u_xlat0.x * 16.666666;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat16_4.xz = texture(_Sight, u_xlat1.xy).xy;
    u_xlat16_1.xyz = texture(_MainTex, u_xlat1.xy).xyz;
    u_xlat16_2.x = u_xlat16_4.z * _Glow;
    u_xlat16_6.xyz = (-u_xlat16_1.xyz) + vec3(0.800000012, 0.800000012, 0.800000012);
    u_xlat16_2.xyz = u_xlat16_2.xxx * u_xlat16_6.xyz + u_xlat16_1.xyz;
    u_xlat16_3.xyz = (-u_xlat16_2.xyz) + _Ink.xyz;
    u_xlat16_2.xyz = u_xlat16_4.xxx * u_xlat16_3.xyz + u_xlat16_2.xyz;
    u_xlatb4.xz = lessThan(vec4(0.75, 0.0, 0.25, 0.25), vec4(_Ready)).xz;
    u_xlat16_3.xyz = (u_xlatb4.z) ? vec3(1.0, 0.649999976, 0.100000001) : vec3(1.0, 0.119999997, 0.0799999982);
    u_xlat16_3.xyz = (u_xlatb4.x) ? vec3(0.25, 1.0, 0.300000012) : u_xlat16_3.xyz;
    u_xlat16_3.xyz = (-u_xlat16_2.xyz) + u_xlat16_3.xyz;
    u_xlat16_2.xyz = u_xlat8.xxx * u_xlat16_3.xyz + u_xlat16_2.xyz;
    u_xlat4.x = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = (-u_xlat4.x) * u_xlat0.x + 1.0;
    u_xlat4.x = _Relief / vs_TEXCOORD1.z;
    u_xlat8.xy = (-vs_TEXCOORD0.xy) + vs_TEXCOORD1.xy;
    u_xlat4.xy = u_xlat4.xx * u_xlat8.xy + vs_TEXCOORD0.xy;
    u_xlat4.x = dot(u_xlat4.xy, u_xlat4.xy);
    u_xlat4.x = sqrt(u_xlat4.x);
    u_xlat4.x = (-_Pupil) * 0.75 + u_xlat4.x;
    u_xlat8.x = _Pupil * 0.399999976;
    u_xlat8.x = float(1.0) / u_xlat8.x;
    u_xlat4.x = u_xlat8.x * u_xlat4.x;
    u_xlat4.x = clamp(u_xlat4.x, 0.0, 1.0);
    u_xlat8.x = u_xlat4.x * -2.0 + 3.0;
    u_xlat4.x = u_xlat4.x * u_xlat4.x;
    u_xlat4.x = (-u_xlat8.x) * u_xlat4.x + 1.0;
    u_xlat16_14 = u_xlat4.x * u_xlat0.x;
    SV_Target0.xyz = vec3(u_xlat16_14) * u_xlat16_2.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "STEREO_MULTIVIEW_ON" }
"// 4230 bytes of SPIR-V for Vulkan, which is not text"
}
}
}
}
}