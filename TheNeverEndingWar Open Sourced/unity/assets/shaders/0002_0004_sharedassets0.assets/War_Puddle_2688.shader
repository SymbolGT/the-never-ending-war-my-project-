//////////////////////////////////////////
//
// NOTE: This is *not* a valid shader file
//
///////////////////////////////////////////
Shader "War/Puddle" {
Properties {

_Ripple ("Ripples", 2D) = "black" { }

_Deep ("Water", Color) = (0.085,0.078,0.066,1)

_SkyLevel ("Sky Brightness", Range(0, 2)) = 0.949999988079071

_Opacity ("Opacity", Range(0, 1)) = 0.800000011920929

_Size ("Ripple Size", Float) = 1.600000023841858

_Strength ("Ripple Strength", Range(0, 2)) = 1.2999999523162842

}
SubShader {
 Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent-60" "RenderType" = "Transparent" }
 Pass {
  Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent-60" "RenderType" = "Transparent" }
 ZWrite Off
 Offset -1.0, -1.0
  GpuProgramID 29073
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
uniform 	float _Size;
in highp vec4 in_POSITION0;
in mediump vec4 in_COLOR0;
out highp vec4 vs_TEXCOORD0;
out highp vec3 vs_TEXCOORD1;
out mediump float vs_TEXCOORD2;
vec4 u_xlat0;
vec4 u_xlat1;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    gl_Position = u_xlat1 + hlslcc_mtx4x4unity_MatrixVP[3];
    u_xlat1.x = _Size * 1.37;
    u_xlat0.w = (-u_xlat0.x);
    u_xlat1.xy = u_xlat0.zw / u_xlat1.xx;
    vs_TEXCOORD0.zw = u_xlat1.xy + vec2(0.370000005, 0.370000005);
    vs_TEXCOORD0.xy = u_xlat0.xz / vec2(vec2(_Size, _Size));
    vs_TEXCOORD1.xyz = (-u_xlat0.xyz) + _WorldSpaceCameraPos.xyz;
    vs_TEXCOORD2 = in_COLOR0.x;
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
uniform 	mediump vec4 unity_FogColor;
uniform 	mediump vec4 _Deep;
uniform 	float _SkyLevel;
uniform 	float _Opacity;
uniform 	float _Strength;
UNITY_LOCATION(0) uniform mediump sampler2D _Ripple;
in highp  vec4 vs_TEXCOORD0;
in highp  vec3 vs_TEXCOORD1;
in mediump  float vs_TEXCOORD2;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
vec4 u_xlat1;
mediump vec4 u_xlat16_1;
vec3 u_xlat2;
mediump float u_xlat16_3;
vec3 u_xlat4;
mediump float u_xlat16_7;
float u_xlat8;
float u_xlat12;
float u_xlat13;
void main()
{
    u_xlat16_0 = texture(_Ripple, vs_TEXCOORD0.zw);
    u_xlat12 = _Time.y * 1.04999995 + u_xlat16_0.w;
    u_xlat12 = fract(u_xlat12);
    u_xlat1.x = u_xlat12 + u_xlat16_0.x;
    u_xlat12 = (-u_xlat12) + 1.0;
    u_xlat0.x = u_xlat16_0.x * u_xlat12;
    u_xlat4.xy = u_xlat16_0.yz * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
    u_xlat12 = u_xlat1.x + -1.0;
    u_xlat12 = u_xlat12 * 9.0;
    u_xlat12 = max(u_xlat12, 0.0);
    u_xlat12 = min(u_xlat12, 3.0);
    u_xlat12 = u_xlat12 * 3.14159274;
    u_xlat12 = sin(u_xlat12);
    u_xlat4.xy = vec2(u_xlat12) * u_xlat4.xy;
    u_xlat0.xy = u_xlat0.xx * u_xlat4.xy;
    u_xlat16_1 = texture(_Ripple, vs_TEXCOORD0.xy);
    u_xlat8 = _Time.y * 1.25 + u_xlat16_1.w;
    u_xlat8 = fract(u_xlat8);
    u_xlat12 = u_xlat8 + u_xlat16_1.x;
    u_xlat8 = (-u_xlat8) + 1.0;
    u_xlat8 = u_xlat16_1.x * u_xlat8;
    u_xlat1.xy = u_xlat16_1.yz * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
    u_xlat12 = u_xlat12 + -1.0;
    u_xlat12 = u_xlat12 * 9.0;
    u_xlat12 = max(u_xlat12, 0.0);
    u_xlat12 = min(u_xlat12, 3.0);
    u_xlat12 = u_xlat12 * 3.14159274;
    u_xlat12 = sin(u_xlat12);
    u_xlat1.xy = vec2(u_xlat12) * u_xlat1.xy;
    u_xlat0.xy = u_xlat1.xy * vec2(u_xlat8) + u_xlat0.xy;
    u_xlat0.xz = u_xlat0.xy * vec2(vec2(_Strength, _Strength));
    u_xlat12 = dot(vs_TEXCOORD1.xyz, vs_TEXCOORD1.xyz);
    u_xlat12 = inversesqrt(u_xlat12);
    u_xlat1.xy = vs_TEXCOORD1.xz * vec2(u_xlat12) + vec2(0.00100000005, 0.00100000005);
    u_xlat2.xyz = vec3(u_xlat12) * vs_TEXCOORD1.xyz;
    u_xlat12 = dot(u_xlat1.xy, u_xlat1.xy);
    u_xlat12 = inversesqrt(u_xlat12);
    u_xlat1.xy = vec2(u_xlat12) * u_xlat1.xy;
    u_xlat12 = dot(u_xlat0.xz, u_xlat1.xy);
    u_xlat12 = u_xlat12 + -0.119999997;
    u_xlat12 = clamp(u_xlat12, 0.0, 1.0);
    u_xlat0.y = 2.20000005;
    u_xlat1.x = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat1.x = inversesqrt(u_xlat1.x);
    u_xlat0.xyz = u_xlat0.xyz * u_xlat1.xxx;
    u_xlat1.x = dot((-u_xlat2.xyz), u_xlat0.xyz);
    u_xlat1.x = u_xlat1.x + u_xlat1.x;
    u_xlat1.x = u_xlat0.y * (-u_xlat1.x) + (-u_xlat2.y);
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat0.x = dot(u_xlat2.xyz, u_xlat0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.x = (-u_xlat0.x) + 1.0;
    u_xlat4.x = u_xlat1.x * -0.279999971 + 1.0;
    u_xlat1.xyz = unity_FogColor.xyz * vec3(_SkyLevel);
    u_xlat2.xyz = u_xlat4.xxx * u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz * u_xlat4.xxx + (-_Deep.xyz);
    u_xlat4.xyz = vec3(u_xlat12) * u_xlat2.xyz;
    u_xlat13 = u_xlat0.x * u_xlat0.x;
    u_xlat13 = u_xlat13 * u_xlat13;
    u_xlat0.x = u_xlat0.x * u_xlat13;
    u_xlat0.x = u_xlat0.x * 0.949999988 + 0.0500000007;
    u_xlat13 = u_xlat0.x * 1.60000002 + 0.0799999982;
    u_xlat0.x = u_xlat0.x * 0.300000012 + _Opacity;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat13 = min(u_xlat13, 1.0);
    u_xlat1.xyz = vec3(u_xlat13) * u_xlat1.xyz + _Deep.xyz;
    u_xlat1.xyz = u_xlat4.xyz * vec3(0.699999988, 0.699999988, 0.699999988) + u_xlat1.xyz;
    u_xlat16_3 = vs_TEXCOORD2 * vs_TEXCOORD2;
    u_xlat16_7 = (-vs_TEXCOORD2) * 2.0 + 3.0;
    u_xlat16_3 = u_xlat16_7 * u_xlat16_3;
    u_xlat1.w = u_xlat0.x * u_xlat16_3;
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
"// 4101 bytes of SPIR-V for Vulkan, which is not text"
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
uniform 	float _Size;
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
in mediump vec4 in_COLOR0;
out highp vec4 vs_TEXCOORD0;
out highp vec3 vs_TEXCOORD1;
out mediump float vs_TEXCOORD2;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec2 u_xlat1;
int u_xlati1;
vec4 u_xlat2;
uint u_xlatu9;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlati1 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat2 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati1 + 1)];
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati1] * u_xlat0.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati1 + 2)] * u_xlat0.zzzz + u_xlat2;
    gl_Position = u_xlat2 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati1 + 3)];
    u_xlat1.x = _Size * 1.37;
    u_xlat0.w = (-u_xlat0.x);
    u_xlat1.xy = u_xlat0.zw / u_xlat1.xx;
    vs_TEXCOORD0.zw = u_xlat1.xy + vec2(0.370000005, 0.370000005);
    vs_TEXCOORD0.xy = u_xlat0.xz / vec2(vec2(_Size, _Size));
    u_xlatu9 = gl_ViewID_OVR;
    vs_TEXCOORD1.xyz = (-u_xlat0.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu9)].xyz;
    vs_TEXCOORD2 = in_COLOR0.x;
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
uniform 	mediump vec4 unity_FogColor;
uniform 	mediump vec4 _Deep;
uniform 	float _SkyLevel;
uniform 	float _Opacity;
uniform 	float _Strength;
UNITY_LOCATION(0) uniform mediump sampler2D _Ripple;
in highp  vec4 vs_TEXCOORD0;
in highp  vec3 vs_TEXCOORD1;
in mediump  float vs_TEXCOORD2;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
vec4 u_xlat1;
mediump vec4 u_xlat16_1;
vec3 u_xlat2;
mediump float u_xlat16_3;
vec3 u_xlat4;
mediump float u_xlat16_7;
float u_xlat8;
float u_xlat12;
float u_xlat13;
void main()
{
    u_xlat16_0 = texture(_Ripple, vs_TEXCOORD0.zw);
    u_xlat12 = _Time.y * 1.04999995 + u_xlat16_0.w;
    u_xlat12 = fract(u_xlat12);
    u_xlat1.x = u_xlat12 + u_xlat16_0.x;
    u_xlat12 = (-u_xlat12) + 1.0;
    u_xlat0.x = u_xlat16_0.x * u_xlat12;
    u_xlat4.xy = u_xlat16_0.yz * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
    u_xlat12 = u_xlat1.x + -1.0;
    u_xlat12 = u_xlat12 * 9.0;
    u_xlat12 = max(u_xlat12, 0.0);
    u_xlat12 = min(u_xlat12, 3.0);
    u_xlat12 = u_xlat12 * 3.14159274;
    u_xlat12 = sin(u_xlat12);
    u_xlat4.xy = vec2(u_xlat12) * u_xlat4.xy;
    u_xlat0.xy = u_xlat0.xx * u_xlat4.xy;
    u_xlat16_1 = texture(_Ripple, vs_TEXCOORD0.xy);
    u_xlat8 = _Time.y * 1.25 + u_xlat16_1.w;
    u_xlat8 = fract(u_xlat8);
    u_xlat12 = u_xlat8 + u_xlat16_1.x;
    u_xlat8 = (-u_xlat8) + 1.0;
    u_xlat8 = u_xlat16_1.x * u_xlat8;
    u_xlat1.xy = u_xlat16_1.yz * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
    u_xlat12 = u_xlat12 + -1.0;
    u_xlat12 = u_xlat12 * 9.0;
    u_xlat12 = max(u_xlat12, 0.0);
    u_xlat12 = min(u_xlat12, 3.0);
    u_xlat12 = u_xlat12 * 3.14159274;
    u_xlat12 = sin(u_xlat12);
    u_xlat1.xy = vec2(u_xlat12) * u_xlat1.xy;
    u_xlat0.xy = u_xlat1.xy * vec2(u_xlat8) + u_xlat0.xy;
    u_xlat0.xz = u_xlat0.xy * vec2(vec2(_Strength, _Strength));
    u_xlat12 = dot(vs_TEXCOORD1.xyz, vs_TEXCOORD1.xyz);
    u_xlat12 = inversesqrt(u_xlat12);
    u_xlat1.xy = vs_TEXCOORD1.xz * vec2(u_xlat12) + vec2(0.00100000005, 0.00100000005);
    u_xlat2.xyz = vec3(u_xlat12) * vs_TEXCOORD1.xyz;
    u_xlat12 = dot(u_xlat1.xy, u_xlat1.xy);
    u_xlat12 = inversesqrt(u_xlat12);
    u_xlat1.xy = vec2(u_xlat12) * u_xlat1.xy;
    u_xlat12 = dot(u_xlat0.xz, u_xlat1.xy);
    u_xlat12 = u_xlat12 + -0.119999997;
    u_xlat12 = clamp(u_xlat12, 0.0, 1.0);
    u_xlat0.y = 2.20000005;
    u_xlat1.x = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat1.x = inversesqrt(u_xlat1.x);
    u_xlat0.xyz = u_xlat0.xyz * u_xlat1.xxx;
    u_xlat1.x = dot((-u_xlat2.xyz), u_xlat0.xyz);
    u_xlat1.x = u_xlat1.x + u_xlat1.x;
    u_xlat1.x = u_xlat0.y * (-u_xlat1.x) + (-u_xlat2.y);
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat0.x = dot(u_xlat2.xyz, u_xlat0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.x = (-u_xlat0.x) + 1.0;
    u_xlat4.x = u_xlat1.x * -0.279999971 + 1.0;
    u_xlat1.xyz = unity_FogColor.xyz * vec3(_SkyLevel);
    u_xlat2.xyz = u_xlat4.xxx * u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz * u_xlat4.xxx + (-_Deep.xyz);
    u_xlat4.xyz = vec3(u_xlat12) * u_xlat2.xyz;
    u_xlat13 = u_xlat0.x * u_xlat0.x;
    u_xlat13 = u_xlat13 * u_xlat13;
    u_xlat0.x = u_xlat0.x * u_xlat13;
    u_xlat0.x = u_xlat0.x * 0.949999988 + 0.0500000007;
    u_xlat13 = u_xlat0.x * 1.60000002 + 0.0799999982;
    u_xlat0.x = u_xlat0.x * 0.300000012 + _Opacity;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat13 = min(u_xlat13, 1.0);
    u_xlat1.xyz = vec3(u_xlat13) * u_xlat1.xyz + _Deep.xyz;
    u_xlat1.xyz = u_xlat4.xyz * vec3(0.699999988, 0.699999988, 0.699999988) + u_xlat1.xyz;
    u_xlat16_3 = vs_TEXCOORD2 * vs_TEXCOORD2;
    u_xlat16_7 = (-vs_TEXCOORD2) * 2.0 + 3.0;
    u_xlat16_3 = u_xlat16_7 * u_xlat16_3;
    u_xlat1.w = u_xlat0.x * u_xlat16_3;
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "STEREO_MULTIVIEW_ON" }
"// 4429 bytes of SPIR-V for Vulkan, which is not text"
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
uniform 	vec3 _WorldSpaceCameraPos;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 unity_FogParams;
uniform 	float _Size;
in highp vec4 in_POSITION0;
in mediump vec4 in_COLOR0;
out highp vec4 vs_TEXCOORD0;
out highp vec3 vs_TEXCOORD1;
out mediump float vs_TEXCOORD2;
out highp float vs_TEXCOORD3;
vec4 u_xlat0;
vec4 u_xlat1;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_MatrixVP[3];
    gl_Position = u_xlat1;
    u_xlat1.x = u_xlat1.z * unity_FogParams.x;
    u_xlat1.x = u_xlat1.x * (-u_xlat1.x);
    vs_TEXCOORD3 = exp2(u_xlat1.x);
    u_xlat1.x = _Size * 1.37;
    u_xlat0.w = (-u_xlat0.x);
    u_xlat1.xy = u_xlat0.zw / u_xlat1.xx;
    vs_TEXCOORD0.zw = u_xlat1.xy + vec2(0.370000005, 0.370000005);
    vs_TEXCOORD0.xy = u_xlat0.xz / vec2(vec2(_Size, _Size));
    vs_TEXCOORD1.xyz = (-u_xlat0.xyz) + _WorldSpaceCameraPos.xyz;
    vs_TEXCOORD2 = in_COLOR0.x;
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
uniform 	mediump vec4 unity_FogColor;
uniform 	mediump vec4 _Deep;
uniform 	float _SkyLevel;
uniform 	float _Opacity;
uniform 	float _Strength;
UNITY_LOCATION(0) uniform mediump sampler2D _Ripple;
in highp  vec4 vs_TEXCOORD0;
in highp  vec3 vs_TEXCOORD1;
in mediump  float vs_TEXCOORD2;
in highp  float vs_TEXCOORD3;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
vec4 u_xlat1;
mediump vec4 u_xlat16_1;
vec3 u_xlat2;
mediump float u_xlat16_3;
vec3 u_xlat4;
mediump float u_xlat16_7;
float u_xlat8;
float u_xlat12;
float u_xlat13;
void main()
{
    u_xlat16_0 = texture(_Ripple, vs_TEXCOORD0.zw);
    u_xlat12 = _Time.y * 1.04999995 + u_xlat16_0.w;
    u_xlat12 = fract(u_xlat12);
    u_xlat1.x = u_xlat12 + u_xlat16_0.x;
    u_xlat12 = (-u_xlat12) + 1.0;
    u_xlat0.x = u_xlat16_0.x * u_xlat12;
    u_xlat4.xy = u_xlat16_0.yz * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
    u_xlat12 = u_xlat1.x + -1.0;
    u_xlat12 = u_xlat12 * 9.0;
    u_xlat12 = max(u_xlat12, 0.0);
    u_xlat12 = min(u_xlat12, 3.0);
    u_xlat12 = u_xlat12 * 3.14159274;
    u_xlat12 = sin(u_xlat12);
    u_xlat4.xy = vec2(u_xlat12) * u_xlat4.xy;
    u_xlat0.xy = u_xlat0.xx * u_xlat4.xy;
    u_xlat16_1 = texture(_Ripple, vs_TEXCOORD0.xy);
    u_xlat8 = _Time.y * 1.25 + u_xlat16_1.w;
    u_xlat8 = fract(u_xlat8);
    u_xlat12 = u_xlat8 + u_xlat16_1.x;
    u_xlat8 = (-u_xlat8) + 1.0;
    u_xlat8 = u_xlat16_1.x * u_xlat8;
    u_xlat1.xy = u_xlat16_1.yz * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
    u_xlat12 = u_xlat12 + -1.0;
    u_xlat12 = u_xlat12 * 9.0;
    u_xlat12 = max(u_xlat12, 0.0);
    u_xlat12 = min(u_xlat12, 3.0);
    u_xlat12 = u_xlat12 * 3.14159274;
    u_xlat12 = sin(u_xlat12);
    u_xlat1.xy = vec2(u_xlat12) * u_xlat1.xy;
    u_xlat0.xy = u_xlat1.xy * vec2(u_xlat8) + u_xlat0.xy;
    u_xlat0.xz = u_xlat0.xy * vec2(vec2(_Strength, _Strength));
    u_xlat12 = dot(vs_TEXCOORD1.xyz, vs_TEXCOORD1.xyz);
    u_xlat12 = inversesqrt(u_xlat12);
    u_xlat1.xy = vs_TEXCOORD1.xz * vec2(u_xlat12) + vec2(0.00100000005, 0.00100000005);
    u_xlat2.xyz = vec3(u_xlat12) * vs_TEXCOORD1.xyz;
    u_xlat12 = dot(u_xlat1.xy, u_xlat1.xy);
    u_xlat12 = inversesqrt(u_xlat12);
    u_xlat1.xy = vec2(u_xlat12) * u_xlat1.xy;
    u_xlat12 = dot(u_xlat0.xz, u_xlat1.xy);
    u_xlat12 = u_xlat12 + -0.119999997;
    u_xlat12 = clamp(u_xlat12, 0.0, 1.0);
    u_xlat0.y = 2.20000005;
    u_xlat1.x = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat1.x = inversesqrt(u_xlat1.x);
    u_xlat0.xyz = u_xlat0.xyz * u_xlat1.xxx;
    u_xlat1.x = dot((-u_xlat2.xyz), u_xlat0.xyz);
    u_xlat1.x = u_xlat1.x + u_xlat1.x;
    u_xlat1.x = u_xlat0.y * (-u_xlat1.x) + (-u_xlat2.y);
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat0.x = dot(u_xlat2.xyz, u_xlat0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.x = (-u_xlat0.x) + 1.0;
    u_xlat4.x = u_xlat1.x * -0.279999971 + 1.0;
    u_xlat1.xyz = unity_FogColor.xyz * vec3(_SkyLevel);
    u_xlat2.xyz = u_xlat4.xxx * u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz * u_xlat4.xxx + (-_Deep.xyz);
    u_xlat4.xyz = vec3(u_xlat12) * u_xlat2.xyz;
    u_xlat13 = u_xlat0.x * u_xlat0.x;
    u_xlat13 = u_xlat13 * u_xlat13;
    u_xlat0.x = u_xlat0.x * u_xlat13;
    u_xlat0.x = u_xlat0.x * 0.949999988 + 0.0500000007;
    u_xlat13 = u_xlat0.x * 1.60000002 + 0.0799999982;
    u_xlat0.x = u_xlat0.x * 0.300000012 + _Opacity;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat13 = min(u_xlat13, 1.0);
    u_xlat1.xyz = vec3(u_xlat13) * u_xlat1.xyz + _Deep.xyz;
    u_xlat4.xyz = u_xlat4.xyz * vec3(0.699999988, 0.699999988, 0.699999988) + u_xlat1.xyz;
    u_xlat4.xyz = u_xlat4.xyz + (-unity_FogColor.xyz);
    u_xlat1.x = vs_TEXCOORD3;
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat1.xyz = u_xlat1.xxx * u_xlat4.xyz + unity_FogColor.xyz;
    u_xlat16_3 = vs_TEXCOORD2 * vs_TEXCOORD2;
    u_xlat16_7 = (-vs_TEXCOORD2) * 2.0 + 3.0;
    u_xlat16_3 = u_xlat16_7 * u_xlat16_3;
    u_xlat1.w = u_xlat0.x * u_xlat16_3;
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "FOG_EXP2" }
"// 4576 bytes of SPIR-V for Vulkan, which is not text"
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
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 unity_FogParams;
uniform 	float _Size;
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
in mediump vec4 in_COLOR0;
out highp vec4 vs_TEXCOORD0;
out highp vec3 vs_TEXCOORD1;
out mediump float vs_TEXCOORD2;
out highp float vs_TEXCOORD3;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec4 u_xlat1;
int u_xlati1;
vec4 u_xlat2;
uint u_xlatu9;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlati1 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat2 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati1 + 1)];
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati1] * u_xlat0.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati1 + 2)] * u_xlat0.zzzz + u_xlat2;
    u_xlat1 = u_xlat2 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati1 + 3)];
    gl_Position = u_xlat1;
    u_xlat1.x = u_xlat1.z * unity_FogParams.x;
    u_xlat1.x = u_xlat1.x * (-u_xlat1.x);
    vs_TEXCOORD3 = exp2(u_xlat1.x);
    u_xlat1.x = _Size * 1.37;
    u_xlat0.w = (-u_xlat0.x);
    u_xlat1.xy = u_xlat0.zw / u_xlat1.xx;
    vs_TEXCOORD0.zw = u_xlat1.xy + vec2(0.370000005, 0.370000005);
    vs_TEXCOORD0.xy = u_xlat0.xz / vec2(vec2(_Size, _Size));
    u_xlatu9 = gl_ViewID_OVR;
    vs_TEXCOORD1.xyz = (-u_xlat0.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu9)].xyz;
    vs_TEXCOORD2 = in_COLOR0.x;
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
uniform 	mediump vec4 unity_FogColor;
uniform 	mediump vec4 _Deep;
uniform 	float _SkyLevel;
uniform 	float _Opacity;
uniform 	float _Strength;
UNITY_LOCATION(0) uniform mediump sampler2D _Ripple;
in highp  vec4 vs_TEXCOORD0;
in highp  vec3 vs_TEXCOORD1;
in mediump  float vs_TEXCOORD2;
in highp  float vs_TEXCOORD3;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
vec4 u_xlat1;
mediump vec4 u_xlat16_1;
vec3 u_xlat2;
mediump float u_xlat16_3;
vec3 u_xlat4;
mediump float u_xlat16_7;
float u_xlat8;
float u_xlat12;
float u_xlat13;
void main()
{
    u_xlat16_0 = texture(_Ripple, vs_TEXCOORD0.zw);
    u_xlat12 = _Time.y * 1.04999995 + u_xlat16_0.w;
    u_xlat12 = fract(u_xlat12);
    u_xlat1.x = u_xlat12 + u_xlat16_0.x;
    u_xlat12 = (-u_xlat12) + 1.0;
    u_xlat0.x = u_xlat16_0.x * u_xlat12;
    u_xlat4.xy = u_xlat16_0.yz * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
    u_xlat12 = u_xlat1.x + -1.0;
    u_xlat12 = u_xlat12 * 9.0;
    u_xlat12 = max(u_xlat12, 0.0);
    u_xlat12 = min(u_xlat12, 3.0);
    u_xlat12 = u_xlat12 * 3.14159274;
    u_xlat12 = sin(u_xlat12);
    u_xlat4.xy = vec2(u_xlat12) * u_xlat4.xy;
    u_xlat0.xy = u_xlat0.xx * u_xlat4.xy;
    u_xlat16_1 = texture(_Ripple, vs_TEXCOORD0.xy);
    u_xlat8 = _Time.y * 1.25 + u_xlat16_1.w;
    u_xlat8 = fract(u_xlat8);
    u_xlat12 = u_xlat8 + u_xlat16_1.x;
    u_xlat8 = (-u_xlat8) + 1.0;
    u_xlat8 = u_xlat16_1.x * u_xlat8;
    u_xlat1.xy = u_xlat16_1.yz * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
    u_xlat12 = u_xlat12 + -1.0;
    u_xlat12 = u_xlat12 * 9.0;
    u_xlat12 = max(u_xlat12, 0.0);
    u_xlat12 = min(u_xlat12, 3.0);
    u_xlat12 = u_xlat12 * 3.14159274;
    u_xlat12 = sin(u_xlat12);
    u_xlat1.xy = vec2(u_xlat12) * u_xlat1.xy;
    u_xlat0.xy = u_xlat1.xy * vec2(u_xlat8) + u_xlat0.xy;
    u_xlat0.xz = u_xlat0.xy * vec2(vec2(_Strength, _Strength));
    u_xlat12 = dot(vs_TEXCOORD1.xyz, vs_TEXCOORD1.xyz);
    u_xlat12 = inversesqrt(u_xlat12);
    u_xlat1.xy = vs_TEXCOORD1.xz * vec2(u_xlat12) + vec2(0.00100000005, 0.00100000005);
    u_xlat2.xyz = vec3(u_xlat12) * vs_TEXCOORD1.xyz;
    u_xlat12 = dot(u_xlat1.xy, u_xlat1.xy);
    u_xlat12 = inversesqrt(u_xlat12);
    u_xlat1.xy = vec2(u_xlat12) * u_xlat1.xy;
    u_xlat12 = dot(u_xlat0.xz, u_xlat1.xy);
    u_xlat12 = u_xlat12 + -0.119999997;
    u_xlat12 = clamp(u_xlat12, 0.0, 1.0);
    u_xlat0.y = 2.20000005;
    u_xlat1.x = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat1.x = inversesqrt(u_xlat1.x);
    u_xlat0.xyz = u_xlat0.xyz * u_xlat1.xxx;
    u_xlat1.x = dot((-u_xlat2.xyz), u_xlat0.xyz);
    u_xlat1.x = u_xlat1.x + u_xlat1.x;
    u_xlat1.x = u_xlat0.y * (-u_xlat1.x) + (-u_xlat2.y);
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat0.x = dot(u_xlat2.xyz, u_xlat0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.x = (-u_xlat0.x) + 1.0;
    u_xlat4.x = u_xlat1.x * -0.279999971 + 1.0;
    u_xlat1.xyz = unity_FogColor.xyz * vec3(_SkyLevel);
    u_xlat2.xyz = u_xlat4.xxx * u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz * u_xlat4.xxx + (-_Deep.xyz);
    u_xlat4.xyz = vec3(u_xlat12) * u_xlat2.xyz;
    u_xlat13 = u_xlat0.x * u_xlat0.x;
    u_xlat13 = u_xlat13 * u_xlat13;
    u_xlat0.x = u_xlat0.x * u_xlat13;
    u_xlat0.x = u_xlat0.x * 0.949999988 + 0.0500000007;
    u_xlat13 = u_xlat0.x * 1.60000002 + 0.0799999982;
    u_xlat0.x = u_xlat0.x * 0.300000012 + _Opacity;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat13 = min(u_xlat13, 1.0);
    u_xlat1.xyz = vec3(u_xlat13) * u_xlat1.xyz + _Deep.xyz;
    u_xlat4.xyz = u_xlat4.xyz * vec3(0.699999988, 0.699999988, 0.699999988) + u_xlat1.xyz;
    u_xlat4.xyz = u_xlat4.xyz + (-unity_FogColor.xyz);
    u_xlat1.x = vs_TEXCOORD3;
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat1.xyz = u_xlat1.xxx * u_xlat4.xyz + unity_FogColor.xyz;
    u_xlat16_3 = vs_TEXCOORD2 * vs_TEXCOORD2;
    u_xlat16_7 = (-vs_TEXCOORD2) * 2.0 + 3.0;
    u_xlat16_3 = u_xlat16_7 * u_xlat16_3;
    u_xlat1.w = u_xlat0.x * u_xlat16_3;
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "FOG_EXP2" "STEREO_MULTIVIEW_ON" }
"// 4920 bytes of SPIR-V for Vulkan, which is not text"
}
}
}
}
}