//////////////////////////////////////////
//
// NOTE: This is *not* a valid shader file
//
///////////////////////////////////////////
Shader "War/Billow" {
Properties {

_MainTex ("Sheet", 2D) = "black" { }

_Color ("Color", Color) = (1,1,1,1)

_Fire ("Fire", Range(0, 4)) = 1.0

_NearFade ("Near Fade", Range(0.01, 4)) = 0.800000011920929

_Light ("Light", Range(0, 1)) = 0.8500000238418579

_Haze ("Haze", Range(0, 1)) = 1.0

}
SubShader {
 Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
 Pass {
  Tags { "IGNOREPROJECTOR" = "true" "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
 ZWrite Off
 Cull Off
  GpuProgramID 16005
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
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	mediump vec4 _Color;
uniform 	mediump vec4 _LightColor0;
uniform 	float _NearFade;
uniform 	float _Light;
in highp vec4 in_POSITION0;
in mediump vec4 in_COLOR0;
in highp vec4 in_TEXCOORD0;
in highp float in_TEXCOORD1;
out highp vec4 vs_TEXCOORD0;
out mediump vec4 vs_COLOR0;
out mediump float vs_TEXCOORD1;
vec4 u_xlat0;
vec4 u_xlat1;
mediump vec4 u_xlat16_1;
mediump vec3 u_xlat16_2;
vec3 u_xlat3;
float u_xlat4;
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
    vs_TEXCOORD0 = in_TEXCOORD0;
    u_xlat4 = u_xlat0.y * hlslcc_mtx4x4unity_MatrixV[1].z;
    u_xlat0.x = hlslcc_mtx4x4unity_MatrixV[0].z * u_xlat0.x + u_xlat4;
    u_xlat0.x = hlslcc_mtx4x4unity_MatrixV[2].z * u_xlat0.z + u_xlat0.x;
    u_xlat0.x = hlslcc_mtx4x4unity_MatrixV[3].z * u_xlat0.w + u_xlat0.x;
    u_xlat0.x = (-u_xlat0.x) + -0.150000006;
    u_xlat0.x = u_xlat0.x / _NearFade;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat16_1 = in_COLOR0 * _Color;
    u_xlat0.w = u_xlat0.x * u_xlat16_1.w;
    u_xlat16_2.x = dot(unity_SHAr.yw, vec2(0.699999988, 1.0));
    u_xlat16_2.y = dot(unity_SHAg.yw, vec2(0.699999988, 1.0));
    u_xlat16_2.z = dot(unity_SHAb.yw, vec2(0.699999988, 1.0));
    u_xlat16_2.xyz = unity_SHC.xyz * vec3(-0.48999998, -0.48999998, -0.48999998) + u_xlat16_2.xyz;
    u_xlat16_2.xyz = _LightColor0.xyz * vec3(0.449999988, 0.449999988, 0.449999988) + u_xlat16_2.xyz;
    u_xlat3.xyz = max(u_xlat16_2.xyz, vec3(0.25, 0.25, 0.25));
    u_xlat3.xyz = min(u_xlat3.xyz, vec3(1.14999998, 1.14999998, 1.14999998));
    u_xlat3.xyz = u_xlat3.xyz + vec3(-1.0, -1.0, -1.0);
    u_xlat3.xyz = vec3(vec3(_Light, _Light, _Light)) * u_xlat3.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat0.xyz = u_xlat16_1.xyz * u_xlat3.xyz;
    vs_COLOR0 = u_xlat0;
    vs_TEXCOORD1 = in_TEXCOORD1;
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
uniform 	float _Fire;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in highp  vec4 vs_TEXCOORD0;
in mediump  vec4 vs_COLOR0;
in mediump  float vs_TEXCOORD1;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec3 u_xlat16_0;
mediump vec4 u_xlat16_1;
mediump vec4 u_xlat16_2;
vec3 u_xlat3;
mediump vec3 u_xlat16_4;
mediump float u_xlat16_7;
mediump float u_xlat16_12;
void main()
{
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.zw).xyz;
    u_xlat16_1.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat0.xyz = u_xlat16_0.xyz + (-u_xlat16_1.xyz);
    u_xlat0.xyz = vec3(vs_TEXCOORD1) * u_xlat0.xyz + u_xlat16_1.xyz;
    u_xlat16_2.xy = u_xlat0.zy * vs_COLOR0.ww;
    u_xlat16_12 = u_xlat16_2.y * u_xlat16_2.y;
    u_xlat16_2.w = u_xlat16_2.y * u_xlat16_12;
    u_xlat16_1.xyw = u_xlat16_2.yyw * vec3(2.70000005, 0.119999997, 1.04999995);
    u_xlat16_1.z = u_xlat16_12 * 1.75 + u_xlat16_1.y;
    u_xlat3.xyz = u_xlat16_1.xzw * vec3(_Fire);
    u_xlat16_7 = u_xlat0.y * 1.60000002;
    u_xlat16_7 = clamp(u_xlat16_7, 0.0, 1.0);
    u_xlat16_12 = u_xlat0.x * u_xlat0.x;
    u_xlat16_12 = u_xlat16_12 * 1.5;
    u_xlat16_4.xyz = vec3(u_xlat16_12) * vs_COLOR0.xyz;
    u_xlat16_4.xyz = u_xlat16_2.xxx * u_xlat16_4.xyz;
    SV_Target0.w = u_xlat16_2.x;
    u_xlat16_2.x = (-u_xlat16_7) + 1.0;
    u_xlat0.xyz = u_xlat16_4.xyz * u_xlat16_2.xxx + u_xlat3.xyz;
    SV_Target0.xyz = u_xlat0.xyz;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
"// 3202 bytes of SPIR-V for Vulkan, which is not text"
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
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	mediump vec4 _Color;
uniform 	mediump vec4 _LightColor0;
uniform 	float _NearFade;
uniform 	float _Light;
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
in mediump vec4 in_COLOR0;
in highp vec4 in_TEXCOORD0;
in highp float in_TEXCOORD1;
out highp vec4 vs_TEXCOORD0;
out mediump vec4 vs_COLOR0;
out mediump float vs_TEXCOORD1;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
mediump vec4 u_xlat16_1;
int u_xlati1;
vec4 u_xlat2;
mediump vec3 u_xlat16_3;
float u_xlat4;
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
    vs_TEXCOORD0 = in_TEXCOORD0;
    u_xlat4 = u_xlat0.y * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati1 + 1)].z;
    u_xlat0.x = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati1].z * u_xlat0.x + u_xlat4;
    u_xlat0.x = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati1 + 2)].z * u_xlat0.z + u_xlat0.x;
    u_xlat0.x = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati1 + 3)].z * u_xlat0.w + u_xlat0.x;
    u_xlat0.x = (-u_xlat0.x) + -0.150000006;
    u_xlat0.x = u_xlat0.x / _NearFade;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat16_1 = in_COLOR0 * _Color;
    u_xlat0.w = u_xlat0.x * u_xlat16_1.w;
    u_xlat16_3.x = dot(unity_SHAr.yw, vec2(0.699999988, 1.0));
    u_xlat16_3.y = dot(unity_SHAg.yw, vec2(0.699999988, 1.0));
    u_xlat16_3.z = dot(unity_SHAb.yw, vec2(0.699999988, 1.0));
    u_xlat16_3.xyz = unity_SHC.xyz * vec3(-0.48999998, -0.48999998, -0.48999998) + u_xlat16_3.xyz;
    u_xlat16_3.xyz = _LightColor0.xyz * vec3(0.449999988, 0.449999988, 0.449999988) + u_xlat16_3.xyz;
    u_xlat2.xyz = max(u_xlat16_3.xyz, vec3(0.25, 0.25, 0.25));
    u_xlat2.xyz = min(u_xlat2.xyz, vec3(1.14999998, 1.14999998, 1.14999998));
    u_xlat2.xyz = u_xlat2.xyz + vec3(-1.0, -1.0, -1.0);
    u_xlat2.xyz = vec3(vec3(_Light, _Light, _Light)) * u_xlat2.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat0.xyz = u_xlat16_1.xyz * u_xlat2.xyz;
    vs_COLOR0 = u_xlat0;
    vs_TEXCOORD1 = in_TEXCOORD1;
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
uniform 	float _Fire;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in highp  vec4 vs_TEXCOORD0;
in mediump  vec4 vs_COLOR0;
in mediump  float vs_TEXCOORD1;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec3 u_xlat16_0;
mediump vec4 u_xlat16_1;
mediump vec4 u_xlat16_2;
vec3 u_xlat3;
mediump vec3 u_xlat16_4;
mediump float u_xlat16_7;
mediump float u_xlat16_12;
void main()
{
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.zw).xyz;
    u_xlat16_1.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat0.xyz = u_xlat16_0.xyz + (-u_xlat16_1.xyz);
    u_xlat0.xyz = vec3(vs_TEXCOORD1) * u_xlat0.xyz + u_xlat16_1.xyz;
    u_xlat16_2.xy = u_xlat0.zy * vs_COLOR0.ww;
    u_xlat16_12 = u_xlat16_2.y * u_xlat16_2.y;
    u_xlat16_2.w = u_xlat16_2.y * u_xlat16_12;
    u_xlat16_1.xyw = u_xlat16_2.yyw * vec3(2.70000005, 0.119999997, 1.04999995);
    u_xlat16_1.z = u_xlat16_12 * 1.75 + u_xlat16_1.y;
    u_xlat3.xyz = u_xlat16_1.xzw * vec3(_Fire);
    u_xlat16_7 = u_xlat0.y * 1.60000002;
    u_xlat16_7 = clamp(u_xlat16_7, 0.0, 1.0);
    u_xlat16_12 = u_xlat0.x * u_xlat0.x;
    u_xlat16_12 = u_xlat16_12 * 1.5;
    u_xlat16_4.xyz = vec3(u_xlat16_12) * vs_COLOR0.xyz;
    u_xlat16_4.xyz = u_xlat16_2.xxx * u_xlat16_4.xyz;
    SV_Target0.w = u_xlat16_2.x;
    u_xlat16_2.x = (-u_xlat16_7) + 1.0;
    u_xlat0.xyz = u_xlat16_4.xyz * u_xlat16_2.xxx + u_xlat3.xyz;
    SV_Target0.xyz = u_xlat0.xyz;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "STEREO_MULTIVIEW_ON" }
