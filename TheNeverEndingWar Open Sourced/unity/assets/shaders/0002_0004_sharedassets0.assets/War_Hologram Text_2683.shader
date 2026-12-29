//////////////////////////////////////////
//
// NOTE: This is *not* a valid shader file
//
///////////////////////////////////////////
Shader "War/Hologram Text" {
Properties {

_MainTex ("Font Atlas", 2D) = "white" { }

_FaceColor ("Face", Color) = (1,1,1,1)

_GradientScale ("Gradient Scale", Float) = 9.0

_TextureWidth ("Texture Width", Float) = 1024.0

_TextureHeight ("Texture Height", Float) = 1024.0

_WeightNormal ("Weight Normal", Float) = 0.0

_WeightBold ("Weight Bold", Float) = 0.5

_ScaleRatioA ("Scale RatioA", Float) = 1.0

_FaceDilate ("Face Dilate", Range(-1, 1)) = 0.0

_OutlineWidth ("Outline Width", Range(0, 1)) = 0.0

_OutlineSoftness ("Outline Softness", Range(0, 1)) = 0.0

_Glow ("Glow", Range(0, 2)) = 0.800000011920929

_Lines ("Lines Per Meter", Float) = 95.0

_Crawl ("Line Speed", Float) = 0.3499999940395355

}
SubShader {
 Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
 Pass {
  Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
 ZWrite Off
 Cull Off
  GpuProgramID 12632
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
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	mediump vec4 _FaceColor;
in highp vec4 in_POSITION0;
in mediump vec4 in_COLOR0;
in highp vec2 in_TEXCOORD0;
out mediump vec4 vs_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD1;
vec4 u_xlat0;
vec4 u_xlat1;
void main()
{
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat1 = u_xlat0 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    vs_TEXCOORD1 = hlslcc_mtx4x4unity_ObjectToWorld[3].y * in_POSITION0.w + u_xlat0.y;
    u_xlat0 = u_xlat1.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat0 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat1.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat1.zzzz + u_xlat0;
    gl_Position = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat1.wwww + u_xlat0;
    vs_COLOR0 = in_COLOR0 * _FaceColor;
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
uniform 	vec4 _Time;
uniform 	vec4 _MainTex_TexelSize;
uniform 	float _Glow;
uniform 	float _Lines;
uniform 	float _Crawl;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in mediump  vec4 vs_COLOR0;
in highp  vec2 vs_TEXCOORD0;
in highp  float vs_TEXCOORD1;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec3 u_xlat1;
vec4 u_xlat2;
float u_xlat3;
float u_xlat5;
float u_xlat6;
float u_xlat9;
float u_xlat10;
void main()
{
    u_xlat0.x = _MainTex_TexelSize.x * 0.899999976;
    u_xlat0.x = (-u_xlat0.x);
    u_xlat0.y = -0.0;
    u_xlat0.xy = u_xlat0.xy + vs_TEXCOORD0.xy;
    u_xlat16_0.x = texture(_MainTex, u_xlat0.xy).w;
    u_xlat3 = texture(_MainTex, vs_TEXCOORD0.xy).w;
    u_xlat6 = dFdx(u_xlat3);
    u_xlat9 = dFdy(u_xlat3);
    u_xlat6 = abs(u_xlat9) + abs(u_xlat6);
    u_xlat6 = u_xlat6 * 0.75;
    u_xlat6 = max(u_xlat6, 0.00999999978);
    u_xlat9 = (-u_xlat6) + 0.5;
    u_xlat16_0.z = u_xlat6 + 0.5;
    u_xlat0.xz = (-vec2(u_xlat9)) + u_xlat16_0.xz;
    u_xlat6 = float(1.0) / u_xlat0.z;
    u_xlat0.x = u_xlat6 * u_xlat0.x;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat1.x = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat1.x = u_xlat0.x * u_xlat1.x;
    u_xlat2.x = _MainTex_TexelSize.x * 0.899999976 + vs_TEXCOORD0.x;
    u_xlat2.y = vs_TEXCOORD0.y;
    u_xlat16_0.x = texture(_MainTex, u_xlat2.xy).w;
    u_xlat0.x = (-u_xlat9) + u_xlat16_0.x;
    u_xlat0.w = (-u_xlat9) + u_xlat3;
    u_xlat0.xw = vec2(u_xlat6) * u_xlat0.xw;
    u_xlat0.xw = clamp(u_xlat0.xw, 0.0, 1.0);
    u_xlat6 = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat1.z = u_xlat0.x * u_xlat6;
    u_xlat1.y = 0.0;
    u_xlat0.x = u_xlat0.w * -2.0 + 3.0;
    u_xlat6 = u_xlat0.w * u_xlat0.w;
    u_xlat1.xyz = (-u_xlat0.xxx) * vec3(u_xlat6) + u_xlat1.xyz;
    u_xlat1.xyz = clamp(u_xlat1.xyz, 0.0, 1.0);
    u_xlat1.xyz = u_xlat1.xyz * vec3(0.210000008, 0.0, 0.300000012);
    u_xlat9 = _Time.y * 0.0900000036;
    u_xlat9 = vs_TEXCOORD1 * 0.550000012 + (-u_xlat9);
    u_xlat9 = fract(u_xlat9);
    u_xlat2.xy = vec2(u_xlat9) + vec2(-0.930000007, -0.985000014);
    u_xlat2.xy = u_xlat2.xy * vec2(18.1818161, 66.6667328);
    u_xlat2.x = u_xlat2.x;
    u_xlat2.x = clamp(u_xlat2.x, 0.0, 1.0);
    u_xlat9 = max(u_xlat2.y, 0.0);
    u_xlat10 = u_xlat2.x * -2.0 + 3.0;
    u_xlat2.x = u_xlat2.x * u_xlat2.x;
    u_xlat10 = u_xlat10 * u_xlat2.x;
    u_xlat2.x = u_xlat9 * -2.0 + 3.0;
    u_xlat9 = u_xlat9 * u_xlat9;
    u_xlat9 = (-u_xlat2.x) * u_xlat9 + 1.0;
    u_xlat9 = u_xlat9 * u_xlat10;
    u_xlat10 = _Time.y * _Crawl;
    u_xlat10 = vs_TEXCOORD1 * _Lines + (-u_xlat10);
    u_xlat10 = u_xlat10 * 6.28318548;
    u_xlat10 = sin(u_xlat10);
    u_xlat10 = u_xlat10 * 0.5 + 0.5;
    u_xlat10 = u_xlat10 * 0.319999993 + -0.189999998;
    u_xlat2.x = dFdx(vs_TEXCOORD1);
    u_xlat5 = dFdy(vs_TEXCOORD1);
    u_xlat2.x = abs(u_xlat5) + abs(u_xlat2.x);
    u_xlat2.x = u_xlat2.x * _Lines;
    u_xlat2.x = (-u_xlat2.x) * 1.60000002 + 1.0;
    u_xlat2.x = clamp(u_xlat2.x, 0.0, 1.0);
    u_xlat10 = u_xlat2.x * u_xlat10 + 0.870000005;
    u_xlat2.x = u_xlat3 + -0.540000021;
    u_xlat3 = u_xlat3 + u_xlat3;
    u_xlat3 = clamp(u_xlat3, 0.0, 1.0);
    u_xlat2.x = u_xlat2.x * 7.14285803;
    u_xlat2.x = clamp(u_xlat2.x, 0.0, 1.0);
    u_xlat5 = u_xlat2.x * -2.0 + 3.0;
    u_xlat2.x = u_xlat2.x * u_xlat2.x;
    u_xlat2.x = (-u_xlat5) * u_xlat2.x + 1.0;
    u_xlat5 = u_xlat6 * u_xlat0.x;
    u_xlat0.x = (-u_xlat0.x) * u_xlat6 + 1.0;
    u_xlat6 = u_xlat2.x * u_xlat5;
    u_xlat6 = u_xlat6 * 0.379999995;
    u_xlat2.xzw = vs_COLOR0.xyz * vec3(0.819999993, 0.819999993, 0.819999993);
    u_xlat2.xzw = u_xlat2.xzw * vec3(u_xlat10) + vec3(u_xlat6);
    u_xlat2.xzw = vec3(u_xlat9) * vec3(0.349999994, 0.349999994, 0.349999994) + u_xlat2.xzw;
    u_xlat1.xyz = u_xlat2.xzw * vec3(u_xlat5) + u_xlat1.xyz;
    u_xlat6 = u_xlat5 * 0.879999995;
    u_xlat2.w = u_xlat6 * vs_COLOR0.w;
    u_xlat6 = u_xlat3 * u_xlat3;
    u_xlat3 = u_xlat3 * u_xlat6;
    u_xlat0.x = u_xlat0.x * u_xlat3;
    u_xlat0.x = u_xlat0.x * _Glow;
    u_xlat0.xyz = u_xlat0.xxx * vs_COLOR0.xyz;
    u_xlat0.xyz = u_xlat0.xyz * vec3(0.550000012, 0.550000012, 0.550000012) + u_xlat1.xyz;
    u_xlat2.xyz = u_xlat0.xyz * vs_COLOR0.www;
    SV_Target0 = u_xlat2;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
"// 4239 bytes of SPIR-V for Vulkan, which is not text"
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
uniform 	mediump vec4 _FaceColor;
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
	UNITY_UNIFORM vec3 Xhlslcc_UnusedXunity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
in highp vec4 in_POSITION0;
in mediump vec4 in_COLOR0;
in highp vec2 in_TEXCOORD0;
out mediump vec4 vs_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD1;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
int u_xlati0;
vec4 u_xlat1;
vec4 u_xlat2;
void main()
{
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat1 = u_xlat0 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    vs_TEXCOORD1 = hlslcc_mtx4x4unity_ObjectToWorld[3].y * in_POSITION0.w + u_xlat0.y;
    u_xlati0 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati0 + 1)];
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati0] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati0 + 2)] * u_xlat1.zzzz + u_xlat2;
    gl_Position = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati0 + 3)] * u_xlat1.wwww + u_xlat2;
    vs_COLOR0 = in_COLOR0 * _FaceColor;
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
uniform 	vec4 _Time;
uniform 	vec4 _MainTex_TexelSize;
uniform 	float _Glow;
uniform 	float _Lines;
uniform 	float _Crawl;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in mediump  vec4 vs_COLOR0;
in highp  vec2 vs_TEXCOORD0;
in highp  float vs_TEXCOORD1;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec3 u_xlat1;
vec4 u_xlat2;
float u_xlat3;
float u_xlat5;
float u_xlat6;
float u_xlat9;
float u_xlat10;
void main()
{
    u_xlat0.x = _MainTex_TexelSize.x * 0.899999976;
    u_xlat0.x = (-u_xlat0.x);
    u_xlat0.y = -0.0;
    u_xlat0.xy = u_xlat0.xy + vs_TEXCOORD0.xy;
    u_xlat16_0.x = texture(_MainTex, u_xlat0.xy).w;
    u_xlat3 = texture(_MainTex, vs_TEXCOORD0.xy).w;
    u_xlat6 = dFdx(u_xlat3);
    u_xlat9 = dFdy(u_xlat3);
    u_xlat6 = abs(u_xlat9) + abs(u_xlat6);
    u_xlat6 = u_xlat6 * 0.75;
    u_xlat6 = max(u_xlat6, 0.00999999978);
    u_xlat9 = (-u_xlat6) + 0.5;
    u_xlat16_0.z = u_xlat6 + 0.5;
    u_xlat0.xz = (-vec2(u_xlat9)) + u_xlat16_0.xz;
    u_xlat6 = float(1.0) / u_xlat0.z;
    u_xlat0.x = u_xlat6 * u_xlat0.x;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat1.x = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat1.x = u_xlat0.x * u_xlat1.x;
    u_xlat2.x = _MainTex_TexelSize.x * 0.899999976 + vs_TEXCOORD0.x;
    u_xlat2.y = vs_TEXCOORD0.y;
    u_xlat16_0.x = texture(_MainTex, u_xlat2.xy).w;
    u_xlat0.x = (-u_xlat9) + u_xlat16_0.x;
    u_xlat0.w = (-u_xlat9) + u_xlat3;
    u_xlat0.xw = vec2(u_xlat6) * u_xlat0.xw;
    u_xlat0.xw = clamp(u_xlat0.xw, 0.0, 1.0);
    u_xlat6 = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat1.z = u_xlat0.x * u_xlat6;
    u_xlat1.y = 0.0;
    u_xlat0.x = u_xlat0.w * -2.0 + 3.0;
    u_xlat6 = u_xlat0.w * u_xlat0.w;
    u_xlat1.xyz = (-u_xlat0.xxx) * vec3(u_xlat6) + u_xlat1.xyz;
    u_xlat1.xyz = clamp(u_xlat1.xyz, 0.0, 1.0);
    u_xlat1.xyz = u_xlat1.xyz * vec3(0.210000008, 0.0, 0.300000012);
    u_xlat9 = _Time.y * 0.0900000036;
    u_xlat9 = vs_TEXCOORD1 * 0.550000012 + (-u_xlat9);
    u_xlat9 = fract(u_xlat9);
    u_xlat2.xy = vec2(u_xlat9) + vec2(-0.930000007, -0.985000014);
    u_xlat2.xy = u_xlat2.xy * vec2(18.1818161, 66.6667328);
    u_xlat2.x = u_xlat2.x;
    u_xlat2.x = clamp(u_xlat2.x, 0.0, 1.0);
    u_xlat9 = max(u_xlat2.y, 0.0);
    u_xlat10 = u_xlat2.x * -2.0 + 3.0;
    u_xlat2.x = u_xlat2.x * u_xlat2.x;
    u_xlat10 = u_xlat10 * u_xlat2.x;
    u_xlat2.x = u_xlat9 * -2.0 + 3.0;
    u_xlat9 = u_xlat9 * u_xlat9;
    u_xlat9 = (-u_xlat2.x) * u_xlat9 + 1.0;
    u_xlat9 = u_xlat9 * u_xlat10;
    u_xlat10 = _Time.y * _Crawl;
    u_xlat10 = vs_TEXCOORD1 * _Lines + (-u_xlat10);
    u_xlat10 = u_xlat10 * 6.28318548;
    u_xlat10 = sin(u_xlat10);
    u_xlat10 = u_xlat10 * 0.5 + 0.5;
    u_xlat10 = u_xlat10 * 0.319999993 + -0.189999998;
    u_xlat2.x = dFdx(vs_TEXCOORD1);
    u_xlat5 = dFdy(vs_TEXCOORD1);
    u_xlat2.x = abs(u_xlat5) + abs(u_xlat2.x);
    u_xlat2.x = u_xlat2.x * _Lines;
    u_xlat2.x = (-u_xlat2.x) * 1.60000002 + 1.0;
    u_xlat2.x = clamp(u_xlat2.x, 0.0, 1.0);
    u_xlat10 = u_xlat2.x * u_xlat10 + 0.870000005;
    u_xlat2.x = u_xlat3 + -0.540000021;
    u_xlat3 = u_xlat3 + u_xlat3;
    u_xlat3 = clamp(u_xlat3, 0.0, 1.0);
    u_xlat2.x = u_xlat2.x * 7.14285803;
    u_xlat2.x = clamp(u_xlat2.x, 0.0, 1.0);
    u_xlat5 = u_xlat2.x * -2.0 + 3.0;
    u_xlat2.x = u_xlat2.x * u_xlat2.x;
    u_xlat2.x = (-u_xlat5) * u_xlat2.x + 1.0;
    u_xlat5 = u_xlat6 * u_xlat0.x;
    u_xlat0.x = (-u_xlat0.x) * u_xlat6 + 1.0;
    u_xlat6 = u_xlat2.x * u_xlat5;
    u_xlat6 = u_xlat6 * 0.379999995;
    u_xlat2.xzw = vs_COLOR0.xyz * vec3(0.819999993, 0.819999993, 0.819999993);
    u_xlat2.xzw = u_xlat2.xzw * vec3(u_xlat10) + vec3(u_xlat6);
    u_xlat2.xzw = vec3(u_xlat9) * vec3(0.349999994, 0.349999994, 0.349999994) + u_xlat2.xzw;
    u_xlat1.xyz = u_xlat2.xzw * vec3(u_xlat5) + u_xlat1.xyz;
    u_xlat6 = u_xlat5 * 0.879999995;
    u_xlat2.w = u_xlat6 * vs_COLOR0.w;
    u_xlat6 = u_xlat3 * u_xlat3;
    u_xlat3 = u_xlat3 * u_xlat6;
    u_xlat0.x = u_xlat0.x * u_xlat3;
    u_xlat0.x = u_xlat0.x * _Glow;
    u_xlat0.xyz = u_xlat0.xxx * vs_COLOR0.xyz;
    u_xlat0.xyz = u_xlat0.xyz * vec3(0.550000012, 0.550000012, 0.550000012) + u_xlat1.xyz;
    u_xlat2.xyz = u_xlat0.xyz * vs_COLOR0.www;
    SV_Target0 = u_xlat2;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "STEREO_MULTIVIEW_ON" }
"// 4555 bytes of SPIR-V for Vulkan, which is not text"
}
}
}
}
}