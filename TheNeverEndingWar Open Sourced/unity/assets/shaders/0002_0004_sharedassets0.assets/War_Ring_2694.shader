//////////////////////////////////////////
//
// NOTE: This is *not* a valid shader file
//
///////////////////////////////////////////
Shader "War/Ring" {
Properties {

_Fill ("Fill", Range(0, 1)) = 0.0

_Alpha ("Alpha", Range(0, 1)) = 1.0

}
SubShader {
 Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Overlay" "RenderType" = "Transparent" }
 Pass {
  Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Overlay" "RenderType" = "Transparent" }
 ZTest Always
 ZWrite Off
 Cull Off
  GpuProgramID 27985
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
in highp vec4 in_POSITION0;
in highp vec2 in_TEXCOORD0;
out highp vec2 vs_TEXCOORD0;
vec4 u_xlat0;
vec4 u_xlat1;
void main()
{
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = u_xlat0 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    gl_Position = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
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
uniform 	float _Fill;
uniform 	float _Alpha;
in highp  vec2 vs_TEXCOORD0;
layout(location = 0) out mediump vec4 SV_Target0;
float u_xlat0;
vec4 u_xlat1;
vec2 u_xlat2;
vec2 u_xlat3;
bool u_xlatb3;
vec2 u_xlat6;
bool u_xlatb6;
vec2 u_xlat7;
float u_xlat9;
bool u_xlatb9;
void main()
{
    u_xlat0 = max(abs(vs_TEXCOORD0.y), abs(vs_TEXCOORD0.x));
    u_xlat0 = float(1.0) / u_xlat0;
    u_xlat3.x = min(abs(vs_TEXCOORD0.y), abs(vs_TEXCOORD0.x));
    u_xlat0 = u_xlat0 * u_xlat3.x;
    u_xlat3.x = u_xlat0 * u_xlat0;
    u_xlat6.x = u_xlat3.x * 0.0208350997 + -0.0851330012;
    u_xlat6.x = u_xlat3.x * u_xlat6.x + 0.180141002;
    u_xlat6.x = u_xlat3.x * u_xlat6.x + -0.330299497;
    u_xlat3.x = u_xlat3.x * u_xlat6.x + 0.999866009;
    u_xlat6.x = u_xlat3.x * u_xlat0;
    u_xlat6.x = u_xlat6.x * -2.0 + 1.57079637;
    u_xlatb9 = abs(vs_TEXCOORD0.y)<abs(vs_TEXCOORD0.x);
    u_xlat6.x = u_xlatb9 ? u_xlat6.x : float(0.0);
    u_xlat0 = u_xlat0 * u_xlat3.x + u_xlat6.x;
    u_xlatb3 = vs_TEXCOORD0.y<(-vs_TEXCOORD0.y);
    u_xlat3.x = u_xlatb3 ? -3.14159274 : float(0.0);
    u_xlat0 = u_xlat3.x + u_xlat0;
    u_xlat3.x = min(vs_TEXCOORD0.y, vs_TEXCOORD0.x);
    u_xlatb3 = u_xlat3.x<(-u_xlat3.x);
    u_xlat6.x = max(vs_TEXCOORD0.y, vs_TEXCOORD0.x);
    u_xlatb6 = u_xlat6.x>=(-u_xlat6.x);
    u_xlatb3 = u_xlatb6 && u_xlatb3;
    u_xlat0 = (u_xlatb3) ? (-u_xlat0) : u_xlat0;
    u_xlat3.x = u_xlat0 * 0.159154937;
    u_xlatb6 = u_xlat0<0.0;
    u_xlat0 = u_xlat0 * 0.159154937 + 1.0;
    u_xlat0 = (u_xlatb6) ? u_xlat0 : u_xlat3.x;
    u_xlat3.x = dot(vs_TEXCOORD0.xy, vs_TEXCOORD0.xy);
    u_xlat3.x = sqrt(u_xlat3.x);
    u_xlat6.x = max(u_xlat3.x, 0.100000001);
    u_xlat6.x = 0.00600000005 / u_xlat6.x;
    u_xlat6.x = (-u_xlat6.x) + _Fill;
    u_xlat0 = (-u_xlat6.x) + u_xlat0;
    u_xlat6.x = (-u_xlat6.x) + _Fill;
    u_xlat6.x = float(1.0) / u_xlat6.x;
    u_xlat0 = u_xlat6.x * u_xlat0;
    u_xlat0 = clamp(u_xlat0, 0.0, 1.0);
    u_xlat6.x = u_xlat0 * -2.0 + 3.0;
    u_xlat0 = u_xlat0 * u_xlat0;
    u_xlat0 = (-u_xlat6.x) * u_xlat0 + 1.0;
    u_xlat6.x = dFdx(u_xlat3.x);
    u_xlat9 = dFdy(u_xlat3.x);
    u_xlat3.x = u_xlat3.x + -0.779999971;
    u_xlat6.x = abs(u_xlat9) + abs(u_xlat6.x);
    u_xlat6.x = max(u_xlat6.x, 0.00400000019);
    u_xlat1.xy = (-u_xlat6.xx) + vec2(0.170000002, 0.100000001);
    u_xlat6.xy = u_xlat6.xx + vec2(0.170000002, 0.100000001);
    u_xlat6.xy = (-u_xlat1.xy) + u_xlat6.xy;
    u_xlat6.xy = vec2(1.0, 1.0) / u_xlat6.xy;
    u_xlat1.xz = abs(u_xlat3.xx) + (-u_xlat1.xy);
    u_xlat3.xy = u_xlat6.xy * u_xlat1.xz;
    u_xlat3.xy = clamp(u_xlat3.xy, 0.0, 1.0);
    u_xlat1.xz = u_xlat3.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat3.xy = u_xlat3.xy * u_xlat3.xy;
    u_xlat3.xy = (-u_xlat1.xz) * u_xlat3.xy + vec2(1.0, 1.0);
    u_xlat0 = u_xlat0 * u_xlat3.y;
    u_xlat3.x = u_xlat3.x * 0.550000012;
    u_xlatb6 = _Fill>=0.00100000005;
    u_xlat6.x = u_xlatb6 ? 1.0 : float(0.0);
    u_xlat0 = u_xlat6.x * u_xlat0;
    u_xlat1.x = _Fill * 6.28318548;
    u_xlat2.x = sin(u_xlat1.x);
    u_xlat1.x = cos(u_xlat1.x);
    u_xlat2.y = u_xlat1.x;
    u_xlat1.xz = (-u_xlat2.xy) * vec2(0.779999971, 0.779999971) + vs_TEXCOORD0.xy;
    u_xlat1.x = dot(u_xlat1.xz, u_xlat1.xz);
    u_xlat7.xy = vs_TEXCOORD0.xy + vec2(-0.0, -0.779999971);
    u_xlat1.z = dot(u_xlat7.xy, u_xlat7.xy);
    u_xlat1.xz = sqrt(u_xlat1.xz);
    u_xlat1.x = min(u_xlat1.z, u_xlat1.x);
    u_xlat1.x = (-u_xlat1.y) + u_xlat1.x;
    u_xlat9 = u_xlat6.y * u_xlat1.x;
    u_xlat9 = clamp(u_xlat9, 0.0, 1.0);
    u_xlat1.x = u_xlat9 * -2.0 + 3.0;
    u_xlat9 = u_xlat9 * u_xlat9;
    u_xlat9 = (-u_xlat1.x) * u_xlat9 + 1.0;
    u_xlat6.x = u_xlat6.x * u_xlat9;
    u_xlat0 = max(u_xlat6.x, u_xlat0);
    u_xlat3.x = max(u_xlat0, u_xlat3.x);
    u_xlat1.xyz = vec3(u_xlat0) * vec3(0.970000029, 0.970000029, 0.970000029) + vec3(0.0299999993, 0.0299999993, 0.0299999993);
    u_xlat1.w = u_xlat3.x * _Alpha;
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
"// 3903 bytes of SPIR-V for Vulkan, which is not text"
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
	UNITY_UNIFORM vec3 Xhlslcc_UnusedXunity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
in highp vec4 in_POSITION0;
in highp vec2 in_TEXCOORD0;
out highp vec2 vs_TEXCOORD0;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
int u_xlati1;
vec4 u_xlat2;
void main()
{
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = u_xlat0 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlati1 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat2 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati1 + 1)];
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati1] * u_xlat0.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati1 + 2)] * u_xlat0.zzzz + u_xlat2;
    gl_Position = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati1 + 3)] * u_xlat0.wwww + u_xlat2;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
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
uniform 	float _Fill;
uniform 	float _Alpha;
in highp  vec2 vs_TEXCOORD0;
layout(location = 0) out mediump vec4 SV_Target0;
float u_xlat0;
vec4 u_xlat1;
vec2 u_xlat2;
vec2 u_xlat3;
bool u_xlatb3;
vec2 u_xlat6;
bool u_xlatb6;
vec2 u_xlat7;
float u_xlat9;
bool u_xlatb9;
void main()
{
    u_xlat0 = max(abs(vs_TEXCOORD0.y), abs(vs_TEXCOORD0.x));
    u_xlat0 = float(1.0) / u_xlat0;
    u_xlat3.x = min(abs(vs_TEXCOORD0.y), abs(vs_TEXCOORD0.x));
    u_xlat0 = u_xlat0 * u_xlat3.x;
    u_xlat3.x = u_xlat0 * u_xlat0;
    u_xlat6.x = u_xlat3.x * 0.0208350997 + -0.0851330012;
    u_xlat6.x = u_xlat3.x * u_xlat6.x + 0.180141002;
    u_xlat6.x = u_xlat3.x * u_xlat6.x + -0.330299497;
    u_xlat3.x = u_xlat3.x * u_xlat6.x + 0.999866009;
    u_xlat6.x = u_xlat3.x * u_xlat0;
    u_xlat6.x = u_xlat6.x * -2.0 + 1.57079637;
    u_xlatb9 = abs(vs_TEXCOORD0.y)<abs(vs_TEXCOORD0.x);
    u_xlat6.x = u_xlatb9 ? u_xlat6.x : float(0.0);
    u_xlat0 = u_xlat0 * u_xlat3.x + u_xlat6.x;
    u_xlatb3 = vs_TEXCOORD0.y<(-vs_TEXCOORD0.y);
    u_xlat3.x = u_xlatb3 ? -3.14159274 : float(0.0);
    u_xlat0 = u_xlat3.x + u_xlat0;
    u_xlat3.x = min(vs_TEXCOORD0.y, vs_TEXCOORD0.x);
    u_xlatb3 = u_xlat3.x<(-u_xlat3.x);
    u_xlat6.x = max(vs_TEXCOORD0.y, vs_TEXCOORD0.x);
    u_xlatb6 = u_xlat6.x>=(-u_xlat6.x);
    u_xlatb3 = u_xlatb6 && u_xlatb3;
    u_xlat0 = (u_xlatb3) ? (-u_xlat0) : u_xlat0;
    u_xlat3.x = u_xlat0 * 0.159154937;
    u_xlatb6 = u_xlat0<0.0;
    u_xlat0 = u_xlat0 * 0.159154937 + 1.0;
    u_xlat0 = (u_xlatb6) ? u_xlat0 : u_xlat3.x;
    u_xlat3.x = dot(vs_TEXCOORD0.xy, vs_TEXCOORD0.xy);
    u_xlat3.x = sqrt(u_xlat3.x);
    u_xlat6.x = max(u_xlat3.x, 0.100000001);
    u_xlat6.x = 0.00600000005 / u_xlat6.x;
    u_xlat6.x = (-u_xlat6.x) + _Fill;
    u_xlat0 = (-u_xlat6.x) + u_xlat0;
    u_xlat6.x = (-u_xlat6.x) + _Fill;
    u_xlat6.x = float(1.0) / u_xlat6.x;
    u_xlat0 = u_xlat6.x * u_xlat0;
    u_xlat0 = clamp(u_xlat0, 0.0, 1.0);
    u_xlat6.x = u_xlat0 * -2.0 + 3.0;
    u_xlat0 = u_xlat0 * u_xlat0;
    u_xlat0 = (-u_xlat6.x) * u_xlat0 + 1.0;
    u_xlat6.x = dFdx(u_xlat3.x);
    u_xlat9 = dFdy(u_xlat3.x);
    u_xlat3.x = u_xlat3.x + -0.779999971;
    u_xlat6.x = abs(u_xlat9) + abs(u_xlat6.x);
    u_xlat6.x = max(u_xlat6.x, 0.00400000019);
    u_xlat1.xy = (-u_xlat6.xx) + vec2(0.170000002, 0.100000001);
    u_xlat6.xy = u_xlat6.xx + vec2(0.170000002, 0.100000001);
    u_xlat6.xy = (-u_xlat1.xy) + u_xlat6.xy;
    u_xlat6.xy = vec2(1.0, 1.0) / u_xlat6.xy;
    u_xlat1.xz = abs(u_xlat3.xx) + (-u_xlat1.xy);
    u_xlat3.xy = u_xlat6.xy * u_xlat1.xz;
    u_xlat3.xy = clamp(u_xlat3.xy, 0.0, 1.0);
    u_xlat1.xz = u_xlat3.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat3.xy = u_xlat3.xy * u_xlat3.xy;
    u_xlat3.xy = (-u_xlat1.xz) * u_xlat3.xy + vec2(1.0, 1.0);
    u_xlat0 = u_xlat0 * u_xlat3.y;
    u_xlat3.x = u_xlat3.x * 0.550000012;
    u_xlatb6 = _Fill>=0.00100000005;
    u_xlat6.x = u_xlatb6 ? 1.0 : float(0.0);
    u_xlat0 = u_xlat6.x * u_xlat0;
    u_xlat1.x = _Fill * 6.28318548;
    u_xlat2.x = sin(u_xlat1.x);
    u_xlat1.x = cos(u_xlat1.x);
    u_xlat2.y = u_xlat1.x;
    u_xlat1.xz = (-u_xlat2.xy) * vec2(0.779999971, 0.779999971) + vs_TEXCOORD0.xy;
    u_xlat1.x = dot(u_xlat1.xz, u_xlat1.xz);
    u_xlat7.xy = vs_TEXCOORD0.xy + vec2(-0.0, -0.779999971);
    u_xlat1.z = dot(u_xlat7.xy, u_xlat7.xy);
    u_xlat1.xz = sqrt(u_xlat1.xz);
    u_xlat1.x = min(u_xlat1.z, u_xlat1.x);
    u_xlat1.x = (-u_xlat1.y) + u_xlat1.x;
    u_xlat9 = u_xlat6.y * u_xlat1.x;
    u_xlat9 = clamp(u_xlat9, 0.0, 1.0);
    u_xlat1.x = u_xlat9 * -2.0 + 3.0;
    u_xlat9 = u_xlat9 * u_xlat9;
    u_xlat9 = (-u_xlat1.x) * u_xlat9 + 1.0;
    u_xlat6.x = u_xlat6.x * u_xlat9;
    u_xlat0 = max(u_xlat6.x, u_xlat0);
    u_xlat3.x = max(u_xlat0, u_xlat3.x);
    u_xlat1.xyz = vec3(u_xlat0) * vec3(0.970000029, 0.970000029, 0.970000029) + vec3(0.0299999993, 0.0299999993, 0.0299999993);
    u_xlat1.w = u_xlat3.x * _Alpha;
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "STEREO_MULTIVIEW_ON" }
"// 4208 bytes of SPIR-V for Vulkan, which is not text"
}
}
}
}
}