"// 3574 bytes of SPIR-V for Vulkan, which is not text"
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
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 unity_FogParams;
uniform 	mediump vec4 _Color;
uniform 	mediump vec4 _LightColor0;
uniform 	float _NearFade;
uniform 	float _Light;
in highp vec4 in_POSITION0;
in mediump vec4 in_COLOR0;
in highp vec4 in_TEXCOORD0;
in highp float in_TEXCOORD1;
out highp vec4 vs_TEXCOORD0;
out mediump vec4 vs_COLOR0;
out mediump float vs_TEXCOORD1;
out highp float vs_TEXCOORD2;
vec4 u_xlat0;
vec4 u_xlat1;
mediump vec4 u_xlat16_1;
mediump vec3 u_xlat16_2;
vec3 u_xlat3;
float u_xlat4;
void main()
{
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = u_xlat0 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
    gl_Position = u_xlat1;
    u_xlat1.x = u_xlat1.z * unity_FogParams.x;
    u_xlat1.x = u_xlat1.x * (-u_xlat1.x);
    vs_TEXCOORD2 = exp2(u_xlat1.x);
    vs_TEXCOORD0 = in_TEXCOORD0;
    u_xlat4 = u_xlat0.y * hlslcc_mtx4x4unity_MatrixV[1].z;
    u_xlat0.x = hlslcc_mtx4x4unity_MatrixV[0].z * u_xlat0.x + u_xlat4;
    u_xlat0.x = hlslcc_mtx4x4unity_MatrixV[2].z * u_xlat0.z + u_xlat0.x;
    u_xlat0.x = hlslcc_mtx4x4unity_MatrixV[3].z * u_xlat0.w + u_xlat0.x;
    u_xlat0.x = (-u_xlat0.x) + -0.150000006;
    u_xlat0.x = u_xlat0.x / _NearFade;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat16_1 = in_COLOR0 * _Color;
    u_xlat0.w = u_xlat0.x * u_xlat16_1.w;
    u_xlat16_2.x = dot(unity_SHAr.yw, vec2(0.699999988, 1.0));
    u_xlat16_2.y = dot(unity_SHAg.yw, vec2(0.699999988, 1.0));
    u_xlat16_2.z = dot(unity_SHAb.yw, vec2(0.699999988, 1.0));
    u_xlat16_2.xyz = unity_SHC.xyz * vec3(-0.48999998, -0.48999998, -0.48999998) + u_xlat16_2.xyz;
    u_xlat16_2.xyz = _LightColor0.xyz * vec3(0.449999988, 0.449999988, 0.449999988) + u_xlat16_2.xyz;
    u_xlat3.xyz = max(u_xlat16_2.xyz, vec3(0.25, 0.25, 0.25));
    u_xlat3.xyz = min(u_xlat3.xyz, vec3(1.14999998, 1.14999998, 1.14999998));
    u_xlat3.xyz = u_xlat3.xyz + vec3(-1.0, -1.0, -1.0);
    u_xlat3.xyz = vec3(vec3(_Light, _Light, _Light)) * u_xlat3.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat0.xyz = u_xlat16_1.xyz * u_xlat3.xyz;
    vs_COLOR0 = u_xlat0;
    vs_TEXCOORD1 = in_TEXCOORD1;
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
uniform 	float _Fire;
uniform 	float _Haze;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in highp  vec4 vs_TEXCOORD0;
in mediump  vec4 vs_COLOR0;
in mediump  float vs_TEXCOORD1;
in highp  float vs_TEXCOORD2;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec3 u_xlat16_0;
mediump vec4 u_xlat16_1;
mediump vec3 u_xlat16_2;
mediump vec2 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec3 u_xlat5;
vec3 u_xlat6;
mediump float u_xlat16_8;
mediump float u_xlat16_20;
void main()
{
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.zw).xyz;
    u_xlat16_1.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat0.xyz = u_xlat16_0.xyz + (-u_xlat16_1.xyz);
    u_xlat0.xyz = vec3(vs_TEXCOORD1) * u_xlat0.xyz + u_xlat16_1.xyz;
    u_xlat16_2.x = u_xlat0.x * u_xlat0.x;
    u_xlat16_2.x = u_xlat16_2.x * 1.5;
    u_xlat16_2.xyz = u_xlat16_2.xxx * vs_COLOR0.xyz;
    u_xlat0.x = vs_TEXCOORD2;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat16_3.xy = u_xlat0.zy * vs_COLOR0.ww;
    u_xlat16_20 = u_xlat0.y * 1.60000002;
    u_xlat16_20 = clamp(u_xlat16_20, 0.0, 1.0);
    u_xlat16_20 = (-u_xlat16_20) + 1.0;
    u_xlat16_4.xyz = u_xlat16_3.xxx * unity_FogColor.xyz;
    u_xlat6.xyz = u_xlat16_2.xyz * u_xlat16_3.xxx + (-u_xlat16_4.xyz);
    u_xlat0.xyz = u_xlat0.xxx * u_xlat6.xyz + u_xlat16_4.xyz;
    u_xlat0.xyz = (-u_xlat16_2.xyz) * u_xlat16_3.xxx + u_xlat0.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_3.xxx;
    u_xlat0.xyz = vec3(vec3(_Haze, _Haze, _Haze)) * u_xlat0.xyz + u_xlat16_2.xyz;
    u_xlat16_2.x = u_xlat16_3.y * u_xlat16_3.y;
    u_xlat16_8 = u_xlat16_3.y * u_xlat16_2.x;
    u_xlat16_1.w = u_xlat16_8 * 1.04999995;
    u_xlat16_1.xy = u_xlat16_3.yy * vec2(2.70000005, 0.119999997);
    SV_Target0.w = u_xlat16_3.x;
    u_xlat16_1.z = u_xlat16_2.x * 1.75 + u_xlat16_1.y;
    u_xlat5.xyz = u_xlat16_1.xzw * vec3(_Fire);
    u_xlat0.xyz = u_xlat0.xyz * vec3(u_xlat16_20) + u_xlat5.xyz;
    SV_Target0.xyz = u_xlat0.xyz;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "FOG_EXP2" }
"// 3897 bytes of SPIR-V for Vulkan, which is not text"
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
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 unity_FogParams;
uniform 	mediump vec4 _Color;
uniform 	mediump vec4 _LightColor0;
uniform 	float _NearFade;
uniform 	float _Light;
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
in mediump vec4 in_COLOR0;
in highp vec4 in_TEXCOORD0;
in highp float in_TEXCOORD1;
out highp vec4 vs_TEXCOORD0;
out mediump vec4 vs_COLOR0;
out mediump float vs_TEXCOORD1;
out highp float vs_TEXCOORD2;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
mediump vec4 u_xlat16_1;
int u_xlati1;
vec4 u_xlat2;
mediump vec3 u_xlat16_3;
float u_xlat4;
float u_xlat5;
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
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati1 + 3)] * u_xlat0.wwww + u_xlat2;
    gl_Position = u_xlat2;
    u_xlat5 = u_xlat2.z * unity_FogParams.x;
    u_xlat5 = u_xlat5 * (-u_xlat5);
    vs_TEXCOORD2 = exp2(u_xlat5);
    vs_TEXCOORD0 = in_TEXCOORD0;
    u_xlat4 = u_xlat0.y * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati1 + 1)].z;
    u_xlat0.x = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati1].z * u_xlat0.x + u_xlat4;
    u_xlat0.x = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati1 + 2)].z * u_xlat0.z + u_xlat0.x;
    u_xlat0.x = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati1 + 3)].z * u_xlat0.w + u_xlat0.x;
    u_xlat0.x = (-u_xlat0.x) + -0.150000006;
    u_xlat0.x = u_xlat0.x / _NearFade;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat16_1 = in_COLOR0 * _Color;
    u_xlat0.w = u_xlat0.x * u_xlat16_1.w;
    u_xlat16_3.x = dot(unity_SHAr.yw, vec2(0.699999988, 1.0));
    u_xlat16_3.y = dot(unity_SHAg.yw, vec2(0.699999988, 1.0));
    u_xlat16_3.z = dot(unity_SHAb.yw, vec2(0.699999988, 1.0));
    u_xlat16_3.xyz = unity_SHC.xyz * vec3(-0.48999998, -0.48999998, -0.48999998) + u_xlat16_3.xyz;
    u_xlat16_3.xyz = _LightColor0.xyz * vec3(0.449999988, 0.449999988, 0.449999988) + u_xlat16_3.xyz;
    u_xlat2.xyz = max(u_xlat16_3.xyz, vec3(0.25, 0.25, 0.25));
    u_xlat2.xyz = min(u_xlat2.xyz, vec3(1.14999998, 1.14999998, 1.14999998));
    u_xlat2.xyz = u_xlat2.xyz + vec3(-1.0, -1.0, -1.0);
    u_xlat2.xyz = vec3(vec3(_Light, _Light, _Light)) * u_xlat2.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat0.xyz = u_xlat16_1.xyz * u_xlat2.xyz;
    vs_COLOR0 = u_xlat0;
    vs_TEXCOORD1 = in_TEXCOORD1;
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
uniform 	float _Fire;
uniform 	float _Haze;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in highp  vec4 vs_TEXCOORD0;
in mediump  vec4 vs_COLOR0;
in mediump  float vs_TEXCOORD1;
in highp  float vs_TEXCOORD2;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec3 u_xlat16_0;
mediump vec4 u_xlat16_1;
mediump vec3 u_xlat16_2;
mediump vec2 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec3 u_xlat5;
vec3 u_xlat6;
mediump float u_xlat16_8;
mediump float u_xlat16_20;
void main()
{
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.zw).xyz;
    u_xlat16_1.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat0.xyz = u_xlat16_0.xyz + (-u_xlat16_1.xyz);
    u_xlat0.xyz = vec3(vs_TEXCOORD1) * u_xlat0.xyz + u_xlat16_1.xyz;
    u_xlat16_2.x = u_xlat0.x * u_xlat0.x;
    u_xlat16_2.x = u_xlat16_2.x * 1.5;
    u_xlat16_2.xyz = u_xlat16_2.xxx * vs_COLOR0.xyz;
    u_xlat0.x = vs_TEXCOORD2;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat16_3.xy = u_xlat0.zy * vs_COLOR0.ww;
    u_xlat16_20 = u_xlat0.y * 1.60000002;
    u_xlat16_20 = clamp(u_xlat16_20, 0.0, 1.0);
    u_xlat16_20 = (-u_xlat16_20) + 1.0;
    u_xlat16_4.xyz = u_xlat16_3.xxx * unity_FogColor.xyz;
    u_xlat6.xyz = u_xlat16_2.xyz * u_xlat16_3.xxx + (-u_xlat16_4.xyz);
    u_xlat0.xyz = u_xlat0.xxx * u_xlat6.xyz + u_xlat16_4.xyz;
    u_xlat0.xyz = (-u_xlat16_2.xyz) * u_xlat16_3.xxx + u_xlat0.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_3.xxx;
    u_xlat0.xyz = vec3(vec3(_Haze, _Haze, _Haze)) * u_xlat0.xyz + u_xlat16_2.xyz;
    u_xlat16_2.x = u_xlat16_3.y * u_xlat16_3.y;
    u_xlat16_8 = u_xlat16_3.y * u_xlat16_2.x;
    u_xlat16_1.w = u_xlat16_8 * 1.04999995;
    u_xlat16_1.xy = u_xlat16_3.yy * vec2(2.70000005, 0.119999997);
    SV_Target0.w = u_xlat16_3.x;
    u_xlat16_1.z = u_xlat16_2.x * 1.75 + u_xlat16_1.y;
    u_xlat5.xyz = u_xlat16_1.xzw * vec3(_Fire);
    u_xlat0.xyz = u_xlat0.xyz * vec3(u_xlat16_20) + u_xlat5.xyz;
    SV_Target0.xyz = u_xlat0.xyz;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "FOG_EXP2" "STEREO_MULTIVIEW_ON" }
"// 4211 bytes of SPIR-V for Vulkan, which is not text"
}
}
}
}
}