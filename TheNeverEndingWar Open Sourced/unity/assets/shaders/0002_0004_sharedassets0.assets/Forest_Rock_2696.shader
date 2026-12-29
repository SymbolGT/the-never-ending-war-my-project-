//////////////////////////////////////////
//
// NOTE: This is *not* a valid shader file
//
///////////////////////////////////////////
Shader "Forest/Rock" {
Properties {

_MainTex ("Rock", 2D) = "white" { }

_MossTex ("Moss", 2D) = "black" { }

_Color ("Color", Color) = (1,1,1,1)

_Sizes ("Rock Moss Patch Size", Vector) = (9,4,37,0)

_Moss ("Moss Amount", Range(0, 1)) = 0.6000000238418579

_Bump ("Bump", Range(0, 0.4)) = 0.11999999731779099

}
SubShader {
 Tags { "QUEUE" = "Geometry" "RenderType" = "Opaque" }
 Pass {
  Tags { "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Geometry" "RenderType" = "Opaque" "SHADOWSUPPORT" = "true" }
  GpuProgramID 43132
Program "vp" {
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" }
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
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
highp vec2 vs_TEXCOORD0;
out highp vec3 vs_TEXCOORD1;
out highp vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out mediump vec4 vs_COLOR0;
vec3 u_xlat0;
vec4 u_xlat1;
mediump vec3 u_xlat16_2;
mediump vec4 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec3 u_xlat5;
vec3 u_xlat6;
float u_xlat7;
float u_xlat11;
float u_xlat12;
vec2 u_xlat13;
vec2 u_xlat17;
float u_xlat18;
float u_xlat19;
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
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat0.xyz;
    u_xlat1.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat1.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat1.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat18 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat18 = inversesqrt(u_xlat18);
    u_xlat1.xyz = vec3(u_xlat18) * u_xlat1.xyz;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
    u_xlat16_2.x = u_xlat1.y * u_xlat1.y;
    u_xlat16_2.x = u_xlat1.x * u_xlat1.x + (-u_xlat16_2.x);
    u_xlat16_3 = u_xlat1.yzzx * u_xlat1.xyzz;
    u_xlat16_4.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_4.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_4.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_2.xyz = unity_SHC.xyz * u_xlat16_2.xxx + u_xlat16_4.xyz;
    u_xlat1.w = 1.0;
    u_xlat16_3.x = dot(unity_SHAr, u_xlat1);
    u_xlat16_3.y = dot(unity_SHAg, u_xlat1);
    u_xlat16_3.z = dot(unity_SHAb, u_xlat1);
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat17.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat17.xy = vec2(1.0, 1.0) / u_xlat17.xy;
    u_xlat5.xy = u_xlat17.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat17.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat17.xy;
    u_xlat6.xz = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat6.xz = u_xlat6.xz * vec2(2.5, 2.5);
    u_xlat6.xz = clamp(u_xlat6.xz, 0.0, 1.0);
    u_xlat17.xy = u_xlat6.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat6.xz;
    u_xlat6.xz = (-u_xlat17.xy) * u_xlat6.xz + vec2(1.0, 1.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat5.xy;
    u_xlat5.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat0.xz = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat19 = dot(u_xlat1.xz, u_xlat5.xy);
    u_xlat5.x = dot(u_xlat5.xy, u_xlat5.xy);
    u_xlat5.x = sqrt(u_xlat5.x);
    u_xlat11 = max(u_xlat5.x, 0.00100000005);
    u_xlat5.x = u_xlat5.x / _DimRoomA.w;
    u_xlat5.xz = u_xlat5.xx + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat19 = u_xlat19 / u_xlat11;
    u_xlat7 = abs(u_xlat1.y) * 1.5 + 0.200000003;
    u_xlat1.x = dot(u_xlat1.xz, u_xlat0.xz);
    u_xlat0.x = dot(u_xlat0.xz, u_xlat0.xz);
    u_xlat0.x = sqrt(u_xlat0.x);
    u_xlat12 = (-u_xlat19) * 2.0 + u_xlat7;
    u_xlat12 = clamp(u_xlat12, 0.0, 1.0);
    u_xlat13.xy = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xz * u_xlat5.xz;
    u_xlat13.xy = (-u_xlat13.xy) * u_xlat5.xy + vec2(1.0, 1.0);
    u_xlat12 = u_xlat12 * u_xlat13.y;
    u_xlat12 = max(u_xlat12, u_xlat13.x);
    u_xlat6.x = u_xlat6.x * u_xlat12;
    u_xlat12 = max(u_xlat0.x, 0.00100000005);
    u_xlat0.x = u_xlat0.x / _DimRoomB.w;
    u_xlat13.xy = u_xlat0.xx + vec2(-0.600000024, -0.949999988);
    u_xlat13.xy = u_xlat13.xy * vec2(5.00000048, 6.66666508);
    u_xlat13.xy = clamp(u_xlat13.xy, 0.0, 1.0);
    u_xlat0.x = u_xlat1.x / u_xlat12;
    u_xlat0.x = (-u_xlat0.x) * 2.0 + u_xlat7;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat1.xy = u_xlat13.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat13.xy = u_xlat13.xy * u_xlat13.xy;
    u_xlat1.xy = (-u_xlat1.xy) * u_xlat13.xy + vec2(1.0, 1.0);
    u_xlat0.x = u_xlat0.x * u_xlat1.y;
    u_xlat0.x = max(u_xlat0.x, u_xlat1.x);
    u_xlat0.x = u_xlat6.z * u_xlat0.x;
    u_xlat0.x = max(u_xlat0.x, u_xlat6.x);
    u_xlat0.x = (-_DimLevel) * u_xlat0.x + 1.0;
    vs_TEXCOORD3.xyz = u_xlat0.xxx * u_xlat16_2.xyz;
    vs_TEXCOORD3.w = u_xlat0.x;
    vs_TEXCOORD6 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_COLOR0 = in_COLOR0;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 _LightColor0;
uniform 	mediump vec4 _Color;
uniform 	vec4 _Sizes;
uniform 	float _Moss;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _MossTex;
in highp  vec3 vs_TEXCOORD1;
in highp  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in mediump  vec4 vs_COLOR0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec4 u_xlat1;
mediump vec3 u_xlat16_1;
vec4 u_xlat2;
vec4 u_xlat3;
mediump vec3 u_xlat16_4;
vec2 u_xlat5;
bool u_xlatb5;
mediump float u_xlat16_9;
vec2 u_xlat11;
vec2 u_xlat13;
float u_xlat15;
float u_xlat16;
bool u_xlatb16;
float u_xlat17;
bool u_xlatb17;
void main()
{
    u_xlat0.xyz = vs_TEXCOORD1.xyz / _Sizes.xxx;
    u_xlat1.x = dot(u_xlat0.xz, vec2(0.709999979, 0.529999971));
    u_xlat1.x = sin(u_xlat1.x);
    u_xlat0.w = u_xlat1.x * 0.349999994 + u_xlat0.y;
    u_xlat1 = u_xlat0.xzxw + vec4(0.370000005, 0.370000005, 0.610000014, 0.610000014);
    u_xlat5.x = dot(vs_TEXCOORD2.xyz, vs_TEXCOORD2.xyz);
    u_xlat5.x = inversesqrt(u_xlat5.x);
    u_xlat2.xyz = u_xlat5.xxx * vs_TEXCOORD2.xyz;
    u_xlatb5 = abs(u_xlat2.z)<abs(u_xlat2.x);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat0.zw : u_xlat1.zw;
    u_xlatb17 = 0.75<abs(u_xlat2.y);
    u_xlat1.xy = (bool(u_xlatb17)) ? u_xlat1.xy : u_xlat11.xy;
    u_xlat3.xyz = dFdx(u_xlat0.xwz);
    u_xlat0.xzw = dFdy(u_xlat0.xwz);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat3.zy : u_xlat3.xy;
    u_xlat11.xy = (bool(u_xlatb17)) ? u_xlat3.xz : u_xlat11.xy;
    u_xlat5.xy = (bool(u_xlatb5)) ? u_xlat0.wz : u_xlat0.xz;
    u_xlat0.xy = (bool(u_xlatb17)) ? u_xlat0.xw : u_xlat5.xy;
    u_xlat16_0.xyz = textureGrad(_MainTex, u_xlat1.xy, vec4(u_xlat11.xyxx).xy, vec4(u_xlat0.xyxx).xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_0.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat1.xy = vs_TEXCOORD1.xz / _Sizes.yy;
    u_xlat16_1.xyz = texture(_MossTex, u_xlat1.xy).xyz;
    u_xlat16_9 = dot(u_xlat16_1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat15 = (-u_xlat16_4.x) + u_xlat16_9;
    u_xlat16 = vs_TEXCOORD1.z + vs_TEXCOORD1.x;
    u_xlat3.xy = vec2(u_xlat16) * vec2(0.230000004, 0.129999995);
    u_xlat13.xy = vs_TEXCOORD1.yy * vec2(0.272000015, 0.463999987);
    u_xlat16 = sin(u_xlat13.x);
    u_xlat16 = u_xlat16 * 1.60000002 + u_xlat3.x;
    u_xlat17 = sin(u_xlat3.y);
    u_xlat17 = u_xlat17 * 1.89999998 + u_xlat13.y;
    u_xlat17 = sin(u_xlat17);
    u_xlat16 = sin(u_xlat16);
    u_xlat16 = u_xlat16 * 0.100000001;
    u_xlat3.xy = vec2(u_xlat16) * vec2(u_xlat17) + vec2(0.219999999, -1.86264515e-09);
    u_xlat16 = u_xlat3.y * 1.20000005 + u_xlat2.y;
    u_xlat16_4.x = u_xlat3.x + 0.0299999993;
    u_xlat17 = u_xlat16_4.x * 2.0999999 + 0.449999988;
    u_xlat15 = u_xlat15 * 0.800000012 + u_xlat16;
    u_xlat15 = u_xlat15 + -0.550000012;
    u_xlat15 = u_xlat15 * 4.0;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat16 = u_xlat15 * -2.0 + 3.0;
    u_xlat15 = u_xlat15 * u_xlat15;
    u_xlat15 = u_xlat15 * u_xlat16;
    u_xlat15 = u_xlat15 * _Moss;
    u_xlat3.xyz = u_xlat16_0.xyz * vec3(u_xlat17);
    u_xlat0.xyz = (-u_xlat16_0.xyz) * vec3(u_xlat17) + u_xlat16_1.xyz;
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + u_xlat3.xyz;
    u_xlat0.xyz = u_xlat0.xyz * _Color.xyz;
    u_xlat16_4.xyz = u_xlat0.xyz * vs_COLOR0.xxx;
    u_xlat0 = u_xlat2.yyyy * vs_TEXCOORD7;
    u_xlat0 = vs_TEXCOORD6 * u_xlat2.xxxx + u_xlat0;
    u_xlat0 = vs_TEXCOORD8 * u_xlat2.zzzz + u_xlat0;
    u_xlat1.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat1.xyz = u_xlat1.xxx * _LightColor0.xyz;
    u_xlat1.xyz = u_xlat1.xyz * vs_TEXCOORD3.www + vs_TEXCOORD3.xyz;
    u_xlat2 = vs_TEXCOORD7 * vs_TEXCOORD7;
    u_xlat2 = vs_TEXCOORD6 * vs_TEXCOORD6 + u_xlat2;
    u_xlat2 = vs_TEXCOORD8 * vs_TEXCOORD8 + u_xlat2;
    u_xlat2 = max(u_xlat2, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat3 = inversesqrt(u_xlat2);
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat0 = max(u_xlat0, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat0 = u_xlat0 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat3 = (-u_xlat2) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat3 = max(u_xlat3, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat3 = u_xlat3 * u_xlat3;
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat3 = u_xlat2 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat2.xy = min(u_xlat2.yw, u_xlat2.xz);
    u_xlat16 = min(u_xlat2.y, u_xlat2.x);
    u_xlatb16 = u_xlat16<1.0;
    u_xlat0 = u_xlat0 / u_xlat3;
    u_xlat2.xyz = u_xlat0.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat0.xxx + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[2].xyz * u_xlat0.zzz + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[3].xyz * u_xlat0.www + u_xlat0.xyz;
    u_xlat0.xyz = bool(u_xlatb16) ? u_xlat0.xyz : vec3(0.0, 0.0, 0.0);
    u_xlat0.xyz = u_xlat0.xyz + u_xlat1.xyz;
    u_xlat0.xyz = u_xlat0.xyz * u_xlat16_4.xyz;
    SV_Target0.xyz = u_xlat0.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" }
"// 8182 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "STEREO_MULTIVIEW_ON" }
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
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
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
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
highp vec2 vs_TEXCOORD0;
out highp vec3 vs_TEXCOORD1;
out highp vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out mediump vec4 vs_COLOR0;
flat out highp uint vs_BLENDINDICES0;
vec3 u_xlat0;
vec4 u_xlat1;
mediump vec3 u_xlat16_2;
mediump vec4 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec3 u_xlat5;
vec3 u_xlat6;
float u_xlat7;
float u_xlat11;
float u_xlat12;
vec2 u_xlat13;
vec2 u_xlat17;
float u_xlat18;
int u_xlati18;
float u_xlat19;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlati18 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati18 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati18] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati18 + 2)] * u_xlat0.zzzz + u_xlat1;
    gl_Position = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati18 + 3)];
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat0.xyz;
    u_xlat1.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat1.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat1.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat18 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat18 = inversesqrt(u_xlat18);
    u_xlat1.xyz = vec3(u_xlat18) * u_xlat1.xyz;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
    u_xlat16_2.x = u_xlat1.y * u_xlat1.y;
    u_xlat16_2.x = u_xlat1.x * u_xlat1.x + (-u_xlat16_2.x);
    u_xlat16_3 = u_xlat1.yzzx * u_xlat1.xyzz;
    u_xlat16_4.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_4.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_4.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_2.xyz = unity_SHC.xyz * u_xlat16_2.xxx + u_xlat16_4.xyz;
    u_xlat1.w = 1.0;
    u_xlat16_3.x = dot(unity_SHAr, u_xlat1);
    u_xlat16_3.y = dot(unity_SHAg, u_xlat1);
    u_xlat16_3.z = dot(unity_SHAb, u_xlat1);
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat17.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat17.xy = vec2(1.0, 1.0) / u_xlat17.xy;
    u_xlat5.xy = u_xlat17.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat17.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat17.xy;
    u_xlat6.xz = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat6.xz = u_xlat6.xz * vec2(2.5, 2.5);
    u_xlat6.xz = clamp(u_xlat6.xz, 0.0, 1.0);
    u_xlat17.xy = u_xlat6.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat6.xz;
    u_xlat6.xz = (-u_xlat17.xy) * u_xlat6.xz + vec2(1.0, 1.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat5.xy;
    u_xlat5.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat0.xz = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat19 = dot(u_xlat1.xz, u_xlat5.xy);
    u_xlat5.x = dot(u_xlat5.xy, u_xlat5.xy);
    u_xlat5.x = sqrt(u_xlat5.x);
    u_xlat11 = max(u_xlat5.x, 0.00100000005);
    u_xlat5.x = u_xlat5.x / _DimRoomA.w;
    u_xlat5.xz = u_xlat5.xx + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat19 = u_xlat19 / u_xlat11;
    u_xlat7 = abs(u_xlat1.y) * 1.5 + 0.200000003;
    u_xlat1.x = dot(u_xlat1.xz, u_xlat0.xz);
    u_xlat0.x = dot(u_xlat0.xz, u_xlat0.xz);
    u_xlat0.x = sqrt(u_xlat0.x);
    u_xlat12 = (-u_xlat19) * 2.0 + u_xlat7;
    u_xlat12 = clamp(u_xlat12, 0.0, 1.0);
    u_xlat13.xy = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xz * u_xlat5.xz;
    u_xlat13.xy = (-u_xlat13.xy) * u_xlat5.xy + vec2(1.0, 1.0);
    u_xlat12 = u_xlat12 * u_xlat13.y;
    u_xlat12 = max(u_xlat12, u_xlat13.x);
    u_xlat6.x = u_xlat6.x * u_xlat12;
    u_xlat12 = max(u_xlat0.x, 0.00100000005);
    u_xlat0.x = u_xlat0.x / _DimRoomB.w;
    u_xlat13.xy = u_xlat0.xx + vec2(-0.600000024, -0.949999988);
    u_xlat13.xy = u_xlat13.xy * vec2(5.00000048, 6.66666508);
    u_xlat13.xy = clamp(u_xlat13.xy, 0.0, 1.0);
    u_xlat0.x = u_xlat1.x / u_xlat12;
    u_xlat0.x = (-u_xlat0.x) * 2.0 + u_xlat7;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat1.xy = u_xlat13.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat13.xy = u_xlat13.xy * u_xlat13.xy;
    u_xlat1.xy = (-u_xlat1.xy) * u_xlat13.xy + vec2(1.0, 1.0);
    u_xlat0.x = u_xlat0.x * u_xlat1.y;
    u_xlat0.x = max(u_xlat0.x, u_xlat1.x);
    u_xlat0.x = u_xlat6.z * u_xlat0.x;
    u_xlat0.x = max(u_xlat0.x, u_xlat6.x);
    u_xlat0.x = (-_DimLevel) * u_xlat0.x + 1.0;
    vs_TEXCOORD3.xyz = u_xlat0.xxx * u_xlat16_2.xyz;
    vs_TEXCOORD3.w = u_xlat0.x;
    vs_TEXCOORD6 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_COLOR0 = in_COLOR0;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 _LightColor0;
uniform 	mediump vec4 _Color;
uniform 	vec4 _Sizes;
uniform 	float _Moss;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _MossTex;
in highp  vec3 vs_TEXCOORD1;
in highp  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in mediump  vec4 vs_COLOR0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec4 u_xlat1;
mediump vec3 u_xlat16_1;
vec4 u_xlat2;
vec4 u_xlat3;
mediump vec3 u_xlat16_4;
vec2 u_xlat5;
bool u_xlatb5;
mediump float u_xlat16_9;
vec2 u_xlat11;
vec2 u_xlat13;
float u_xlat15;
float u_xlat16;
bool u_xlatb16;
float u_xlat17;
bool u_xlatb17;
void main()
{
    u_xlat0.xyz = vs_TEXCOORD1.xyz / _Sizes.xxx;
    u_xlat1.x = dot(u_xlat0.xz, vec2(0.709999979, 0.529999971));
    u_xlat1.x = sin(u_xlat1.x);
    u_xlat0.w = u_xlat1.x * 0.349999994 + u_xlat0.y;
    u_xlat1 = u_xlat0.xzxw + vec4(0.370000005, 0.370000005, 0.610000014, 0.610000014);
    u_xlat5.x = dot(vs_TEXCOORD2.xyz, vs_TEXCOORD2.xyz);
    u_xlat5.x = inversesqrt(u_xlat5.x);
    u_xlat2.xyz = u_xlat5.xxx * vs_TEXCOORD2.xyz;
    u_xlatb5 = abs(u_xlat2.z)<abs(u_xlat2.x);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat0.zw : u_xlat1.zw;
    u_xlatb17 = 0.75<abs(u_xlat2.y);
    u_xlat1.xy = (bool(u_xlatb17)) ? u_xlat1.xy : u_xlat11.xy;
    u_xlat3.xyz = dFdx(u_xlat0.xwz);
    u_xlat0.xzw = dFdy(u_xlat0.xwz);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat3.zy : u_xlat3.xy;
    u_xlat11.xy = (bool(u_xlatb17)) ? u_xlat3.xz : u_xlat11.xy;
    u_xlat5.xy = (bool(u_xlatb5)) ? u_xlat0.wz : u_xlat0.xz;
    u_xlat0.xy = (bool(u_xlatb17)) ? u_xlat0.xw : u_xlat5.xy;
    u_xlat16_0.xyz = textureGrad(_MainTex, u_xlat1.xy, vec4(u_xlat11.xyxx).xy, vec4(u_xlat0.xyxx).xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_0.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat1.xy = vs_TEXCOORD1.xz / _Sizes.yy;
    u_xlat16_1.xyz = texture(_MossTex, u_xlat1.xy).xyz;
    u_xlat16_9 = dot(u_xlat16_1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat15 = (-u_xlat16_4.x) + u_xlat16_9;
    u_xlat16 = vs_TEXCOORD1.z + vs_TEXCOORD1.x;
    u_xlat3.xy = vec2(u_xlat16) * vec2(0.230000004, 0.129999995);
    u_xlat13.xy = vs_TEXCOORD1.yy * vec2(0.272000015, 0.463999987);
    u_xlat16 = sin(u_xlat13.x);
    u_xlat16 = u_xlat16 * 1.60000002 + u_xlat3.x;
    u_xlat17 = sin(u_xlat3.y);
    u_xlat17 = u_xlat17 * 1.89999998 + u_xlat13.y;
    u_xlat17 = sin(u_xlat17);
    u_xlat16 = sin(u_xlat16);
    u_xlat16 = u_xlat16 * 0.100000001;
    u_xlat3.xy = vec2(u_xlat16) * vec2(u_xlat17) + vec2(0.219999999, -1.86264515e-09);
    u_xlat16 = u_xlat3.y * 1.20000005 + u_xlat2.y;
    u_xlat16_4.x = u_xlat3.x + 0.0299999993;
    u_xlat17 = u_xlat16_4.x * 2.0999999 + 0.449999988;
    u_xlat15 = u_xlat15 * 0.800000012 + u_xlat16;
    u_xlat15 = u_xlat15 + -0.550000012;
    u_xlat15 = u_xlat15 * 4.0;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat16 = u_xlat15 * -2.0 + 3.0;
    u_xlat15 = u_xlat15 * u_xlat15;
    u_xlat15 = u_xlat15 * u_xlat16;
    u_xlat15 = u_xlat15 * _Moss;
    u_xlat3.xyz = u_xlat16_0.xyz * vec3(u_xlat17);
    u_xlat0.xyz = (-u_xlat16_0.xyz) * vec3(u_xlat17) + u_xlat16_1.xyz;
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + u_xlat3.xyz;
    u_xlat0.xyz = u_xlat0.xyz * _Color.xyz;
    u_xlat16_4.xyz = u_xlat0.xyz * vs_COLOR0.xxx;
    u_xlat0 = u_xlat2.yyyy * vs_TEXCOORD7;
    u_xlat0 = vs_TEXCOORD6 * u_xlat2.xxxx + u_xlat0;
    u_xlat0 = vs_TEXCOORD8 * u_xlat2.zzzz + u_xlat0;
    u_xlat1.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat1.xyz = u_xlat1.xxx * _LightColor0.xyz;
    u_xlat1.xyz = u_xlat1.xyz * vs_TEXCOORD3.www + vs_TEXCOORD3.xyz;
    u_xlat2 = vs_TEXCOORD7 * vs_TEXCOORD7;
    u_xlat2 = vs_TEXCOORD6 * vs_TEXCOORD6 + u_xlat2;
    u_xlat2 = vs_TEXCOORD8 * vs_TEXCOORD8 + u_xlat2;
    u_xlat2 = max(u_xlat2, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat3 = inversesqrt(u_xlat2);
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat0 = max(u_xlat0, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat0 = u_xlat0 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat3 = (-u_xlat2) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat3 = max(u_xlat3, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat3 = u_xlat3 * u_xlat3;
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat3 = u_xlat2 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat2.xy = min(u_xlat2.yw, u_xlat2.xz);
    u_xlat16 = min(u_xlat2.y, u_xlat2.x);
    u_xlatb16 = u_xlat16<1.0;
    u_xlat0 = u_xlat0 / u_xlat3;
    u_xlat2.xyz = u_xlat0.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat0.xxx + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[2].xyz * u_xlat0.zzz + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[3].xyz * u_xlat0.www + u_xlat0.xyz;
    u_xlat0.xyz = bool(u_xlatb16) ? u_xlat0.xyz : vec3(0.0, 0.0, 0.0);
    u_xlat0.xyz = u_xlat0.xyz + u_xlat1.xyz;
    u_xlat0.xyz = u_xlat0.xyz * u_xlat16_4.xyz;
    SV_Target0.xyz = u_xlat0.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "STEREO_MULTIVIEW_ON" }
"// 8568 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "LIGHTPROBE_SH" }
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
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
highp vec2 vs_TEXCOORD0;
out highp vec3 vs_TEXCOORD1;
out highp vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out mediump vec4 vs_COLOR0;
vec3 u_xlat0;
vec4 u_xlat1;
mediump vec3 u_xlat16_2;
mediump vec4 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec3 u_xlat5;
vec3 u_xlat6;
float u_xlat7;
float u_xlat11;
float u_xlat12;
vec2 u_xlat13;
vec2 u_xlat17;
float u_xlat18;
float u_xlat19;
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
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat0.xyz;
    u_xlat1.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat1.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat1.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat18 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat18 = inversesqrt(u_xlat18);
    u_xlat1.xyz = vec3(u_xlat18) * u_xlat1.xyz;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
    u_xlat16_2.x = u_xlat1.y * u_xlat1.y;
    u_xlat16_2.x = u_xlat1.x * u_xlat1.x + (-u_xlat16_2.x);
    u_xlat16_3 = u_xlat1.yzzx * u_xlat1.xyzz;
    u_xlat16_4.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_4.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_4.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_2.xyz = unity_SHC.xyz * u_xlat16_2.xxx + u_xlat16_4.xyz;
    u_xlat1.w = 1.0;
    u_xlat16_3.x = dot(unity_SHAr, u_xlat1);
    u_xlat16_3.y = dot(unity_SHAg, u_xlat1);
    u_xlat16_3.z = dot(unity_SHAb, u_xlat1);
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat17.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat17.xy = vec2(1.0, 1.0) / u_xlat17.xy;
    u_xlat5.xy = u_xlat17.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat17.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat17.xy;
    u_xlat6.xz = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat6.xz = u_xlat6.xz * vec2(2.5, 2.5);
    u_xlat6.xz = clamp(u_xlat6.xz, 0.0, 1.0);
    u_xlat17.xy = u_xlat6.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat6.xz;
    u_xlat6.xz = (-u_xlat17.xy) * u_xlat6.xz + vec2(1.0, 1.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat5.xy;
    u_xlat5.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat0.xz = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat19 = dot(u_xlat1.xz, u_xlat5.xy);
    u_xlat5.x = dot(u_xlat5.xy, u_xlat5.xy);
    u_xlat5.x = sqrt(u_xlat5.x);
    u_xlat11 = max(u_xlat5.x, 0.00100000005);
    u_xlat5.x = u_xlat5.x / _DimRoomA.w;
    u_xlat5.xz = u_xlat5.xx + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat19 = u_xlat19 / u_xlat11;
    u_xlat7 = abs(u_xlat1.y) * 1.5 + 0.200000003;
    u_xlat1.x = dot(u_xlat1.xz, u_xlat0.xz);
    u_xlat0.x = dot(u_xlat0.xz, u_xlat0.xz);
    u_xlat0.x = sqrt(u_xlat0.x);
    u_xlat12 = (-u_xlat19) * 2.0 + u_xlat7;
    u_xlat12 = clamp(u_xlat12, 0.0, 1.0);
    u_xlat13.xy = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xz * u_xlat5.xz;
    u_xlat13.xy = (-u_xlat13.xy) * u_xlat5.xy + vec2(1.0, 1.0);
    u_xlat12 = u_xlat12 * u_xlat13.y;
    u_xlat12 = max(u_xlat12, u_xlat13.x);
    u_xlat6.x = u_xlat6.x * u_xlat12;
    u_xlat12 = max(u_xlat0.x, 0.00100000005);
    u_xlat0.x = u_xlat0.x / _DimRoomB.w;
    u_xlat13.xy = u_xlat0.xx + vec2(-0.600000024, -0.949999988);
    u_xlat13.xy = u_xlat13.xy * vec2(5.00000048, 6.66666508);
    u_xlat13.xy = clamp(u_xlat13.xy, 0.0, 1.0);
    u_xlat0.x = u_xlat1.x / u_xlat12;
    u_xlat0.x = (-u_xlat0.x) * 2.0 + u_xlat7;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat1.xy = u_xlat13.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat13.xy = u_xlat13.xy * u_xlat13.xy;
    u_xlat1.xy = (-u_xlat1.xy) * u_xlat13.xy + vec2(1.0, 1.0);
    u_xlat0.x = u_xlat0.x * u_xlat1.y;
    u_xlat0.x = max(u_xlat0.x, u_xlat1.x);
    u_xlat0.x = u_xlat6.z * u_xlat0.x;
    u_xlat0.x = max(u_xlat0.x, u_xlat6.x);
    u_xlat0.x = (-_DimLevel) * u_xlat0.x + 1.0;
    vs_TEXCOORD3.xyz = u_xlat0.xxx * u_xlat16_2.xyz;
    vs_TEXCOORD3.w = u_xlat0.x;
    vs_TEXCOORD6 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_COLOR0 = in_COLOR0;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 _LightColor0;
uniform 	mediump vec4 _Color;
uniform 	vec4 _Sizes;
uniform 	float _Moss;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _MossTex;
in highp  vec3 vs_TEXCOORD1;
in highp  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in mediump  vec4 vs_COLOR0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec4 u_xlat1;
mediump vec3 u_xlat16_1;
vec4 u_xlat2;
vec4 u_xlat3;
mediump vec3 u_xlat16_4;
vec2 u_xlat5;
bool u_xlatb5;
mediump float u_xlat16_9;
vec2 u_xlat11;
vec2 u_xlat13;
float u_xlat15;
float u_xlat16;
bool u_xlatb16;
float u_xlat17;
bool u_xlatb17;
void main()
{
    u_xlat0.xyz = vs_TEXCOORD1.xyz / _Sizes.xxx;
    u_xlat1.x = dot(u_xlat0.xz, vec2(0.709999979, 0.529999971));
    u_xlat1.x = sin(u_xlat1.x);
    u_xlat0.w = u_xlat1.x * 0.349999994 + u_xlat0.y;
    u_xlat1 = u_xlat0.xzxw + vec4(0.370000005, 0.370000005, 0.610000014, 0.610000014);
    u_xlat5.x = dot(vs_TEXCOORD2.xyz, vs_TEXCOORD2.xyz);
    u_xlat5.x = inversesqrt(u_xlat5.x);
    u_xlat2.xyz = u_xlat5.xxx * vs_TEXCOORD2.xyz;
    u_xlatb5 = abs(u_xlat2.z)<abs(u_xlat2.x);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat0.zw : u_xlat1.zw;
    u_xlatb17 = 0.75<abs(u_xlat2.y);
    u_xlat1.xy = (bool(u_xlatb17)) ? u_xlat1.xy : u_xlat11.xy;
    u_xlat3.xyz = dFdx(u_xlat0.xwz);
    u_xlat0.xzw = dFdy(u_xlat0.xwz);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat3.zy : u_xlat3.xy;
    u_xlat11.xy = (bool(u_xlatb17)) ? u_xlat3.xz : u_xlat11.xy;
    u_xlat5.xy = (bool(u_xlatb5)) ? u_xlat0.wz : u_xlat0.xz;
    u_xlat0.xy = (bool(u_xlatb17)) ? u_xlat0.xw : u_xlat5.xy;
    u_xlat16_0.xyz = textureGrad(_MainTex, u_xlat1.xy, vec4(u_xlat11.xyxx).xy, vec4(u_xlat0.xyxx).xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_0.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat1.xy = vs_TEXCOORD1.xz / _Sizes.yy;
    u_xlat16_1.xyz = texture(_MossTex, u_xlat1.xy).xyz;
    u_xlat16_9 = dot(u_xlat16_1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat15 = (-u_xlat16_4.x) + u_xlat16_9;
    u_xlat16 = vs_TEXCOORD1.z + vs_TEXCOORD1.x;
    u_xlat3.xy = vec2(u_xlat16) * vec2(0.230000004, 0.129999995);
    u_xlat13.xy = vs_TEXCOORD1.yy * vec2(0.272000015, 0.463999987);
    u_xlat16 = sin(u_xlat13.x);
    u_xlat16 = u_xlat16 * 1.60000002 + u_xlat3.x;
    u_xlat17 = sin(u_xlat3.y);
    u_xlat17 = u_xlat17 * 1.89999998 + u_xlat13.y;
    u_xlat17 = sin(u_xlat17);
    u_xlat16 = sin(u_xlat16);
    u_xlat16 = u_xlat16 * 0.100000001;
    u_xlat3.xy = vec2(u_xlat16) * vec2(u_xlat17) + vec2(0.219999999, -1.86264515e-09);
    u_xlat16 = u_xlat3.y * 1.20000005 + u_xlat2.y;
    u_xlat16_4.x = u_xlat3.x + 0.0299999993;
    u_xlat17 = u_xlat16_4.x * 2.0999999 + 0.449999988;
    u_xlat15 = u_xlat15 * 0.800000012 + u_xlat16;
    u_xlat15 = u_xlat15 + -0.550000012;
    u_xlat15 = u_xlat15 * 4.0;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat16 = u_xlat15 * -2.0 + 3.0;
    u_xlat15 = u_xlat15 * u_xlat15;
    u_xlat15 = u_xlat15 * u_xlat16;
    u_xlat15 = u_xlat15 * _Moss;
    u_xlat3.xyz = u_xlat16_0.xyz * vec3(u_xlat17);
    u_xlat0.xyz = (-u_xlat16_0.xyz) * vec3(u_xlat17) + u_xlat16_1.xyz;
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + u_xlat3.xyz;
    u_xlat0.xyz = u_xlat0.xyz * _Color.xyz;
    u_xlat16_4.xyz = u_xlat0.xyz * vs_COLOR0.xxx;
    u_xlat0 = u_xlat2.yyyy * vs_TEXCOORD7;
    u_xlat0 = vs_TEXCOORD6 * u_xlat2.xxxx + u_xlat0;
    u_xlat0 = vs_TEXCOORD8 * u_xlat2.zzzz + u_xlat0;
    u_xlat1.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat1.xyz = u_xlat1.xxx * _LightColor0.xyz;
    u_xlat1.xyz = u_xlat1.xyz * vs_TEXCOORD3.www + vs_TEXCOORD3.xyz;
    u_xlat2 = vs_TEXCOORD7 * vs_TEXCOORD7;
    u_xlat2 = vs_TEXCOORD6 * vs_TEXCOORD6 + u_xlat2;
    u_xlat2 = vs_TEXCOORD8 * vs_TEXCOORD8 + u_xlat2;
    u_xlat2 = max(u_xlat2, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat3 = inversesqrt(u_xlat2);
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat0 = max(u_xlat0, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat0 = u_xlat0 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat3 = (-u_xlat2) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat3 = max(u_xlat3, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat3 = u_xlat3 * u_xlat3;
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat3 = u_xlat2 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat2.xy = min(u_xlat2.yw, u_xlat2.xz);
    u_xlat16 = min(u_xlat2.y, u_xlat2.x);
    u_xlatb16 = u_xlat16<1.0;
    u_xlat0 = u_xlat0 / u_xlat3;
    u_xlat2.xyz = u_xlat0.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat0.xxx + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[2].xyz * u_xlat0.zzz + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[3].xyz * u_xlat0.www + u_xlat0.xyz;
    u_xlat0.xyz = bool(u_xlatb16) ? u_xlat0.xyz : vec3(0.0, 0.0, 0.0);
    u_xlat0.xyz = u_xlat0.xyz + u_xlat1.xyz;
    u_xlat0.xyz = u_xlat0.xyz * u_xlat16_4.xyz;
    SV_Target0.xyz = u_xlat0.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "LIGHTPROBE_SH" }
"// 8182 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "LIGHTPROBE_SH" "STEREO_MULTIVIEW_ON" }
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
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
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
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
highp vec2 vs_TEXCOORD0;
out highp vec3 vs_TEXCOORD1;
out highp vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out mediump vec4 vs_COLOR0;
flat out highp uint vs_BLENDINDICES0;
vec3 u_xlat0;
vec4 u_xlat1;
mediump vec3 u_xlat16_2;
mediump vec4 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec3 u_xlat5;
vec3 u_xlat6;
float u_xlat7;
float u_xlat11;
float u_xlat12;
vec2 u_xlat13;
vec2 u_xlat17;
float u_xlat18;
int u_xlati18;
float u_xlat19;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlati18 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati18 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati18] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati18 + 2)] * u_xlat0.zzzz + u_xlat1;
    gl_Position = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati18 + 3)];
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat0.xyz;
    u_xlat1.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat1.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat1.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat18 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat18 = inversesqrt(u_xlat18);
    u_xlat1.xyz = vec3(u_xlat18) * u_xlat1.xyz;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
    u_xlat16_2.x = u_xlat1.y * u_xlat1.y;
    u_xlat16_2.x = u_xlat1.x * u_xlat1.x + (-u_xlat16_2.x);
    u_xlat16_3 = u_xlat1.yzzx * u_xlat1.xyzz;
    u_xlat16_4.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_4.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_4.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_2.xyz = unity_SHC.xyz * u_xlat16_2.xxx + u_xlat16_4.xyz;
    u_xlat1.w = 1.0;
    u_xlat16_3.x = dot(unity_SHAr, u_xlat1);
    u_xlat16_3.y = dot(unity_SHAg, u_xlat1);
    u_xlat16_3.z = dot(unity_SHAb, u_xlat1);
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat17.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat17.xy = vec2(1.0, 1.0) / u_xlat17.xy;
    u_xlat5.xy = u_xlat17.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat17.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat17.xy;
    u_xlat6.xz = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat6.xz = u_xlat6.xz * vec2(2.5, 2.5);
    u_xlat6.xz = clamp(u_xlat6.xz, 0.0, 1.0);
    u_xlat17.xy = u_xlat6.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat6.xz;
    u_xlat6.xz = (-u_xlat17.xy) * u_xlat6.xz + vec2(1.0, 1.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat5.xy;
    u_xlat5.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat0.xz = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat19 = dot(u_xlat1.xz, u_xlat5.xy);
    u_xlat5.x = dot(u_xlat5.xy, u_xlat5.xy);
    u_xlat5.x = sqrt(u_xlat5.x);
    u_xlat11 = max(u_xlat5.x, 0.00100000005);
    u_xlat5.x = u_xlat5.x / _DimRoomA.w;
    u_xlat5.xz = u_xlat5.xx + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat19 = u_xlat19 / u_xlat11;
    u_xlat7 = abs(u_xlat1.y) * 1.5 + 0.200000003;
    u_xlat1.x = dot(u_xlat1.xz, u_xlat0.xz);
    u_xlat0.x = dot(u_xlat0.xz, u_xlat0.xz);
    u_xlat0.x = sqrt(u_xlat0.x);
    u_xlat12 = (-u_xlat19) * 2.0 + u_xlat7;
    u_xlat12 = clamp(u_xlat12, 0.0, 1.0);
    u_xlat13.xy = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xz * u_xlat5.xz;
    u_xlat13.xy = (-u_xlat13.xy) * u_xlat5.xy + vec2(1.0, 1.0);
    u_xlat12 = u_xlat12 * u_xlat13.y;
    u_xlat12 = max(u_xlat12, u_xlat13.x);
    u_xlat6.x = u_xlat6.x * u_xlat12;
    u_xlat12 = max(u_xlat0.x, 0.00100000005);
    u_xlat0.x = u_xlat0.x / _DimRoomB.w;
    u_xlat13.xy = u_xlat0.xx + vec2(-0.600000024, -0.949999988);
    u_xlat13.xy = u_xlat13.xy * vec2(5.00000048, 6.66666508);
    u_xlat13.xy = clamp(u_xlat13.xy, 0.0, 1.0);
    u_xlat0.x = u_xlat1.x / u_xlat12;
    u_xlat0.x = (-u_xlat0.x) * 2.0 + u_xlat7;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat1.xy = u_xlat13.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat13.xy = u_xlat13.xy * u_xlat13.xy;
    u_xlat1.xy = (-u_xlat1.xy) * u_xlat13.xy + vec2(1.0, 1.0);
    u_xlat0.x = u_xlat0.x * u_xlat1.y;
    u_xlat0.x = max(u_xlat0.x, u_xlat1.x);
    u_xlat0.x = u_xlat6.z * u_xlat0.x;
    u_xlat0.x = max(u_xlat0.x, u_xlat6.x);
    u_xlat0.x = (-_DimLevel) * u_xlat0.x + 1.0;
    vs_TEXCOORD3.xyz = u_xlat0.xxx * u_xlat16_2.xyz;
    vs_TEXCOORD3.w = u_xlat0.x;
    vs_TEXCOORD6 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_COLOR0 = in_COLOR0;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 _LightColor0;
uniform 	mediump vec4 _Color;
uniform 	vec4 _Sizes;
uniform 	float _Moss;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _MossTex;
in highp  vec3 vs_TEXCOORD1;
in highp  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in mediump  vec4 vs_COLOR0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec4 u_xlat1;
mediump vec3 u_xlat16_1;
vec4 u_xlat2;
vec4 u_xlat3;
mediump vec3 u_xlat16_4;
vec2 u_xlat5;
bool u_xlatb5;
mediump float u_xlat16_9;
vec2 u_xlat11;
vec2 u_xlat13;
float u_xlat15;
float u_xlat16;
bool u_xlatb16;
float u_xlat17;
bool u_xlatb17;
void main()
{
    u_xlat0.xyz = vs_TEXCOORD1.xyz / _Sizes.xxx;
    u_xlat1.x = dot(u_xlat0.xz, vec2(0.709999979, 0.529999971));
    u_xlat1.x = sin(u_xlat1.x);
    u_xlat0.w = u_xlat1.x * 0.349999994 + u_xlat0.y;
    u_xlat1 = u_xlat0.xzxw + vec4(0.370000005, 0.370000005, 0.610000014, 0.610000014);
    u_xlat5.x = dot(vs_TEXCOORD2.xyz, vs_TEXCOORD2.xyz);
    u_xlat5.x = inversesqrt(u_xlat5.x);
    u_xlat2.xyz = u_xlat5.xxx * vs_TEXCOORD2.xyz;
    u_xlatb5 = abs(u_xlat2.z)<abs(u_xlat2.x);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat0.zw : u_xlat1.zw;
    u_xlatb17 = 0.75<abs(u_xlat2.y);
    u_xlat1.xy = (bool(u_xlatb17)) ? u_xlat1.xy : u_xlat11.xy;
    u_xlat3.xyz = dFdx(u_xlat0.xwz);
    u_xlat0.xzw = dFdy(u_xlat0.xwz);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat3.zy : u_xlat3.xy;
    u_xlat11.xy = (bool(u_xlatb17)) ? u_xlat3.xz : u_xlat11.xy;
    u_xlat5.xy = (bool(u_xlatb5)) ? u_xlat0.wz : u_xlat0.xz;
    u_xlat0.xy = (bool(u_xlatb17)) ? u_xlat0.xw : u_xlat5.xy;
    u_xlat16_0.xyz = textureGrad(_MainTex, u_xlat1.xy, vec4(u_xlat11.xyxx).xy, vec4(u_xlat0.xyxx).xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_0.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat1.xy = vs_TEXCOORD1.xz / _Sizes.yy;
    u_xlat16_1.xyz = texture(_MossTex, u_xlat1.xy).xyz;
    u_xlat16_9 = dot(u_xlat16_1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat15 = (-u_xlat16_4.x) + u_xlat16_9;
    u_xlat16 = vs_TEXCOORD1.z + vs_TEXCOORD1.x;
    u_xlat3.xy = vec2(u_xlat16) * vec2(0.230000004, 0.129999995);
    u_xlat13.xy = vs_TEXCOORD1.yy * vec2(0.272000015, 0.463999987);
    u_xlat16 = sin(u_xlat13.x);
    u_xlat16 = u_xlat16 * 1.60000002 + u_xlat3.x;
    u_xlat17 = sin(u_xlat3.y);
    u_xlat17 = u_xlat17 * 1.89999998 + u_xlat13.y;
    u_xlat17 = sin(u_xlat17);
    u_xlat16 = sin(u_xlat16);
    u_xlat16 = u_xlat16 * 0.100000001;
    u_xlat3.xy = vec2(u_xlat16) * vec2(u_xlat17) + vec2(0.219999999, -1.86264515e-09);
    u_xlat16 = u_xlat3.y * 1.20000005 + u_xlat2.y;
    u_xlat16_4.x = u_xlat3.x + 0.0299999993;
    u_xlat17 = u_xlat16_4.x * 2.0999999 + 0.449999988;
    u_xlat15 = u_xlat15 * 0.800000012 + u_xlat16;
    u_xlat15 = u_xlat15 + -0.550000012;
    u_xlat15 = u_xlat15 * 4.0;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat16 = u_xlat15 * -2.0 + 3.0;
    u_xlat15 = u_xlat15 * u_xlat15;
    u_xlat15 = u_xlat15 * u_xlat16;
    u_xlat15 = u_xlat15 * _Moss;
    u_xlat3.xyz = u_xlat16_0.xyz * vec3(u_xlat17);
    u_xlat0.xyz = (-u_xlat16_0.xyz) * vec3(u_xlat17) + u_xlat16_1.xyz;
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + u_xlat3.xyz;
    u_xlat0.xyz = u_xlat0.xyz * _Color.xyz;
    u_xlat16_4.xyz = u_xlat0.xyz * vs_COLOR0.xxx;
    u_xlat0 = u_xlat2.yyyy * vs_TEXCOORD7;
    u_xlat0 = vs_TEXCOORD6 * u_xlat2.xxxx + u_xlat0;
    u_xlat0 = vs_TEXCOORD8 * u_xlat2.zzzz + u_xlat0;
    u_xlat1.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat1.xyz = u_xlat1.xxx * _LightColor0.xyz;
    u_xlat1.xyz = u_xlat1.xyz * vs_TEXCOORD3.www + vs_TEXCOORD3.xyz;
    u_xlat2 = vs_TEXCOORD7 * vs_TEXCOORD7;
    u_xlat2 = vs_TEXCOORD6 * vs_TEXCOORD6 + u_xlat2;
    u_xlat2 = vs_TEXCOORD8 * vs_TEXCOORD8 + u_xlat2;
    u_xlat2 = max(u_xlat2, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat3 = inversesqrt(u_xlat2);
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat0 = max(u_xlat0, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat0 = u_xlat0 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat3 = (-u_xlat2) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat3 = max(u_xlat3, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat3 = u_xlat3 * u_xlat3;
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat3 = u_xlat2 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat2.xy = min(u_xlat2.yw, u_xlat2.xz);
    u_xlat16 = min(u_xlat2.y, u_xlat2.x);
    u_xlatb16 = u_xlat16<1.0;
    u_xlat0 = u_xlat0 / u_xlat3;
    u_xlat2.xyz = u_xlat0.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat0.xxx + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[2].xyz * u_xlat0.zzz + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[3].xyz * u_xlat0.www + u_xlat0.xyz;
    u_xlat0.xyz = bool(u_xlatb16) ? u_xlat0.xyz : vec3(0.0, 0.0, 0.0);
    u_xlat0.xyz = u_xlat0.xyz + u_xlat1.xyz;
    u_xlat0.xyz = u_xlat0.xyz * u_xlat16_4.xyz;
    SV_Target0.xyz = u_xlat0.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "LIGHTPROBE_SH" "STEREO_MULTIVIEW_ON" }
"// 8568 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "LIGHTMAP_ON" }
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
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
highp vec2 vs_TEXCOORD0;
out highp vec3 vs_TEXCOORD1;
out highp vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out mediump vec4 vs_COLOR0;
vec3 u_xlat0;
vec4 u_xlat1;
mediump vec3 u_xlat16_2;
mediump vec4 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec3 u_xlat5;
vec3 u_xlat6;
float u_xlat7;
float u_xlat11;
float u_xlat12;
vec2 u_xlat13;
vec2 u_xlat17;
float u_xlat18;
float u_xlat19;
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
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat0.xyz;
    u_xlat1.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat1.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat1.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat18 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat18 = inversesqrt(u_xlat18);
    u_xlat1.xyz = vec3(u_xlat18) * u_xlat1.xyz;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
    u_xlat16_2.x = u_xlat1.y * u_xlat1.y;
    u_xlat16_2.x = u_xlat1.x * u_xlat1.x + (-u_xlat16_2.x);
    u_xlat16_3 = u_xlat1.yzzx * u_xlat1.xyzz;
    u_xlat16_4.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_4.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_4.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_2.xyz = unity_SHC.xyz * u_xlat16_2.xxx + u_xlat16_4.xyz;
    u_xlat1.w = 1.0;
    u_xlat16_3.x = dot(unity_SHAr, u_xlat1);
    u_xlat16_3.y = dot(unity_SHAg, u_xlat1);
    u_xlat16_3.z = dot(unity_SHAb, u_xlat1);
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat17.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat17.xy = vec2(1.0, 1.0) / u_xlat17.xy;
    u_xlat5.xy = u_xlat17.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat17.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat17.xy;
    u_xlat6.xz = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat6.xz = u_xlat6.xz * vec2(2.5, 2.5);
    u_xlat6.xz = clamp(u_xlat6.xz, 0.0, 1.0);
    u_xlat17.xy = u_xlat6.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat6.xz;
    u_xlat6.xz = (-u_xlat17.xy) * u_xlat6.xz + vec2(1.0, 1.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat5.xy;
    u_xlat5.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat0.xz = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat19 = dot(u_xlat1.xz, u_xlat5.xy);
    u_xlat5.x = dot(u_xlat5.xy, u_xlat5.xy);
    u_xlat5.x = sqrt(u_xlat5.x);
    u_xlat11 = max(u_xlat5.x, 0.00100000005);
    u_xlat5.x = u_xlat5.x / _DimRoomA.w;
    u_xlat5.xz = u_xlat5.xx + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat19 = u_xlat19 / u_xlat11;
    u_xlat7 = abs(u_xlat1.y) * 1.5 + 0.200000003;
    u_xlat1.x = dot(u_xlat1.xz, u_xlat0.xz);
    u_xlat0.x = dot(u_xlat0.xz, u_xlat0.xz);
    u_xlat0.x = sqrt(u_xlat0.x);
    u_xlat12 = (-u_xlat19) * 2.0 + u_xlat7;
    u_xlat12 = clamp(u_xlat12, 0.0, 1.0);
    u_xlat13.xy = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xz * u_xlat5.xz;
    u_xlat13.xy = (-u_xlat13.xy) * u_xlat5.xy + vec2(1.0, 1.0);
    u_xlat12 = u_xlat12 * u_xlat13.y;
    u_xlat12 = max(u_xlat12, u_xlat13.x);
    u_xlat6.x = u_xlat6.x * u_xlat12;
    u_xlat12 = max(u_xlat0.x, 0.00100000005);
    u_xlat0.x = u_xlat0.x / _DimRoomB.w;
    u_xlat13.xy = u_xlat0.xx + vec2(-0.600000024, -0.949999988);
    u_xlat13.xy = u_xlat13.xy * vec2(5.00000048, 6.66666508);
    u_xlat13.xy = clamp(u_xlat13.xy, 0.0, 1.0);
    u_xlat0.x = u_xlat1.x / u_xlat12;
    u_xlat0.x = (-u_xlat0.x) * 2.0 + u_xlat7;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat1.xy = u_xlat13.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat13.xy = u_xlat13.xy * u_xlat13.xy;
    u_xlat1.xy = (-u_xlat1.xy) * u_xlat13.xy + vec2(1.0, 1.0);
    u_xlat0.x = u_xlat0.x * u_xlat1.y;
    u_xlat0.x = max(u_xlat0.x, u_xlat1.x);
    u_xlat0.x = u_xlat6.z * u_xlat0.x;
    u_xlat0.x = max(u_xlat0.x, u_xlat6.x);
    u_xlat0.x = (-_DimLevel) * u_xlat0.x + 1.0;
    vs_TEXCOORD3.xyz = u_xlat0.xxx * u_xlat16_2.xyz;
    vs_TEXCOORD3.w = u_xlat0.x;
    vs_TEXCOORD6 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_COLOR0 = in_COLOR0;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 _LightColor0;
uniform 	mediump vec4 _Color;
uniform 	vec4 _Sizes;
uniform 	float _Moss;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _MossTex;
in highp  vec3 vs_TEXCOORD1;
in highp  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in mediump  vec4 vs_COLOR0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec4 u_xlat1;
mediump vec3 u_xlat16_1;
vec4 u_xlat2;
vec4 u_xlat3;
mediump vec3 u_xlat16_4;
vec2 u_xlat5;
bool u_xlatb5;
mediump float u_xlat16_9;
vec2 u_xlat11;
vec2 u_xlat13;
float u_xlat15;
float u_xlat16;
bool u_xlatb16;
float u_xlat17;
bool u_xlatb17;
void main()
{
    u_xlat0.xyz = vs_TEXCOORD1.xyz / _Sizes.xxx;
    u_xlat1.x = dot(u_xlat0.xz, vec2(0.709999979, 0.529999971));
    u_xlat1.x = sin(u_xlat1.x);
    u_xlat0.w = u_xlat1.x * 0.349999994 + u_xlat0.y;
    u_xlat1 = u_xlat0.xzxw + vec4(0.370000005, 0.370000005, 0.610000014, 0.610000014);
    u_xlat5.x = dot(vs_TEXCOORD2.xyz, vs_TEXCOORD2.xyz);
    u_xlat5.x = inversesqrt(u_xlat5.x);
    u_xlat2.xyz = u_xlat5.xxx * vs_TEXCOORD2.xyz;
    u_xlatb5 = abs(u_xlat2.z)<abs(u_xlat2.x);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat0.zw : u_xlat1.zw;
    u_xlatb17 = 0.75<abs(u_xlat2.y);
    u_xlat1.xy = (bool(u_xlatb17)) ? u_xlat1.xy : u_xlat11.xy;
    u_xlat3.xyz = dFdx(u_xlat0.xwz);
    u_xlat0.xzw = dFdy(u_xlat0.xwz);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat3.zy : u_xlat3.xy;
    u_xlat11.xy = (bool(u_xlatb17)) ? u_xlat3.xz : u_xlat11.xy;
    u_xlat5.xy = (bool(u_xlatb5)) ? u_xlat0.wz : u_xlat0.xz;
    u_xlat0.xy = (bool(u_xlatb17)) ? u_xlat0.xw : u_xlat5.xy;
    u_xlat16_0.xyz = textureGrad(_MainTex, u_xlat1.xy, vec4(u_xlat11.xyxx).xy, vec4(u_xlat0.xyxx).xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_0.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat1.xy = vs_TEXCOORD1.xz / _Sizes.yy;
    u_xlat16_1.xyz = texture(_MossTex, u_xlat1.xy).xyz;
    u_xlat16_9 = dot(u_xlat16_1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat15 = (-u_xlat16_4.x) + u_xlat16_9;
    u_xlat16 = vs_TEXCOORD1.z + vs_TEXCOORD1.x;
    u_xlat3.xy = vec2(u_xlat16) * vec2(0.230000004, 0.129999995);
    u_xlat13.xy = vs_TEXCOORD1.yy * vec2(0.272000015, 0.463999987);
    u_xlat16 = sin(u_xlat13.x);
    u_xlat16 = u_xlat16 * 1.60000002 + u_xlat3.x;
    u_xlat17 = sin(u_xlat3.y);
    u_xlat17 = u_xlat17 * 1.89999998 + u_xlat13.y;
    u_xlat17 = sin(u_xlat17);
    u_xlat16 = sin(u_xlat16);
    u_xlat16 = u_xlat16 * 0.100000001;
    u_xlat3.xy = vec2(u_xlat16) * vec2(u_xlat17) + vec2(0.219999999, -1.86264515e-09);
    u_xlat16 = u_xlat3.y * 1.20000005 + u_xlat2.y;
    u_xlat16_4.x = u_xlat3.x + 0.0299999993;
    u_xlat17 = u_xlat16_4.x * 2.0999999 + 0.449999988;
    u_xlat15 = u_xlat15 * 0.800000012 + u_xlat16;
    u_xlat15 = u_xlat15 + -0.550000012;
    u_xlat15 = u_xlat15 * 4.0;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat16 = u_xlat15 * -2.0 + 3.0;
    u_xlat15 = u_xlat15 * u_xlat15;
    u_xlat15 = u_xlat15 * u_xlat16;
    u_xlat15 = u_xlat15 * _Moss;
    u_xlat3.xyz = u_xlat16_0.xyz * vec3(u_xlat17);
    u_xlat0.xyz = (-u_xlat16_0.xyz) * vec3(u_xlat17) + u_xlat16_1.xyz;
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + u_xlat3.xyz;
    u_xlat0.xyz = u_xlat0.xyz * _Color.xyz;
    u_xlat16_4.xyz = u_xlat0.xyz * vs_COLOR0.xxx;
    u_xlat0 = u_xlat2.yyyy * vs_TEXCOORD7;
    u_xlat0 = vs_TEXCOORD6 * u_xlat2.xxxx + u_xlat0;
    u_xlat0 = vs_TEXCOORD8 * u_xlat2.zzzz + u_xlat0;
    u_xlat1.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat1.xyz = u_xlat1.xxx * _LightColor0.xyz;
    u_xlat1.xyz = u_xlat1.xyz * vs_TEXCOORD3.www + vs_TEXCOORD3.xyz;
    u_xlat2 = vs_TEXCOORD7 * vs_TEXCOORD7;
    u_xlat2 = vs_TEXCOORD6 * vs_TEXCOORD6 + u_xlat2;
    u_xlat2 = vs_TEXCOORD8 * vs_TEXCOORD8 + u_xlat2;
    u_xlat2 = max(u_xlat2, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat3 = inversesqrt(u_xlat2);
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat0 = max(u_xlat0, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat0 = u_xlat0 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat3 = (-u_xlat2) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat3 = max(u_xlat3, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat3 = u_xlat3 * u_xlat3;
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat3 = u_xlat2 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat2.xy = min(u_xlat2.yw, u_xlat2.xz);
    u_xlat16 = min(u_xlat2.y, u_xlat2.x);
    u_xlatb16 = u_xlat16<1.0;
    u_xlat0 = u_xlat0 / u_xlat3;
    u_xlat2.xyz = u_xlat0.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat0.xxx + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[2].xyz * u_xlat0.zzz + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[3].xyz * u_xlat0.www + u_xlat0.xyz;
    u_xlat0.xyz = bool(u_xlatb16) ? u_xlat0.xyz : vec3(0.0, 0.0, 0.0);
    u_xlat0.xyz = u_xlat0.xyz + u_xlat1.xyz;
    u_xlat0.xyz = u_xlat0.xyz * u_xlat16_4.xyz;
    SV_Target0.xyz = u_xlat0.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "LIGHTMAP_ON" }
"// 8182 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "LIGHTMAP_ON" "STEREO_MULTIVIEW_ON" }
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
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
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
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
highp vec2 vs_TEXCOORD0;
out highp vec3 vs_TEXCOORD1;
out highp vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out mediump vec4 vs_COLOR0;
flat out highp uint vs_BLENDINDICES0;
vec3 u_xlat0;
vec4 u_xlat1;
mediump vec3 u_xlat16_2;
mediump vec4 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec3 u_xlat5;
vec3 u_xlat6;
float u_xlat7;
float u_xlat11;
float u_xlat12;
vec2 u_xlat13;
vec2 u_xlat17;
float u_xlat18;
int u_xlati18;
float u_xlat19;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlati18 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati18 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati18] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati18 + 2)] * u_xlat0.zzzz + u_xlat1;
    gl_Position = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati18 + 3)];
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat0.xyz;
    u_xlat1.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat1.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat1.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat18 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat18 = inversesqrt(u_xlat18);
    u_xlat1.xyz = vec3(u_xlat18) * u_xlat1.xyz;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
    u_xlat16_2.x = u_xlat1.y * u_xlat1.y;
    u_xlat16_2.x = u_xlat1.x * u_xlat1.x + (-u_xlat16_2.x);
    u_xlat16_3 = u_xlat1.yzzx * u_xlat1.xyzz;
    u_xlat16_4.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_4.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_4.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_2.xyz = unity_SHC.xyz * u_xlat16_2.xxx + u_xlat16_4.xyz;
    u_xlat1.w = 1.0;
    u_xlat16_3.x = dot(unity_SHAr, u_xlat1);
    u_xlat16_3.y = dot(unity_SHAg, u_xlat1);
    u_xlat16_3.z = dot(unity_SHAb, u_xlat1);
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat17.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat17.xy = vec2(1.0, 1.0) / u_xlat17.xy;
    u_xlat5.xy = u_xlat17.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat17.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat17.xy;
    u_xlat6.xz = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat6.xz = u_xlat6.xz * vec2(2.5, 2.5);
    u_xlat6.xz = clamp(u_xlat6.xz, 0.0, 1.0);
    u_xlat17.xy = u_xlat6.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat6.xz;
    u_xlat6.xz = (-u_xlat17.xy) * u_xlat6.xz + vec2(1.0, 1.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat5.xy;
    u_xlat5.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat0.xz = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat19 = dot(u_xlat1.xz, u_xlat5.xy);
    u_xlat5.x = dot(u_xlat5.xy, u_xlat5.xy);
    u_xlat5.x = sqrt(u_xlat5.x);
    u_xlat11 = max(u_xlat5.x, 0.00100000005);
    u_xlat5.x = u_xlat5.x / _DimRoomA.w;
    u_xlat5.xz = u_xlat5.xx + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat19 = u_xlat19 / u_xlat11;
    u_xlat7 = abs(u_xlat1.y) * 1.5 + 0.200000003;
    u_xlat1.x = dot(u_xlat1.xz, u_xlat0.xz);
    u_xlat0.x = dot(u_xlat0.xz, u_xlat0.xz);
    u_xlat0.x = sqrt(u_xlat0.x);
    u_xlat12 = (-u_xlat19) * 2.0 + u_xlat7;
    u_xlat12 = clamp(u_xlat12, 0.0, 1.0);
    u_xlat13.xy = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xz * u_xlat5.xz;
    u_xlat13.xy = (-u_xlat13.xy) * u_xlat5.xy + vec2(1.0, 1.0);
    u_xlat12 = u_xlat12 * u_xlat13.y;
    u_xlat12 = max(u_xlat12, u_xlat13.x);
    u_xlat6.x = u_xlat6.x * u_xlat12;
    u_xlat12 = max(u_xlat0.x, 0.00100000005);
    u_xlat0.x = u_xlat0.x / _DimRoomB.w;
    u_xlat13.xy = u_xlat0.xx + vec2(-0.600000024, -0.949999988);
    u_xlat13.xy = u_xlat13.xy * vec2(5.00000048, 6.66666508);
    u_xlat13.xy = clamp(u_xlat13.xy, 0.0, 1.0);
    u_xlat0.x = u_xlat1.x / u_xlat12;
    u_xlat0.x = (-u_xlat0.x) * 2.0 + u_xlat7;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat1.xy = u_xlat13.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat13.xy = u_xlat13.xy * u_xlat13.xy;
    u_xlat1.xy = (-u_xlat1.xy) * u_xlat13.xy + vec2(1.0, 1.0);
    u_xlat0.x = u_xlat0.x * u_xlat1.y;
    u_xlat0.x = max(u_xlat0.x, u_xlat1.x);
    u_xlat0.x = u_xlat6.z * u_xlat0.x;
    u_xlat0.x = max(u_xlat0.x, u_xlat6.x);
    u_xlat0.x = (-_DimLevel) * u_xlat0.x + 1.0;
    vs_TEXCOORD3.xyz = u_xlat0.xxx * u_xlat16_2.xyz;
    vs_TEXCOORD3.w = u_xlat0.x;
    vs_TEXCOORD6 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_COLOR0 = in_COLOR0;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 _LightColor0;
uniform 	mediump vec4 _Color;
uniform 	vec4 _Sizes;
uniform 	float _Moss;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _MossTex;
in highp  vec3 vs_TEXCOORD1;
in highp  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in mediump  vec4 vs_COLOR0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec4 u_xlat1;
mediump vec3 u_xlat16_1;
vec4 u_xlat2;
vec4 u_xlat3;
mediump vec3 u_xlat16_4;
vec2 u_xlat5;
bool u_xlatb5;
mediump float u_xlat16_9;
vec2 u_xlat11;
vec2 u_xlat13;
float u_xlat15;
float u_xlat16;
bool u_xlatb16;
float u_xlat17;
bool u_xlatb17;
void main()
{
    u_xlat0.xyz = vs_TEXCOORD1.xyz / _Sizes.xxx;
    u_xlat1.x = dot(u_xlat0.xz, vec2(0.709999979, 0.529999971));
    u_xlat1.x = sin(u_xlat1.x);
    u_xlat0.w = u_xlat1.x * 0.349999994 + u_xlat0.y;
    u_xlat1 = u_xlat0.xzxw + vec4(0.370000005, 0.370000005, 0.610000014, 0.610000014);
    u_xlat5.x = dot(vs_TEXCOORD2.xyz, vs_TEXCOORD2.xyz);
    u_xlat5.x = inversesqrt(u_xlat5.x);
    u_xlat2.xyz = u_xlat5.xxx * vs_TEXCOORD2.xyz;
    u_xlatb5 = abs(u_xlat2.z)<abs(u_xlat2.x);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat0.zw : u_xlat1.zw;
    u_xlatb17 = 0.75<abs(u_xlat2.y);
    u_xlat1.xy = (bool(u_xlatb17)) ? u_xlat1.xy : u_xlat11.xy;
    u_xlat3.xyz = dFdx(u_xlat0.xwz);
    u_xlat0.xzw = dFdy(u_xlat0.xwz);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat3.zy : u_xlat3.xy;
    u_xlat11.xy = (bool(u_xlatb17)) ? u_xlat3.xz : u_xlat11.xy;
    u_xlat5.xy = (bool(u_xlatb5)) ? u_xlat0.wz : u_xlat0.xz;
    u_xlat0.xy = (bool(u_xlatb17)) ? u_xlat0.xw : u_xlat5.xy;
    u_xlat16_0.xyz = textureGrad(_MainTex, u_xlat1.xy, vec4(u_xlat11.xyxx).xy, vec4(u_xlat0.xyxx).xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_0.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat1.xy = vs_TEXCOORD1.xz / _Sizes.yy;
    u_xlat16_1.xyz = texture(_MossTex, u_xlat1.xy).xyz;
    u_xlat16_9 = dot(u_xlat16_1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat15 = (-u_xlat16_4.x) + u_xlat16_9;
    u_xlat16 = vs_TEXCOORD1.z + vs_TEXCOORD1.x;
    u_xlat3.xy = vec2(u_xlat16) * vec2(0.230000004, 0.129999995);
    u_xlat13.xy = vs_TEXCOORD1.yy * vec2(0.272000015, 0.463999987);
    u_xlat16 = sin(u_xlat13.x);
    u_xlat16 = u_xlat16 * 1.60000002 + u_xlat3.x;
    u_xlat17 = sin(u_xlat3.y);
    u_xlat17 = u_xlat17 * 1.89999998 + u_xlat13.y;
    u_xlat17 = sin(u_xlat17);
    u_xlat16 = sin(u_xlat16);
    u_xlat16 = u_xlat16 * 0.100000001;
    u_xlat3.xy = vec2(u_xlat16) * vec2(u_xlat17) + vec2(0.219999999, -1.86264515e-09);
    u_xlat16 = u_xlat3.y * 1.20000005 + u_xlat2.y;
    u_xlat16_4.x = u_xlat3.x + 0.0299999993;
    u_xlat17 = u_xlat16_4.x * 2.0999999 + 0.449999988;
    u_xlat15 = u_xlat15 * 0.800000012 + u_xlat16;
    u_xlat15 = u_xlat15 + -0.550000012;
    u_xlat15 = u_xlat15 * 4.0;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat16 = u_xlat15 * -2.0 + 3.0;
    u_xlat15 = u_xlat15 * u_xlat15;
    u_xlat15 = u_xlat15 * u_xlat16;
    u_xlat15 = u_xlat15 * _Moss;
    u_xlat3.xyz = u_xlat16_0.xyz * vec3(u_xlat17);
    u_xlat0.xyz = (-u_xlat16_0.xyz) * vec3(u_xlat17) + u_xlat16_1.xyz;
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + u_xlat3.xyz;
    u_xlat0.xyz = u_xlat0.xyz * _Color.xyz;
    u_xlat16_4.xyz = u_xlat0.xyz * vs_COLOR0.xxx;
    u_xlat0 = u_xlat2.yyyy * vs_TEXCOORD7;
    u_xlat0 = vs_TEXCOORD6 * u_xlat2.xxxx + u_xlat0;
    u_xlat0 = vs_TEXCOORD8 * u_xlat2.zzzz + u_xlat0;
    u_xlat1.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat1.xyz = u_xlat1.xxx * _LightColor0.xyz;
    u_xlat1.xyz = u_xlat1.xyz * vs_TEXCOORD3.www + vs_TEXCOORD3.xyz;
    u_xlat2 = vs_TEXCOORD7 * vs_TEXCOORD7;
    u_xlat2 = vs_TEXCOORD6 * vs_TEXCOORD6 + u_xlat2;
    u_xlat2 = vs_TEXCOORD8 * vs_TEXCOORD8 + u_xlat2;
    u_xlat2 = max(u_xlat2, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat3 = inversesqrt(u_xlat2);
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat0 = max(u_xlat0, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat0 = u_xlat0 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat3 = (-u_xlat2) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat3 = max(u_xlat3, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat3 = u_xlat3 * u_xlat3;
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat3 = u_xlat2 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat2.xy = min(u_xlat2.yw, u_xlat2.xz);
    u_xlat16 = min(u_xlat2.y, u_xlat2.x);
    u_xlatb16 = u_xlat16<1.0;
    u_xlat0 = u_xlat0 / u_xlat3;
    u_xlat2.xyz = u_xlat0.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat0.xxx + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[2].xyz * u_xlat0.zzz + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[3].xyz * u_xlat0.www + u_xlat0.xyz;
    u_xlat0.xyz = bool(u_xlatb16) ? u_xlat0.xyz : vec3(0.0, 0.0, 0.0);
    u_xlat0.xyz = u_xlat0.xyz + u_xlat1.xyz;
    u_xlat0.xyz = u_xlat0.xyz * u_xlat16_4.xyz;
    SV_Target0.xyz = u_xlat0.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "LIGHTMAP_ON" "STEREO_MULTIVIEW_ON" }
"// 8568 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "LIGHTMAP_ON" "LIGHTPROBE_SH" }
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
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
highp vec2 vs_TEXCOORD0;
out highp vec3 vs_TEXCOORD1;
out highp vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out mediump vec4 vs_COLOR0;
vec3 u_xlat0;
vec4 u_xlat1;
mediump vec3 u_xlat16_2;
mediump vec4 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec3 u_xlat5;
vec3 u_xlat6;
float u_xlat7;
float u_xlat11;
float u_xlat12;
vec2 u_xlat13;
vec2 u_xlat17;
float u_xlat18;
float u_xlat19;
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
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat0.xyz;
    u_xlat1.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat1.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat1.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat18 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat18 = inversesqrt(u_xlat18);
    u_xlat1.xyz = vec3(u_xlat18) * u_xlat1.xyz;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
    u_xlat16_2.x = u_xlat1.y * u_xlat1.y;
    u_xlat16_2.x = u_xlat1.x * u_xlat1.x + (-u_xlat16_2.x);
    u_xlat16_3 = u_xlat1.yzzx * u_xlat1.xyzz;
    u_xlat16_4.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_4.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_4.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_2.xyz = unity_SHC.xyz * u_xlat16_2.xxx + u_xlat16_4.xyz;
    u_xlat1.w = 1.0;
    u_xlat16_3.x = dot(unity_SHAr, u_xlat1);
    u_xlat16_3.y = dot(unity_SHAg, u_xlat1);
    u_xlat16_3.z = dot(unity_SHAb, u_xlat1);
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat17.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat17.xy = vec2(1.0, 1.0) / u_xlat17.xy;
    u_xlat5.xy = u_xlat17.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat17.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat17.xy;
    u_xlat6.xz = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat6.xz = u_xlat6.xz * vec2(2.5, 2.5);
    u_xlat6.xz = clamp(u_xlat6.xz, 0.0, 1.0);
    u_xlat17.xy = u_xlat6.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat6.xz;
    u_xlat6.xz = (-u_xlat17.xy) * u_xlat6.xz + vec2(1.0, 1.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat5.xy;
    u_xlat5.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat0.xz = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat19 = dot(u_xlat1.xz, u_xlat5.xy);
    u_xlat5.x = dot(u_xlat5.xy, u_xlat5.xy);
    u_xlat5.x = sqrt(u_xlat5.x);
    u_xlat11 = max(u_xlat5.x, 0.00100000005);
    u_xlat5.x = u_xlat5.x / _DimRoomA.w;
    u_xlat5.xz = u_xlat5.xx + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat19 = u_xlat19 / u_xlat11;
    u_xlat7 = abs(u_xlat1.y) * 1.5 + 0.200000003;
    u_xlat1.x = dot(u_xlat1.xz, u_xlat0.xz);
    u_xlat0.x = dot(u_xlat0.xz, u_xlat0.xz);
    u_xlat0.x = sqrt(u_xlat0.x);
    u_xlat12 = (-u_xlat19) * 2.0 + u_xlat7;
    u_xlat12 = clamp(u_xlat12, 0.0, 1.0);
    u_xlat13.xy = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xz * u_xlat5.xz;
    u_xlat13.xy = (-u_xlat13.xy) * u_xlat5.xy + vec2(1.0, 1.0);
    u_xlat12 = u_xlat12 * u_xlat13.y;
    u_xlat12 = max(u_xlat12, u_xlat13.x);
    u_xlat6.x = u_xlat6.x * u_xlat12;
    u_xlat12 = max(u_xlat0.x, 0.00100000005);
    u_xlat0.x = u_xlat0.x / _DimRoomB.w;
    u_xlat13.xy = u_xlat0.xx + vec2(-0.600000024, -0.949999988);
    u_xlat13.xy = u_xlat13.xy * vec2(5.00000048, 6.66666508);
    u_xlat13.xy = clamp(u_xlat13.xy, 0.0, 1.0);
    u_xlat0.x = u_xlat1.x / u_xlat12;
    u_xlat0.x = (-u_xlat0.x) * 2.0 + u_xlat7;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat1.xy = u_xlat13.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat13.xy = u_xlat13.xy * u_xlat13.xy;
    u_xlat1.xy = (-u_xlat1.xy) * u_xlat13.xy + vec2(1.0, 1.0);
    u_xlat0.x = u_xlat0.x * u_xlat1.y;
    u_xlat0.x = max(u_xlat0.x, u_xlat1.x);
    u_xlat0.x = u_xlat6.z * u_xlat0.x;
    u_xlat0.x = max(u_xlat0.x, u_xlat6.x);
    u_xlat0.x = (-_DimLevel) * u_xlat0.x + 1.0;
    vs_TEXCOORD3.xyz = u_xlat0.xxx * u_xlat16_2.xyz;
    vs_TEXCOORD3.w = u_xlat0.x;
    vs_TEXCOORD6 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_COLOR0 = in_COLOR0;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 _LightColor0;
uniform 	mediump vec4 _Color;
uniform 	vec4 _Sizes;
uniform 	float _Moss;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _MossTex;
in highp  vec3 vs_TEXCOORD1;
in highp  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in mediump  vec4 vs_COLOR0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec4 u_xlat1;
mediump vec3 u_xlat16_1;
vec4 u_xlat2;
vec4 u_xlat3;
mediump vec3 u_xlat16_4;
vec2 u_xlat5;
bool u_xlatb5;
mediump float u_xlat16_9;
vec2 u_xlat11;
vec2 u_xlat13;
float u_xlat15;
float u_xlat16;
bool u_xlatb16;
float u_xlat17;
bool u_xlatb17;
void main()
{
    u_xlat0.xyz = vs_TEXCOORD1.xyz / _Sizes.xxx;
    u_xlat1.x = dot(u_xlat0.xz, vec2(0.709999979, 0.529999971));
    u_xlat1.x = sin(u_xlat1.x);
    u_xlat0.w = u_xlat1.x * 0.349999994 + u_xlat0.y;
    u_xlat1 = u_xlat0.xzxw + vec4(0.370000005, 0.370000005, 0.610000014, 0.610000014);
    u_xlat5.x = dot(vs_TEXCOORD2.xyz, vs_TEXCOORD2.xyz);
    u_xlat5.x = inversesqrt(u_xlat5.x);
    u_xlat2.xyz = u_xlat5.xxx * vs_TEXCOORD2.xyz;
    u_xlatb5 = abs(u_xlat2.z)<abs(u_xlat2.x);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat0.zw : u_xlat1.zw;
    u_xlatb17 = 0.75<abs(u_xlat2.y);
    u_xlat1.xy = (bool(u_xlatb17)) ? u_xlat1.xy : u_xlat11.xy;
    u_xlat3.xyz = dFdx(u_xlat0.xwz);
    u_xlat0.xzw = dFdy(u_xlat0.xwz);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat3.zy : u_xlat3.xy;
    u_xlat11.xy = (bool(u_xlatb17)) ? u_xlat3.xz : u_xlat11.xy;
    u_xlat5.xy = (bool(u_xlatb5)) ? u_xlat0.wz : u_xlat0.xz;
    u_xlat0.xy = (bool(u_xlatb17)) ? u_xlat0.xw : u_xlat5.xy;
    u_xlat16_0.xyz = textureGrad(_MainTex, u_xlat1.xy, vec4(u_xlat11.xyxx).xy, vec4(u_xlat0.xyxx).xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_0.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat1.xy = vs_TEXCOORD1.xz / _Sizes.yy;
    u_xlat16_1.xyz = texture(_MossTex, u_xlat1.xy).xyz;
    u_xlat16_9 = dot(u_xlat16_1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat15 = (-u_xlat16_4.x) + u_xlat16_9;
    u_xlat16 = vs_TEXCOORD1.z + vs_TEXCOORD1.x;
    u_xlat3.xy = vec2(u_xlat16) * vec2(0.230000004, 0.129999995);
    u_xlat13.xy = vs_TEXCOORD1.yy * vec2(0.272000015, 0.463999987);
    u_xlat16 = sin(u_xlat13.x);
    u_xlat16 = u_xlat16 * 1.60000002 + u_xlat3.x;
    u_xlat17 = sin(u_xlat3.y);
    u_xlat17 = u_xlat17 * 1.89999998 + u_xlat13.y;
    u_xlat17 = sin(u_xlat17);
    u_xlat16 = sin(u_xlat16);
    u_xlat16 = u_xlat16 * 0.100000001;
    u_xlat3.xy = vec2(u_xlat16) * vec2(u_xlat17) + vec2(0.219999999, -1.86264515e-09);
    u_xlat16 = u_xlat3.y * 1.20000005 + u_xlat2.y;
    u_xlat16_4.x = u_xlat3.x + 0.0299999993;
    u_xlat17 = u_xlat16_4.x * 2.0999999 + 0.449999988;
    u_xlat15 = u_xlat15 * 0.800000012 + u_xlat16;
    u_xlat15 = u_xlat15 + -0.550000012;
    u_xlat15 = u_xlat15 * 4.0;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat16 = u_xlat15 * -2.0 + 3.0;
    u_xlat15 = u_xlat15 * u_xlat15;
    u_xlat15 = u_xlat15 * u_xlat16;
    u_xlat15 = u_xlat15 * _Moss;
    u_xlat3.xyz = u_xlat16_0.xyz * vec3(u_xlat17);
    u_xlat0.xyz = (-u_xlat16_0.xyz) * vec3(u_xlat17) + u_xlat16_1.xyz;
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + u_xlat3.xyz;
    u_xlat0.xyz = u_xlat0.xyz * _Color.xyz;
    u_xlat16_4.xyz = u_xlat0.xyz * vs_COLOR0.xxx;
    u_xlat0 = u_xlat2.yyyy * vs_TEXCOORD7;
    u_xlat0 = vs_TEXCOORD6 * u_xlat2.xxxx + u_xlat0;
    u_xlat0 = vs_TEXCOORD8 * u_xlat2.zzzz + u_xlat0;
    u_xlat1.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat1.xyz = u_xlat1.xxx * _LightColor0.xyz;
    u_xlat1.xyz = u_xlat1.xyz * vs_TEXCOORD3.www + vs_TEXCOORD3.xyz;
    u_xlat2 = vs_TEXCOORD7 * vs_TEXCOORD7;
    u_xlat2 = vs_TEXCOORD6 * vs_TEXCOORD6 + u_xlat2;
    u_xlat2 = vs_TEXCOORD8 * vs_TEXCOORD8 + u_xlat2;
    u_xlat2 = max(u_xlat2, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat3 = inversesqrt(u_xlat2);
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat0 = max(u_xlat0, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat0 = u_xlat0 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat3 = (-u_xlat2) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat3 = max(u_xlat3, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat3 = u_xlat3 * u_xlat3;
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat3 = u_xlat2 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat2.xy = min(u_xlat2.yw, u_xlat2.xz);
    u_xlat16 = min(u_xlat2.y, u_xlat2.x);
    u_xlatb16 = u_xlat16<1.0;
    u_xlat0 = u_xlat0 / u_xlat3;
    u_xlat2.xyz = u_xlat0.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat0.xxx + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[2].xyz * u_xlat0.zzz + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[3].xyz * u_xlat0.www + u_xlat0.xyz;
    u_xlat0.xyz = bool(u_xlatb16) ? u_xlat0.xyz : vec3(0.0, 0.0, 0.0);
    u_xlat0.xyz = u_xlat0.xyz + u_xlat1.xyz;
    u_xlat0.xyz = u_xlat0.xyz * u_xlat16_4.xyz;
    SV_Target0.xyz = u_xlat0.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "LIGHTMAP_ON" "LIGHTPROBE_SH" }
"// 8182 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "LIGHTMAP_ON" "LIGHTPROBE_SH" "STEREO_MULTIVIEW_ON" }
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
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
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
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
highp vec2 vs_TEXCOORD0;
out highp vec3 vs_TEXCOORD1;
out highp vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out mediump vec4 vs_COLOR0;
flat out highp uint vs_BLENDINDICES0;
vec3 u_xlat0;
vec4 u_xlat1;
mediump vec3 u_xlat16_2;
mediump vec4 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec3 u_xlat5;
vec3 u_xlat6;
float u_xlat7;
float u_xlat11;
float u_xlat12;
vec2 u_xlat13;
vec2 u_xlat17;
float u_xlat18;
int u_xlati18;
float u_xlat19;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlati18 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati18 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati18] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati18 + 2)] * u_xlat0.zzzz + u_xlat1;
    gl_Position = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati18 + 3)];
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat0.xyz;
    u_xlat1.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat1.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat1.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat18 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat18 = inversesqrt(u_xlat18);
    u_xlat1.xyz = vec3(u_xlat18) * u_xlat1.xyz;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
    u_xlat16_2.x = u_xlat1.y * u_xlat1.y;
    u_xlat16_2.x = u_xlat1.x * u_xlat1.x + (-u_xlat16_2.x);
    u_xlat16_3 = u_xlat1.yzzx * u_xlat1.xyzz;
    u_xlat16_4.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_4.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_4.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_2.xyz = unity_SHC.xyz * u_xlat16_2.xxx + u_xlat16_4.xyz;
    u_xlat1.w = 1.0;
    u_xlat16_3.x = dot(unity_SHAr, u_xlat1);
    u_xlat16_3.y = dot(unity_SHAg, u_xlat1);
    u_xlat16_3.z = dot(unity_SHAb, u_xlat1);
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat17.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat17.xy = vec2(1.0, 1.0) / u_xlat17.xy;
    u_xlat5.xy = u_xlat17.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat17.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat17.xy;
    u_xlat6.xz = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat6.xz = u_xlat6.xz * vec2(2.5, 2.5);
    u_xlat6.xz = clamp(u_xlat6.xz, 0.0, 1.0);
    u_xlat17.xy = u_xlat6.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat6.xz;
    u_xlat6.xz = (-u_xlat17.xy) * u_xlat6.xz + vec2(1.0, 1.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat5.xy;
    u_xlat5.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat0.xz = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat19 = dot(u_xlat1.xz, u_xlat5.xy);
    u_xlat5.x = dot(u_xlat5.xy, u_xlat5.xy);
    u_xlat5.x = sqrt(u_xlat5.x);
    u_xlat11 = max(u_xlat5.x, 0.00100000005);
    u_xlat5.x = u_xlat5.x / _DimRoomA.w;
    u_xlat5.xz = u_xlat5.xx + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat19 = u_xlat19 / u_xlat11;
    u_xlat7 = abs(u_xlat1.y) * 1.5 + 0.200000003;
    u_xlat1.x = dot(u_xlat1.xz, u_xlat0.xz);
    u_xlat0.x = dot(u_xlat0.xz, u_xlat0.xz);
    u_xlat0.x = sqrt(u_xlat0.x);
    u_xlat12 = (-u_xlat19) * 2.0 + u_xlat7;
    u_xlat12 = clamp(u_xlat12, 0.0, 1.0);
    u_xlat13.xy = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xz * u_xlat5.xz;
    u_xlat13.xy = (-u_xlat13.xy) * u_xlat5.xy + vec2(1.0, 1.0);
    u_xlat12 = u_xlat12 * u_xlat13.y;
    u_xlat12 = max(u_xlat12, u_xlat13.x);
    u_xlat6.x = u_xlat6.x * u_xlat12;
    u_xlat12 = max(u_xlat0.x, 0.00100000005);
    u_xlat0.x = u_xlat0.x / _DimRoomB.w;
    u_xlat13.xy = u_xlat0.xx + vec2(-0.600000024, -0.949999988);
    u_xlat13.xy = u_xlat13.xy * vec2(5.00000048, 6.66666508);
    u_xlat13.xy = clamp(u_xlat13.xy, 0.0, 1.0);
    u_xlat0.x = u_xlat1.x / u_xlat12;
    u_xlat0.x = (-u_xlat0.x) * 2.0 + u_xlat7;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat1.xy = u_xlat13.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat13.xy = u_xlat13.xy * u_xlat13.xy;
    u_xlat1.xy = (-u_xlat1.xy) * u_xlat13.xy + vec2(1.0, 1.0);
    u_xlat0.x = u_xlat0.x * u_xlat1.y;
    u_xlat0.x = max(u_xlat0.x, u_xlat1.x);
    u_xlat0.x = u_xlat6.z * u_xlat0.x;
    u_xlat0.x = max(u_xlat0.x, u_xlat6.x);
    u_xlat0.x = (-_DimLevel) * u_xlat0.x + 1.0;
    vs_TEXCOORD3.xyz = u_xlat0.xxx * u_xlat16_2.xyz;
    vs_TEXCOORD3.w = u_xlat0.x;
    vs_TEXCOORD6 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_COLOR0 = in_COLOR0;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 _LightColor0;
uniform 	mediump vec4 _Color;
uniform 	vec4 _Sizes;
uniform 	float _Moss;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _MossTex;
in highp  vec3 vs_TEXCOORD1;
in highp  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in mediump  vec4 vs_COLOR0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec4 u_xlat1;
mediump vec3 u_xlat16_1;
vec4 u_xlat2;
vec4 u_xlat3;
mediump vec3 u_xlat16_4;
vec2 u_xlat5;
bool u_xlatb5;
mediump float u_xlat16_9;
vec2 u_xlat11;
vec2 u_xlat13;
float u_xlat15;
float u_xlat16;
bool u_xlatb16;
float u_xlat17;
bool u_xlatb17;
void main()
{
    u_xlat0.xyz = vs_TEXCOORD1.xyz / _Sizes.xxx;
    u_xlat1.x = dot(u_xlat0.xz, vec2(0.709999979, 0.529999971));
    u_xlat1.x = sin(u_xlat1.x);
    u_xlat0.w = u_xlat1.x * 0.349999994 + u_xlat0.y;
    u_xlat1 = u_xlat0.xzxw + vec4(0.370000005, 0.370000005, 0.610000014, 0.610000014);
    u_xlat5.x = dot(vs_TEXCOORD2.xyz, vs_TEXCOORD2.xyz);
    u_xlat5.x = inversesqrt(u_xlat5.x);
    u_xlat2.xyz = u_xlat5.xxx * vs_TEXCOORD2.xyz;
    u_xlatb5 = abs(u_xlat2.z)<abs(u_xlat2.x);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat0.zw : u_xlat1.zw;
    u_xlatb17 = 0.75<abs(u_xlat2.y);
    u_xlat1.xy = (bool(u_xlatb17)) ? u_xlat1.xy : u_xlat11.xy;
    u_xlat3.xyz = dFdx(u_xlat0.xwz);
    u_xlat0.xzw = dFdy(u_xlat0.xwz);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat3.zy : u_xlat3.xy;
    u_xlat11.xy = (bool(u_xlatb17)) ? u_xlat3.xz : u_xlat11.xy;
    u_xlat5.xy = (bool(u_xlatb5)) ? u_xlat0.wz : u_xlat0.xz;
    u_xlat0.xy = (bool(u_xlatb17)) ? u_xlat0.xw : u_xlat5.xy;
    u_xlat16_0.xyz = textureGrad(_MainTex, u_xlat1.xy, vec4(u_xlat11.xyxx).xy, vec4(u_xlat0.xyxx).xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_0.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat1.xy = vs_TEXCOORD1.xz / _Sizes.yy;
    u_xlat16_1.xyz = texture(_MossTex, u_xlat1.xy).xyz;
    u_xlat16_9 = dot(u_xlat16_1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat15 = (-u_xlat16_4.x) + u_xlat16_9;
    u_xlat16 = vs_TEXCOORD1.z + vs_TEXCOORD1.x;
    u_xlat3.xy = vec2(u_xlat16) * vec2(0.230000004, 0.129999995);
    u_xlat13.xy = vs_TEXCOORD1.yy * vec2(0.272000015, 0.463999987);
    u_xlat16 = sin(u_xlat13.x);
    u_xlat16 = u_xlat16 * 1.60000002 + u_xlat3.x;
    u_xlat17 = sin(u_xlat3.y);
    u_xlat17 = u_xlat17 * 1.89999998 + u_xlat13.y;
    u_xlat17 = sin(u_xlat17);
    u_xlat16 = sin(u_xlat16);
    u_xlat16 = u_xlat16 * 0.100000001;
    u_xlat3.xy = vec2(u_xlat16) * vec2(u_xlat17) + vec2(0.219999999, -1.86264515e-09);
    u_xlat16 = u_xlat3.y * 1.20000005 + u_xlat2.y;
    u_xlat16_4.x = u_xlat3.x + 0.0299999993;
    u_xlat17 = u_xlat16_4.x * 2.0999999 + 0.449999988;
    u_xlat15 = u_xlat15 * 0.800000012 + u_xlat16;
    u_xlat15 = u_xlat15 + -0.550000012;
    u_xlat15 = u_xlat15 * 4.0;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat16 = u_xlat15 * -2.0 + 3.0;
    u_xlat15 = u_xlat15 * u_xlat15;
    u_xlat15 = u_xlat15 * u_xlat16;
    u_xlat15 = u_xlat15 * _Moss;
    u_xlat3.xyz = u_xlat16_0.xyz * vec3(u_xlat17);
    u_xlat0.xyz = (-u_xlat16_0.xyz) * vec3(u_xlat17) + u_xlat16_1.xyz;
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + u_xlat3.xyz;
    u_xlat0.xyz = u_xlat0.xyz * _Color.xyz;
    u_xlat16_4.xyz = u_xlat0.xyz * vs_COLOR0.xxx;
    u_xlat0 = u_xlat2.yyyy * vs_TEXCOORD7;
    u_xlat0 = vs_TEXCOORD6 * u_xlat2.xxxx + u_xlat0;
    u_xlat0 = vs_TEXCOORD8 * u_xlat2.zzzz + u_xlat0;
    u_xlat1.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat1.xyz = u_xlat1.xxx * _LightColor0.xyz;
    u_xlat1.xyz = u_xlat1.xyz * vs_TEXCOORD3.www + vs_TEXCOORD3.xyz;
    u_xlat2 = vs_TEXCOORD7 * vs_TEXCOORD7;
    u_xlat2 = vs_TEXCOORD6 * vs_TEXCOORD6 + u_xlat2;
    u_xlat2 = vs_TEXCOORD8 * vs_TEXCOORD8 + u_xlat2;
    u_xlat2 = max(u_xlat2, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat3 = inversesqrt(u_xlat2);
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat0 = max(u_xlat0, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat0 = u_xlat0 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat3 = (-u_xlat2) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat3 = max(u_xlat3, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat3 = u_xlat3 * u_xlat3;
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat3 = u_xlat2 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat2.xy = min(u_xlat2.yw, u_xlat2.xz);
    u_xlat16 = min(u_xlat2.y, u_xlat2.x);
    u_xlatb16 = u_xlat16<1.0;
    u_xlat0 = u_xlat0 / u_xlat3;
    u_xlat2.xyz = u_xlat0.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat0.xxx + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[2].xyz * u_xlat0.zzz + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[3].xyz * u_xlat0.www + u_xlat0.xyz;
    u_xlat0.xyz = bool(u_xlatb16) ? u_xlat0.xyz : vec3(0.0, 0.0, 0.0);
    u_xlat0.xyz = u_xlat0.xyz + u_xlat1.xyz;
    u_xlat0.xyz = u_xlat0.xyz * u_xlat16_4.xyz;
    SV_Target0.xyz = u_xlat0.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "LIGHTMAP_ON" "LIGHTPROBE_SH" "STEREO_MULTIVIEW_ON" }
"// 8568 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "SHADOWS_SCREEN" }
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
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
highp vec2 vs_TEXCOORD0;
out highp vec3 vs_TEXCOORD1;
out highp vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD5;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out mediump vec4 vs_COLOR0;
vec4 u_xlat0;
vec4 u_xlat1;
mediump vec3 u_xlat16_2;
mediump vec4 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec3 u_xlat5;
vec3 u_xlat6;
float u_xlat7;
float u_xlat11;
float u_xlat12;
vec2 u_xlat13;
vec2 u_xlat17;
float u_xlat18;
float u_xlat19;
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
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat0.xyz;
    u_xlat1.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat1.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat1.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat18 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat18 = inversesqrt(u_xlat18);
    u_xlat1.xyz = vec3(u_xlat18) * u_xlat1.xyz;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
    u_xlat16_2.x = u_xlat1.y * u_xlat1.y;
    u_xlat16_2.x = u_xlat1.x * u_xlat1.x + (-u_xlat16_2.x);
    u_xlat16_3 = u_xlat1.yzzx * u_xlat1.xyzz;
    u_xlat16_4.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_4.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_4.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_2.xyz = unity_SHC.xyz * u_xlat16_2.xxx + u_xlat16_4.xyz;
    u_xlat1.w = 1.0;
    u_xlat16_3.x = dot(unity_SHAr, u_xlat1);
    u_xlat16_3.y = dot(unity_SHAg, u_xlat1);
    u_xlat16_3.z = dot(unity_SHAb, u_xlat1);
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat17.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat17.xy = vec2(1.0, 1.0) / u_xlat17.xy;
    u_xlat5.xy = u_xlat17.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat17.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat17.xy;
    u_xlat6.xz = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat6.xz = u_xlat6.xz * vec2(2.5, 2.5);
    u_xlat6.xz = clamp(u_xlat6.xz, 0.0, 1.0);
    u_xlat17.xy = u_xlat6.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat6.xz;
    u_xlat6.xz = (-u_xlat17.xy) * u_xlat6.xz + vec2(1.0, 1.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat5.xy;
    u_xlat5.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat0.xz = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat19 = dot(u_xlat1.xz, u_xlat5.xy);
    u_xlat5.x = dot(u_xlat5.xy, u_xlat5.xy);
    u_xlat5.x = sqrt(u_xlat5.x);
    u_xlat11 = max(u_xlat5.x, 0.00100000005);
    u_xlat5.x = u_xlat5.x / _DimRoomA.w;
    u_xlat5.xz = u_xlat5.xx + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat19 = u_xlat19 / u_xlat11;
    u_xlat7 = abs(u_xlat1.y) * 1.5 + 0.200000003;
    u_xlat1.x = dot(u_xlat1.xz, u_xlat0.xz);
    u_xlat0.x = dot(u_xlat0.xz, u_xlat0.xz);
    u_xlat0.x = sqrt(u_xlat0.x);
    u_xlat12 = (-u_xlat19) * 2.0 + u_xlat7;
    u_xlat12 = clamp(u_xlat12, 0.0, 1.0);
    u_xlat13.xy = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xz * u_xlat5.xz;
    u_xlat13.xy = (-u_xlat13.xy) * u_xlat5.xy + vec2(1.0, 1.0);
    u_xlat12 = u_xlat12 * u_xlat13.y;
    u_xlat12 = max(u_xlat12, u_xlat13.x);
    u_xlat6.x = u_xlat6.x * u_xlat12;
    u_xlat12 = max(u_xlat0.x, 0.00100000005);
    u_xlat0.x = u_xlat0.x / _DimRoomB.w;
    u_xlat13.xy = u_xlat0.xx + vec2(-0.600000024, -0.949999988);
    u_xlat13.xy = u_xlat13.xy * vec2(5.00000048, 6.66666508);
    u_xlat13.xy = clamp(u_xlat13.xy, 0.0, 1.0);
    u_xlat0.x = u_xlat1.x / u_xlat12;
    u_xlat0.x = (-u_xlat0.x) * 2.0 + u_xlat7;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat1.xy = u_xlat13.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat13.xy = u_xlat13.xy * u_xlat13.xy;
    u_xlat1.xy = (-u_xlat1.xy) * u_xlat13.xy + vec2(1.0, 1.0);
    u_xlat0.x = u_xlat0.x * u_xlat1.y;
    u_xlat0.x = max(u_xlat0.x, u_xlat1.x);
    u_xlat0.x = u_xlat6.z * u_xlat0.x;
    u_xlat0.x = max(u_xlat0.x, u_xlat6.x);
    u_xlat0.x = (-_DimLevel) * u_xlat0.x + 1.0;
    vs_TEXCOORD3.xyz = u_xlat0.xxx * u_xlat16_2.xyz;
    vs_TEXCOORD3.w = u_xlat0.x;
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat0.zzzz + u_xlat1;
    vs_TEXCOORD5 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat0.wwww + u_xlat1;
    vs_TEXCOORD6 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_COLOR0 = in_COLOR0;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 _LightColor0;
uniform 	mediump vec4 _Color;
uniform 	vec4 _Sizes;
uniform 	float _Moss;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _MossTex;
UNITY_LOCATION(2) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(3) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  vec3 vs_TEXCOORD1;
in highp  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD5;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in mediump  vec4 vs_COLOR0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec4 u_xlat1;
mediump vec3 u_xlat16_1;
vec4 u_xlat2;
vec4 u_xlat3;
mediump vec3 u_xlat16_4;
vec2 u_xlat5;
bool u_xlatb5;
mediump float u_xlat16_9;
vec2 u_xlat11;
vec2 u_xlat13;
float u_xlat15;
float u_xlat16;
bool u_xlatb16;
float u_xlat17;
bool u_xlatb17;
void main()
{
    u_xlat0.xyz = vs_TEXCOORD1.xyz / _Sizes.xxx;
    u_xlat1.x = dot(u_xlat0.xz, vec2(0.709999979, 0.529999971));
    u_xlat1.x = sin(u_xlat1.x);
    u_xlat0.w = u_xlat1.x * 0.349999994 + u_xlat0.y;
    u_xlat1 = u_xlat0.xzxw + vec4(0.370000005, 0.370000005, 0.610000014, 0.610000014);
    u_xlat5.x = dot(vs_TEXCOORD2.xyz, vs_TEXCOORD2.xyz);
    u_xlat5.x = inversesqrt(u_xlat5.x);
    u_xlat2.xyz = u_xlat5.xxx * vs_TEXCOORD2.xyz;
    u_xlatb5 = abs(u_xlat2.z)<abs(u_xlat2.x);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat0.zw : u_xlat1.zw;
    u_xlatb17 = 0.75<abs(u_xlat2.y);
    u_xlat1.xy = (bool(u_xlatb17)) ? u_xlat1.xy : u_xlat11.xy;
    u_xlat3.xyz = dFdx(u_xlat0.xwz);
    u_xlat0.xzw = dFdy(u_xlat0.xwz);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat3.zy : u_xlat3.xy;
    u_xlat11.xy = (bool(u_xlatb17)) ? u_xlat3.xz : u_xlat11.xy;
    u_xlat5.xy = (bool(u_xlatb5)) ? u_xlat0.wz : u_xlat0.xz;
    u_xlat0.xy = (bool(u_xlatb17)) ? u_xlat0.xw : u_xlat5.xy;
    u_xlat16_0.xyz = textureGrad(_MainTex, u_xlat1.xy, vec4(u_xlat11.xyxx).xy, vec4(u_xlat0.xyxx).xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_0.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat1.xy = vs_TEXCOORD1.xz / _Sizes.yy;
    u_xlat16_1.xyz = texture(_MossTex, u_xlat1.xy).xyz;
    u_xlat16_9 = dot(u_xlat16_1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat15 = (-u_xlat16_4.x) + u_xlat16_9;
    u_xlat16 = vs_TEXCOORD1.z + vs_TEXCOORD1.x;
    u_xlat3.xy = vec2(u_xlat16) * vec2(0.230000004, 0.129999995);
    u_xlat13.xy = vs_TEXCOORD1.yy * vec2(0.272000015, 0.463999987);
    u_xlat16 = sin(u_xlat13.x);
    u_xlat16 = u_xlat16 * 1.60000002 + u_xlat3.x;
    u_xlat17 = sin(u_xlat3.y);
    u_xlat17 = u_xlat17 * 1.89999998 + u_xlat13.y;
    u_xlat17 = sin(u_xlat17);
    u_xlat16 = sin(u_xlat16);
    u_xlat16 = u_xlat16 * 0.100000001;
    u_xlat3.xy = vec2(u_xlat16) * vec2(u_xlat17) + vec2(0.219999999, -1.86264515e-09);
    u_xlat16 = u_xlat3.y * 1.20000005 + u_xlat2.y;
    u_xlat16_4.x = u_xlat3.x + 0.0299999993;
    u_xlat17 = u_xlat16_4.x * 2.0999999 + 0.449999988;
    u_xlat15 = u_xlat15 * 0.800000012 + u_xlat16;
    u_xlat15 = u_xlat15 + -0.550000012;
    u_xlat15 = u_xlat15 * 4.0;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat16 = u_xlat15 * -2.0 + 3.0;
    u_xlat15 = u_xlat15 * u_xlat15;
    u_xlat15 = u_xlat15 * u_xlat16;
    u_xlat15 = u_xlat15 * _Moss;
    u_xlat3.xyz = u_xlat16_0.xyz * vec3(u_xlat17);
    u_xlat0.xyz = (-u_xlat16_0.xyz) * vec3(u_xlat17) + u_xlat16_1.xyz;
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + u_xlat3.xyz;
    u_xlat0.xyz = u_xlat0.xyz * _Color.xyz;
    u_xlat16_4.xyz = u_xlat0.xyz * vs_COLOR0.xxx;
    u_xlat0 = u_xlat2.yyyy * vs_TEXCOORD7;
    u_xlat0 = vs_TEXCOORD6 * u_xlat2.xxxx + u_xlat0;
    u_xlat0 = vs_TEXCOORD8 * u_xlat2.zzzz + u_xlat0;
    u_xlat1.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat1.xyz = u_xlat1.xxx * _LightColor0.xyz;
    u_xlat2 = vs_TEXCOORD7 * vs_TEXCOORD7;
    u_xlat2 = vs_TEXCOORD6 * vs_TEXCOORD6 + u_xlat2;
    u_xlat2 = vs_TEXCOORD8 * vs_TEXCOORD8 + u_xlat2;
    u_xlat2 = max(u_xlat2, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat3 = inversesqrt(u_xlat2);
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat0 = max(u_xlat0, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat0 = u_xlat0 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat3 = (-u_xlat2) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat3 = max(u_xlat3, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat3 = u_xlat3 * u_xlat3;
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat3 = u_xlat2 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat2.xy = min(u_xlat2.yw, u_xlat2.xz);
    u_xlat16 = min(u_xlat2.y, u_xlat2.x);
    u_xlatb16 = u_xlat16<1.0;
    u_xlat0 = u_xlat0 / u_xlat3;
    u_xlat2.xyz = u_xlat0.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat0.xxx + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[2].xyz * u_xlat0.zzz + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[3].xyz * u_xlat0.www + u_xlat0.xyz;
    u_xlat0.xyz = bool(u_xlatb16) ? u_xlat0.xyz : vec3(0.0, 0.0, 0.0);
    vec3 txVec0 = vec3(vs_TEXCOORD5.xy,vs_TEXCOORD5.z);
    u_xlat15 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat16 = (-_LightShadowData.x) + 1.0;
    u_xlat15 = u_xlat15 * u_xlat16 + _LightShadowData.x;
    u_xlat1.xyz = vec3(u_xlat15) * u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz * vs_TEXCOORD3.www + vs_TEXCOORD3.xyz;
    u_xlat0.xyz = u_xlat0.xyz + u_xlat1.xyz;
    u_xlat0.xyz = u_xlat0.xyz * u_xlat16_4.xyz;
    SV_Target0.xyz = u_xlat0.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "SHADOWS_SCREEN" }
"// 8897 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" }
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
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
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
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
highp vec2 vs_TEXCOORD0;
out highp vec3 vs_TEXCOORD1;
out highp vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD5;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out mediump vec4 vs_COLOR0;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec4 u_xlat1;
mediump vec3 u_xlat16_2;
mediump vec4 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec3 u_xlat5;
vec3 u_xlat6;
float u_xlat7;
float u_xlat11;
float u_xlat12;
vec2 u_xlat13;
vec2 u_xlat17;
float u_xlat18;
int u_xlati18;
float u_xlat19;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlati18 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati18 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati18] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati18 + 2)] * u_xlat0.zzzz + u_xlat1;
    gl_Position = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati18 + 3)];
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat0.xyz;
    u_xlat1.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat1.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat1.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat18 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat18 = inversesqrt(u_xlat18);
    u_xlat1.xyz = vec3(u_xlat18) * u_xlat1.xyz;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
    u_xlat16_2.x = u_xlat1.y * u_xlat1.y;
    u_xlat16_2.x = u_xlat1.x * u_xlat1.x + (-u_xlat16_2.x);
    u_xlat16_3 = u_xlat1.yzzx * u_xlat1.xyzz;
    u_xlat16_4.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_4.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_4.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_2.xyz = unity_SHC.xyz * u_xlat16_2.xxx + u_xlat16_4.xyz;
    u_xlat1.w = 1.0;
    u_xlat16_3.x = dot(unity_SHAr, u_xlat1);
    u_xlat16_3.y = dot(unity_SHAg, u_xlat1);
    u_xlat16_3.z = dot(unity_SHAb, u_xlat1);
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat17.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat17.xy = vec2(1.0, 1.0) / u_xlat17.xy;
    u_xlat5.xy = u_xlat17.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat17.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat17.xy;
    u_xlat6.xz = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat6.xz = u_xlat6.xz * vec2(2.5, 2.5);
    u_xlat6.xz = clamp(u_xlat6.xz, 0.0, 1.0);
    u_xlat17.xy = u_xlat6.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat6.xz;
    u_xlat6.xz = (-u_xlat17.xy) * u_xlat6.xz + vec2(1.0, 1.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat5.xy;
    u_xlat5.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat0.xz = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat19 = dot(u_xlat1.xz, u_xlat5.xy);
    u_xlat5.x = dot(u_xlat5.xy, u_xlat5.xy);
    u_xlat5.x = sqrt(u_xlat5.x);
    u_xlat11 = max(u_xlat5.x, 0.00100000005);
    u_xlat5.x = u_xlat5.x / _DimRoomA.w;
    u_xlat5.xz = u_xlat5.xx + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat19 = u_xlat19 / u_xlat11;
    u_xlat7 = abs(u_xlat1.y) * 1.5 + 0.200000003;
    u_xlat1.x = dot(u_xlat1.xz, u_xlat0.xz);
    u_xlat0.x = dot(u_xlat0.xz, u_xlat0.xz);
    u_xlat0.x = sqrt(u_xlat0.x);
    u_xlat12 = (-u_xlat19) * 2.0 + u_xlat7;
    u_xlat12 = clamp(u_xlat12, 0.0, 1.0);
    u_xlat13.xy = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xz * u_xlat5.xz;
    u_xlat13.xy = (-u_xlat13.xy) * u_xlat5.xy + vec2(1.0, 1.0);
    u_xlat12 = u_xlat12 * u_xlat13.y;
    u_xlat12 = max(u_xlat12, u_xlat13.x);
    u_xlat6.x = u_xlat6.x * u_xlat12;
    u_xlat12 = max(u_xlat0.x, 0.00100000005);
    u_xlat0.x = u_xlat0.x / _DimRoomB.w;
    u_xlat13.xy = u_xlat0.xx + vec2(-0.600000024, -0.949999988);
    u_xlat13.xy = u_xlat13.xy * vec2(5.00000048, 6.66666508);
    u_xlat13.xy = clamp(u_xlat13.xy, 0.0, 1.0);
    u_xlat0.x = u_xlat1.x / u_xlat12;
    u_xlat0.x = (-u_xlat0.x) * 2.0 + u_xlat7;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat1.xy = u_xlat13.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat13.xy = u_xlat13.xy * u_xlat13.xy;
    u_xlat1.xy = (-u_xlat1.xy) * u_xlat13.xy + vec2(1.0, 1.0);
    u_xlat0.x = u_xlat0.x * u_xlat1.y;
    u_xlat0.x = max(u_xlat0.x, u_xlat1.x);
    u_xlat0.x = u_xlat6.z * u_xlat0.x;
    u_xlat0.x = max(u_xlat0.x, u_xlat6.x);
    u_xlat0.x = (-_DimLevel) * u_xlat0.x + 1.0;
    vs_TEXCOORD3.xyz = u_xlat0.xxx * u_xlat16_2.xyz;
    vs_TEXCOORD3.w = u_xlat0.x;
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat0.zzzz + u_xlat1;
    vs_TEXCOORD5 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat0.wwww + u_xlat1;
    vs_TEXCOORD6 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_COLOR0 = in_COLOR0;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 _LightColor0;
uniform 	mediump vec4 _Color;
uniform 	vec4 _Sizes;
uniform 	float _Moss;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _MossTex;
UNITY_LOCATION(2) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(3) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  vec3 vs_TEXCOORD1;
in highp  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD5;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in mediump  vec4 vs_COLOR0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec4 u_xlat1;
mediump vec3 u_xlat16_1;
vec4 u_xlat2;
vec4 u_xlat3;
mediump vec3 u_xlat16_4;
vec2 u_xlat5;
bool u_xlatb5;
mediump float u_xlat16_9;
vec2 u_xlat11;
vec2 u_xlat13;
float u_xlat15;
float u_xlat16;
bool u_xlatb16;
float u_xlat17;
bool u_xlatb17;
void main()
{
    u_xlat0.xyz = vs_TEXCOORD1.xyz / _Sizes.xxx;
    u_xlat1.x = dot(u_xlat0.xz, vec2(0.709999979, 0.529999971));
    u_xlat1.x = sin(u_xlat1.x);
    u_xlat0.w = u_xlat1.x * 0.349999994 + u_xlat0.y;
    u_xlat1 = u_xlat0.xzxw + vec4(0.370000005, 0.370000005, 0.610000014, 0.610000014);
    u_xlat5.x = dot(vs_TEXCOORD2.xyz, vs_TEXCOORD2.xyz);
    u_xlat5.x = inversesqrt(u_xlat5.x);
    u_xlat2.xyz = u_xlat5.xxx * vs_TEXCOORD2.xyz;
    u_xlatb5 = abs(u_xlat2.z)<abs(u_xlat2.x);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat0.zw : u_xlat1.zw;
    u_xlatb17 = 0.75<abs(u_xlat2.y);
    u_xlat1.xy = (bool(u_xlatb17)) ? u_xlat1.xy : u_xlat11.xy;
    u_xlat3.xyz = dFdx(u_xlat0.xwz);
    u_xlat0.xzw = dFdy(u_xlat0.xwz);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat3.zy : u_xlat3.xy;
    u_xlat11.xy = (bool(u_xlatb17)) ? u_xlat3.xz : u_xlat11.xy;
    u_xlat5.xy = (bool(u_xlatb5)) ? u_xlat0.wz : u_xlat0.xz;
    u_xlat0.xy = (bool(u_xlatb17)) ? u_xlat0.xw : u_xlat5.xy;
    u_xlat16_0.xyz = textureGrad(_MainTex, u_xlat1.xy, vec4(u_xlat11.xyxx).xy, vec4(u_xlat0.xyxx).xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_0.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat1.xy = vs_TEXCOORD1.xz / _Sizes.yy;
    u_xlat16_1.xyz = texture(_MossTex, u_xlat1.xy).xyz;
    u_xlat16_9 = dot(u_xlat16_1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat15 = (-u_xlat16_4.x) + u_xlat16_9;
    u_xlat16 = vs_TEXCOORD1.z + vs_TEXCOORD1.x;
    u_xlat3.xy = vec2(u_xlat16) * vec2(0.230000004, 0.129999995);
    u_xlat13.xy = vs_TEXCOORD1.yy * vec2(0.272000015, 0.463999987);
    u_xlat16 = sin(u_xlat13.x);
    u_xlat16 = u_xlat16 * 1.60000002 + u_xlat3.x;
    u_xlat17 = sin(u_xlat3.y);
    u_xlat17 = u_xlat17 * 1.89999998 + u_xlat13.y;
    u_xlat17 = sin(u_xlat17);
    u_xlat16 = sin(u_xlat16);
    u_xlat16 = u_xlat16 * 0.100000001;
    u_xlat3.xy = vec2(u_xlat16) * vec2(u_xlat17) + vec2(0.219999999, -1.86264515e-09);
    u_xlat16 = u_xlat3.y * 1.20000005 + u_xlat2.y;
    u_xlat16_4.x = u_xlat3.x + 0.0299999993;
    u_xlat17 = u_xlat16_4.x * 2.0999999 + 0.449999988;
    u_xlat15 = u_xlat15 * 0.800000012 + u_xlat16;
    u_xlat15 = u_xlat15 + -0.550000012;
    u_xlat15 = u_xlat15 * 4.0;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat16 = u_xlat15 * -2.0 + 3.0;
    u_xlat15 = u_xlat15 * u_xlat15;
    u_xlat15 = u_xlat15 * u_xlat16;
    u_xlat15 = u_xlat15 * _Moss;
    u_xlat3.xyz = u_xlat16_0.xyz * vec3(u_xlat17);
    u_xlat0.xyz = (-u_xlat16_0.xyz) * vec3(u_xlat17) + u_xlat16_1.xyz;
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + u_xlat3.xyz;
    u_xlat0.xyz = u_xlat0.xyz * _Color.xyz;
    u_xlat16_4.xyz = u_xlat0.xyz * vs_COLOR0.xxx;
    u_xlat0 = u_xlat2.yyyy * vs_TEXCOORD7;
    u_xlat0 = vs_TEXCOORD6 * u_xlat2.xxxx + u_xlat0;
    u_xlat0 = vs_TEXCOORD8 * u_xlat2.zzzz + u_xlat0;
    u_xlat1.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat1.xyz = u_xlat1.xxx * _LightColor0.xyz;
    u_xlat2 = vs_TEXCOORD7 * vs_TEXCOORD7;
    u_xlat2 = vs_TEXCOORD6 * vs_TEXCOORD6 + u_xlat2;
    u_xlat2 = vs_TEXCOORD8 * vs_TEXCOORD8 + u_xlat2;
    u_xlat2 = max(u_xlat2, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat3 = inversesqrt(u_xlat2);
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat0 = max(u_xlat0, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat0 = u_xlat0 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat3 = (-u_xlat2) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat3 = max(u_xlat3, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat3 = u_xlat3 * u_xlat3;
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat3 = u_xlat2 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat2.xy = min(u_xlat2.yw, u_xlat2.xz);
    u_xlat16 = min(u_xlat2.y, u_xlat2.x);
    u_xlatb16 = u_xlat16<1.0;
    u_xlat0 = u_xlat0 / u_xlat3;
    u_xlat2.xyz = u_xlat0.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat0.xxx + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[2].xyz * u_xlat0.zzz + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[3].xyz * u_xlat0.www + u_xlat0.xyz;
    u_xlat0.xyz = bool(u_xlatb16) ? u_xlat0.xyz : vec3(0.0, 0.0, 0.0);
    vec3 txVec0 = vec3(vs_TEXCOORD5.xy,vs_TEXCOORD5.z);
    u_xlat15 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat16 = (-_LightShadowData.x) + 1.0;
    u_xlat15 = u_xlat15 * u_xlat16 + _LightShadowData.x;
    u_xlat1.xyz = vec3(u_xlat15) * u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz * vs_TEXCOORD3.www + vs_TEXCOORD3.xyz;
    u_xlat0.xyz = u_xlat0.xyz + u_xlat1.xyz;
    u_xlat0.xyz = u_xlat0.xyz * u_xlat16_4.xyz;
    SV_Target0.xyz = u_xlat0.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" }
"// 9410 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "LIGHTPROBE_SH" "SHADOWS_SCREEN" }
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
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
highp vec2 vs_TEXCOORD0;
out highp vec3 vs_TEXCOORD1;
out highp vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD5;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out mediump vec4 vs_COLOR0;
vec4 u_xlat0;
vec4 u_xlat1;
mediump vec3 u_xlat16_2;
mediump vec4 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec3 u_xlat5;
vec3 u_xlat6;
float u_xlat7;
float u_xlat11;
float u_xlat12;
vec2 u_xlat13;
vec2 u_xlat17;
float u_xlat18;
float u_xlat19;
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
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat0.xyz;
    u_xlat1.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat1.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat1.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat18 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat18 = inversesqrt(u_xlat18);
    u_xlat1.xyz = vec3(u_xlat18) * u_xlat1.xyz;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
    u_xlat16_2.x = u_xlat1.y * u_xlat1.y;
    u_xlat16_2.x = u_xlat1.x * u_xlat1.x + (-u_xlat16_2.x);
    u_xlat16_3 = u_xlat1.yzzx * u_xlat1.xyzz;
    u_xlat16_4.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_4.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_4.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_2.xyz = unity_SHC.xyz * u_xlat16_2.xxx + u_xlat16_4.xyz;
    u_xlat1.w = 1.0;
    u_xlat16_3.x = dot(unity_SHAr, u_xlat1);
    u_xlat16_3.y = dot(unity_SHAg, u_xlat1);
    u_xlat16_3.z = dot(unity_SHAb, u_xlat1);
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat17.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat17.xy = vec2(1.0, 1.0) / u_xlat17.xy;
    u_xlat5.xy = u_xlat17.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat17.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat17.xy;
    u_xlat6.xz = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat6.xz = u_xlat6.xz * vec2(2.5, 2.5);
    u_xlat6.xz = clamp(u_xlat6.xz, 0.0, 1.0);
    u_xlat17.xy = u_xlat6.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat6.xz;
    u_xlat6.xz = (-u_xlat17.xy) * u_xlat6.xz + vec2(1.0, 1.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat5.xy;
    u_xlat5.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat0.xz = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat19 = dot(u_xlat1.xz, u_xlat5.xy);
    u_xlat5.x = dot(u_xlat5.xy, u_xlat5.xy);
    u_xlat5.x = sqrt(u_xlat5.x);
    u_xlat11 = max(u_xlat5.x, 0.00100000005);
    u_xlat5.x = u_xlat5.x / _DimRoomA.w;
    u_xlat5.xz = u_xlat5.xx + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat19 = u_xlat19 / u_xlat11;
    u_xlat7 = abs(u_xlat1.y) * 1.5 + 0.200000003;
    u_xlat1.x = dot(u_xlat1.xz, u_xlat0.xz);
    u_xlat0.x = dot(u_xlat0.xz, u_xlat0.xz);
    u_xlat0.x = sqrt(u_xlat0.x);
    u_xlat12 = (-u_xlat19) * 2.0 + u_xlat7;
    u_xlat12 = clamp(u_xlat12, 0.0, 1.0);
    u_xlat13.xy = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xz * u_xlat5.xz;
    u_xlat13.xy = (-u_xlat13.xy) * u_xlat5.xy + vec2(1.0, 1.0);
    u_xlat12 = u_xlat12 * u_xlat13.y;
    u_xlat12 = max(u_xlat12, u_xlat13.x);
    u_xlat6.x = u_xlat6.x * u_xlat12;
    u_xlat12 = max(u_xlat0.x, 0.00100000005);
    u_xlat0.x = u_xlat0.x / _DimRoomB.w;
    u_xlat13.xy = u_xlat0.xx + vec2(-0.600000024, -0.949999988);
    u_xlat13.xy = u_xlat13.xy * vec2(5.00000048, 6.66666508);
    u_xlat13.xy = clamp(u_xlat13.xy, 0.0, 1.0);
    u_xlat0.x = u_xlat1.x / u_xlat12;
    u_xlat0.x = (-u_xlat0.x) * 2.0 + u_xlat7;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat1.xy = u_xlat13.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat13.xy = u_xlat13.xy * u_xlat13.xy;
    u_xlat1.xy = (-u_xlat1.xy) * u_xlat13.xy + vec2(1.0, 1.0);
    u_xlat0.x = u_xlat0.x * u_xlat1.y;
    u_xlat0.x = max(u_xlat0.x, u_xlat1.x);
    u_xlat0.x = u_xlat6.z * u_xlat0.x;
    u_xlat0.x = max(u_xlat0.x, u_xlat6.x);
    u_xlat0.x = (-_DimLevel) * u_xlat0.x + 1.0;
    vs_TEXCOORD3.xyz = u_xlat0.xxx * u_xlat16_2.xyz;
    vs_TEXCOORD3.w = u_xlat0.x;
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat0.zzzz + u_xlat1;
    vs_TEXCOORD5 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat0.wwww + u_xlat1;
    vs_TEXCOORD6 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_COLOR0 = in_COLOR0;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 _LightColor0;
uniform 	mediump vec4 _Color;
uniform 	vec4 _Sizes;
uniform 	float _Moss;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _MossTex;
UNITY_LOCATION(2) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(3) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  vec3 vs_TEXCOORD1;
in highp  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD5;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in mediump  vec4 vs_COLOR0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec4 u_xlat1;
mediump vec3 u_xlat16_1;
vec4 u_xlat2;
vec4 u_xlat3;
mediump vec3 u_xlat16_4;
vec2 u_xlat5;
bool u_xlatb5;
mediump float u_xlat16_9;
vec2 u_xlat11;
vec2 u_xlat13;
float u_xlat15;
float u_xlat16;
bool u_xlatb16;
float u_xlat17;
bool u_xlatb17;
void main()
{
    u_xlat0.xyz = vs_TEXCOORD1.xyz / _Sizes.xxx;
    u_xlat1.x = dot(u_xlat0.xz, vec2(0.709999979, 0.529999971));
    u_xlat1.x = sin(u_xlat1.x);
    u_xlat0.w = u_xlat1.x * 0.349999994 + u_xlat0.y;
    u_xlat1 = u_xlat0.xzxw + vec4(0.370000005, 0.370000005, 0.610000014, 0.610000014);
    u_xlat5.x = dot(vs_TEXCOORD2.xyz, vs_TEXCOORD2.xyz);
    u_xlat5.x = inversesqrt(u_xlat5.x);
    u_xlat2.xyz = u_xlat5.xxx * vs_TEXCOORD2.xyz;
    u_xlatb5 = abs(u_xlat2.z)<abs(u_xlat2.x);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat0.zw : u_xlat1.zw;
    u_xlatb17 = 0.75<abs(u_xlat2.y);
    u_xlat1.xy = (bool(u_xlatb17)) ? u_xlat1.xy : u_xlat11.xy;
    u_xlat3.xyz = dFdx(u_xlat0.xwz);
    u_xlat0.xzw = dFdy(u_xlat0.xwz);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat3.zy : u_xlat3.xy;
    u_xlat11.xy = (bool(u_xlatb17)) ? u_xlat3.xz : u_xlat11.xy;
    u_xlat5.xy = (bool(u_xlatb5)) ? u_xlat0.wz : u_xlat0.xz;
    u_xlat0.xy = (bool(u_xlatb17)) ? u_xlat0.xw : u_xlat5.xy;
    u_xlat16_0.xyz = textureGrad(_MainTex, u_xlat1.xy, vec4(u_xlat11.xyxx).xy, vec4(u_xlat0.xyxx).xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_0.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat1.xy = vs_TEXCOORD1.xz / _Sizes.yy;
    u_xlat16_1.xyz = texture(_MossTex, u_xlat1.xy).xyz;
    u_xlat16_9 = dot(u_xlat16_1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat15 = (-u_xlat16_4.x) + u_xlat16_9;
    u_xlat16 = vs_TEXCOORD1.z + vs_TEXCOORD1.x;
    u_xlat3.xy = vec2(u_xlat16) * vec2(0.230000004, 0.129999995);
    u_xlat13.xy = vs_TEXCOORD1.yy * vec2(0.272000015, 0.463999987);
    u_xlat16 = sin(u_xlat13.x);
    u_xlat16 = u_xlat16 * 1.60000002 + u_xlat3.x;
    u_xlat17 = sin(u_xlat3.y);
    u_xlat17 = u_xlat17 * 1.89999998 + u_xlat13.y;
    u_xlat17 = sin(u_xlat17);
    u_xlat16 = sin(u_xlat16);
    u_xlat16 = u_xlat16 * 0.100000001;
    u_xlat3.xy = vec2(u_xlat16) * vec2(u_xlat17) + vec2(0.219999999, -1.86264515e-09);
    u_xlat16 = u_xlat3.y * 1.20000005 + u_xlat2.y;
    u_xlat16_4.x = u_xlat3.x + 0.0299999993;
    u_xlat17 = u_xlat16_4.x * 2.0999999 + 0.449999988;
    u_xlat15 = u_xlat15 * 0.800000012 + u_xlat16;
    u_xlat15 = u_xlat15 + -0.550000012;
    u_xlat15 = u_xlat15 * 4.0;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat16 = u_xlat15 * -2.0 + 3.0;
    u_xlat15 = u_xlat15 * u_xlat15;
    u_xlat15 = u_xlat15 * u_xlat16;
    u_xlat15 = u_xlat15 * _Moss;
    u_xlat3.xyz = u_xlat16_0.xyz * vec3(u_xlat17);
    u_xlat0.xyz = (-u_xlat16_0.xyz) * vec3(u_xlat17) + u_xlat16_1.xyz;
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + u_xlat3.xyz;
    u_xlat0.xyz = u_xlat0.xyz * _Color.xyz;
    u_xlat16_4.xyz = u_xlat0.xyz * vs_COLOR0.xxx;
    u_xlat0 = u_xlat2.yyyy * vs_TEXCOORD7;
    u_xlat0 = vs_TEXCOORD6 * u_xlat2.xxxx + u_xlat0;
    u_xlat0 = vs_TEXCOORD8 * u_xlat2.zzzz + u_xlat0;
    u_xlat1.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat1.xyz = u_xlat1.xxx * _LightColor0.xyz;
    u_xlat2 = vs_TEXCOORD7 * vs_TEXCOORD7;
    u_xlat2 = vs_TEXCOORD6 * vs_TEXCOORD6 + u_xlat2;
    u_xlat2 = vs_TEXCOORD8 * vs_TEXCOORD8 + u_xlat2;
    u_xlat2 = max(u_xlat2, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat3 = inversesqrt(u_xlat2);
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat0 = max(u_xlat0, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat0 = u_xlat0 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat3 = (-u_xlat2) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat3 = max(u_xlat3, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat3 = u_xlat3 * u_xlat3;
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat3 = u_xlat2 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat2.xy = min(u_xlat2.yw, u_xlat2.xz);
    u_xlat16 = min(u_xlat2.y, u_xlat2.x);
    u_xlatb16 = u_xlat16<1.0;
    u_xlat0 = u_xlat0 / u_xlat3;
    u_xlat2.xyz = u_xlat0.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat0.xxx + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[2].xyz * u_xlat0.zzz + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[3].xyz * u_xlat0.www + u_xlat0.xyz;
    u_xlat0.xyz = bool(u_xlatb16) ? u_xlat0.xyz : vec3(0.0, 0.0, 0.0);
    vec3 txVec0 = vec3(vs_TEXCOORD5.xy,vs_TEXCOORD5.z);
    u_xlat15 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat16 = (-_LightShadowData.x) + 1.0;
    u_xlat15 = u_xlat15 * u_xlat16 + _LightShadowData.x;
    u_xlat1.xyz = vec3(u_xlat15) * u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz * vs_TEXCOORD3.www + vs_TEXCOORD3.xyz;
    u_xlat0.xyz = u_xlat0.xyz + u_xlat1.xyz;
    u_xlat0.xyz = u_xlat0.xyz * u_xlat16_4.xyz;
    SV_Target0.xyz = u_xlat0.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "LIGHTPROBE_SH" "SHADOWS_SCREEN" }
"// 8897 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "LIGHTPROBE_SH" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" }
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
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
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
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
highp vec2 vs_TEXCOORD0;
out highp vec3 vs_TEXCOORD1;
out highp vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD5;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out mediump vec4 vs_COLOR0;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec4 u_xlat1;
mediump vec3 u_xlat16_2;
mediump vec4 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec3 u_xlat5;
vec3 u_xlat6;
float u_xlat7;
float u_xlat11;
float u_xlat12;
vec2 u_xlat13;
vec2 u_xlat17;
float u_xlat18;
int u_xlati18;
float u_xlat19;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlati18 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati18 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati18] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati18 + 2)] * u_xlat0.zzzz + u_xlat1;
    gl_Position = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati18 + 3)];
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat0.xyz;
    u_xlat1.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat1.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat1.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat18 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat18 = inversesqrt(u_xlat18);
    u_xlat1.xyz = vec3(u_xlat18) * u_xlat1.xyz;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
    u_xlat16_2.x = u_xlat1.y * u_xlat1.y;
    u_xlat16_2.x = u_xlat1.x * u_xlat1.x + (-u_xlat16_2.x);
    u_xlat16_3 = u_xlat1.yzzx * u_xlat1.xyzz;
    u_xlat16_4.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_4.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_4.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_2.xyz = unity_SHC.xyz * u_xlat16_2.xxx + u_xlat16_4.xyz;
    u_xlat1.w = 1.0;
    u_xlat16_3.x = dot(unity_SHAr, u_xlat1);
    u_xlat16_3.y = dot(unity_SHAg, u_xlat1);
    u_xlat16_3.z = dot(unity_SHAb, u_xlat1);
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat17.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat17.xy = vec2(1.0, 1.0) / u_xlat17.xy;
    u_xlat5.xy = u_xlat17.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat17.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat17.xy;
    u_xlat6.xz = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat6.xz = u_xlat6.xz * vec2(2.5, 2.5);
    u_xlat6.xz = clamp(u_xlat6.xz, 0.0, 1.0);
    u_xlat17.xy = u_xlat6.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat6.xz;
    u_xlat6.xz = (-u_xlat17.xy) * u_xlat6.xz + vec2(1.0, 1.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat5.xy;
    u_xlat5.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat0.xz = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat19 = dot(u_xlat1.xz, u_xlat5.xy);
    u_xlat5.x = dot(u_xlat5.xy, u_xlat5.xy);
    u_xlat5.x = sqrt(u_xlat5.x);
    u_xlat11 = max(u_xlat5.x, 0.00100000005);
    u_xlat5.x = u_xlat5.x / _DimRoomA.w;
    u_xlat5.xz = u_xlat5.xx + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat19 = u_xlat19 / u_xlat11;
    u_xlat7 = abs(u_xlat1.y) * 1.5 + 0.200000003;
    u_xlat1.x = dot(u_xlat1.xz, u_xlat0.xz);
    u_xlat0.x = dot(u_xlat0.xz, u_xlat0.xz);
    u_xlat0.x = sqrt(u_xlat0.x);
    u_xlat12 = (-u_xlat19) * 2.0 + u_xlat7;
    u_xlat12 = clamp(u_xlat12, 0.0, 1.0);
    u_xlat13.xy = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xz * u_xlat5.xz;
    u_xlat13.xy = (-u_xlat13.xy) * u_xlat5.xy + vec2(1.0, 1.0);
    u_xlat12 = u_xlat12 * u_xlat13.y;
    u_xlat12 = max(u_xlat12, u_xlat13.x);
    u_xlat6.x = u_xlat6.x * u_xlat12;
    u_xlat12 = max(u_xlat0.x, 0.00100000005);
    u_xlat0.x = u_xlat0.x / _DimRoomB.w;
    u_xlat13.xy = u_xlat0.xx + vec2(-0.600000024, -0.949999988);
    u_xlat13.xy = u_xlat13.xy * vec2(5.00000048, 6.66666508);
    u_xlat13.xy = clamp(u_xlat13.xy, 0.0, 1.0);
    u_xlat0.x = u_xlat1.x / u_xlat12;
    u_xlat0.x = (-u_xlat0.x) * 2.0 + u_xlat7;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat1.xy = u_xlat13.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat13.xy = u_xlat13.xy * u_xlat13.xy;
    u_xlat1.xy = (-u_xlat1.xy) * u_xlat13.xy + vec2(1.0, 1.0);
    u_xlat0.x = u_xlat0.x * u_xlat1.y;
    u_xlat0.x = max(u_xlat0.x, u_xlat1.x);
    u_xlat0.x = u_xlat6.z * u_xlat0.x;
    u_xlat0.x = max(u_xlat0.x, u_xlat6.x);
    u_xlat0.x = (-_DimLevel) * u_xlat0.x + 1.0;
    vs_TEXCOORD3.xyz = u_xlat0.xxx * u_xlat16_2.xyz;
    vs_TEXCOORD3.w = u_xlat0.x;
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat0.zzzz + u_xlat1;
    vs_TEXCOORD5 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat0.wwww + u_xlat1;
    vs_TEXCOORD6 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_COLOR0 = in_COLOR0;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 _LightColor0;
uniform 	mediump vec4 _Color;
uniform 	vec4 _Sizes;
uniform 	float _Moss;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _MossTex;
UNITY_LOCATION(2) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(3) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  vec3 vs_TEXCOORD1;
in highp  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD5;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in mediump  vec4 vs_COLOR0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec4 u_xlat1;
mediump vec3 u_xlat16_1;
vec4 u_xlat2;
vec4 u_xlat3;
mediump vec3 u_xlat16_4;
vec2 u_xlat5;
bool u_xlatb5;
mediump float u_xlat16_9;
vec2 u_xlat11;
vec2 u_xlat13;
float u_xlat15;
float u_xlat16;
bool u_xlatb16;
float u_xlat17;
bool u_xlatb17;
void main()
{
    u_xlat0.xyz = vs_TEXCOORD1.xyz / _Sizes.xxx;
    u_xlat1.x = dot(u_xlat0.xz, vec2(0.709999979, 0.529999971));
    u_xlat1.x = sin(u_xlat1.x);
    u_xlat0.w = u_xlat1.x * 0.349999994 + u_xlat0.y;
    u_xlat1 = u_xlat0.xzxw + vec4(0.370000005, 0.370000005, 0.610000014, 0.610000014);
    u_xlat5.x = dot(vs_TEXCOORD2.xyz, vs_TEXCOORD2.xyz);
    u_xlat5.x = inversesqrt(u_xlat5.x);
    u_xlat2.xyz = u_xlat5.xxx * vs_TEXCOORD2.xyz;
    u_xlatb5 = abs(u_xlat2.z)<abs(u_xlat2.x);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat0.zw : u_xlat1.zw;
    u_xlatb17 = 0.75<abs(u_xlat2.y);
    u_xlat1.xy = (bool(u_xlatb17)) ? u_xlat1.xy : u_xlat11.xy;
    u_xlat3.xyz = dFdx(u_xlat0.xwz);
    u_xlat0.xzw = dFdy(u_xlat0.xwz);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat3.zy : u_xlat3.xy;
    u_xlat11.xy = (bool(u_xlatb17)) ? u_xlat3.xz : u_xlat11.xy;
    u_xlat5.xy = (bool(u_xlatb5)) ? u_xlat0.wz : u_xlat0.xz;
    u_xlat0.xy = (bool(u_xlatb17)) ? u_xlat0.xw : u_xlat5.xy;
    u_xlat16_0.xyz = textureGrad(_MainTex, u_xlat1.xy, vec4(u_xlat11.xyxx).xy, vec4(u_xlat0.xyxx).xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_0.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat1.xy = vs_TEXCOORD1.xz / _Sizes.yy;
    u_xlat16_1.xyz = texture(_MossTex, u_xlat1.xy).xyz;
    u_xlat16_9 = dot(u_xlat16_1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat15 = (-u_xlat16_4.x) + u_xlat16_9;
    u_xlat16 = vs_TEXCOORD1.z + vs_TEXCOORD1.x;
    u_xlat3.xy = vec2(u_xlat16) * vec2(0.230000004, 0.129999995);
    u_xlat13.xy = vs_TEXCOORD1.yy * vec2(0.272000015, 0.463999987);
    u_xlat16 = sin(u_xlat13.x);
    u_xlat16 = u_xlat16 * 1.60000002 + u_xlat3.x;
    u_xlat17 = sin(u_xlat3.y);
    u_xlat17 = u_xlat17 * 1.89999998 + u_xlat13.y;
    u_xlat17 = sin(u_xlat17);
    u_xlat16 = sin(u_xlat16);
    u_xlat16 = u_xlat16 * 0.100000001;
    u_xlat3.xy = vec2(u_xlat16) * vec2(u_xlat17) + vec2(0.219999999, -1.86264515e-09);
    u_xlat16 = u_xlat3.y * 1.20000005 + u_xlat2.y;
    u_xlat16_4.x = u_xlat3.x + 0.0299999993;
    u_xlat17 = u_xlat16_4.x * 2.0999999 + 0.449999988;
    u_xlat15 = u_xlat15 * 0.800000012 + u_xlat16;
    u_xlat15 = u_xlat15 + -0.550000012;
    u_xlat15 = u_xlat15 * 4.0;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat16 = u_xlat15 * -2.0 + 3.0;
    u_xlat15 = u_xlat15 * u_xlat15;
    u_xlat15 = u_xlat15 * u_xlat16;
    u_xlat15 = u_xlat15 * _Moss;
    u_xlat3.xyz = u_xlat16_0.xyz * vec3(u_xlat17);
    u_xlat0.xyz = (-u_xlat16_0.xyz) * vec3(u_xlat17) + u_xlat16_1.xyz;
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + u_xlat3.xyz;
    u_xlat0.xyz = u_xlat0.xyz * _Color.xyz;
    u_xlat16_4.xyz = u_xlat0.xyz * vs_COLOR0.xxx;
    u_xlat0 = u_xlat2.yyyy * vs_TEXCOORD7;
    u_xlat0 = vs_TEXCOORD6 * u_xlat2.xxxx + u_xlat0;
    u_xlat0 = vs_TEXCOORD8 * u_xlat2.zzzz + u_xlat0;
    u_xlat1.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat1.xyz = u_xlat1.xxx * _LightColor0.xyz;
    u_xlat2 = vs_TEXCOORD7 * vs_TEXCOORD7;
    u_xlat2 = vs_TEXCOORD6 * vs_TEXCOORD6 + u_xlat2;
    u_xlat2 = vs_TEXCOORD8 * vs_TEXCOORD8 + u_xlat2;
    u_xlat2 = max(u_xlat2, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat3 = inversesqrt(u_xlat2);
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat0 = max(u_xlat0, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat0 = u_xlat0 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat3 = (-u_xlat2) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat3 = max(u_xlat3, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat3 = u_xlat3 * u_xlat3;
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat3 = u_xlat2 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat2.xy = min(u_xlat2.yw, u_xlat2.xz);
    u_xlat16 = min(u_xlat2.y, u_xlat2.x);
    u_xlatb16 = u_xlat16<1.0;
    u_xlat0 = u_xlat0 / u_xlat3;
    u_xlat2.xyz = u_xlat0.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat0.xxx + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[2].xyz * u_xlat0.zzz + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[3].xyz * u_xlat0.www + u_xlat0.xyz;
    u_xlat0.xyz = bool(u_xlatb16) ? u_xlat0.xyz : vec3(0.0, 0.0, 0.0);
    vec3 txVec0 = vec3(vs_TEXCOORD5.xy,vs_TEXCOORD5.z);
    u_xlat15 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat16 = (-_LightShadowData.x) + 1.0;
    u_xlat15 = u_xlat15 * u_xlat16 + _LightShadowData.x;
    u_xlat1.xyz = vec3(u_xlat15) * u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz * vs_TEXCOORD3.www + vs_TEXCOORD3.xyz;
    u_xlat0.xyz = u_xlat0.xyz + u_xlat1.xyz;
    u_xlat0.xyz = u_xlat0.xyz * u_xlat16_4.xyz;
    SV_Target0.xyz = u_xlat0.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "LIGHTPROBE_SH" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" }
"// 9410 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "LIGHTMAP_ON" "SHADOWS_SCREEN" }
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
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
highp vec2 vs_TEXCOORD0;
out highp vec3 vs_TEXCOORD1;
out highp vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD5;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out mediump vec4 vs_COLOR0;
vec4 u_xlat0;
vec4 u_xlat1;
mediump vec3 u_xlat16_2;
mediump vec4 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec3 u_xlat5;
vec3 u_xlat6;
float u_xlat7;
float u_xlat11;
float u_xlat12;
vec2 u_xlat13;
vec2 u_xlat17;
float u_xlat18;
float u_xlat19;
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
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat0.xyz;
    u_xlat1.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat1.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat1.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat18 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat18 = inversesqrt(u_xlat18);
    u_xlat1.xyz = vec3(u_xlat18) * u_xlat1.xyz;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
    u_xlat16_2.x = u_xlat1.y * u_xlat1.y;
    u_xlat16_2.x = u_xlat1.x * u_xlat1.x + (-u_xlat16_2.x);
    u_xlat16_3 = u_xlat1.yzzx * u_xlat1.xyzz;
    u_xlat16_4.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_4.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_4.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_2.xyz = unity_SHC.xyz * u_xlat16_2.xxx + u_xlat16_4.xyz;
    u_xlat1.w = 1.0;
    u_xlat16_3.x = dot(unity_SHAr, u_xlat1);
    u_xlat16_3.y = dot(unity_SHAg, u_xlat1);
    u_xlat16_3.z = dot(unity_SHAb, u_xlat1);
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat17.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat17.xy = vec2(1.0, 1.0) / u_xlat17.xy;
    u_xlat5.xy = u_xlat17.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat17.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat17.xy;
    u_xlat6.xz = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat6.xz = u_xlat6.xz * vec2(2.5, 2.5);
    u_xlat6.xz = clamp(u_xlat6.xz, 0.0, 1.0);
    u_xlat17.xy = u_xlat6.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat6.xz;
    u_xlat6.xz = (-u_xlat17.xy) * u_xlat6.xz + vec2(1.0, 1.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat5.xy;
    u_xlat5.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat0.xz = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat19 = dot(u_xlat1.xz, u_xlat5.xy);
    u_xlat5.x = dot(u_xlat5.xy, u_xlat5.xy);
    u_xlat5.x = sqrt(u_xlat5.x);
    u_xlat11 = max(u_xlat5.x, 0.00100000005);
    u_xlat5.x = u_xlat5.x / _DimRoomA.w;
    u_xlat5.xz = u_xlat5.xx + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat19 = u_xlat19 / u_xlat11;
    u_xlat7 = abs(u_xlat1.y) * 1.5 + 0.200000003;
    u_xlat1.x = dot(u_xlat1.xz, u_xlat0.xz);
    u_xlat0.x = dot(u_xlat0.xz, u_xlat0.xz);
    u_xlat0.x = sqrt(u_xlat0.x);
    u_xlat12 = (-u_xlat19) * 2.0 + u_xlat7;
    u_xlat12 = clamp(u_xlat12, 0.0, 1.0);
    u_xlat13.xy = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xz * u_xlat5.xz;
    u_xlat13.xy = (-u_xlat13.xy) * u_xlat5.xy + vec2(1.0, 1.0);
    u_xlat12 = u_xlat12 * u_xlat13.y;
    u_xlat12 = max(u_xlat12, u_xlat13.x);
    u_xlat6.x = u_xlat6.x * u_xlat12;
    u_xlat12 = max(u_xlat0.x, 0.00100000005);
    u_xlat0.x = u_xlat0.x / _DimRoomB.w;
    u_xlat13.xy = u_xlat0.xx + vec2(-0.600000024, -0.949999988);
    u_xlat13.xy = u_xlat13.xy * vec2(5.00000048, 6.66666508);
    u_xlat13.xy = clamp(u_xlat13.xy, 0.0, 1.0);
    u_xlat0.x = u_xlat1.x / u_xlat12;
    u_xlat0.x = (-u_xlat0.x) * 2.0 + u_xlat7;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat1.xy = u_xlat13.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat13.xy = u_xlat13.xy * u_xlat13.xy;
    u_xlat1.xy = (-u_xlat1.xy) * u_xlat13.xy + vec2(1.0, 1.0);
    u_xlat0.x = u_xlat0.x * u_xlat1.y;
    u_xlat0.x = max(u_xlat0.x, u_xlat1.x);
    u_xlat0.x = u_xlat6.z * u_xlat0.x;
    u_xlat0.x = max(u_xlat0.x, u_xlat6.x);
    u_xlat0.x = (-_DimLevel) * u_xlat0.x + 1.0;
    vs_TEXCOORD3.xyz = u_xlat0.xxx * u_xlat16_2.xyz;
    vs_TEXCOORD3.w = u_xlat0.x;
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat0.zzzz + u_xlat1;
    vs_TEXCOORD5 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat0.wwww + u_xlat1;
    vs_TEXCOORD6 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_COLOR0 = in_COLOR0;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 _LightColor0;
uniform 	mediump vec4 _Color;
uniform 	vec4 _Sizes;
uniform 	float _Moss;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _MossTex;
UNITY_LOCATION(2) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(3) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  vec3 vs_TEXCOORD1;
in highp  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD5;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in mediump  vec4 vs_COLOR0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec4 u_xlat1;
mediump vec3 u_xlat16_1;
vec4 u_xlat2;
vec4 u_xlat3;
mediump vec3 u_xlat16_4;
vec2 u_xlat5;
bool u_xlatb5;
mediump float u_xlat16_9;
vec2 u_xlat11;
vec2 u_xlat13;
float u_xlat15;
float u_xlat16;
bool u_xlatb16;
float u_xlat17;
bool u_xlatb17;
void main()
{
    u_xlat0.xyz = vs_TEXCOORD1.xyz / _Sizes.xxx;
    u_xlat1.x = dot(u_xlat0.xz, vec2(0.709999979, 0.529999971));
    u_xlat1.x = sin(u_xlat1.x);
    u_xlat0.w = u_xlat1.x * 0.349999994 + u_xlat0.y;
    u_xlat1 = u_xlat0.xzxw + vec4(0.370000005, 0.370000005, 0.610000014, 0.610000014);
    u_xlat5.x = dot(vs_TEXCOORD2.xyz, vs_TEXCOORD2.xyz);
    u_xlat5.x = inversesqrt(u_xlat5.x);
    u_xlat2.xyz = u_xlat5.xxx * vs_TEXCOORD2.xyz;
    u_xlatb5 = abs(u_xlat2.z)<abs(u_xlat2.x);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat0.zw : u_xlat1.zw;
    u_xlatb17 = 0.75<abs(u_xlat2.y);
    u_xlat1.xy = (bool(u_xlatb17)) ? u_xlat1.xy : u_xlat11.xy;
    u_xlat3.xyz = dFdx(u_xlat0.xwz);
    u_xlat0.xzw = dFdy(u_xlat0.xwz);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat3.zy : u_xlat3.xy;
    u_xlat11.xy = (bool(u_xlatb17)) ? u_xlat3.xz : u_xlat11.xy;
    u_xlat5.xy = (bool(u_xlatb5)) ? u_xlat0.wz : u_xlat0.xz;
    u_xlat0.xy = (bool(u_xlatb17)) ? u_xlat0.xw : u_xlat5.xy;
    u_xlat16_0.xyz = textureGrad(_MainTex, u_xlat1.xy, vec4(u_xlat11.xyxx).xy, vec4(u_xlat0.xyxx).xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_0.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat1.xy = vs_TEXCOORD1.xz / _Sizes.yy;
    u_xlat16_1.xyz = texture(_MossTex, u_xlat1.xy).xyz;
    u_xlat16_9 = dot(u_xlat16_1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat15 = (-u_xlat16_4.x) + u_xlat16_9;
    u_xlat16 = vs_TEXCOORD1.z + vs_TEXCOORD1.x;
    u_xlat3.xy = vec2(u_xlat16) * vec2(0.230000004, 0.129999995);
    u_xlat13.xy = vs_TEXCOORD1.yy * vec2(0.272000015, 0.463999987);
    u_xlat16 = sin(u_xlat13.x);
    u_xlat16 = u_xlat16 * 1.60000002 + u_xlat3.x;
    u_xlat17 = sin(u_xlat3.y);
    u_xlat17 = u_xlat17 * 1.89999998 + u_xlat13.y;
    u_xlat17 = sin(u_xlat17);
    u_xlat16 = sin(u_xlat16);
    u_xlat16 = u_xlat16 * 0.100000001;
    u_xlat3.xy = vec2(u_xlat16) * vec2(u_xlat17) + vec2(0.219999999, -1.86264515e-09);
    u_xlat16 = u_xlat3.y * 1.20000005 + u_xlat2.y;
    u_xlat16_4.x = u_xlat3.x + 0.0299999993;
    u_xlat17 = u_xlat16_4.x * 2.0999999 + 0.449999988;
    u_xlat15 = u_xlat15 * 0.800000012 + u_xlat16;
    u_xlat15 = u_xlat15 + -0.550000012;
    u_xlat15 = u_xlat15 * 4.0;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat16 = u_xlat15 * -2.0 + 3.0;
    u_xlat15 = u_xlat15 * u_xlat15;
    u_xlat15 = u_xlat15 * u_xlat16;
    u_xlat15 = u_xlat15 * _Moss;
    u_xlat3.xyz = u_xlat16_0.xyz * vec3(u_xlat17);
    u_xlat0.xyz = (-u_xlat16_0.xyz) * vec3(u_xlat17) + u_xlat16_1.xyz;
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + u_xlat3.xyz;
    u_xlat0.xyz = u_xlat0.xyz * _Color.xyz;
    u_xlat16_4.xyz = u_xlat0.xyz * vs_COLOR0.xxx;
    u_xlat0 = u_xlat2.yyyy * vs_TEXCOORD7;
    u_xlat0 = vs_TEXCOORD6 * u_xlat2.xxxx + u_xlat0;
    u_xlat0 = vs_TEXCOORD8 * u_xlat2.zzzz + u_xlat0;
    u_xlat1.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat1.xyz = u_xlat1.xxx * _LightColor0.xyz;
    u_xlat2 = vs_TEXCOORD7 * vs_TEXCOORD7;
    u_xlat2 = vs_TEXCOORD6 * vs_TEXCOORD6 + u_xlat2;
    u_xlat2 = vs_TEXCOORD8 * vs_TEXCOORD8 + u_xlat2;
    u_xlat2 = max(u_xlat2, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat3 = inversesqrt(u_xlat2);
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat0 = max(u_xlat0, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat0 = u_xlat0 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat3 = (-u_xlat2) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat3 = max(u_xlat3, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat3 = u_xlat3 * u_xlat3;
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat3 = u_xlat2 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat2.xy = min(u_xlat2.yw, u_xlat2.xz);
    u_xlat16 = min(u_xlat2.y, u_xlat2.x);
    u_xlatb16 = u_xlat16<1.0;
    u_xlat0 = u_xlat0 / u_xlat3;
    u_xlat2.xyz = u_xlat0.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat0.xxx + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[2].xyz * u_xlat0.zzz + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[3].xyz * u_xlat0.www + u_xlat0.xyz;
    u_xlat0.xyz = bool(u_xlatb16) ? u_xlat0.xyz : vec3(0.0, 0.0, 0.0);
    vec3 txVec0 = vec3(vs_TEXCOORD5.xy,vs_TEXCOORD5.z);
    u_xlat15 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat16 = (-_LightShadowData.x) + 1.0;
    u_xlat15 = u_xlat15 * u_xlat16 + _LightShadowData.x;
    u_xlat1.xyz = vec3(u_xlat15) * u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz * vs_TEXCOORD3.www + vs_TEXCOORD3.xyz;
    u_xlat0.xyz = u_xlat0.xyz + u_xlat1.xyz;
    u_xlat0.xyz = u_xlat0.xyz * u_xlat16_4.xyz;
    SV_Target0.xyz = u_xlat0.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "LIGHTMAP_ON" "SHADOWS_SCREEN" }
"// 8897 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "LIGHTMAP_ON" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" }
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
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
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
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
highp vec2 vs_TEXCOORD0;
out highp vec3 vs_TEXCOORD1;
out highp vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD5;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out mediump vec4 vs_COLOR0;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec4 u_xlat1;
mediump vec3 u_xlat16_2;
mediump vec4 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec3 u_xlat5;
vec3 u_xlat6;
float u_xlat7;
float u_xlat11;
float u_xlat12;
vec2 u_xlat13;
vec2 u_xlat17;
float u_xlat18;
int u_xlati18;
float u_xlat19;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlati18 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati18 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati18] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati18 + 2)] * u_xlat0.zzzz + u_xlat1;
    gl_Position = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati18 + 3)];
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat0.xyz;
    u_xlat1.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat1.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat1.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat18 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat18 = inversesqrt(u_xlat18);
    u_xlat1.xyz = vec3(u_xlat18) * u_xlat1.xyz;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
    u_xlat16_2.x = u_xlat1.y * u_xlat1.y;
    u_xlat16_2.x = u_xlat1.x * u_xlat1.x + (-u_xlat16_2.x);
    u_xlat16_3 = u_xlat1.yzzx * u_xlat1.xyzz;
    u_xlat16_4.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_4.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_4.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_2.xyz = unity_SHC.xyz * u_xlat16_2.xxx + u_xlat16_4.xyz;
    u_xlat1.w = 1.0;
    u_xlat16_3.x = dot(unity_SHAr, u_xlat1);
    u_xlat16_3.y = dot(unity_SHAg, u_xlat1);
    u_xlat16_3.z = dot(unity_SHAb, u_xlat1);
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat17.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat17.xy = vec2(1.0, 1.0) / u_xlat17.xy;
    u_xlat5.xy = u_xlat17.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat17.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat17.xy;
    u_xlat6.xz = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat6.xz = u_xlat6.xz * vec2(2.5, 2.5);
    u_xlat6.xz = clamp(u_xlat6.xz, 0.0, 1.0);
    u_xlat17.xy = u_xlat6.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat6.xz;
    u_xlat6.xz = (-u_xlat17.xy) * u_xlat6.xz + vec2(1.0, 1.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat5.xy;
    u_xlat5.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat0.xz = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat19 = dot(u_xlat1.xz, u_xlat5.xy);
    u_xlat5.x = dot(u_xlat5.xy, u_xlat5.xy);
    u_xlat5.x = sqrt(u_xlat5.x);
    u_xlat11 = max(u_xlat5.x, 0.00100000005);
    u_xlat5.x = u_xlat5.x / _DimRoomA.w;
    u_xlat5.xz = u_xlat5.xx + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat19 = u_xlat19 / u_xlat11;
    u_xlat7 = abs(u_xlat1.y) * 1.5 + 0.200000003;
    u_xlat1.x = dot(u_xlat1.xz, u_xlat0.xz);
    u_xlat0.x = dot(u_xlat0.xz, u_xlat0.xz);
    u_xlat0.x = sqrt(u_xlat0.x);
    u_xlat12 = (-u_xlat19) * 2.0 + u_xlat7;
    u_xlat12 = clamp(u_xlat12, 0.0, 1.0);
    u_xlat13.xy = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xz * u_xlat5.xz;
    u_xlat13.xy = (-u_xlat13.xy) * u_xlat5.xy + vec2(1.0, 1.0);
    u_xlat12 = u_xlat12 * u_xlat13.y;
    u_xlat12 = max(u_xlat12, u_xlat13.x);
    u_xlat6.x = u_xlat6.x * u_xlat12;
    u_xlat12 = max(u_xlat0.x, 0.00100000005);
    u_xlat0.x = u_xlat0.x / _DimRoomB.w;
    u_xlat13.xy = u_xlat0.xx + vec2(-0.600000024, -0.949999988);
    u_xlat13.xy = u_xlat13.xy * vec2(5.00000048, 6.66666508);
    u_xlat13.xy = clamp(u_xlat13.xy, 0.0, 1.0);
    u_xlat0.x = u_xlat1.x / u_xlat12;
    u_xlat0.x = (-u_xlat0.x) * 2.0 + u_xlat7;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat1.xy = u_xlat13.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat13.xy = u_xlat13.xy * u_xlat13.xy;
    u_xlat1.xy = (-u_xlat1.xy) * u_xlat13.xy + vec2(1.0, 1.0);
    u_xlat0.x = u_xlat0.x * u_xlat1.y;
    u_xlat0.x = max(u_xlat0.x, u_xlat1.x);
    u_xlat0.x = u_xlat6.z * u_xlat0.x;
    u_xlat0.x = max(u_xlat0.x, u_xlat6.x);
    u_xlat0.x = (-_DimLevel) * u_xlat0.x + 1.0;
    vs_TEXCOORD3.xyz = u_xlat0.xxx * u_xlat16_2.xyz;
    vs_TEXCOORD3.w = u_xlat0.x;
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat0.zzzz + u_xlat1;
    vs_TEXCOORD5 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat0.wwww + u_xlat1;
    vs_TEXCOORD6 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_COLOR0 = in_COLOR0;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 _LightColor0;
uniform 	mediump vec4 _Color;
uniform 	vec4 _Sizes;
uniform 	float _Moss;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _MossTex;
UNITY_LOCATION(2) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(3) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  vec3 vs_TEXCOORD1;
in highp  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD5;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in mediump  vec4 vs_COLOR0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec4 u_xlat1;
mediump vec3 u_xlat16_1;
vec4 u_xlat2;
vec4 u_xlat3;
mediump vec3 u_xlat16_4;
vec2 u_xlat5;
bool u_xlatb5;
mediump float u_xlat16_9;
vec2 u_xlat11;
vec2 u_xlat13;
float u_xlat15;
float u_xlat16;
bool u_xlatb16;
float u_xlat17;
bool u_xlatb17;
void main()
{
    u_xlat0.xyz = vs_TEXCOORD1.xyz / _Sizes.xxx;
    u_xlat1.x = dot(u_xlat0.xz, vec2(0.709999979, 0.529999971));
    u_xlat1.x = sin(u_xlat1.x);
    u_xlat0.w = u_xlat1.x * 0.349999994 + u_xlat0.y;
    u_xlat1 = u_xlat0.xzxw + vec4(0.370000005, 0.370000005, 0.610000014, 0.610000014);
    u_xlat5.x = dot(vs_TEXCOORD2.xyz, vs_TEXCOORD2.xyz);
    u_xlat5.x = inversesqrt(u_xlat5.x);
    u_xlat2.xyz = u_xlat5.xxx * vs_TEXCOORD2.xyz;
    u_xlatb5 = abs(u_xlat2.z)<abs(u_xlat2.x);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat0.zw : u_xlat1.zw;
    u_xlatb17 = 0.75<abs(u_xlat2.y);
    u_xlat1.xy = (bool(u_xlatb17)) ? u_xlat1.xy : u_xlat11.xy;
    u_xlat3.xyz = dFdx(u_xlat0.xwz);
    u_xlat0.xzw = dFdy(u_xlat0.xwz);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat3.zy : u_xlat3.xy;
    u_xlat11.xy = (bool(u_xlatb17)) ? u_xlat3.xz : u_xlat11.xy;
    u_xlat5.xy = (bool(u_xlatb5)) ? u_xlat0.wz : u_xlat0.xz;
    u_xlat0.xy = (bool(u_xlatb17)) ? u_xlat0.xw : u_xlat5.xy;
    u_xlat16_0.xyz = textureGrad(_MainTex, u_xlat1.xy, vec4(u_xlat11.xyxx).xy, vec4(u_xlat0.xyxx).xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_0.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat1.xy = vs_TEXCOORD1.xz / _Sizes.yy;
    u_xlat16_1.xyz = texture(_MossTex, u_xlat1.xy).xyz;
    u_xlat16_9 = dot(u_xlat16_1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat15 = (-u_xlat16_4.x) + u_xlat16_9;
    u_xlat16 = vs_TEXCOORD1.z + vs_TEXCOORD1.x;
    u_xlat3.xy = vec2(u_xlat16) * vec2(0.230000004, 0.129999995);
    u_xlat13.xy = vs_TEXCOORD1.yy * vec2(0.272000015, 0.463999987);
    u_xlat16 = sin(u_xlat13.x);
    u_xlat16 = u_xlat16 * 1.60000002 + u_xlat3.x;
    u_xlat17 = sin(u_xlat3.y);
    u_xlat17 = u_xlat17 * 1.89999998 + u_xlat13.y;
    u_xlat17 = sin(u_xlat17);
    u_xlat16 = sin(u_xlat16);
    u_xlat16 = u_xlat16 * 0.100000001;
    u_xlat3.xy = vec2(u_xlat16) * vec2(u_xlat17) + vec2(0.219999999, -1.86264515e-09);
    u_xlat16 = u_xlat3.y * 1.20000005 + u_xlat2.y;
    u_xlat16_4.x = u_xlat3.x + 0.0299999993;
    u_xlat17 = u_xlat16_4.x * 2.0999999 + 0.449999988;
    u_xlat15 = u_xlat15 * 0.800000012 + u_xlat16;
    u_xlat15 = u_xlat15 + -0.550000012;
    u_xlat15 = u_xlat15 * 4.0;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat16 = u_xlat15 * -2.0 + 3.0;
    u_xlat15 = u_xlat15 * u_xlat15;
    u_xlat15 = u_xlat15 * u_xlat16;
    u_xlat15 = u_xlat15 * _Moss;
    u_xlat3.xyz = u_xlat16_0.xyz * vec3(u_xlat17);
    u_xlat0.xyz = (-u_xlat16_0.xyz) * vec3(u_xlat17) + u_xlat16_1.xyz;
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + u_xlat3.xyz;
    u_xlat0.xyz = u_xlat0.xyz * _Color.xyz;
    u_xlat16_4.xyz = u_xlat0.xyz * vs_COLOR0.xxx;
    u_xlat0 = u_xlat2.yyyy * vs_TEXCOORD7;
    u_xlat0 = vs_TEXCOORD6 * u_xlat2.xxxx + u_xlat0;
    u_xlat0 = vs_TEXCOORD8 * u_xlat2.zzzz + u_xlat0;
    u_xlat1.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat1.xyz = u_xlat1.xxx * _LightColor0.xyz;
    u_xlat2 = vs_TEXCOORD7 * vs_TEXCOORD7;
    u_xlat2 = vs_TEXCOORD6 * vs_TEXCOORD6 + u_xlat2;
    u_xlat2 = vs_TEXCOORD8 * vs_TEXCOORD8 + u_xlat2;
    u_xlat2 = max(u_xlat2, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat3 = inversesqrt(u_xlat2);
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat0 = max(u_xlat0, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat0 = u_xlat0 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat3 = (-u_xlat2) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat3 = max(u_xlat3, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat3 = u_xlat3 * u_xlat3;
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat3 = u_xlat2 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat2.xy = min(u_xlat2.yw, u_xlat2.xz);
    u_xlat16 = min(u_xlat2.y, u_xlat2.x);
    u_xlatb16 = u_xlat16<1.0;
    u_xlat0 = u_xlat0 / u_xlat3;
    u_xlat2.xyz = u_xlat0.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat0.xxx + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[2].xyz * u_xlat0.zzz + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[3].xyz * u_xlat0.www + u_xlat0.xyz;
    u_xlat0.xyz = bool(u_xlatb16) ? u_xlat0.xyz : vec3(0.0, 0.0, 0.0);
    vec3 txVec0 = vec3(vs_TEXCOORD5.xy,vs_TEXCOORD5.z);
    u_xlat15 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat16 = (-_LightShadowData.x) + 1.0;
    u_xlat15 = u_xlat15 * u_xlat16 + _LightShadowData.x;
    u_xlat1.xyz = vec3(u_xlat15) * u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz * vs_TEXCOORD3.www + vs_TEXCOORD3.xyz;
    u_xlat0.xyz = u_xlat0.xyz + u_xlat1.xyz;
    u_xlat0.xyz = u_xlat0.xyz * u_xlat16_4.xyz;
    SV_Target0.xyz = u_xlat0.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "LIGHTMAP_ON" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" }
"// 9410 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "LIGHTMAP_ON" "LIGHTPROBE_SH" "SHADOWS_SCREEN" }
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
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
highp vec2 vs_TEXCOORD0;
out highp vec3 vs_TEXCOORD1;
out highp vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD5;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out mediump vec4 vs_COLOR0;
vec4 u_xlat0;
vec4 u_xlat1;
mediump vec3 u_xlat16_2;
mediump vec4 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec3 u_xlat5;
vec3 u_xlat6;
float u_xlat7;
float u_xlat11;
float u_xlat12;
vec2 u_xlat13;
vec2 u_xlat17;
float u_xlat18;
float u_xlat19;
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
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat0.xyz;
    u_xlat1.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat1.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat1.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat18 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat18 = inversesqrt(u_xlat18);
    u_xlat1.xyz = vec3(u_xlat18) * u_xlat1.xyz;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
    u_xlat16_2.x = u_xlat1.y * u_xlat1.y;
    u_xlat16_2.x = u_xlat1.x * u_xlat1.x + (-u_xlat16_2.x);
    u_xlat16_3 = u_xlat1.yzzx * u_xlat1.xyzz;
    u_xlat16_4.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_4.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_4.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_2.xyz = unity_SHC.xyz * u_xlat16_2.xxx + u_xlat16_4.xyz;
    u_xlat1.w = 1.0;
    u_xlat16_3.x = dot(unity_SHAr, u_xlat1);
    u_xlat16_3.y = dot(unity_SHAg, u_xlat1);
    u_xlat16_3.z = dot(unity_SHAb, u_xlat1);
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat17.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat17.xy = vec2(1.0, 1.0) / u_xlat17.xy;
    u_xlat5.xy = u_xlat17.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat17.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat17.xy;
    u_xlat6.xz = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat6.xz = u_xlat6.xz * vec2(2.5, 2.5);
    u_xlat6.xz = clamp(u_xlat6.xz, 0.0, 1.0);
    u_xlat17.xy = u_xlat6.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat6.xz;
    u_xlat6.xz = (-u_xlat17.xy) * u_xlat6.xz + vec2(1.0, 1.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat5.xy;
    u_xlat5.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat0.xz = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat19 = dot(u_xlat1.xz, u_xlat5.xy);
    u_xlat5.x = dot(u_xlat5.xy, u_xlat5.xy);
    u_xlat5.x = sqrt(u_xlat5.x);
    u_xlat11 = max(u_xlat5.x, 0.00100000005);
    u_xlat5.x = u_xlat5.x / _DimRoomA.w;
    u_xlat5.xz = u_xlat5.xx + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat19 = u_xlat19 / u_xlat11;
    u_xlat7 = abs(u_xlat1.y) * 1.5 + 0.200000003;
    u_xlat1.x = dot(u_xlat1.xz, u_xlat0.xz);
    u_xlat0.x = dot(u_xlat0.xz, u_xlat0.xz);
    u_xlat0.x = sqrt(u_xlat0.x);
    u_xlat12 = (-u_xlat19) * 2.0 + u_xlat7;
    u_xlat12 = clamp(u_xlat12, 0.0, 1.0);
    u_xlat13.xy = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xz * u_xlat5.xz;
    u_xlat13.xy = (-u_xlat13.xy) * u_xlat5.xy + vec2(1.0, 1.0);
    u_xlat12 = u_xlat12 * u_xlat13.y;
    u_xlat12 = max(u_xlat12, u_xlat13.x);
    u_xlat6.x = u_xlat6.x * u_xlat12;
    u_xlat12 = max(u_xlat0.x, 0.00100000005);
    u_xlat0.x = u_xlat0.x / _DimRoomB.w;
    u_xlat13.xy = u_xlat0.xx + vec2(-0.600000024, -0.949999988);
    u_xlat13.xy = u_xlat13.xy * vec2(5.00000048, 6.66666508);
    u_xlat13.xy = clamp(u_xlat13.xy, 0.0, 1.0);
    u_xlat0.x = u_xlat1.x / u_xlat12;
    u_xlat0.x = (-u_xlat0.x) * 2.0 + u_xlat7;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat1.xy = u_xlat13.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat13.xy = u_xlat13.xy * u_xlat13.xy;
    u_xlat1.xy = (-u_xlat1.xy) * u_xlat13.xy + vec2(1.0, 1.0);
    u_xlat0.x = u_xlat0.x * u_xlat1.y;
    u_xlat0.x = max(u_xlat0.x, u_xlat1.x);
    u_xlat0.x = u_xlat6.z * u_xlat0.x;
    u_xlat0.x = max(u_xlat0.x, u_xlat6.x);
    u_xlat0.x = (-_DimLevel) * u_xlat0.x + 1.0;
    vs_TEXCOORD3.xyz = u_xlat0.xxx * u_xlat16_2.xyz;
    vs_TEXCOORD3.w = u_xlat0.x;
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat0.zzzz + u_xlat1;
    vs_TEXCOORD5 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat0.wwww + u_xlat1;
    vs_TEXCOORD6 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_COLOR0 = in_COLOR0;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 _LightColor0;
uniform 	mediump vec4 _Color;
uniform 	vec4 _Sizes;
uniform 	float _Moss;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _MossTex;
UNITY_LOCATION(2) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(3) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  vec3 vs_TEXCOORD1;
in highp  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD5;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in mediump  vec4 vs_COLOR0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec4 u_xlat1;
mediump vec3 u_xlat16_1;
vec4 u_xlat2;
vec4 u_xlat3;
mediump vec3 u_xlat16_4;
vec2 u_xlat5;
bool u_xlatb5;
mediump float u_xlat16_9;
vec2 u_xlat11;
vec2 u_xlat13;
float u_xlat15;
float u_xlat16;
bool u_xlatb16;
float u_xlat17;
bool u_xlatb17;
void main()
{
    u_xlat0.xyz = vs_TEXCOORD1.xyz / _Sizes.xxx;
    u_xlat1.x = dot(u_xlat0.xz, vec2(0.709999979, 0.529999971));
    u_xlat1.x = sin(u_xlat1.x);
    u_xlat0.w = u_xlat1.x * 0.349999994 + u_xlat0.y;
    u_xlat1 = u_xlat0.xzxw + vec4(0.370000005, 0.370000005, 0.610000014, 0.610000014);
    u_xlat5.x = dot(vs_TEXCOORD2.xyz, vs_TEXCOORD2.xyz);
    u_xlat5.x = inversesqrt(u_xlat5.x);
    u_xlat2.xyz = u_xlat5.xxx * vs_TEXCOORD2.xyz;
    u_xlatb5 = abs(u_xlat2.z)<abs(u_xlat2.x);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat0.zw : u_xlat1.zw;
    u_xlatb17 = 0.75<abs(u_xlat2.y);
    u_xlat1.xy = (bool(u_xlatb17)) ? u_xlat1.xy : u_xlat11.xy;
    u_xlat3.xyz = dFdx(u_xlat0.xwz);
    u_xlat0.xzw = dFdy(u_xlat0.xwz);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat3.zy : u_xlat3.xy;
    u_xlat11.xy = (bool(u_xlatb17)) ? u_xlat3.xz : u_xlat11.xy;
    u_xlat5.xy = (bool(u_xlatb5)) ? u_xlat0.wz : u_xlat0.xz;
    u_xlat0.xy = (bool(u_xlatb17)) ? u_xlat0.xw : u_xlat5.xy;
    u_xlat16_0.xyz = textureGrad(_MainTex, u_xlat1.xy, vec4(u_xlat11.xyxx).xy, vec4(u_xlat0.xyxx).xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_0.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat1.xy = vs_TEXCOORD1.xz / _Sizes.yy;
    u_xlat16_1.xyz = texture(_MossTex, u_xlat1.xy).xyz;
    u_xlat16_9 = dot(u_xlat16_1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat15 = (-u_xlat16_4.x) + u_xlat16_9;
    u_xlat16 = vs_TEXCOORD1.z + vs_TEXCOORD1.x;
    u_xlat3.xy = vec2(u_xlat16) * vec2(0.230000004, 0.129999995);
    u_xlat13.xy = vs_TEXCOORD1.yy * vec2(0.272000015, 0.463999987);
    u_xlat16 = sin(u_xlat13.x);
    u_xlat16 = u_xlat16 * 1.60000002 + u_xlat3.x;
    u_xlat17 = sin(u_xlat3.y);
    u_xlat17 = u_xlat17 * 1.89999998 + u_xlat13.y;
    u_xlat17 = sin(u_xlat17);
    u_xlat16 = sin(u_xlat16);
    u_xlat16 = u_xlat16 * 0.100000001;
    u_xlat3.xy = vec2(u_xlat16) * vec2(u_xlat17) + vec2(0.219999999, -1.86264515e-09);
    u_xlat16 = u_xlat3.y * 1.20000005 + u_xlat2.y;
    u_xlat16_4.x = u_xlat3.x + 0.0299999993;
    u_xlat17 = u_xlat16_4.x * 2.0999999 + 0.449999988;
    u_xlat15 = u_xlat15 * 0.800000012 + u_xlat16;
    u_xlat15 = u_xlat15 + -0.550000012;
    u_xlat15 = u_xlat15 * 4.0;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat16 = u_xlat15 * -2.0 + 3.0;
    u_xlat15 = u_xlat15 * u_xlat15;
    u_xlat15 = u_xlat15 * u_xlat16;
    u_xlat15 = u_xlat15 * _Moss;
    u_xlat3.xyz = u_xlat16_0.xyz * vec3(u_xlat17);
    u_xlat0.xyz = (-u_xlat16_0.xyz) * vec3(u_xlat17) + u_xlat16_1.xyz;
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + u_xlat3.xyz;
    u_xlat0.xyz = u_xlat0.xyz * _Color.xyz;
    u_xlat16_4.xyz = u_xlat0.xyz * vs_COLOR0.xxx;
    u_xlat0 = u_xlat2.yyyy * vs_TEXCOORD7;
    u_xlat0 = vs_TEXCOORD6 * u_xlat2.xxxx + u_xlat0;
    u_xlat0 = vs_TEXCOORD8 * u_xlat2.zzzz + u_xlat0;
    u_xlat1.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat1.xyz = u_xlat1.xxx * _LightColor0.xyz;
    u_xlat2 = vs_TEXCOORD7 * vs_TEXCOORD7;
    u_xlat2 = vs_TEXCOORD6 * vs_TEXCOORD6 + u_xlat2;
    u_xlat2 = vs_TEXCOORD8 * vs_TEXCOORD8 + u_xlat2;
    u_xlat2 = max(u_xlat2, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat3 = inversesqrt(u_xlat2);
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat0 = max(u_xlat0, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat0 = u_xlat0 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat3 = (-u_xlat2) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat3 = max(u_xlat3, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat3 = u_xlat3 * u_xlat3;
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat3 = u_xlat2 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat2.xy = min(u_xlat2.yw, u_xlat2.xz);
    u_xlat16 = min(u_xlat2.y, u_xlat2.x);
    u_xlatb16 = u_xlat16<1.0;
    u_xlat0 = u_xlat0 / u_xlat3;
    u_xlat2.xyz = u_xlat0.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat0.xxx + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[2].xyz * u_xlat0.zzz + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[3].xyz * u_xlat0.www + u_xlat0.xyz;
    u_xlat0.xyz = bool(u_xlatb16) ? u_xlat0.xyz : vec3(0.0, 0.0, 0.0);
    vec3 txVec0 = vec3(vs_TEXCOORD5.xy,vs_TEXCOORD5.z);
    u_xlat15 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat16 = (-_LightShadowData.x) + 1.0;
    u_xlat15 = u_xlat15 * u_xlat16 + _LightShadowData.x;
    u_xlat1.xyz = vec3(u_xlat15) * u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz * vs_TEXCOORD3.www + vs_TEXCOORD3.xyz;
    u_xlat0.xyz = u_xlat0.xyz + u_xlat1.xyz;
    u_xlat0.xyz = u_xlat0.xyz * u_xlat16_4.xyz;
    SV_Target0.xyz = u_xlat0.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "LIGHTMAP_ON" "LIGHTPROBE_SH" "SHADOWS_SCREEN" }
"// 8897 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "LIGHTMAP_ON" "LIGHTPROBE_SH" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" }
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
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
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
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
highp vec2 vs_TEXCOORD0;
out highp vec3 vs_TEXCOORD1;
out highp vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD5;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out mediump vec4 vs_COLOR0;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec4 u_xlat1;
mediump vec3 u_xlat16_2;
mediump vec4 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec3 u_xlat5;
vec3 u_xlat6;
float u_xlat7;
float u_xlat11;
float u_xlat12;
vec2 u_xlat13;
vec2 u_xlat17;
float u_xlat18;
int u_xlati18;
float u_xlat19;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlati18 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati18 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati18] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati18 + 2)] * u_xlat0.zzzz + u_xlat1;
    gl_Position = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati18 + 3)];
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat0.xyz;
    u_xlat1.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat1.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat1.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat18 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat18 = inversesqrt(u_xlat18);
    u_xlat1.xyz = vec3(u_xlat18) * u_xlat1.xyz;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
    u_xlat16_2.x = u_xlat1.y * u_xlat1.y;
    u_xlat16_2.x = u_xlat1.x * u_xlat1.x + (-u_xlat16_2.x);
    u_xlat16_3 = u_xlat1.yzzx * u_xlat1.xyzz;
    u_xlat16_4.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_4.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_4.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_2.xyz = unity_SHC.xyz * u_xlat16_2.xxx + u_xlat16_4.xyz;
    u_xlat1.w = 1.0;
    u_xlat16_3.x = dot(unity_SHAr, u_xlat1);
    u_xlat16_3.y = dot(unity_SHAg, u_xlat1);
    u_xlat16_3.z = dot(unity_SHAb, u_xlat1);
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat17.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat17.xy = vec2(1.0, 1.0) / u_xlat17.xy;
    u_xlat5.xy = u_xlat17.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat17.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat17.xy;
    u_xlat6.xz = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat6.xz = u_xlat6.xz * vec2(2.5, 2.5);
    u_xlat6.xz = clamp(u_xlat6.xz, 0.0, 1.0);
    u_xlat17.xy = u_xlat6.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat6.xz;
    u_xlat6.xz = (-u_xlat17.xy) * u_xlat6.xz + vec2(1.0, 1.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat5.xy;
    u_xlat5.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat0.xz = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat19 = dot(u_xlat1.xz, u_xlat5.xy);
    u_xlat5.x = dot(u_xlat5.xy, u_xlat5.xy);
    u_xlat5.x = sqrt(u_xlat5.x);
    u_xlat11 = max(u_xlat5.x, 0.00100000005);
    u_xlat5.x = u_xlat5.x / _DimRoomA.w;
    u_xlat5.xz = u_xlat5.xx + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat19 = u_xlat19 / u_xlat11;
    u_xlat7 = abs(u_xlat1.y) * 1.5 + 0.200000003;
    u_xlat1.x = dot(u_xlat1.xz, u_xlat0.xz);
    u_xlat0.x = dot(u_xlat0.xz, u_xlat0.xz);
    u_xlat0.x = sqrt(u_xlat0.x);
    u_xlat12 = (-u_xlat19) * 2.0 + u_xlat7;
    u_xlat12 = clamp(u_xlat12, 0.0, 1.0);
    u_xlat13.xy = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xz * u_xlat5.xz;
    u_xlat13.xy = (-u_xlat13.xy) * u_xlat5.xy + vec2(1.0, 1.0);
    u_xlat12 = u_xlat12 * u_xlat13.y;
    u_xlat12 = max(u_xlat12, u_xlat13.x);
    u_xlat6.x = u_xlat6.x * u_xlat12;
    u_xlat12 = max(u_xlat0.x, 0.00100000005);
    u_xlat0.x = u_xlat0.x / _DimRoomB.w;
    u_xlat13.xy = u_xlat0.xx + vec2(-0.600000024, -0.949999988);
    u_xlat13.xy = u_xlat13.xy * vec2(5.00000048, 6.66666508);
    u_xlat13.xy = clamp(u_xlat13.xy, 0.0, 1.0);
    u_xlat0.x = u_xlat1.x / u_xlat12;
    u_xlat0.x = (-u_xlat0.x) * 2.0 + u_xlat7;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat1.xy = u_xlat13.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat13.xy = u_xlat13.xy * u_xlat13.xy;
    u_xlat1.xy = (-u_xlat1.xy) * u_xlat13.xy + vec2(1.0, 1.0);
    u_xlat0.x = u_xlat0.x * u_xlat1.y;
    u_xlat0.x = max(u_xlat0.x, u_xlat1.x);
    u_xlat0.x = u_xlat6.z * u_xlat0.x;
    u_xlat0.x = max(u_xlat0.x, u_xlat6.x);
    u_xlat0.x = (-_DimLevel) * u_xlat0.x + 1.0;
    vs_TEXCOORD3.xyz = u_xlat0.xxx * u_xlat16_2.xyz;
    vs_TEXCOORD3.w = u_xlat0.x;
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat0.zzzz + u_xlat1;
    vs_TEXCOORD5 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat0.wwww + u_xlat1;
    vs_TEXCOORD6 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_COLOR0 = in_COLOR0;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 _LightColor0;
uniform 	mediump vec4 _Color;
uniform 	vec4 _Sizes;
uniform 	float _Moss;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _MossTex;
UNITY_LOCATION(2) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(3) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  vec3 vs_TEXCOORD1;
in highp  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD5;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in mediump  vec4 vs_COLOR0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec4 u_xlat1;
mediump vec3 u_xlat16_1;
vec4 u_xlat2;
vec4 u_xlat3;
mediump vec3 u_xlat16_4;
vec2 u_xlat5;
bool u_xlatb5;
mediump float u_xlat16_9;
vec2 u_xlat11;
vec2 u_xlat13;
float u_xlat15;
float u_xlat16;
bool u_xlatb16;
float u_xlat17;
bool u_xlatb17;
void main()
{
    u_xlat0.xyz = vs_TEXCOORD1.xyz / _Sizes.xxx;
    u_xlat1.x = dot(u_xlat0.xz, vec2(0.709999979, 0.529999971));
    u_xlat1.x = sin(u_xlat1.x);
    u_xlat0.w = u_xlat1.x * 0.349999994 + u_xlat0.y;
    u_xlat1 = u_xlat0.xzxw + vec4(0.370000005, 0.370000005, 0.610000014, 0.610000014);
    u_xlat5.x = dot(vs_TEXCOORD2.xyz, vs_TEXCOORD2.xyz);
    u_xlat5.x = inversesqrt(u_xlat5.x);
    u_xlat2.xyz = u_xlat5.xxx * vs_TEXCOORD2.xyz;
    u_xlatb5 = abs(u_xlat2.z)<abs(u_xlat2.x);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat0.zw : u_xlat1.zw;
    u_xlatb17 = 0.75<abs(u_xlat2.y);
    u_xlat1.xy = (bool(u_xlatb17)) ? u_xlat1.xy : u_xlat11.xy;
    u_xlat3.xyz = dFdx(u_xlat0.xwz);
    u_xlat0.xzw = dFdy(u_xlat0.xwz);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat3.zy : u_xlat3.xy;
    u_xlat11.xy = (bool(u_xlatb17)) ? u_xlat3.xz : u_xlat11.xy;
    u_xlat5.xy = (bool(u_xlatb5)) ? u_xlat0.wz : u_xlat0.xz;
    u_xlat0.xy = (bool(u_xlatb17)) ? u_xlat0.xw : u_xlat5.xy;
    u_xlat16_0.xyz = textureGrad(_MainTex, u_xlat1.xy, vec4(u_xlat11.xyxx).xy, vec4(u_xlat0.xyxx).xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_0.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat1.xy = vs_TEXCOORD1.xz / _Sizes.yy;
    u_xlat16_1.xyz = texture(_MossTex, u_xlat1.xy).xyz;
    u_xlat16_9 = dot(u_xlat16_1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat15 = (-u_xlat16_4.x) + u_xlat16_9;
    u_xlat16 = vs_TEXCOORD1.z + vs_TEXCOORD1.x;
    u_xlat3.xy = vec2(u_xlat16) * vec2(0.230000004, 0.129999995);
    u_xlat13.xy = vs_TEXCOORD1.yy * vec2(0.272000015, 0.463999987);
    u_xlat16 = sin(u_xlat13.x);
    u_xlat16 = u_xlat16 * 1.60000002 + u_xlat3.x;
    u_xlat17 = sin(u_xlat3.y);
    u_xlat17 = u_xlat17 * 1.89999998 + u_xlat13.y;
    u_xlat17 = sin(u_xlat17);
    u_xlat16 = sin(u_xlat16);
    u_xlat16 = u_xlat16 * 0.100000001;
    u_xlat3.xy = vec2(u_xlat16) * vec2(u_xlat17) + vec2(0.219999999, -1.86264515e-09);
    u_xlat16 = u_xlat3.y * 1.20000005 + u_xlat2.y;
    u_xlat16_4.x = u_xlat3.x + 0.0299999993;
    u_xlat17 = u_xlat16_4.x * 2.0999999 + 0.449999988;
    u_xlat15 = u_xlat15 * 0.800000012 + u_xlat16;
    u_xlat15 = u_xlat15 + -0.550000012;
    u_xlat15 = u_xlat15 * 4.0;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat16 = u_xlat15 * -2.0 + 3.0;
    u_xlat15 = u_xlat15 * u_xlat15;
    u_xlat15 = u_xlat15 * u_xlat16;
    u_xlat15 = u_xlat15 * _Moss;
    u_xlat3.xyz = u_xlat16_0.xyz * vec3(u_xlat17);
    u_xlat0.xyz = (-u_xlat16_0.xyz) * vec3(u_xlat17) + u_xlat16_1.xyz;
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + u_xlat3.xyz;
    u_xlat0.xyz = u_xlat0.xyz * _Color.xyz;
    u_xlat16_4.xyz = u_xlat0.xyz * vs_COLOR0.xxx;
    u_xlat0 = u_xlat2.yyyy * vs_TEXCOORD7;
    u_xlat0 = vs_TEXCOORD6 * u_xlat2.xxxx + u_xlat0;
    u_xlat0 = vs_TEXCOORD8 * u_xlat2.zzzz + u_xlat0;
    u_xlat1.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat1.xyz = u_xlat1.xxx * _LightColor0.xyz;
    u_xlat2 = vs_TEXCOORD7 * vs_TEXCOORD7;
    u_xlat2 = vs_TEXCOORD6 * vs_TEXCOORD6 + u_xlat2;
    u_xlat2 = vs_TEXCOORD8 * vs_TEXCOORD8 + u_xlat2;
    u_xlat2 = max(u_xlat2, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat3 = inversesqrt(u_xlat2);
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat0 = max(u_xlat0, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat0 = u_xlat0 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat3 = (-u_xlat2) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat3 = max(u_xlat3, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat3 = u_xlat3 * u_xlat3;
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat3 = u_xlat2 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat2.xy = min(u_xlat2.yw, u_xlat2.xz);
    u_xlat16 = min(u_xlat2.y, u_xlat2.x);
    u_xlatb16 = u_xlat16<1.0;
    u_xlat0 = u_xlat0 / u_xlat3;
    u_xlat2.xyz = u_xlat0.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat0.xxx + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[2].xyz * u_xlat0.zzz + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[3].xyz * u_xlat0.www + u_xlat0.xyz;
    u_xlat0.xyz = bool(u_xlatb16) ? u_xlat0.xyz : vec3(0.0, 0.0, 0.0);
    vec3 txVec0 = vec3(vs_TEXCOORD5.xy,vs_TEXCOORD5.z);
    u_xlat15 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat16 = (-_LightShadowData.x) + 1.0;
    u_xlat15 = u_xlat15 * u_xlat16 + _LightShadowData.x;
    u_xlat1.xyz = vec3(u_xlat15) * u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz * vs_TEXCOORD3.www + vs_TEXCOORD3.xyz;
    u_xlat0.xyz = u_xlat0.xyz + u_xlat1.xyz;
    u_xlat0.xyz = u_xlat0.xyz * u_xlat16_4.xyz;
    SV_Target0.xyz = u_xlat0.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "LIGHTMAP_ON" "LIGHTPROBE_SH" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" }
"// 9410 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "VERTEXLIGHT_ON" }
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
uniform 	vec4 unity_4LightPosX0;
uniform 	vec4 unity_4LightPosY0;
uniform 	vec4 unity_4LightPosZ0;
uniform 	mediump vec4 unity_4LightAtten0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
highp vec2 vs_TEXCOORD0;
out highp vec3 vs_TEXCOORD1;
out highp vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out mediump vec4 vs_COLOR0;
vec4 u_xlat0;
vec4 u_xlat1;
mediump vec4 u_xlat16_2;
mediump vec4 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec2 u_xlat6;
vec3 u_xlat8;
vec2 u_xlat12;
float u_xlat15;
vec2 u_xlat19;
float u_xlat21;
float u_xlat22;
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
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat0.xyz;
    u_xlat1.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat1.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat1.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat21 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat21 = inversesqrt(u_xlat21);
    u_xlat1.xyz = vec3(u_xlat21) * u_xlat1.xyz;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
    u_xlat16_2.x = u_xlat1.y * u_xlat1.y;
    u_xlat16_2.x = u_xlat1.x * u_xlat1.x + (-u_xlat16_2.x);
    u_xlat16_3 = u_xlat1.yzzx * u_xlat1.xyzz;
    u_xlat16_4.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_4.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_4.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_2.xyz = unity_SHC.xyz * u_xlat16_2.xxx + u_xlat16_4.xyz;
    u_xlat1.w = 1.0;
    u_xlat16_3.x = dot(unity_SHAr, u_xlat1);
    u_xlat16_3.y = dot(unity_SHAg, u_xlat1);
    u_xlat16_3.z = dot(unity_SHAb, u_xlat1);
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat21 = abs(u_xlat1.y) * 1.5 + 0.200000003;
    u_xlat8.xz = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat5.x = dot(u_xlat1.xz, u_xlat8.xz);
    u_xlat8.x = dot(u_xlat8.xz, u_xlat8.xz);
    u_xlat8.x = sqrt(u_xlat8.x);
    u_xlat22 = max(u_xlat8.x, 0.00100000005);
    u_xlat8.x = u_xlat8.x / _DimRoomA.w;
    u_xlat12.xy = u_xlat8.xx + vec2(-0.600000024, -0.949999988);
    u_xlat12.xy = u_xlat12.xy * vec2(5.00000048, 6.66666508);
    u_xlat12.xy = clamp(u_xlat12.xy, 0.0, 1.0);
    u_xlat8.x = u_xlat5.x / u_xlat22;
    u_xlat8.x = (-u_xlat8.x) * 2.0 + u_xlat21;
    u_xlat8.x = clamp(u_xlat8.x, 0.0, 1.0);
    u_xlat5.xw = u_xlat12.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat12.xy = u_xlat12.xy * u_xlat12.xy;
    u_xlat5.xy = (-u_xlat5.xw) * u_xlat12.xy + vec2(1.0, 1.0);
    u_xlat8.x = u_xlat8.x * u_xlat5.y;
    u_xlat8.x = max(u_xlat8.x, u_xlat5.x);
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat19.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat19.xy = vec2(1.0, 1.0) / u_xlat19.xy;
    u_xlat5.xy = u_xlat19.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat19.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat19.xy;
    u_xlat19.xy = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat19.xy = u_xlat19.xy * vec2(2.5, 2.5);
    u_xlat19.xy = clamp(u_xlat19.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat19.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat19.xy = u_xlat19.xy * u_xlat19.xy;
    u_xlat19.xy = (-u_xlat6.xy) * u_xlat19.xy + vec2(1.0, 1.0);
    u_xlat5.xy = u_xlat19.xy * u_xlat5.xy;
    u_xlat8.x = u_xlat8.x * u_xlat5.x;
    u_xlat5.xz = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat1.x = dot(u_xlat1.xz, u_xlat5.xz);
    u_xlat15 = dot(u_xlat5.xz, u_xlat5.xz);
    u_xlat15 = sqrt(u_xlat15);
    u_xlat22 = max(u_xlat15, 0.00100000005);
    u_xlat15 = u_xlat15 / _DimRoomB.w;
    u_xlat5.xz = vec2(u_xlat15) + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat1.x = u_xlat1.x / u_xlat22;
    u_xlat21 = (-u_xlat1.x) * 2.0 + u_xlat21;
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat1.xz = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xz = u_xlat5.xz * u_xlat5.xz;
    u_xlat1.xz = (-u_xlat1.xz) * u_xlat5.xz + vec2(1.0, 1.0);
    u_xlat21 = u_xlat21 * u_xlat1.z;
    u_xlat21 = max(u_xlat21, u_xlat1.x);
    u_xlat21 = u_xlat5.y * u_xlat21;
    u_xlat21 = max(u_xlat21, u_xlat8.x);
    u_xlat21 = (-_DimLevel) * u_xlat21 + 1.0;
    vs_TEXCOORD3.xyz = vec3(u_xlat21) * u_xlat16_2.xyz;
    vs_TEXCOORD3.w = u_xlat21;
    u_xlat1 = (-u_xlat0.xxxx) + unity_4LightPosX0;
    u_xlat16_2 = unity_4LightAtten0 * vec4(0.0399999991, 0.0399999991, 0.0399999991, 0.0399999991);
    u_xlat16_2 = sqrt(u_xlat16_2);
    vs_TEXCOORD6 = u_xlat1 * u_xlat16_2;
    u_xlat1 = (-u_xlat0.yyyy) + unity_4LightPosY0;
    u_xlat0 = (-u_xlat0.zzzz) + unity_4LightPosZ0;
    vs_TEXCOORD8 = u_xlat16_2 * u_xlat0;
    vs_TEXCOORD7 = u_xlat16_2 * u_xlat1;
    vs_COLOR0 = in_COLOR0;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 _LightColor0;
uniform 	mediump vec4 _Color;
uniform 	vec4 _Sizes;
uniform 	float _Moss;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _MossTex;
in highp  vec3 vs_TEXCOORD1;
in highp  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in mediump  vec4 vs_COLOR0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec4 u_xlat1;
mediump vec3 u_xlat16_1;
vec4 u_xlat2;
vec4 u_xlat3;
mediump vec3 u_xlat16_4;
vec2 u_xlat5;
bool u_xlatb5;
mediump float u_xlat16_9;
vec2 u_xlat11;
vec2 u_xlat13;
float u_xlat15;
float u_xlat16;
bool u_xlatb16;
float u_xlat17;
bool u_xlatb17;
void main()
{
    u_xlat0.xyz = vs_TEXCOORD1.xyz / _Sizes.xxx;
    u_xlat1.x = dot(u_xlat0.xz, vec2(0.709999979, 0.529999971));
    u_xlat1.x = sin(u_xlat1.x);
    u_xlat0.w = u_xlat1.x * 0.349999994 + u_xlat0.y;
    u_xlat1 = u_xlat0.xzxw + vec4(0.370000005, 0.370000005, 0.610000014, 0.610000014);
    u_xlat5.x = dot(vs_TEXCOORD2.xyz, vs_TEXCOORD2.xyz);
    u_xlat5.x = inversesqrt(u_xlat5.x);
    u_xlat2.xyz = u_xlat5.xxx * vs_TEXCOORD2.xyz;
    u_xlatb5 = abs(u_xlat2.z)<abs(u_xlat2.x);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat0.zw : u_xlat1.zw;
    u_xlatb17 = 0.75<abs(u_xlat2.y);
    u_xlat1.xy = (bool(u_xlatb17)) ? u_xlat1.xy : u_xlat11.xy;
    u_xlat3.xyz = dFdx(u_xlat0.xwz);
    u_xlat0.xzw = dFdy(u_xlat0.xwz);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat3.zy : u_xlat3.xy;
    u_xlat11.xy = (bool(u_xlatb17)) ? u_xlat3.xz : u_xlat11.xy;
    u_xlat5.xy = (bool(u_xlatb5)) ? u_xlat0.wz : u_xlat0.xz;
    u_xlat0.xy = (bool(u_xlatb17)) ? u_xlat0.xw : u_xlat5.xy;
    u_xlat16_0.xyz = textureGrad(_MainTex, u_xlat1.xy, vec4(u_xlat11.xyxx).xy, vec4(u_xlat0.xyxx).xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_0.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat1.xy = vs_TEXCOORD1.xz / _Sizes.yy;
    u_xlat16_1.xyz = texture(_MossTex, u_xlat1.xy).xyz;
    u_xlat16_9 = dot(u_xlat16_1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat15 = (-u_xlat16_4.x) + u_xlat16_9;
    u_xlat16 = vs_TEXCOORD1.z + vs_TEXCOORD1.x;
    u_xlat3.xy = vec2(u_xlat16) * vec2(0.230000004, 0.129999995);
    u_xlat13.xy = vs_TEXCOORD1.yy * vec2(0.272000015, 0.463999987);
    u_xlat16 = sin(u_xlat13.x);
    u_xlat16 = u_xlat16 * 1.60000002 + u_xlat3.x;
    u_xlat17 = sin(u_xlat3.y);
    u_xlat17 = u_xlat17 * 1.89999998 + u_xlat13.y;
    u_xlat17 = sin(u_xlat17);
    u_xlat16 = sin(u_xlat16);
    u_xlat16 = u_xlat16 * 0.100000001;
    u_xlat3.xy = vec2(u_xlat16) * vec2(u_xlat17) + vec2(0.219999999, -1.86264515e-09);
    u_xlat16 = u_xlat3.y * 1.20000005 + u_xlat2.y;
    u_xlat16_4.x = u_xlat3.x + 0.0299999993;
    u_xlat17 = u_xlat16_4.x * 2.0999999 + 0.449999988;
    u_xlat15 = u_xlat15 * 0.800000012 + u_xlat16;
    u_xlat15 = u_xlat15 + -0.550000012;
    u_xlat15 = u_xlat15 * 4.0;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat16 = u_xlat15 * -2.0 + 3.0;
    u_xlat15 = u_xlat15 * u_xlat15;
    u_xlat15 = u_xlat15 * u_xlat16;
    u_xlat15 = u_xlat15 * _Moss;
    u_xlat3.xyz = u_xlat16_0.xyz * vec3(u_xlat17);
    u_xlat0.xyz = (-u_xlat16_0.xyz) * vec3(u_xlat17) + u_xlat16_1.xyz;
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + u_xlat3.xyz;
    u_xlat0.xyz = u_xlat0.xyz * _Color.xyz;
    u_xlat16_4.xyz = u_xlat0.xyz * vs_COLOR0.xxx;
    u_xlat0 = u_xlat2.yyyy * vs_TEXCOORD7;
    u_xlat0 = vs_TEXCOORD6 * u_xlat2.xxxx + u_xlat0;
    u_xlat0 = vs_TEXCOORD8 * u_xlat2.zzzz + u_xlat0;
    u_xlat1.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat1.xyz = u_xlat1.xxx * _LightColor0.xyz;
    u_xlat1.xyz = u_xlat1.xyz * vs_TEXCOORD3.www + vs_TEXCOORD3.xyz;
    u_xlat2 = vs_TEXCOORD7 * vs_TEXCOORD7;
    u_xlat2 = vs_TEXCOORD6 * vs_TEXCOORD6 + u_xlat2;
    u_xlat2 = vs_TEXCOORD8 * vs_TEXCOORD8 + u_xlat2;
    u_xlat2 = max(u_xlat2, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat3 = inversesqrt(u_xlat2);
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat0 = max(u_xlat0, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat0 = u_xlat0 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat3 = (-u_xlat2) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat3 = max(u_xlat3, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat3 = u_xlat3 * u_xlat3;
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat3 = u_xlat2 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat2.xy = min(u_xlat2.yw, u_xlat2.xz);
    u_xlat16 = min(u_xlat2.y, u_xlat2.x);
    u_xlatb16 = u_xlat16<1.0;
    u_xlat0 = u_xlat0 / u_xlat3;
    u_xlat2.xyz = u_xlat0.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat0.xxx + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[2].xyz * u_xlat0.zzz + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[3].xyz * u_xlat0.www + u_xlat0.xyz;
    u_xlat0.xyz = bool(u_xlatb16) ? u_xlat0.xyz : vec3(0.0, 0.0, 0.0);
    u_xlat0.xyz = u_xlat0.xyz + u_xlat1.xyz;
    u_xlat0.xyz = u_xlat0.xyz * u_xlat16_4.xyz;
    SV_Target0.xyz = u_xlat0.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "VERTEXLIGHT_ON" }
"// 8527 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "STEREO_MULTIVIEW_ON" "VERTEXLIGHT_ON" }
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
uniform 	vec4 unity_4LightPosX0;
uniform 	vec4 unity_4LightPosY0;
uniform 	vec4 unity_4LightPosZ0;
uniform 	mediump vec4 unity_4LightAtten0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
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
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
highp vec2 vs_TEXCOORD0;
out highp vec3 vs_TEXCOORD1;
out highp vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out mediump vec4 vs_COLOR0;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
int u_xlati0;
vec4 u_xlat1;
mediump vec4 u_xlat16_2;
mediump vec4 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec2 u_xlat6;
vec3 u_xlat7;
vec3 u_xlat8;
vec2 u_xlat12;
float u_xlat15;
vec2 u_xlat19;
float u_xlat22;
void main()
{
    u_xlati0 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat7.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat7.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat7.xyz;
    u_xlat7.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat7.xyz;
    u_xlat7.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat7.xyz;
    u_xlat1 = u_xlat7.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati0 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati0] * u_xlat7.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati0 + 2)] * u_xlat7.zzzz + u_xlat1;
    gl_Position = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati0 + 3)];
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat7.xyz;
    u_xlat1.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat1.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat1.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat0.x = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat0.x = inversesqrt(u_xlat0.x);
    u_xlat1.xyz = u_xlat0.xxx * u_xlat1.xyz;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
    u_xlat16_2.x = u_xlat1.y * u_xlat1.y;
    u_xlat16_2.x = u_xlat1.x * u_xlat1.x + (-u_xlat16_2.x);
    u_xlat16_3 = u_xlat1.yzzx * u_xlat1.xyzz;
    u_xlat16_4.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_4.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_4.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_2.xyz = unity_SHC.xyz * u_xlat16_2.xxx + u_xlat16_4.xyz;
    u_xlat1.w = 1.0;
    u_xlat16_3.x = dot(unity_SHAr, u_xlat1);
    u_xlat16_3.y = dot(unity_SHAg, u_xlat1);
    u_xlat16_3.z = dot(unity_SHAb, u_xlat1);
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat0.x = abs(u_xlat1.y) * 1.5 + 0.200000003;
    u_xlat8.xz = u_xlat7.xz + (-_DimRoomA.xz);
    u_xlat5.x = dot(u_xlat1.xz, u_xlat8.xz);
    u_xlat8.x = dot(u_xlat8.xz, u_xlat8.xz);
    u_xlat8.x = sqrt(u_xlat8.x);
    u_xlat22 = max(u_xlat8.x, 0.00100000005);
    u_xlat8.x = u_xlat8.x / _DimRoomA.w;
    u_xlat12.xy = u_xlat8.xx + vec2(-0.600000024, -0.949999988);
    u_xlat12.xy = u_xlat12.xy * vec2(5.00000048, 6.66666508);
    u_xlat12.xy = clamp(u_xlat12.xy, 0.0, 1.0);
    u_xlat8.x = u_xlat5.x / u_xlat22;
    u_xlat8.x = (-u_xlat8.x) * 2.0 + u_xlat0.x;
    u_xlat8.x = clamp(u_xlat8.x, 0.0, 1.0);
    u_xlat5.xw = u_xlat12.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat12.xy = u_xlat12.xy * u_xlat12.xy;
    u_xlat5.xy = (-u_xlat5.xw) * u_xlat12.xy + vec2(1.0, 1.0);
    u_xlat8.x = u_xlat8.x * u_xlat5.y;
    u_xlat8.x = max(u_xlat8.x, u_xlat5.x);
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat19.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat7.yy + (-u_xlat5.xy);
    u_xlat19.xy = vec2(1.0, 1.0) / u_xlat19.xy;
    u_xlat5.xy = u_xlat19.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat19.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat19.xy;
    u_xlat19.xy = u_xlat7.yy + (-_DimHeights.yw);
    u_xlat19.xy = u_xlat19.xy * vec2(2.5, 2.5);
    u_xlat19.xy = clamp(u_xlat19.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat19.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat19.xy = u_xlat19.xy * u_xlat19.xy;
    u_xlat19.xy = (-u_xlat6.xy) * u_xlat19.xy + vec2(1.0, 1.0);
    u_xlat5.xy = u_xlat19.xy * u_xlat5.xy;
    u_xlat8.x = u_xlat8.x * u_xlat5.x;
    u_xlat5.xz = u_xlat7.xz + (-_DimRoomB.xz);
    u_xlat1.x = dot(u_xlat1.xz, u_xlat5.xz);
    u_xlat15 = dot(u_xlat5.xz, u_xlat5.xz);
    u_xlat15 = sqrt(u_xlat15);
    u_xlat22 = max(u_xlat15, 0.00100000005);
    u_xlat15 = u_xlat15 / _DimRoomB.w;
    u_xlat5.xz = vec2(u_xlat15) + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat1.x = u_xlat1.x / u_xlat22;
    u_xlat0.x = (-u_xlat1.x) * 2.0 + u_xlat0.x;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat1.xz = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xz = u_xlat5.xz * u_xlat5.xz;
    u_xlat1.xz = (-u_xlat1.xz) * u_xlat5.xz + vec2(1.0, 1.0);
    u_xlat0.x = u_xlat0.x * u_xlat1.z;
    u_xlat0.x = max(u_xlat0.x, u_xlat1.x);
    u_xlat0.x = u_xlat5.y * u_xlat0.x;
    u_xlat0.x = max(u_xlat0.x, u_xlat8.x);
    u_xlat0.x = (-_DimLevel) * u_xlat0.x + 1.0;
    vs_TEXCOORD3.xyz = u_xlat0.xxx * u_xlat16_2.xyz;
    vs_TEXCOORD3.w = u_xlat0.x;
    u_xlat1 = (-u_xlat7.xxxx) + unity_4LightPosX0;
    u_xlat16_2 = unity_4LightAtten0 * vec4(0.0399999991, 0.0399999991, 0.0399999991, 0.0399999991);
    u_xlat16_2 = sqrt(u_xlat16_2);
    vs_TEXCOORD6 = u_xlat1 * u_xlat16_2;
    u_xlat1 = (-u_xlat7.yyyy) + unity_4LightPosY0;
    u_xlat0 = (-u_xlat7.zzzz) + unity_4LightPosZ0;
    vs_TEXCOORD8 = u_xlat16_2 * u_xlat0;
    vs_TEXCOORD7 = u_xlat16_2 * u_xlat1;
    vs_COLOR0 = in_COLOR0;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 _LightColor0;
uniform 	mediump vec4 _Color;
uniform 	vec4 _Sizes;
uniform 	float _Moss;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _MossTex;
in highp  vec3 vs_TEXCOORD1;
in highp  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in mediump  vec4 vs_COLOR0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec4 u_xlat1;
mediump vec3 u_xlat16_1;
vec4 u_xlat2;
vec4 u_xlat3;
mediump vec3 u_xlat16_4;
vec2 u_xlat5;
bool u_xlatb5;
mediump float u_xlat16_9;
vec2 u_xlat11;
vec2 u_xlat13;
float u_xlat15;
float u_xlat16;
bool u_xlatb16;
float u_xlat17;
bool u_xlatb17;
void main()
{
    u_xlat0.xyz = vs_TEXCOORD1.xyz / _Sizes.xxx;
    u_xlat1.x = dot(u_xlat0.xz, vec2(0.709999979, 0.529999971));
    u_xlat1.x = sin(u_xlat1.x);
    u_xlat0.w = u_xlat1.x * 0.349999994 + u_xlat0.y;
    u_xlat1 = u_xlat0.xzxw + vec4(0.370000005, 0.370000005, 0.610000014, 0.610000014);
    u_xlat5.x = dot(vs_TEXCOORD2.xyz, vs_TEXCOORD2.xyz);
    u_xlat5.x = inversesqrt(u_xlat5.x);
    u_xlat2.xyz = u_xlat5.xxx * vs_TEXCOORD2.xyz;
    u_xlatb5 = abs(u_xlat2.z)<abs(u_xlat2.x);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat0.zw : u_xlat1.zw;
    u_xlatb17 = 0.75<abs(u_xlat2.y);
    u_xlat1.xy = (bool(u_xlatb17)) ? u_xlat1.xy : u_xlat11.xy;
    u_xlat3.xyz = dFdx(u_xlat0.xwz);
    u_xlat0.xzw = dFdy(u_xlat0.xwz);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat3.zy : u_xlat3.xy;
    u_xlat11.xy = (bool(u_xlatb17)) ? u_xlat3.xz : u_xlat11.xy;
    u_xlat5.xy = (bool(u_xlatb5)) ? u_xlat0.wz : u_xlat0.xz;
    u_xlat0.xy = (bool(u_xlatb17)) ? u_xlat0.xw : u_xlat5.xy;
    u_xlat16_0.xyz = textureGrad(_MainTex, u_xlat1.xy, vec4(u_xlat11.xyxx).xy, vec4(u_xlat0.xyxx).xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_0.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat1.xy = vs_TEXCOORD1.xz / _Sizes.yy;
    u_xlat16_1.xyz = texture(_MossTex, u_xlat1.xy).xyz;
    u_xlat16_9 = dot(u_xlat16_1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat15 = (-u_xlat16_4.x) + u_xlat16_9;
    u_xlat16 = vs_TEXCOORD1.z + vs_TEXCOORD1.x;
    u_xlat3.xy = vec2(u_xlat16) * vec2(0.230000004, 0.129999995);
    u_xlat13.xy = vs_TEXCOORD1.yy * vec2(0.272000015, 0.463999987);
    u_xlat16 = sin(u_xlat13.x);
    u_xlat16 = u_xlat16 * 1.60000002 + u_xlat3.x;
    u_xlat17 = sin(u_xlat3.y);
    u_xlat17 = u_xlat17 * 1.89999998 + u_xlat13.y;
    u_xlat17 = sin(u_xlat17);
    u_xlat16 = sin(u_xlat16);
    u_xlat16 = u_xlat16 * 0.100000001;
    u_xlat3.xy = vec2(u_xlat16) * vec2(u_xlat17) + vec2(0.219999999, -1.86264515e-09);
    u_xlat16 = u_xlat3.y * 1.20000005 + u_xlat2.y;
    u_xlat16_4.x = u_xlat3.x + 0.0299999993;
    u_xlat17 = u_xlat16_4.x * 2.0999999 + 0.449999988;
    u_xlat15 = u_xlat15 * 0.800000012 + u_xlat16;
    u_xlat15 = u_xlat15 + -0.550000012;
    u_xlat15 = u_xlat15 * 4.0;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat16 = u_xlat15 * -2.0 + 3.0;
    u_xlat15 = u_xlat15 * u_xlat15;
    u_xlat15 = u_xlat15 * u_xlat16;
    u_xlat15 = u_xlat15 * _Moss;
    u_xlat3.xyz = u_xlat16_0.xyz * vec3(u_xlat17);
    u_xlat0.xyz = (-u_xlat16_0.xyz) * vec3(u_xlat17) + u_xlat16_1.xyz;
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + u_xlat3.xyz;
    u_xlat0.xyz = u_xlat0.xyz * _Color.xyz;
    u_xlat16_4.xyz = u_xlat0.xyz * vs_COLOR0.xxx;
    u_xlat0 = u_xlat2.yyyy * vs_TEXCOORD7;
    u_xlat0 = vs_TEXCOORD6 * u_xlat2.xxxx + u_xlat0;
    u_xlat0 = vs_TEXCOORD8 * u_xlat2.zzzz + u_xlat0;
    u_xlat1.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat1.xyz = u_xlat1.xxx * _LightColor0.xyz;
    u_xlat1.xyz = u_xlat1.xyz * vs_TEXCOORD3.www + vs_TEXCOORD3.xyz;
    u_xlat2 = vs_TEXCOORD7 * vs_TEXCOORD7;
    u_xlat2 = vs_TEXCOORD6 * vs_TEXCOORD6 + u_xlat2;
    u_xlat2 = vs_TEXCOORD8 * vs_TEXCOORD8 + u_xlat2;
    u_xlat2 = max(u_xlat2, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat3 = inversesqrt(u_xlat2);
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat0 = max(u_xlat0, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat0 = u_xlat0 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat3 = (-u_xlat2) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat3 = max(u_xlat3, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat3 = u_xlat3 * u_xlat3;
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat3 = u_xlat2 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat2.xy = min(u_xlat2.yw, u_xlat2.xz);
    u_xlat16 = min(u_xlat2.y, u_xlat2.x);
    u_xlatb16 = u_xlat16<1.0;
    u_xlat0 = u_xlat0 / u_xlat3;
    u_xlat2.xyz = u_xlat0.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat0.xxx + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[2].xyz * u_xlat0.zzz + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[3].xyz * u_xlat0.www + u_xlat0.xyz;
    u_xlat0.xyz = bool(u_xlatb16) ? u_xlat0.xyz : vec3(0.0, 0.0, 0.0);
    u_xlat0.xyz = u_xlat0.xyz + u_xlat1.xyz;
    u_xlat0.xyz = u_xlat0.xyz * u_xlat16_4.xyz;
    SV_Target0.xyz = u_xlat0.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "STEREO_MULTIVIEW_ON" "VERTEXLIGHT_ON" }
"// 8949 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "LIGHTPROBE_SH" "VERTEXLIGHT_ON" }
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
uniform 	vec4 unity_4LightPosX0;
uniform 	vec4 unity_4LightPosY0;
uniform 	vec4 unity_4LightPosZ0;
uniform 	mediump vec4 unity_4LightAtten0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
highp vec2 vs_TEXCOORD0;
out highp vec3 vs_TEXCOORD1;
out highp vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out mediump vec4 vs_COLOR0;
vec4 u_xlat0;
vec4 u_xlat1;
mediump vec4 u_xlat16_2;
mediump vec4 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec2 u_xlat6;
vec3 u_xlat8;
vec2 u_xlat12;
float u_xlat15;
vec2 u_xlat19;
float u_xlat21;
float u_xlat22;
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
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat0.xyz;
    u_xlat1.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat1.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat1.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat21 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat21 = inversesqrt(u_xlat21);
    u_xlat1.xyz = vec3(u_xlat21) * u_xlat1.xyz;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
    u_xlat16_2.x = u_xlat1.y * u_xlat1.y;
    u_xlat16_2.x = u_xlat1.x * u_xlat1.x + (-u_xlat16_2.x);
    u_xlat16_3 = u_xlat1.yzzx * u_xlat1.xyzz;
    u_xlat16_4.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_4.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_4.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_2.xyz = unity_SHC.xyz * u_xlat16_2.xxx + u_xlat16_4.xyz;
    u_xlat1.w = 1.0;
    u_xlat16_3.x = dot(unity_SHAr, u_xlat1);
    u_xlat16_3.y = dot(unity_SHAg, u_xlat1);
    u_xlat16_3.z = dot(unity_SHAb, u_xlat1);
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat21 = abs(u_xlat1.y) * 1.5 + 0.200000003;
    u_xlat8.xz = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat5.x = dot(u_xlat1.xz, u_xlat8.xz);
    u_xlat8.x = dot(u_xlat8.xz, u_xlat8.xz);
    u_xlat8.x = sqrt(u_xlat8.x);
    u_xlat22 = max(u_xlat8.x, 0.00100000005);
    u_xlat8.x = u_xlat8.x / _DimRoomA.w;
    u_xlat12.xy = u_xlat8.xx + vec2(-0.600000024, -0.949999988);
    u_xlat12.xy = u_xlat12.xy * vec2(5.00000048, 6.66666508);
    u_xlat12.xy = clamp(u_xlat12.xy, 0.0, 1.0);
    u_xlat8.x = u_xlat5.x / u_xlat22;
    u_xlat8.x = (-u_xlat8.x) * 2.0 + u_xlat21;
    u_xlat8.x = clamp(u_xlat8.x, 0.0, 1.0);
    u_xlat5.xw = u_xlat12.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat12.xy = u_xlat12.xy * u_xlat12.xy;
    u_xlat5.xy = (-u_xlat5.xw) * u_xlat12.xy + vec2(1.0, 1.0);
    u_xlat8.x = u_xlat8.x * u_xlat5.y;
    u_xlat8.x = max(u_xlat8.x, u_xlat5.x);
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat19.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat19.xy = vec2(1.0, 1.0) / u_xlat19.xy;
    u_xlat5.xy = u_xlat19.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat19.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat19.xy;
    u_xlat19.xy = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat19.xy = u_xlat19.xy * vec2(2.5, 2.5);
    u_xlat19.xy = clamp(u_xlat19.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat19.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat19.xy = u_xlat19.xy * u_xlat19.xy;
    u_xlat19.xy = (-u_xlat6.xy) * u_xlat19.xy + vec2(1.0, 1.0);
    u_xlat5.xy = u_xlat19.xy * u_xlat5.xy;
    u_xlat8.x = u_xlat8.x * u_xlat5.x;
    u_xlat5.xz = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat1.x = dot(u_xlat1.xz, u_xlat5.xz);
    u_xlat15 = dot(u_xlat5.xz, u_xlat5.xz);
    u_xlat15 = sqrt(u_xlat15);
    u_xlat22 = max(u_xlat15, 0.00100000005);
    u_xlat15 = u_xlat15 / _DimRoomB.w;
    u_xlat5.xz = vec2(u_xlat15) + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat1.x = u_xlat1.x / u_xlat22;
    u_xlat21 = (-u_xlat1.x) * 2.0 + u_xlat21;
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat1.xz = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xz = u_xlat5.xz * u_xlat5.xz;
    u_xlat1.xz = (-u_xlat1.xz) * u_xlat5.xz + vec2(1.0, 1.0);
    u_xlat21 = u_xlat21 * u_xlat1.z;
    u_xlat21 = max(u_xlat21, u_xlat1.x);
    u_xlat21 = u_xlat5.y * u_xlat21;
    u_xlat21 = max(u_xlat21, u_xlat8.x);
    u_xlat21 = (-_DimLevel) * u_xlat21 + 1.0;
    vs_TEXCOORD3.xyz = vec3(u_xlat21) * u_xlat16_2.xyz;
    vs_TEXCOORD3.w = u_xlat21;
    u_xlat1 = (-u_xlat0.xxxx) + unity_4LightPosX0;
    u_xlat16_2 = unity_4LightAtten0 * vec4(0.0399999991, 0.0399999991, 0.0399999991, 0.0399999991);
    u_xlat16_2 = sqrt(u_xlat16_2);
    vs_TEXCOORD6 = u_xlat1 * u_xlat16_2;
    u_xlat1 = (-u_xlat0.yyyy) + unity_4LightPosY0;
    u_xlat0 = (-u_xlat0.zzzz) + unity_4LightPosZ0;
    vs_TEXCOORD8 = u_xlat16_2 * u_xlat0;
    vs_TEXCOORD7 = u_xlat16_2 * u_xlat1;
    vs_COLOR0 = in_COLOR0;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 _LightColor0;
uniform 	mediump vec4 _Color;
uniform 	vec4 _Sizes;
uniform 	float _Moss;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _MossTex;
in highp  vec3 vs_TEXCOORD1;
in highp  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in mediump  vec4 vs_COLOR0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec4 u_xlat1;
mediump vec3 u_xlat16_1;
vec4 u_xlat2;
vec4 u_xlat3;
mediump vec3 u_xlat16_4;
vec2 u_xlat5;
bool u_xlatb5;
mediump float u_xlat16_9;
vec2 u_xlat11;
vec2 u_xlat13;
float u_xlat15;
float u_xlat16;
bool u_xlatb16;
float u_xlat17;
bool u_xlatb17;
void main()
{
    u_xlat0.xyz = vs_TEXCOORD1.xyz / _Sizes.xxx;
    u_xlat1.x = dot(u_xlat0.xz, vec2(0.709999979, 0.529999971));
    u_xlat1.x = sin(u_xlat1.x);
    u_xlat0.w = u_xlat1.x * 0.349999994 + u_xlat0.y;
    u_xlat1 = u_xlat0.xzxw + vec4(0.370000005, 0.370000005, 0.610000014, 0.610000014);
    u_xlat5.x = dot(vs_TEXCOORD2.xyz, vs_TEXCOORD2.xyz);
    u_xlat5.x = inversesqrt(u_xlat5.x);
    u_xlat2.xyz = u_xlat5.xxx * vs_TEXCOORD2.xyz;
    u_xlatb5 = abs(u_xlat2.z)<abs(u_xlat2.x);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat0.zw : u_xlat1.zw;
    u_xlatb17 = 0.75<abs(u_xlat2.y);
    u_xlat1.xy = (bool(u_xlatb17)) ? u_xlat1.xy : u_xlat11.xy;
    u_xlat3.xyz = dFdx(u_xlat0.xwz);
    u_xlat0.xzw = dFdy(u_xlat0.xwz);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat3.zy : u_xlat3.xy;
    u_xlat11.xy = (bool(u_xlatb17)) ? u_xlat3.xz : u_xlat11.xy;
    u_xlat5.xy = (bool(u_xlatb5)) ? u_xlat0.wz : u_xlat0.xz;
    u_xlat0.xy = (bool(u_xlatb17)) ? u_xlat0.xw : u_xlat5.xy;
    u_xlat16_0.xyz = textureGrad(_MainTex, u_xlat1.xy, vec4(u_xlat11.xyxx).xy, vec4(u_xlat0.xyxx).xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_0.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat1.xy = vs_TEXCOORD1.xz / _Sizes.yy;
    u_xlat16_1.xyz = texture(_MossTex, u_xlat1.xy).xyz;
    u_xlat16_9 = dot(u_xlat16_1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat15 = (-u_xlat16_4.x) + u_xlat16_9;
    u_xlat16 = vs_TEXCOORD1.z + vs_TEXCOORD1.x;
    u_xlat3.xy = vec2(u_xlat16) * vec2(0.230000004, 0.129999995);
    u_xlat13.xy = vs_TEXCOORD1.yy * vec2(0.272000015, 0.463999987);
    u_xlat16 = sin(u_xlat13.x);
    u_xlat16 = u_xlat16 * 1.60000002 + u_xlat3.x;
    u_xlat17 = sin(u_xlat3.y);
    u_xlat17 = u_xlat17 * 1.89999998 + u_xlat13.y;
    u_xlat17 = sin(u_xlat17);
    u_xlat16 = sin(u_xlat16);
    u_xlat16 = u_xlat16 * 0.100000001;
    u_xlat3.xy = vec2(u_xlat16) * vec2(u_xlat17) + vec2(0.219999999, -1.86264515e-09);
    u_xlat16 = u_xlat3.y * 1.20000005 + u_xlat2.y;
    u_xlat16_4.x = u_xlat3.x + 0.0299999993;
    u_xlat17 = u_xlat16_4.x * 2.0999999 + 0.449999988;
    u_xlat15 = u_xlat15 * 0.800000012 + u_xlat16;
    u_xlat15 = u_xlat15 + -0.550000012;
    u_xlat15 = u_xlat15 * 4.0;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat16 = u_xlat15 * -2.0 + 3.0;
    u_xlat15 = u_xlat15 * u_xlat15;
    u_xlat15 = u_xlat15 * u_xlat16;
    u_xlat15 = u_xlat15 * _Moss;
    u_xlat3.xyz = u_xlat16_0.xyz * vec3(u_xlat17);
    u_xlat0.xyz = (-u_xlat16_0.xyz) * vec3(u_xlat17) + u_xlat16_1.xyz;
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + u_xlat3.xyz;
    u_xlat0.xyz = u_xlat0.xyz * _Color.xyz;
    u_xlat16_4.xyz = u_xlat0.xyz * vs_COLOR0.xxx;
    u_xlat0 = u_xlat2.yyyy * vs_TEXCOORD7;
    u_xlat0 = vs_TEXCOORD6 * u_xlat2.xxxx + u_xlat0;
    u_xlat0 = vs_TEXCOORD8 * u_xlat2.zzzz + u_xlat0;
    u_xlat1.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat1.xyz = u_xlat1.xxx * _LightColor0.xyz;
    u_xlat1.xyz = u_xlat1.xyz * vs_TEXCOORD3.www + vs_TEXCOORD3.xyz;
    u_xlat2 = vs_TEXCOORD7 * vs_TEXCOORD7;
    u_xlat2 = vs_TEXCOORD6 * vs_TEXCOORD6 + u_xlat2;
    u_xlat2 = vs_TEXCOORD8 * vs_TEXCOORD8 + u_xlat2;
    u_xlat2 = max(u_xlat2, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat3 = inversesqrt(u_xlat2);
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat0 = max(u_xlat0, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat0 = u_xlat0 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat3 = (-u_xlat2) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat3 = max(u_xlat3, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat3 = u_xlat3 * u_xlat3;
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat3 = u_xlat2 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat2.xy = min(u_xlat2.yw, u_xlat2.xz);
    u_xlat16 = min(u_xlat2.y, u_xlat2.x);
    u_xlatb16 = u_xlat16<1.0;
    u_xlat0 = u_xlat0 / u_xlat3;
    u_xlat2.xyz = u_xlat0.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat0.xxx + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[2].xyz * u_xlat0.zzz + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[3].xyz * u_xlat0.www + u_xlat0.xyz;
    u_xlat0.xyz = bool(u_xlatb16) ? u_xlat0.xyz : vec3(0.0, 0.0, 0.0);
    u_xlat0.xyz = u_xlat0.xyz + u_xlat1.xyz;
    u_xlat0.xyz = u_xlat0.xyz * u_xlat16_4.xyz;
    SV_Target0.xyz = u_xlat0.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "LIGHTPROBE_SH" "VERTEXLIGHT_ON" }
"// 8527 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "LIGHTPROBE_SH" "STEREO_MULTIVIEW_ON" "VERTEXLIGHT_ON" }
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
uniform 	vec4 unity_4LightPosX0;
uniform 	vec4 unity_4LightPosY0;
uniform 	vec4 unity_4LightPosZ0;
uniform 	mediump vec4 unity_4LightAtten0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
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
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
highp vec2 vs_TEXCOORD0;
out highp vec3 vs_TEXCOORD1;
out highp vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out mediump vec4 vs_COLOR0;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
int u_xlati0;
vec4 u_xlat1;
mediump vec4 u_xlat16_2;
mediump vec4 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec2 u_xlat6;
vec3 u_xlat7;
vec3 u_xlat8;
vec2 u_xlat12;
float u_xlat15;
vec2 u_xlat19;
float u_xlat22;
void main()
{
    u_xlati0 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat7.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat7.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat7.xyz;
    u_xlat7.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat7.xyz;
    u_xlat7.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat7.xyz;
    u_xlat1 = u_xlat7.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati0 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati0] * u_xlat7.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati0 + 2)] * u_xlat7.zzzz + u_xlat1;
    gl_Position = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati0 + 3)];
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat7.xyz;
    u_xlat1.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat1.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat1.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat0.x = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat0.x = inversesqrt(u_xlat0.x);
    u_xlat1.xyz = u_xlat0.xxx * u_xlat1.xyz;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
    u_xlat16_2.x = u_xlat1.y * u_xlat1.y;
    u_xlat16_2.x = u_xlat1.x * u_xlat1.x + (-u_xlat16_2.x);
    u_xlat16_3 = u_xlat1.yzzx * u_xlat1.xyzz;
    u_xlat16_4.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_4.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_4.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_2.xyz = unity_SHC.xyz * u_xlat16_2.xxx + u_xlat16_4.xyz;
    u_xlat1.w = 1.0;
    u_xlat16_3.x = dot(unity_SHAr, u_xlat1);
    u_xlat16_3.y = dot(unity_SHAg, u_xlat1);
    u_xlat16_3.z = dot(unity_SHAb, u_xlat1);
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat0.x = abs(u_xlat1.y) * 1.5 + 0.200000003;
    u_xlat8.xz = u_xlat7.xz + (-_DimRoomA.xz);
    u_xlat5.x = dot(u_xlat1.xz, u_xlat8.xz);
    u_xlat8.x = dot(u_xlat8.xz, u_xlat8.xz);
    u_xlat8.x = sqrt(u_xlat8.x);
    u_xlat22 = max(u_xlat8.x, 0.00100000005);
    u_xlat8.x = u_xlat8.x / _DimRoomA.w;
    u_xlat12.xy = u_xlat8.xx + vec2(-0.600000024, -0.949999988);
    u_xlat12.xy = u_xlat12.xy * vec2(5.00000048, 6.66666508);
    u_xlat12.xy = clamp(u_xlat12.xy, 0.0, 1.0);
    u_xlat8.x = u_xlat5.x / u_xlat22;
    u_xlat8.x = (-u_xlat8.x) * 2.0 + u_xlat0.x;
    u_xlat8.x = clamp(u_xlat8.x, 0.0, 1.0);
    u_xlat5.xw = u_xlat12.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat12.xy = u_xlat12.xy * u_xlat12.xy;
    u_xlat5.xy = (-u_xlat5.xw) * u_xlat12.xy + vec2(1.0, 1.0);
    u_xlat8.x = u_xlat8.x * u_xlat5.y;
    u_xlat8.x = max(u_xlat8.x, u_xlat5.x);
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat19.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat7.yy + (-u_xlat5.xy);
    u_xlat19.xy = vec2(1.0, 1.0) / u_xlat19.xy;
    u_xlat5.xy = u_xlat19.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat19.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat19.xy;
    u_xlat19.xy = u_xlat7.yy + (-_DimHeights.yw);
    u_xlat19.xy = u_xlat19.xy * vec2(2.5, 2.5);
    u_xlat19.xy = clamp(u_xlat19.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat19.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat19.xy = u_xlat19.xy * u_xlat19.xy;
    u_xlat19.xy = (-u_xlat6.xy) * u_xlat19.xy + vec2(1.0, 1.0);
    u_xlat5.xy = u_xlat19.xy * u_xlat5.xy;
    u_xlat8.x = u_xlat8.x * u_xlat5.x;
    u_xlat5.xz = u_xlat7.xz + (-_DimRoomB.xz);
    u_xlat1.x = dot(u_xlat1.xz, u_xlat5.xz);
    u_xlat15 = dot(u_xlat5.xz, u_xlat5.xz);
    u_xlat15 = sqrt(u_xlat15);
    u_xlat22 = max(u_xlat15, 0.00100000005);
    u_xlat15 = u_xlat15 / _DimRoomB.w;
    u_xlat5.xz = vec2(u_xlat15) + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat1.x = u_xlat1.x / u_xlat22;
    u_xlat0.x = (-u_xlat1.x) * 2.0 + u_xlat0.x;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat1.xz = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xz = u_xlat5.xz * u_xlat5.xz;
    u_xlat1.xz = (-u_xlat1.xz) * u_xlat5.xz + vec2(1.0, 1.0);
    u_xlat0.x = u_xlat0.x * u_xlat1.z;
    u_xlat0.x = max(u_xlat0.x, u_xlat1.x);
    u_xlat0.x = u_xlat5.y * u_xlat0.x;
    u_xlat0.x = max(u_xlat0.x, u_xlat8.x);
    u_xlat0.x = (-_DimLevel) * u_xlat0.x + 1.0;
    vs_TEXCOORD3.xyz = u_xlat0.xxx * u_xlat16_2.xyz;
    vs_TEXCOORD3.w = u_xlat0.x;
    u_xlat1 = (-u_xlat7.xxxx) + unity_4LightPosX0;
    u_xlat16_2 = unity_4LightAtten0 * vec4(0.0399999991, 0.0399999991, 0.0399999991, 0.0399999991);
    u_xlat16_2 = sqrt(u_xlat16_2);
    vs_TEXCOORD6 = u_xlat1 * u_xlat16_2;
    u_xlat1 = (-u_xlat7.yyyy) + unity_4LightPosY0;
    u_xlat0 = (-u_xlat7.zzzz) + unity_4LightPosZ0;
    vs_TEXCOORD8 = u_xlat16_2 * u_xlat0;
    vs_TEXCOORD7 = u_xlat16_2 * u_xlat1;
    vs_COLOR0 = in_COLOR0;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 _LightColor0;
uniform 	mediump vec4 _Color;
uniform 	vec4 _Sizes;
uniform 	float _Moss;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _MossTex;
in highp  vec3 vs_TEXCOORD1;
in highp  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in mediump  vec4 vs_COLOR0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec4 u_xlat1;
mediump vec3 u_xlat16_1;
vec4 u_xlat2;
vec4 u_xlat3;
mediump vec3 u_xlat16_4;
vec2 u_xlat5;
bool u_xlatb5;
mediump float u_xlat16_9;
vec2 u_xlat11;
vec2 u_xlat13;
float u_xlat15;
float u_xlat16;
bool u_xlatb16;
float u_xlat17;
bool u_xlatb17;
void main()
{
    u_xlat0.xyz = vs_TEXCOORD1.xyz / _Sizes.xxx;
    u_xlat1.x = dot(u_xlat0.xz, vec2(0.709999979, 0.529999971));
    u_xlat1.x = sin(u_xlat1.x);
    u_xlat0.w = u_xlat1.x * 0.349999994 + u_xlat0.y;
    u_xlat1 = u_xlat0.xzxw + vec4(0.370000005, 0.370000005, 0.610000014, 0.610000014);
    u_xlat5.x = dot(vs_TEXCOORD2.xyz, vs_TEXCOORD2.xyz);
    u_xlat5.x = inversesqrt(u_xlat5.x);
    u_xlat2.xyz = u_xlat5.xxx * vs_TEXCOORD2.xyz;
    u_xlatb5 = abs(u_xlat2.z)<abs(u_xlat2.x);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat0.zw : u_xlat1.zw;
    u_xlatb17 = 0.75<abs(u_xlat2.y);
    u_xlat1.xy = (bool(u_xlatb17)) ? u_xlat1.xy : u_xlat11.xy;
    u_xlat3.xyz = dFdx(u_xlat0.xwz);
    u_xlat0.xzw = dFdy(u_xlat0.xwz);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat3.zy : u_xlat3.xy;
    u_xlat11.xy = (bool(u_xlatb17)) ? u_xlat3.xz : u_xlat11.xy;
    u_xlat5.xy = (bool(u_xlatb5)) ? u_xlat0.wz : u_xlat0.xz;
    u_xlat0.xy = (bool(u_xlatb17)) ? u_xlat0.xw : u_xlat5.xy;
    u_xlat16_0.xyz = textureGrad(_MainTex, u_xlat1.xy, vec4(u_xlat11.xyxx).xy, vec4(u_xlat0.xyxx).xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_0.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat1.xy = vs_TEXCOORD1.xz / _Sizes.yy;
    u_xlat16_1.xyz = texture(_MossTex, u_xlat1.xy).xyz;
    u_xlat16_9 = dot(u_xlat16_1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat15 = (-u_xlat16_4.x) + u_xlat16_9;
    u_xlat16 = vs_TEXCOORD1.z + vs_TEXCOORD1.x;
    u_xlat3.xy = vec2(u_xlat16) * vec2(0.230000004, 0.129999995);
    u_xlat13.xy = vs_TEXCOORD1.yy * vec2(0.272000015, 0.463999987);
    u_xlat16 = sin(u_xlat13.x);
    u_xlat16 = u_xlat16 * 1.60000002 + u_xlat3.x;
    u_xlat17 = sin(u_xlat3.y);
    u_xlat17 = u_xlat17 * 1.89999998 + u_xlat13.y;
    u_xlat17 = sin(u_xlat17);
    u_xlat16 = sin(u_xlat16);
    u_xlat16 = u_xlat16 * 0.100000001;
    u_xlat3.xy = vec2(u_xlat16) * vec2(u_xlat17) + vec2(0.219999999, -1.86264515e-09);
    u_xlat16 = u_xlat3.y * 1.20000005 + u_xlat2.y;
    u_xlat16_4.x = u_xlat3.x + 0.0299999993;
    u_xlat17 = u_xlat16_4.x * 2.0999999 + 0.449999988;
    u_xlat15 = u_xlat15 * 0.800000012 + u_xlat16;
    u_xlat15 = u_xlat15 + -0.550000012;
    u_xlat15 = u_xlat15 * 4.0;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat16 = u_xlat15 * -2.0 + 3.0;
    u_xlat15 = u_xlat15 * u_xlat15;
    u_xlat15 = u_xlat15 * u_xlat16;
    u_xlat15 = u_xlat15 * _Moss;
    u_xlat3.xyz = u_xlat16_0.xyz * vec3(u_xlat17);
    u_xlat0.xyz = (-u_xlat16_0.xyz) * vec3(u_xlat17) + u_xlat16_1.xyz;
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + u_xlat3.xyz;
    u_xlat0.xyz = u_xlat0.xyz * _Color.xyz;
    u_xlat16_4.xyz = u_xlat0.xyz * vs_COLOR0.xxx;
    u_xlat0 = u_xlat2.yyyy * vs_TEXCOORD7;
    u_xlat0 = vs_TEXCOORD6 * u_xlat2.xxxx + u_xlat0;
    u_xlat0 = vs_TEXCOORD8 * u_xlat2.zzzz + u_xlat0;
    u_xlat1.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat1.xyz = u_xlat1.xxx * _LightColor0.xyz;
    u_xlat1.xyz = u_xlat1.xyz * vs_TEXCOORD3.www + vs_TEXCOORD3.xyz;
    u_xlat2 = vs_TEXCOORD7 * vs_TEXCOORD7;
    u_xlat2 = vs_TEXCOORD6 * vs_TEXCOORD6 + u_xlat2;
    u_xlat2 = vs_TEXCOORD8 * vs_TEXCOORD8 + u_xlat2;
    u_xlat2 = max(u_xlat2, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat3 = inversesqrt(u_xlat2);
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat0 = max(u_xlat0, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat0 = u_xlat0 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat3 = (-u_xlat2) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat3 = max(u_xlat3, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat3 = u_xlat3 * u_xlat3;
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat3 = u_xlat2 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat2.xy = min(u_xlat2.yw, u_xlat2.xz);
    u_xlat16 = min(u_xlat2.y, u_xlat2.x);
    u_xlatb16 = u_xlat16<1.0;
    u_xlat0 = u_xlat0 / u_xlat3;
    u_xlat2.xyz = u_xlat0.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat0.xxx + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[2].xyz * u_xlat0.zzz + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[3].xyz * u_xlat0.www + u_xlat0.xyz;
    u_xlat0.xyz = bool(u_xlatb16) ? u_xlat0.xyz : vec3(0.0, 0.0, 0.0);
    u_xlat0.xyz = u_xlat0.xyz + u_xlat1.xyz;
    u_xlat0.xyz = u_xlat0.xyz * u_xlat16_4.xyz;
    SV_Target0.xyz = u_xlat0.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "LIGHTPROBE_SH" "STEREO_MULTIVIEW_ON" "VERTEXLIGHT_ON" }
"// 8949 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "SHADOWS_SCREEN" "VERTEXLIGHT_ON" }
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
uniform 	vec4 unity_4LightPosX0;
uniform 	vec4 unity_4LightPosY0;
uniform 	vec4 unity_4LightPosZ0;
uniform 	mediump vec4 unity_4LightAtten0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
highp vec2 vs_TEXCOORD0;
out highp vec3 vs_TEXCOORD1;
out highp vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD5;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out mediump vec4 vs_COLOR0;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
mediump vec4 u_xlat16_2;
mediump vec4 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec2 u_xlat6;
vec3 u_xlat8;
vec2 u_xlat12;
float u_xlat15;
vec2 u_xlat19;
float u_xlat21;
float u_xlat22;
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
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat0.xyz;
    u_xlat1.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat1.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat1.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat21 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat21 = inversesqrt(u_xlat21);
    u_xlat1.xyz = vec3(u_xlat21) * u_xlat1.xyz;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
    u_xlat16_2.x = u_xlat1.y * u_xlat1.y;
    u_xlat16_2.x = u_xlat1.x * u_xlat1.x + (-u_xlat16_2.x);
    u_xlat16_3 = u_xlat1.yzzx * u_xlat1.xyzz;
    u_xlat16_4.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_4.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_4.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_2.xyz = unity_SHC.xyz * u_xlat16_2.xxx + u_xlat16_4.xyz;
    u_xlat1.w = 1.0;
    u_xlat16_3.x = dot(unity_SHAr, u_xlat1);
    u_xlat16_3.y = dot(unity_SHAg, u_xlat1);
    u_xlat16_3.z = dot(unity_SHAb, u_xlat1);
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat21 = abs(u_xlat1.y) * 1.5 + 0.200000003;
    u_xlat8.xz = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat5.x = dot(u_xlat1.xz, u_xlat8.xz);
    u_xlat8.x = dot(u_xlat8.xz, u_xlat8.xz);
    u_xlat8.x = sqrt(u_xlat8.x);
    u_xlat22 = max(u_xlat8.x, 0.00100000005);
    u_xlat8.x = u_xlat8.x / _DimRoomA.w;
    u_xlat12.xy = u_xlat8.xx + vec2(-0.600000024, -0.949999988);
    u_xlat12.xy = u_xlat12.xy * vec2(5.00000048, 6.66666508);
    u_xlat12.xy = clamp(u_xlat12.xy, 0.0, 1.0);
    u_xlat8.x = u_xlat5.x / u_xlat22;
    u_xlat8.x = (-u_xlat8.x) * 2.0 + u_xlat21;
    u_xlat8.x = clamp(u_xlat8.x, 0.0, 1.0);
    u_xlat5.xw = u_xlat12.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat12.xy = u_xlat12.xy * u_xlat12.xy;
    u_xlat5.xy = (-u_xlat5.xw) * u_xlat12.xy + vec2(1.0, 1.0);
    u_xlat8.x = u_xlat8.x * u_xlat5.y;
    u_xlat8.x = max(u_xlat8.x, u_xlat5.x);
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat19.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat19.xy = vec2(1.0, 1.0) / u_xlat19.xy;
    u_xlat5.xy = u_xlat19.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat19.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat19.xy;
    u_xlat19.xy = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat19.xy = u_xlat19.xy * vec2(2.5, 2.5);
    u_xlat19.xy = clamp(u_xlat19.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat19.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat19.xy = u_xlat19.xy * u_xlat19.xy;
    u_xlat19.xy = (-u_xlat6.xy) * u_xlat19.xy + vec2(1.0, 1.0);
    u_xlat5.xy = u_xlat19.xy * u_xlat5.xy;
    u_xlat8.x = u_xlat8.x * u_xlat5.x;
    u_xlat5.xz = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat1.x = dot(u_xlat1.xz, u_xlat5.xz);
    u_xlat15 = dot(u_xlat5.xz, u_xlat5.xz);
    u_xlat15 = sqrt(u_xlat15);
    u_xlat22 = max(u_xlat15, 0.00100000005);
    u_xlat15 = u_xlat15 / _DimRoomB.w;
    u_xlat5.xz = vec2(u_xlat15) + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat1.x = u_xlat1.x / u_xlat22;
    u_xlat21 = (-u_xlat1.x) * 2.0 + u_xlat21;
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat1.xz = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xz = u_xlat5.xz * u_xlat5.xz;
    u_xlat1.xz = (-u_xlat1.xz) * u_xlat5.xz + vec2(1.0, 1.0);
    u_xlat21 = u_xlat21 * u_xlat1.z;
    u_xlat21 = max(u_xlat21, u_xlat1.x);
    u_xlat21 = u_xlat5.y * u_xlat21;
    u_xlat21 = max(u_xlat21, u_xlat8.x);
    u_xlat21 = (-_DimLevel) * u_xlat21 + 1.0;
    vs_TEXCOORD3.xyz = vec3(u_xlat21) * u_xlat16_2.xyz;
    vs_TEXCOORD3.w = u_xlat21;
    u_xlat1 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat1;
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat2 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat1.zzzz + u_xlat2;
    vs_TEXCOORD5 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat1.wwww + u_xlat2;
    u_xlat1 = (-u_xlat0.xxxx) + unity_4LightPosX0;
    u_xlat16_2 = unity_4LightAtten0 * vec4(0.0399999991, 0.0399999991, 0.0399999991, 0.0399999991);
    u_xlat16_2 = sqrt(u_xlat16_2);
    vs_TEXCOORD6 = u_xlat1 * u_xlat16_2;
    u_xlat1 = (-u_xlat0.yyyy) + unity_4LightPosY0;
    u_xlat0 = (-u_xlat0.zzzz) + unity_4LightPosZ0;
    vs_TEXCOORD8 = u_xlat16_2 * u_xlat0;
    vs_TEXCOORD7 = u_xlat16_2 * u_xlat1;
    vs_COLOR0 = in_COLOR0;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 _LightColor0;
uniform 	mediump vec4 _Color;
uniform 	vec4 _Sizes;
uniform 	float _Moss;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _MossTex;
UNITY_LOCATION(2) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(3) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  vec3 vs_TEXCOORD1;
in highp  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD5;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in mediump  vec4 vs_COLOR0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec4 u_xlat1;
mediump vec3 u_xlat16_1;
vec4 u_xlat2;
vec4 u_xlat3;
mediump vec3 u_xlat16_4;
vec2 u_xlat5;
bool u_xlatb5;
mediump float u_xlat16_9;
vec2 u_xlat11;
vec2 u_xlat13;
float u_xlat15;
float u_xlat16;
bool u_xlatb16;
float u_xlat17;
bool u_xlatb17;
void main()
{
    u_xlat0.xyz = vs_TEXCOORD1.xyz / _Sizes.xxx;
    u_xlat1.x = dot(u_xlat0.xz, vec2(0.709999979, 0.529999971));
    u_xlat1.x = sin(u_xlat1.x);
    u_xlat0.w = u_xlat1.x * 0.349999994 + u_xlat0.y;
    u_xlat1 = u_xlat0.xzxw + vec4(0.370000005, 0.370000005, 0.610000014, 0.610000014);
    u_xlat5.x = dot(vs_TEXCOORD2.xyz, vs_TEXCOORD2.xyz);
    u_xlat5.x = inversesqrt(u_xlat5.x);
    u_xlat2.xyz = u_xlat5.xxx * vs_TEXCOORD2.xyz;
    u_xlatb5 = abs(u_xlat2.z)<abs(u_xlat2.x);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat0.zw : u_xlat1.zw;
    u_xlatb17 = 0.75<abs(u_xlat2.y);
    u_xlat1.xy = (bool(u_xlatb17)) ? u_xlat1.xy : u_xlat11.xy;
    u_xlat3.xyz = dFdx(u_xlat0.xwz);
    u_xlat0.xzw = dFdy(u_xlat0.xwz);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat3.zy : u_xlat3.xy;
    u_xlat11.xy = (bool(u_xlatb17)) ? u_xlat3.xz : u_xlat11.xy;
    u_xlat5.xy = (bool(u_xlatb5)) ? u_xlat0.wz : u_xlat0.xz;
    u_xlat0.xy = (bool(u_xlatb17)) ? u_xlat0.xw : u_xlat5.xy;
    u_xlat16_0.xyz = textureGrad(_MainTex, u_xlat1.xy, vec4(u_xlat11.xyxx).xy, vec4(u_xlat0.xyxx).xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_0.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat1.xy = vs_TEXCOORD1.xz / _Sizes.yy;
    u_xlat16_1.xyz = texture(_MossTex, u_xlat1.xy).xyz;
    u_xlat16_9 = dot(u_xlat16_1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat15 = (-u_xlat16_4.x) + u_xlat16_9;
    u_xlat16 = vs_TEXCOORD1.z + vs_TEXCOORD1.x;
    u_xlat3.xy = vec2(u_xlat16) * vec2(0.230000004, 0.129999995);
    u_xlat13.xy = vs_TEXCOORD1.yy * vec2(0.272000015, 0.463999987);
    u_xlat16 = sin(u_xlat13.x);
    u_xlat16 = u_xlat16 * 1.60000002 + u_xlat3.x;
    u_xlat17 = sin(u_xlat3.y);
    u_xlat17 = u_xlat17 * 1.89999998 + u_xlat13.y;
    u_xlat17 = sin(u_xlat17);
    u_xlat16 = sin(u_xlat16);
    u_xlat16 = u_xlat16 * 0.100000001;
    u_xlat3.xy = vec2(u_xlat16) * vec2(u_xlat17) + vec2(0.219999999, -1.86264515e-09);
    u_xlat16 = u_xlat3.y * 1.20000005 + u_xlat2.y;
    u_xlat16_4.x = u_xlat3.x + 0.0299999993;
    u_xlat17 = u_xlat16_4.x * 2.0999999 + 0.449999988;
    u_xlat15 = u_xlat15 * 0.800000012 + u_xlat16;
    u_xlat15 = u_xlat15 + -0.550000012;
    u_xlat15 = u_xlat15 * 4.0;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat16 = u_xlat15 * -2.0 + 3.0;
    u_xlat15 = u_xlat15 * u_xlat15;
    u_xlat15 = u_xlat15 * u_xlat16;
    u_xlat15 = u_xlat15 * _Moss;
    u_xlat3.xyz = u_xlat16_0.xyz * vec3(u_xlat17);
    u_xlat0.xyz = (-u_xlat16_0.xyz) * vec3(u_xlat17) + u_xlat16_1.xyz;
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + u_xlat3.xyz;
    u_xlat0.xyz = u_xlat0.xyz * _Color.xyz;
    u_xlat16_4.xyz = u_xlat0.xyz * vs_COLOR0.xxx;
    u_xlat0 = u_xlat2.yyyy * vs_TEXCOORD7;
    u_xlat0 = vs_TEXCOORD6 * u_xlat2.xxxx + u_xlat0;
    u_xlat0 = vs_TEXCOORD8 * u_xlat2.zzzz + u_xlat0;
    u_xlat1.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat1.xyz = u_xlat1.xxx * _LightColor0.xyz;
    u_xlat2 = vs_TEXCOORD7 * vs_TEXCOORD7;
    u_xlat2 = vs_TEXCOORD6 * vs_TEXCOORD6 + u_xlat2;
    u_xlat2 = vs_TEXCOORD8 * vs_TEXCOORD8 + u_xlat2;
    u_xlat2 = max(u_xlat2, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat3 = inversesqrt(u_xlat2);
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat0 = max(u_xlat0, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat0 = u_xlat0 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat3 = (-u_xlat2) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat3 = max(u_xlat3, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat3 = u_xlat3 * u_xlat3;
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat3 = u_xlat2 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat2.xy = min(u_xlat2.yw, u_xlat2.xz);
    u_xlat16 = min(u_xlat2.y, u_xlat2.x);
    u_xlatb16 = u_xlat16<1.0;
    u_xlat0 = u_xlat0 / u_xlat3;
    u_xlat2.xyz = u_xlat0.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat0.xxx + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[2].xyz * u_xlat0.zzz + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[3].xyz * u_xlat0.www + u_xlat0.xyz;
    u_xlat0.xyz = bool(u_xlatb16) ? u_xlat0.xyz : vec3(0.0, 0.0, 0.0);
    vec3 txVec0 = vec3(vs_TEXCOORD5.xy,vs_TEXCOORD5.z);
    u_xlat15 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat16 = (-_LightShadowData.x) + 1.0;
    u_xlat15 = u_xlat15 * u_xlat16 + _LightShadowData.x;
    u_xlat1.xyz = vec3(u_xlat15) * u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz * vs_TEXCOORD3.www + vs_TEXCOORD3.xyz;
    u_xlat0.xyz = u_xlat0.xyz + u_xlat1.xyz;
    u_xlat0.xyz = u_xlat0.xyz * u_xlat16_4.xyz;
    SV_Target0.xyz = u_xlat0.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "SHADOWS_SCREEN" "VERTEXLIGHT_ON" }
"// 9152 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" "VERTEXLIGHT_ON" }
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
uniform 	vec4 unity_4LightPosX0;
uniform 	vec4 unity_4LightPosY0;
uniform 	vec4 unity_4LightPosZ0;
uniform 	mediump vec4 unity_4LightAtten0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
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
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
highp vec2 vs_TEXCOORD0;
out highp vec3 vs_TEXCOORD1;
out highp vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD5;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out mediump vec4 vs_COLOR0;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
int u_xlati0;
vec4 u_xlat1;
vec4 u_xlat2;
mediump vec4 u_xlat16_2;
mediump vec4 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec2 u_xlat6;
vec3 u_xlat7;
vec3 u_xlat8;
vec2 u_xlat12;
float u_xlat15;
vec2 u_xlat19;
float u_xlat22;
void main()
{
    u_xlati0 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat7.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat7.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat7.xyz;
    u_xlat7.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat7.xyz;
    u_xlat7.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat7.xyz;
    u_xlat1 = u_xlat7.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati0 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati0] * u_xlat7.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati0 + 2)] * u_xlat7.zzzz + u_xlat1;
    gl_Position = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati0 + 3)];
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat7.xyz;
    u_xlat1.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat1.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat1.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat0.x = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat0.x = inversesqrt(u_xlat0.x);
    u_xlat1.xyz = u_xlat0.xxx * u_xlat1.xyz;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
    u_xlat16_2.x = u_xlat1.y * u_xlat1.y;
    u_xlat16_2.x = u_xlat1.x * u_xlat1.x + (-u_xlat16_2.x);
    u_xlat16_3 = u_xlat1.yzzx * u_xlat1.xyzz;
    u_xlat16_4.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_4.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_4.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_2.xyz = unity_SHC.xyz * u_xlat16_2.xxx + u_xlat16_4.xyz;
    u_xlat1.w = 1.0;
    u_xlat16_3.x = dot(unity_SHAr, u_xlat1);
    u_xlat16_3.y = dot(unity_SHAg, u_xlat1);
    u_xlat16_3.z = dot(unity_SHAb, u_xlat1);
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat0.x = abs(u_xlat1.y) * 1.5 + 0.200000003;
    u_xlat8.xz = u_xlat7.xz + (-_DimRoomA.xz);
    u_xlat5.x = dot(u_xlat1.xz, u_xlat8.xz);
    u_xlat8.x = dot(u_xlat8.xz, u_xlat8.xz);
    u_xlat8.x = sqrt(u_xlat8.x);
    u_xlat22 = max(u_xlat8.x, 0.00100000005);
    u_xlat8.x = u_xlat8.x / _DimRoomA.w;
    u_xlat12.xy = u_xlat8.xx + vec2(-0.600000024, -0.949999988);
    u_xlat12.xy = u_xlat12.xy * vec2(5.00000048, 6.66666508);
    u_xlat12.xy = clamp(u_xlat12.xy, 0.0, 1.0);
    u_xlat8.x = u_xlat5.x / u_xlat22;
    u_xlat8.x = (-u_xlat8.x) * 2.0 + u_xlat0.x;
    u_xlat8.x = clamp(u_xlat8.x, 0.0, 1.0);
    u_xlat5.xw = u_xlat12.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat12.xy = u_xlat12.xy * u_xlat12.xy;
    u_xlat5.xy = (-u_xlat5.xw) * u_xlat12.xy + vec2(1.0, 1.0);
    u_xlat8.x = u_xlat8.x * u_xlat5.y;
    u_xlat8.x = max(u_xlat8.x, u_xlat5.x);
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat19.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat7.yy + (-u_xlat5.xy);
    u_xlat19.xy = vec2(1.0, 1.0) / u_xlat19.xy;
    u_xlat5.xy = u_xlat19.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat19.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat19.xy;
    u_xlat19.xy = u_xlat7.yy + (-_DimHeights.yw);
    u_xlat19.xy = u_xlat19.xy * vec2(2.5, 2.5);
    u_xlat19.xy = clamp(u_xlat19.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat19.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat19.xy = u_xlat19.xy * u_xlat19.xy;
    u_xlat19.xy = (-u_xlat6.xy) * u_xlat19.xy + vec2(1.0, 1.0);
    u_xlat5.xy = u_xlat19.xy * u_xlat5.xy;
    u_xlat8.x = u_xlat8.x * u_xlat5.x;
    u_xlat5.xz = u_xlat7.xz + (-_DimRoomB.xz);
    u_xlat1.x = dot(u_xlat1.xz, u_xlat5.xz);
    u_xlat15 = dot(u_xlat5.xz, u_xlat5.xz);
    u_xlat15 = sqrt(u_xlat15);
    u_xlat22 = max(u_xlat15, 0.00100000005);
    u_xlat15 = u_xlat15 / _DimRoomB.w;
    u_xlat5.xz = vec2(u_xlat15) + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat1.x = u_xlat1.x / u_xlat22;
    u_xlat0.x = (-u_xlat1.x) * 2.0 + u_xlat0.x;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat1.xz = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xz = u_xlat5.xz * u_xlat5.xz;
    u_xlat1.xz = (-u_xlat1.xz) * u_xlat5.xz + vec2(1.0, 1.0);
    u_xlat0.x = u_xlat0.x * u_xlat1.z;
    u_xlat0.x = max(u_xlat0.x, u_xlat1.x);
    u_xlat0.x = u_xlat5.y * u_xlat0.x;
    u_xlat0.x = max(u_xlat0.x, u_xlat8.x);
    u_xlat0.x = (-_DimLevel) * u_xlat0.x + 1.0;
    vs_TEXCOORD3.xyz = u_xlat0.xxx * u_xlat16_2.xyz;
    vs_TEXCOORD3.w = u_xlat0.x;
    u_xlat1 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat1;
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat2 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat1.zzzz + u_xlat2;
    vs_TEXCOORD5 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat1.wwww + u_xlat2;
    u_xlat1 = (-u_xlat7.xxxx) + unity_4LightPosX0;
    u_xlat16_2 = unity_4LightAtten0 * vec4(0.0399999991, 0.0399999991, 0.0399999991, 0.0399999991);
    u_xlat16_2 = sqrt(u_xlat16_2);
    vs_TEXCOORD6 = u_xlat1 * u_xlat16_2;
    u_xlat1 = (-u_xlat7.yyyy) + unity_4LightPosY0;
    u_xlat0 = (-u_xlat7.zzzz) + unity_4LightPosZ0;
    vs_TEXCOORD8 = u_xlat16_2 * u_xlat0;
    vs_TEXCOORD7 = u_xlat16_2 * u_xlat1;
    vs_COLOR0 = in_COLOR0;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 _LightColor0;
uniform 	mediump vec4 _Color;
uniform 	vec4 _Sizes;
uniform 	float _Moss;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _MossTex;
UNITY_LOCATION(2) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(3) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  vec3 vs_TEXCOORD1;
in highp  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD5;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in mediump  vec4 vs_COLOR0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec4 u_xlat1;
mediump vec3 u_xlat16_1;
vec4 u_xlat2;
vec4 u_xlat3;
mediump vec3 u_xlat16_4;
vec2 u_xlat5;
bool u_xlatb5;
mediump float u_xlat16_9;
vec2 u_xlat11;
vec2 u_xlat13;
float u_xlat15;
float u_xlat16;
bool u_xlatb16;
float u_xlat17;
bool u_xlatb17;
void main()
{
    u_xlat0.xyz = vs_TEXCOORD1.xyz / _Sizes.xxx;
    u_xlat1.x = dot(u_xlat0.xz, vec2(0.709999979, 0.529999971));
    u_xlat1.x = sin(u_xlat1.x);
    u_xlat0.w = u_xlat1.x * 0.349999994 + u_xlat0.y;
    u_xlat1 = u_xlat0.xzxw + vec4(0.370000005, 0.370000005, 0.610000014, 0.610000014);
    u_xlat5.x = dot(vs_TEXCOORD2.xyz, vs_TEXCOORD2.xyz);
    u_xlat5.x = inversesqrt(u_xlat5.x);
    u_xlat2.xyz = u_xlat5.xxx * vs_TEXCOORD2.xyz;
    u_xlatb5 = abs(u_xlat2.z)<abs(u_xlat2.x);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat0.zw : u_xlat1.zw;
    u_xlatb17 = 0.75<abs(u_xlat2.y);
    u_xlat1.xy = (bool(u_xlatb17)) ? u_xlat1.xy : u_xlat11.xy;
    u_xlat3.xyz = dFdx(u_xlat0.xwz);
    u_xlat0.xzw = dFdy(u_xlat0.xwz);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat3.zy : u_xlat3.xy;
    u_xlat11.xy = (bool(u_xlatb17)) ? u_xlat3.xz : u_xlat11.xy;
    u_xlat5.xy = (bool(u_xlatb5)) ? u_xlat0.wz : u_xlat0.xz;
    u_xlat0.xy = (bool(u_xlatb17)) ? u_xlat0.xw : u_xlat5.xy;
    u_xlat16_0.xyz = textureGrad(_MainTex, u_xlat1.xy, vec4(u_xlat11.xyxx).xy, vec4(u_xlat0.xyxx).xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_0.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat1.xy = vs_TEXCOORD1.xz / _Sizes.yy;
    u_xlat16_1.xyz = texture(_MossTex, u_xlat1.xy).xyz;
    u_xlat16_9 = dot(u_xlat16_1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat15 = (-u_xlat16_4.x) + u_xlat16_9;
    u_xlat16 = vs_TEXCOORD1.z + vs_TEXCOORD1.x;
    u_xlat3.xy = vec2(u_xlat16) * vec2(0.230000004, 0.129999995);
    u_xlat13.xy = vs_TEXCOORD1.yy * vec2(0.272000015, 0.463999987);
    u_xlat16 = sin(u_xlat13.x);
    u_xlat16 = u_xlat16 * 1.60000002 + u_xlat3.x;
    u_xlat17 = sin(u_xlat3.y);
    u_xlat17 = u_xlat17 * 1.89999998 + u_xlat13.y;
    u_xlat17 = sin(u_xlat17);
    u_xlat16 = sin(u_xlat16);
    u_xlat16 = u_xlat16 * 0.100000001;
    u_xlat3.xy = vec2(u_xlat16) * vec2(u_xlat17) + vec2(0.219999999, -1.86264515e-09);
    u_xlat16 = u_xlat3.y * 1.20000005 + u_xlat2.y;
    u_xlat16_4.x = u_xlat3.x + 0.0299999993;
    u_xlat17 = u_xlat16_4.x * 2.0999999 + 0.449999988;
    u_xlat15 = u_xlat15 * 0.800000012 + u_xlat16;
    u_xlat15 = u_xlat15 + -0.550000012;
    u_xlat15 = u_xlat15 * 4.0;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat16 = u_xlat15 * -2.0 + 3.0;
    u_xlat15 = u_xlat15 * u_xlat15;
    u_xlat15 = u_xlat15 * u_xlat16;
    u_xlat15 = u_xlat15 * _Moss;
    u_xlat3.xyz = u_xlat16_0.xyz * vec3(u_xlat17);
    u_xlat0.xyz = (-u_xlat16_0.xyz) * vec3(u_xlat17) + u_xlat16_1.xyz;
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + u_xlat3.xyz;
    u_xlat0.xyz = u_xlat0.xyz * _Color.xyz;
    u_xlat16_4.xyz = u_xlat0.xyz * vs_COLOR0.xxx;
    u_xlat0 = u_xlat2.yyyy * vs_TEXCOORD7;
    u_xlat0 = vs_TEXCOORD6 * u_xlat2.xxxx + u_xlat0;
    u_xlat0 = vs_TEXCOORD8 * u_xlat2.zzzz + u_xlat0;
    u_xlat1.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat1.xyz = u_xlat1.xxx * _LightColor0.xyz;
    u_xlat2 = vs_TEXCOORD7 * vs_TEXCOORD7;
    u_xlat2 = vs_TEXCOORD6 * vs_TEXCOORD6 + u_xlat2;
    u_xlat2 = vs_TEXCOORD8 * vs_TEXCOORD8 + u_xlat2;
    u_xlat2 = max(u_xlat2, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat3 = inversesqrt(u_xlat2);
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat0 = max(u_xlat0, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat0 = u_xlat0 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat3 = (-u_xlat2) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat3 = max(u_xlat3, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat3 = u_xlat3 * u_xlat3;
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat3 = u_xlat2 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat2.xy = min(u_xlat2.yw, u_xlat2.xz);
    u_xlat16 = min(u_xlat2.y, u_xlat2.x);
    u_xlatb16 = u_xlat16<1.0;
    u_xlat0 = u_xlat0 / u_xlat3;
    u_xlat2.xyz = u_xlat0.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat0.xxx + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[2].xyz * u_xlat0.zzz + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[3].xyz * u_xlat0.www + u_xlat0.xyz;
    u_xlat0.xyz = bool(u_xlatb16) ? u_xlat0.xyz : vec3(0.0, 0.0, 0.0);
    vec3 txVec0 = vec3(vs_TEXCOORD5.xy,vs_TEXCOORD5.z);
    u_xlat15 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat16 = (-_LightShadowData.x) + 1.0;
    u_xlat15 = u_xlat15 * u_xlat16 + _LightShadowData.x;
    u_xlat1.xyz = vec3(u_xlat15) * u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz * vs_TEXCOORD3.www + vs_TEXCOORD3.xyz;
    u_xlat0.xyz = u_xlat0.xyz + u_xlat1.xyz;
    u_xlat0.xyz = u_xlat0.xyz * u_xlat16_4.xyz;
    SV_Target0.xyz = u_xlat0.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" "VERTEXLIGHT_ON" }
"// 9575 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "LIGHTPROBE_SH" "SHADOWS_SCREEN" "VERTEXLIGHT_ON" }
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
uniform 	vec4 unity_4LightPosX0;
uniform 	vec4 unity_4LightPosY0;
uniform 	vec4 unity_4LightPosZ0;
uniform 	mediump vec4 unity_4LightAtten0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
highp vec2 vs_TEXCOORD0;
out highp vec3 vs_TEXCOORD1;
out highp vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD5;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out mediump vec4 vs_COLOR0;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
mediump vec4 u_xlat16_2;
mediump vec4 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec2 u_xlat6;
vec3 u_xlat8;
vec2 u_xlat12;
float u_xlat15;
vec2 u_xlat19;
float u_xlat21;
float u_xlat22;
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
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat0.xyz;
    u_xlat1.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat1.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat1.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat21 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat21 = inversesqrt(u_xlat21);
    u_xlat1.xyz = vec3(u_xlat21) * u_xlat1.xyz;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
    u_xlat16_2.x = u_xlat1.y * u_xlat1.y;
    u_xlat16_2.x = u_xlat1.x * u_xlat1.x + (-u_xlat16_2.x);
    u_xlat16_3 = u_xlat1.yzzx * u_xlat1.xyzz;
    u_xlat16_4.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_4.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_4.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_2.xyz = unity_SHC.xyz * u_xlat16_2.xxx + u_xlat16_4.xyz;
    u_xlat1.w = 1.0;
    u_xlat16_3.x = dot(unity_SHAr, u_xlat1);
    u_xlat16_3.y = dot(unity_SHAg, u_xlat1);
    u_xlat16_3.z = dot(unity_SHAb, u_xlat1);
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat21 = abs(u_xlat1.y) * 1.5 + 0.200000003;
    u_xlat8.xz = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat5.x = dot(u_xlat1.xz, u_xlat8.xz);
    u_xlat8.x = dot(u_xlat8.xz, u_xlat8.xz);
    u_xlat8.x = sqrt(u_xlat8.x);
    u_xlat22 = max(u_xlat8.x, 0.00100000005);
    u_xlat8.x = u_xlat8.x / _DimRoomA.w;
    u_xlat12.xy = u_xlat8.xx + vec2(-0.600000024, -0.949999988);
    u_xlat12.xy = u_xlat12.xy * vec2(5.00000048, 6.66666508);
    u_xlat12.xy = clamp(u_xlat12.xy, 0.0, 1.0);
    u_xlat8.x = u_xlat5.x / u_xlat22;
    u_xlat8.x = (-u_xlat8.x) * 2.0 + u_xlat21;
    u_xlat8.x = clamp(u_xlat8.x, 0.0, 1.0);
    u_xlat5.xw = u_xlat12.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat12.xy = u_xlat12.xy * u_xlat12.xy;
    u_xlat5.xy = (-u_xlat5.xw) * u_xlat12.xy + vec2(1.0, 1.0);
    u_xlat8.x = u_xlat8.x * u_xlat5.y;
    u_xlat8.x = max(u_xlat8.x, u_xlat5.x);
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat19.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat19.xy = vec2(1.0, 1.0) / u_xlat19.xy;
    u_xlat5.xy = u_xlat19.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat19.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat19.xy;
    u_xlat19.xy = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat19.xy = u_xlat19.xy * vec2(2.5, 2.5);
    u_xlat19.xy = clamp(u_xlat19.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat19.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat19.xy = u_xlat19.xy * u_xlat19.xy;
    u_xlat19.xy = (-u_xlat6.xy) * u_xlat19.xy + vec2(1.0, 1.0);
    u_xlat5.xy = u_xlat19.xy * u_xlat5.xy;
    u_xlat8.x = u_xlat8.x * u_xlat5.x;
    u_xlat5.xz = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat1.x = dot(u_xlat1.xz, u_xlat5.xz);
    u_xlat15 = dot(u_xlat5.xz, u_xlat5.xz);
    u_xlat15 = sqrt(u_xlat15);
    u_xlat22 = max(u_xlat15, 0.00100000005);
    u_xlat15 = u_xlat15 / _DimRoomB.w;
    u_xlat5.xz = vec2(u_xlat15) + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat1.x = u_xlat1.x / u_xlat22;
    u_xlat21 = (-u_xlat1.x) * 2.0 + u_xlat21;
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat1.xz = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xz = u_xlat5.xz * u_xlat5.xz;
    u_xlat1.xz = (-u_xlat1.xz) * u_xlat5.xz + vec2(1.0, 1.0);
    u_xlat21 = u_xlat21 * u_xlat1.z;
    u_xlat21 = max(u_xlat21, u_xlat1.x);
    u_xlat21 = u_xlat5.y * u_xlat21;
    u_xlat21 = max(u_xlat21, u_xlat8.x);
    u_xlat21 = (-_DimLevel) * u_xlat21 + 1.0;
    vs_TEXCOORD3.xyz = vec3(u_xlat21) * u_xlat16_2.xyz;
    vs_TEXCOORD3.w = u_xlat21;
    u_xlat1 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat1;
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat2 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat1.zzzz + u_xlat2;
    vs_TEXCOORD5 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat1.wwww + u_xlat2;
    u_xlat1 = (-u_xlat0.xxxx) + unity_4LightPosX0;
    u_xlat16_2 = unity_4LightAtten0 * vec4(0.0399999991, 0.0399999991, 0.0399999991, 0.0399999991);
    u_xlat16_2 = sqrt(u_xlat16_2);
    vs_TEXCOORD6 = u_xlat1 * u_xlat16_2;
    u_xlat1 = (-u_xlat0.yyyy) + unity_4LightPosY0;
    u_xlat0 = (-u_xlat0.zzzz) + unity_4LightPosZ0;
    vs_TEXCOORD8 = u_xlat16_2 * u_xlat0;
    vs_TEXCOORD7 = u_xlat16_2 * u_xlat1;
    vs_COLOR0 = in_COLOR0;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 _LightColor0;
uniform 	mediump vec4 _Color;
uniform 	vec4 _Sizes;
uniform 	float _Moss;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _MossTex;
UNITY_LOCATION(2) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(3) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  vec3 vs_TEXCOORD1;
in highp  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD5;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in mediump  vec4 vs_COLOR0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec4 u_xlat1;
mediump vec3 u_xlat16_1;
vec4 u_xlat2;
vec4 u_xlat3;
mediump vec3 u_xlat16_4;
vec2 u_xlat5;
bool u_xlatb5;
mediump float u_xlat16_9;
vec2 u_xlat11;
vec2 u_xlat13;
float u_xlat15;
float u_xlat16;
bool u_xlatb16;
float u_xlat17;
bool u_xlatb17;
void main()
{
    u_xlat0.xyz = vs_TEXCOORD1.xyz / _Sizes.xxx;
    u_xlat1.x = dot(u_xlat0.xz, vec2(0.709999979, 0.529999971));
    u_xlat1.x = sin(u_xlat1.x);
    u_xlat0.w = u_xlat1.x * 0.349999994 + u_xlat0.y;
    u_xlat1 = u_xlat0.xzxw + vec4(0.370000005, 0.370000005, 0.610000014, 0.610000014);
    u_xlat5.x = dot(vs_TEXCOORD2.xyz, vs_TEXCOORD2.xyz);
    u_xlat5.x = inversesqrt(u_xlat5.x);
    u_xlat2.xyz = u_xlat5.xxx * vs_TEXCOORD2.xyz;
    u_xlatb5 = abs(u_xlat2.z)<abs(u_xlat2.x);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat0.zw : u_xlat1.zw;
    u_xlatb17 = 0.75<abs(u_xlat2.y);
    u_xlat1.xy = (bool(u_xlatb17)) ? u_xlat1.xy : u_xlat11.xy;
    u_xlat3.xyz = dFdx(u_xlat0.xwz);
    u_xlat0.xzw = dFdy(u_xlat0.xwz);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat3.zy : u_xlat3.xy;
    u_xlat11.xy = (bool(u_xlatb17)) ? u_xlat3.xz : u_xlat11.xy;
    u_xlat5.xy = (bool(u_xlatb5)) ? u_xlat0.wz : u_xlat0.xz;
    u_xlat0.xy = (bool(u_xlatb17)) ? u_xlat0.xw : u_xlat5.xy;
    u_xlat16_0.xyz = textureGrad(_MainTex, u_xlat1.xy, vec4(u_xlat11.xyxx).xy, vec4(u_xlat0.xyxx).xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_0.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat1.xy = vs_TEXCOORD1.xz / _Sizes.yy;
    u_xlat16_1.xyz = texture(_MossTex, u_xlat1.xy).xyz;
    u_xlat16_9 = dot(u_xlat16_1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat15 = (-u_xlat16_4.x) + u_xlat16_9;
    u_xlat16 = vs_TEXCOORD1.z + vs_TEXCOORD1.x;
    u_xlat3.xy = vec2(u_xlat16) * vec2(0.230000004, 0.129999995);
    u_xlat13.xy = vs_TEXCOORD1.yy * vec2(0.272000015, 0.463999987);
    u_xlat16 = sin(u_xlat13.x);
    u_xlat16 = u_xlat16 * 1.60000002 + u_xlat3.x;
    u_xlat17 = sin(u_xlat3.y);
    u_xlat17 = u_xlat17 * 1.89999998 + u_xlat13.y;
    u_xlat17 = sin(u_xlat17);
    u_xlat16 = sin(u_xlat16);
    u_xlat16 = u_xlat16 * 0.100000001;
    u_xlat3.xy = vec2(u_xlat16) * vec2(u_xlat17) + vec2(0.219999999, -1.86264515e-09);
    u_xlat16 = u_xlat3.y * 1.20000005 + u_xlat2.y;
    u_xlat16_4.x = u_xlat3.x + 0.0299999993;
    u_xlat17 = u_xlat16_4.x * 2.0999999 + 0.449999988;
    u_xlat15 = u_xlat15 * 0.800000012 + u_xlat16;
    u_xlat15 = u_xlat15 + -0.550000012;
    u_xlat15 = u_xlat15 * 4.0;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat16 = u_xlat15 * -2.0 + 3.0;
    u_xlat15 = u_xlat15 * u_xlat15;
    u_xlat15 = u_xlat15 * u_xlat16;
    u_xlat15 = u_xlat15 * _Moss;
    u_xlat3.xyz = u_xlat16_0.xyz * vec3(u_xlat17);
    u_xlat0.xyz = (-u_xlat16_0.xyz) * vec3(u_xlat17) + u_xlat16_1.xyz;
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + u_xlat3.xyz;
    u_xlat0.xyz = u_xlat0.xyz * _Color.xyz;
    u_xlat16_4.xyz = u_xlat0.xyz * vs_COLOR0.xxx;
    u_xlat0 = u_xlat2.yyyy * vs_TEXCOORD7;
    u_xlat0 = vs_TEXCOORD6 * u_xlat2.xxxx + u_xlat0;
    u_xlat0 = vs_TEXCOORD8 * u_xlat2.zzzz + u_xlat0;
    u_xlat1.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat1.xyz = u_xlat1.xxx * _LightColor0.xyz;
    u_xlat2 = vs_TEXCOORD7 * vs_TEXCOORD7;
    u_xlat2 = vs_TEXCOORD6 * vs_TEXCOORD6 + u_xlat2;
    u_xlat2 = vs_TEXCOORD8 * vs_TEXCOORD8 + u_xlat2;
    u_xlat2 = max(u_xlat2, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat3 = inversesqrt(u_xlat2);
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat0 = max(u_xlat0, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat0 = u_xlat0 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat3 = (-u_xlat2) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat3 = max(u_xlat3, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat3 = u_xlat3 * u_xlat3;
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat3 = u_xlat2 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat2.xy = min(u_xlat2.yw, u_xlat2.xz);
    u_xlat16 = min(u_xlat2.y, u_xlat2.x);
    u_xlatb16 = u_xlat16<1.0;
    u_xlat0 = u_xlat0 / u_xlat3;
    u_xlat2.xyz = u_xlat0.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat0.xxx + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[2].xyz * u_xlat0.zzz + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[3].xyz * u_xlat0.www + u_xlat0.xyz;
    u_xlat0.xyz = bool(u_xlatb16) ? u_xlat0.xyz : vec3(0.0, 0.0, 0.0);
    vec3 txVec0 = vec3(vs_TEXCOORD5.xy,vs_TEXCOORD5.z);
    u_xlat15 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat16 = (-_LightShadowData.x) + 1.0;
    u_xlat15 = u_xlat15 * u_xlat16 + _LightShadowData.x;
    u_xlat1.xyz = vec3(u_xlat15) * u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz * vs_TEXCOORD3.www + vs_TEXCOORD3.xyz;
    u_xlat0.xyz = u_xlat0.xyz + u_xlat1.xyz;
    u_xlat0.xyz = u_xlat0.xyz * u_xlat16_4.xyz;
    SV_Target0.xyz = u_xlat0.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "LIGHTPROBE_SH" "SHADOWS_SCREEN" "VERTEXLIGHT_ON" }
"// 9152 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "LIGHTPROBE_SH" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" "VERTEXLIGHT_ON" }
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
uniform 	vec4 unity_4LightPosX0;
uniform 	vec4 unity_4LightPosY0;
uniform 	vec4 unity_4LightPosZ0;
uniform 	mediump vec4 unity_4LightAtten0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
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
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
highp vec2 vs_TEXCOORD0;
out highp vec3 vs_TEXCOORD1;
out highp vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD5;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out mediump vec4 vs_COLOR0;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
int u_xlati0;
vec4 u_xlat1;
vec4 u_xlat2;
mediump vec4 u_xlat16_2;
mediump vec4 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec2 u_xlat6;
vec3 u_xlat7;
vec3 u_xlat8;
vec2 u_xlat12;
float u_xlat15;
vec2 u_xlat19;
float u_xlat22;
void main()
{
    u_xlati0 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat7.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat7.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat7.xyz;
    u_xlat7.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat7.xyz;
    u_xlat7.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat7.xyz;
    u_xlat1 = u_xlat7.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati0 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati0] * u_xlat7.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati0 + 2)] * u_xlat7.zzzz + u_xlat1;
    gl_Position = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati0 + 3)];
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat7.xyz;
    u_xlat1.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat1.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat1.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat0.x = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat0.x = inversesqrt(u_xlat0.x);
    u_xlat1.xyz = u_xlat0.xxx * u_xlat1.xyz;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
    u_xlat16_2.x = u_xlat1.y * u_xlat1.y;
    u_xlat16_2.x = u_xlat1.x * u_xlat1.x + (-u_xlat16_2.x);
    u_xlat16_3 = u_xlat1.yzzx * u_xlat1.xyzz;
    u_xlat16_4.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_4.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_4.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_2.xyz = unity_SHC.xyz * u_xlat16_2.xxx + u_xlat16_4.xyz;
    u_xlat1.w = 1.0;
    u_xlat16_3.x = dot(unity_SHAr, u_xlat1);
    u_xlat16_3.y = dot(unity_SHAg, u_xlat1);
    u_xlat16_3.z = dot(unity_SHAb, u_xlat1);
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat0.x = abs(u_xlat1.y) * 1.5 + 0.200000003;
    u_xlat8.xz = u_xlat7.xz + (-_DimRoomA.xz);
    u_xlat5.x = dot(u_xlat1.xz, u_xlat8.xz);
    u_xlat8.x = dot(u_xlat8.xz, u_xlat8.xz);
    u_xlat8.x = sqrt(u_xlat8.x);
    u_xlat22 = max(u_xlat8.x, 0.00100000005);
    u_xlat8.x = u_xlat8.x / _DimRoomA.w;
    u_xlat12.xy = u_xlat8.xx + vec2(-0.600000024, -0.949999988);
    u_xlat12.xy = u_xlat12.xy * vec2(5.00000048, 6.66666508);
    u_xlat12.xy = clamp(u_xlat12.xy, 0.0, 1.0);
    u_xlat8.x = u_xlat5.x / u_xlat22;
    u_xlat8.x = (-u_xlat8.x) * 2.0 + u_xlat0.x;
    u_xlat8.x = clamp(u_xlat8.x, 0.0, 1.0);
    u_xlat5.xw = u_xlat12.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat12.xy = u_xlat12.xy * u_xlat12.xy;
    u_xlat5.xy = (-u_xlat5.xw) * u_xlat12.xy + vec2(1.0, 1.0);
    u_xlat8.x = u_xlat8.x * u_xlat5.y;
    u_xlat8.x = max(u_xlat8.x, u_xlat5.x);
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat19.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat7.yy + (-u_xlat5.xy);
    u_xlat19.xy = vec2(1.0, 1.0) / u_xlat19.xy;
    u_xlat5.xy = u_xlat19.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat19.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat19.xy;
    u_xlat19.xy = u_xlat7.yy + (-_DimHeights.yw);
    u_xlat19.xy = u_xlat19.xy * vec2(2.5, 2.5);
    u_xlat19.xy = clamp(u_xlat19.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat19.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat19.xy = u_xlat19.xy * u_xlat19.xy;
    u_xlat19.xy = (-u_xlat6.xy) * u_xlat19.xy + vec2(1.0, 1.0);
    u_xlat5.xy = u_xlat19.xy * u_xlat5.xy;
    u_xlat8.x = u_xlat8.x * u_xlat5.x;
    u_xlat5.xz = u_xlat7.xz + (-_DimRoomB.xz);
    u_xlat1.x = dot(u_xlat1.xz, u_xlat5.xz);
    u_xlat15 = dot(u_xlat5.xz, u_xlat5.xz);
    u_xlat15 = sqrt(u_xlat15);
    u_xlat22 = max(u_xlat15, 0.00100000005);
    u_xlat15 = u_xlat15 / _DimRoomB.w;
    u_xlat5.xz = vec2(u_xlat15) + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat1.x = u_xlat1.x / u_xlat22;
    u_xlat0.x = (-u_xlat1.x) * 2.0 + u_xlat0.x;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat1.xz = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xz = u_xlat5.xz * u_xlat5.xz;
    u_xlat1.xz = (-u_xlat1.xz) * u_xlat5.xz + vec2(1.0, 1.0);
    u_xlat0.x = u_xlat0.x * u_xlat1.z;
    u_xlat0.x = max(u_xlat0.x, u_xlat1.x);
    u_xlat0.x = u_xlat5.y * u_xlat0.x;
    u_xlat0.x = max(u_xlat0.x, u_xlat8.x);
    u_xlat0.x = (-_DimLevel) * u_xlat0.x + 1.0;
    vs_TEXCOORD3.xyz = u_xlat0.xxx * u_xlat16_2.xyz;
    vs_TEXCOORD3.w = u_xlat0.x;
    u_xlat1 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat1;
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat2 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat1.zzzz + u_xlat2;
    vs_TEXCOORD5 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat1.wwww + u_xlat2;
    u_xlat1 = (-u_xlat7.xxxx) + unity_4LightPosX0;
    u_xlat16_2 = unity_4LightAtten0 * vec4(0.0399999991, 0.0399999991, 0.0399999991, 0.0399999991);
    u_xlat16_2 = sqrt(u_xlat16_2);
    vs_TEXCOORD6 = u_xlat1 * u_xlat16_2;
    u_xlat1 = (-u_xlat7.yyyy) + unity_4LightPosY0;
    u_xlat0 = (-u_xlat7.zzzz) + unity_4LightPosZ0;
    vs_TEXCOORD8 = u_xlat16_2 * u_xlat0;
    vs_TEXCOORD7 = u_xlat16_2 * u_xlat1;
    vs_COLOR0 = in_COLOR0;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 _LightColor0;
uniform 	mediump vec4 _Color;
uniform 	vec4 _Sizes;
uniform 	float _Moss;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _MossTex;
UNITY_LOCATION(2) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(3) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  vec3 vs_TEXCOORD1;
in highp  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD5;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in mediump  vec4 vs_COLOR0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec4 u_xlat1;
mediump vec3 u_xlat16_1;
vec4 u_xlat2;
vec4 u_xlat3;
mediump vec3 u_xlat16_4;
vec2 u_xlat5;
bool u_xlatb5;
mediump float u_xlat16_9;
vec2 u_xlat11;
vec2 u_xlat13;
float u_xlat15;
float u_xlat16;
bool u_xlatb16;
float u_xlat17;
bool u_xlatb17;
void main()
{
    u_xlat0.xyz = vs_TEXCOORD1.xyz / _Sizes.xxx;
    u_xlat1.x = dot(u_xlat0.xz, vec2(0.709999979, 0.529999971));
    u_xlat1.x = sin(u_xlat1.x);
    u_xlat0.w = u_xlat1.x * 0.349999994 + u_xlat0.y;
    u_xlat1 = u_xlat0.xzxw + vec4(0.370000005, 0.370000005, 0.610000014, 0.610000014);
    u_xlat5.x = dot(vs_TEXCOORD2.xyz, vs_TEXCOORD2.xyz);
    u_xlat5.x = inversesqrt(u_xlat5.x);
    u_xlat2.xyz = u_xlat5.xxx * vs_TEXCOORD2.xyz;
    u_xlatb5 = abs(u_xlat2.z)<abs(u_xlat2.x);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat0.zw : u_xlat1.zw;
    u_xlatb17 = 0.75<abs(u_xlat2.y);
    u_xlat1.xy = (bool(u_xlatb17)) ? u_xlat1.xy : u_xlat11.xy;
    u_xlat3.xyz = dFdx(u_xlat0.xwz);
    u_xlat0.xzw = dFdy(u_xlat0.xwz);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat3.zy : u_xlat3.xy;
    u_xlat11.xy = (bool(u_xlatb17)) ? u_xlat3.xz : u_xlat11.xy;
    u_xlat5.xy = (bool(u_xlatb5)) ? u_xlat0.wz : u_xlat0.xz;
    u_xlat0.xy = (bool(u_xlatb17)) ? u_xlat0.xw : u_xlat5.xy;
    u_xlat16_0.xyz = textureGrad(_MainTex, u_xlat1.xy, vec4(u_xlat11.xyxx).xy, vec4(u_xlat0.xyxx).xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_0.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat1.xy = vs_TEXCOORD1.xz / _Sizes.yy;
    u_xlat16_1.xyz = texture(_MossTex, u_xlat1.xy).xyz;
    u_xlat16_9 = dot(u_xlat16_1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat15 = (-u_xlat16_4.x) + u_xlat16_9;
    u_xlat16 = vs_TEXCOORD1.z + vs_TEXCOORD1.x;
    u_xlat3.xy = vec2(u_xlat16) * vec2(0.230000004, 0.129999995);
    u_xlat13.xy = vs_TEXCOORD1.yy * vec2(0.272000015, 0.463999987);
    u_xlat16 = sin(u_xlat13.x);
    u_xlat16 = u_xlat16 * 1.60000002 + u_xlat3.x;
    u_xlat17 = sin(u_xlat3.y);
    u_xlat17 = u_xlat17 * 1.89999998 + u_xlat13.y;
    u_xlat17 = sin(u_xlat17);
    u_xlat16 = sin(u_xlat16);
    u_xlat16 = u_xlat16 * 0.100000001;
    u_xlat3.xy = vec2(u_xlat16) * vec2(u_xlat17) + vec2(0.219999999, -1.86264515e-09);
    u_xlat16 = u_xlat3.y * 1.20000005 + u_xlat2.y;
    u_xlat16_4.x = u_xlat3.x + 0.0299999993;
    u_xlat17 = u_xlat16_4.x * 2.0999999 + 0.449999988;
    u_xlat15 = u_xlat15 * 0.800000012 + u_xlat16;
    u_xlat15 = u_xlat15 + -0.550000012;
    u_xlat15 = u_xlat15 * 4.0;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat16 = u_xlat15 * -2.0 + 3.0;
    u_xlat15 = u_xlat15 * u_xlat15;
    u_xlat15 = u_xlat15 * u_xlat16;
    u_xlat15 = u_xlat15 * _Moss;
    u_xlat3.xyz = u_xlat16_0.xyz * vec3(u_xlat17);
    u_xlat0.xyz = (-u_xlat16_0.xyz) * vec3(u_xlat17) + u_xlat16_1.xyz;
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + u_xlat3.xyz;
    u_xlat0.xyz = u_xlat0.xyz * _Color.xyz;
    u_xlat16_4.xyz = u_xlat0.xyz * vs_COLOR0.xxx;
    u_xlat0 = u_xlat2.yyyy * vs_TEXCOORD7;
    u_xlat0 = vs_TEXCOORD6 * u_xlat2.xxxx + u_xlat0;
    u_xlat0 = vs_TEXCOORD8 * u_xlat2.zzzz + u_xlat0;
    u_xlat1.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat1.xyz = u_xlat1.xxx * _LightColor0.xyz;
    u_xlat2 = vs_TEXCOORD7 * vs_TEXCOORD7;
    u_xlat2 = vs_TEXCOORD6 * vs_TEXCOORD6 + u_xlat2;
    u_xlat2 = vs_TEXCOORD8 * vs_TEXCOORD8 + u_xlat2;
    u_xlat2 = max(u_xlat2, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat3 = inversesqrt(u_xlat2);
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat0 = max(u_xlat0, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat0 = u_xlat0 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat3 = (-u_xlat2) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat3 = max(u_xlat3, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat3 = u_xlat3 * u_xlat3;
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat3 = u_xlat2 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat2.xy = min(u_xlat2.yw, u_xlat2.xz);
    u_xlat16 = min(u_xlat2.y, u_xlat2.x);
    u_xlatb16 = u_xlat16<1.0;
    u_xlat0 = u_xlat0 / u_xlat3;
    u_xlat2.xyz = u_xlat0.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat0.xxx + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[2].xyz * u_xlat0.zzz + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[3].xyz * u_xlat0.www + u_xlat0.xyz;
    u_xlat0.xyz = bool(u_xlatb16) ? u_xlat0.xyz : vec3(0.0, 0.0, 0.0);
    vec3 txVec0 = vec3(vs_TEXCOORD5.xy,vs_TEXCOORD5.z);
    u_xlat15 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat16 = (-_LightShadowData.x) + 1.0;
    u_xlat15 = u_xlat15 * u_xlat16 + _LightShadowData.x;
    u_xlat1.xyz = vec3(u_xlat15) * u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz * vs_TEXCOORD3.www + vs_TEXCOORD3.xyz;
    u_xlat0.xyz = u_xlat0.xyz + u_xlat1.xyz;
    u_xlat0.xyz = u_xlat0.xyz * u_xlat16_4.xyz;
    SV_Target0.xyz = u_xlat0.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "LIGHTPROBE_SH" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" "VERTEXLIGHT_ON" }
"// 9575 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" }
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
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 unity_FogParams;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD4;
out highp vec3 vs_TEXCOORD1;
out highp vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out mediump vec4 vs_COLOR0;
vec3 u_xlat0;
vec4 u_xlat1;
mediump vec3 u_xlat16_2;
mediump vec4 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec3 u_xlat5;
vec3 u_xlat6;
float u_xlat7;
float u_xlat11;
float u_xlat12;
vec2 u_xlat13;
vec2 u_xlat17;
float u_xlat18;
float u_xlat19;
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
    u_xlat18 = u_xlat1.z * unity_FogParams.x;
    u_xlat18 = u_xlat18 * (-u_xlat18);
    vs_TEXCOORD4 = exp2(u_xlat18);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat0.xyz;
    u_xlat1.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat1.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat1.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat18 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat18 = inversesqrt(u_xlat18);
    u_xlat1.xyz = vec3(u_xlat18) * u_xlat1.xyz;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
    u_xlat16_2.x = u_xlat1.y * u_xlat1.y;
    u_xlat16_2.x = u_xlat1.x * u_xlat1.x + (-u_xlat16_2.x);
    u_xlat16_3 = u_xlat1.yzzx * u_xlat1.xyzz;
    u_xlat16_4.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_4.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_4.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_2.xyz = unity_SHC.xyz * u_xlat16_2.xxx + u_xlat16_4.xyz;
    u_xlat1.w = 1.0;
    u_xlat16_3.x = dot(unity_SHAr, u_xlat1);
    u_xlat16_3.y = dot(unity_SHAg, u_xlat1);
    u_xlat16_3.z = dot(unity_SHAb, u_xlat1);
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat17.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat17.xy = vec2(1.0, 1.0) / u_xlat17.xy;
    u_xlat5.xy = u_xlat17.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat17.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat17.xy;
    u_xlat6.xz = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat6.xz = u_xlat6.xz * vec2(2.5, 2.5);
    u_xlat6.xz = clamp(u_xlat6.xz, 0.0, 1.0);
    u_xlat17.xy = u_xlat6.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat6.xz;
    u_xlat6.xz = (-u_xlat17.xy) * u_xlat6.xz + vec2(1.0, 1.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat5.xy;
    u_xlat5.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat0.xz = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat19 = dot(u_xlat1.xz, u_xlat5.xy);
    u_xlat5.x = dot(u_xlat5.xy, u_xlat5.xy);
    u_xlat5.x = sqrt(u_xlat5.x);
    u_xlat11 = max(u_xlat5.x, 0.00100000005);
    u_xlat5.x = u_xlat5.x / _DimRoomA.w;
    u_xlat5.xz = u_xlat5.xx + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat19 = u_xlat19 / u_xlat11;
    u_xlat7 = abs(u_xlat1.y) * 1.5 + 0.200000003;
    u_xlat1.x = dot(u_xlat1.xz, u_xlat0.xz);
    u_xlat0.x = dot(u_xlat0.xz, u_xlat0.xz);
    u_xlat0.x = sqrt(u_xlat0.x);
    u_xlat12 = (-u_xlat19) * 2.0 + u_xlat7;
    u_xlat12 = clamp(u_xlat12, 0.0, 1.0);
    u_xlat13.xy = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xz * u_xlat5.xz;
    u_xlat13.xy = (-u_xlat13.xy) * u_xlat5.xy + vec2(1.0, 1.0);
    u_xlat12 = u_xlat12 * u_xlat13.y;
    u_xlat12 = max(u_xlat12, u_xlat13.x);
    u_xlat6.x = u_xlat6.x * u_xlat12;
    u_xlat12 = max(u_xlat0.x, 0.00100000005);
    u_xlat0.x = u_xlat0.x / _DimRoomB.w;
    u_xlat13.xy = u_xlat0.xx + vec2(-0.600000024, -0.949999988);
    u_xlat13.xy = u_xlat13.xy * vec2(5.00000048, 6.66666508);
    u_xlat13.xy = clamp(u_xlat13.xy, 0.0, 1.0);
    u_xlat0.x = u_xlat1.x / u_xlat12;
    u_xlat0.x = (-u_xlat0.x) * 2.0 + u_xlat7;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat1.xy = u_xlat13.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat13.xy = u_xlat13.xy * u_xlat13.xy;
    u_xlat1.xy = (-u_xlat1.xy) * u_xlat13.xy + vec2(1.0, 1.0);
    u_xlat0.x = u_xlat0.x * u_xlat1.y;
    u_xlat0.x = max(u_xlat0.x, u_xlat1.x);
    u_xlat0.x = u_xlat6.z * u_xlat0.x;
    u_xlat0.x = max(u_xlat0.x, u_xlat6.x);
    u_xlat0.x = (-_DimLevel) * u_xlat0.x + 1.0;
    vs_TEXCOORD3.xyz = u_xlat0.xxx * u_xlat16_2.xyz;
    vs_TEXCOORD3.w = u_xlat0.x;
    vs_TEXCOORD6 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_COLOR0 = in_COLOR0;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 unity_FogColor;
uniform 	mediump vec4 _LightColor0;
uniform 	mediump vec4 _Color;
uniform 	vec4 _Sizes;
uniform 	float _Moss;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _MossTex;
in highp  float vs_TEXCOORD4;
in highp  vec3 vs_TEXCOORD1;
in highp  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in mediump  vec4 vs_COLOR0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec4 u_xlat1;
mediump vec3 u_xlat16_1;
vec4 u_xlat2;
vec4 u_xlat3;
mediump vec3 u_xlat16_4;
vec2 u_xlat5;
bool u_xlatb5;
mediump float u_xlat16_9;
vec2 u_xlat11;
vec2 u_xlat13;
float u_xlat15;
float u_xlat16;
bool u_xlatb16;
float u_xlat17;
bool u_xlatb17;
void main()
{
    u_xlat0.xyz = vs_TEXCOORD1.xyz / _Sizes.xxx;
    u_xlat1.x = dot(u_xlat0.xz, vec2(0.709999979, 0.529999971));
    u_xlat1.x = sin(u_xlat1.x);
    u_xlat0.w = u_xlat1.x * 0.349999994 + u_xlat0.y;
    u_xlat1 = u_xlat0.xzxw + vec4(0.370000005, 0.370000005, 0.610000014, 0.610000014);
    u_xlat5.x = dot(vs_TEXCOORD2.xyz, vs_TEXCOORD2.xyz);
    u_xlat5.x = inversesqrt(u_xlat5.x);
    u_xlat2.xyz = u_xlat5.xxx * vs_TEXCOORD2.xyz;
    u_xlatb5 = abs(u_xlat2.z)<abs(u_xlat2.x);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat0.zw : u_xlat1.zw;
    u_xlatb17 = 0.75<abs(u_xlat2.y);
    u_xlat1.xy = (bool(u_xlatb17)) ? u_xlat1.xy : u_xlat11.xy;
    u_xlat3.xyz = dFdx(u_xlat0.xwz);
    u_xlat0.xzw = dFdy(u_xlat0.xwz);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat3.zy : u_xlat3.xy;
    u_xlat11.xy = (bool(u_xlatb17)) ? u_xlat3.xz : u_xlat11.xy;
    u_xlat5.xy = (bool(u_xlatb5)) ? u_xlat0.wz : u_xlat0.xz;
    u_xlat0.xy = (bool(u_xlatb17)) ? u_xlat0.xw : u_xlat5.xy;
    u_xlat16_0.xyz = textureGrad(_MainTex, u_xlat1.xy, vec4(u_xlat11.xyxx).xy, vec4(u_xlat0.xyxx).xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_0.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat1.xy = vs_TEXCOORD1.xz / _Sizes.yy;
    u_xlat16_1.xyz = texture(_MossTex, u_xlat1.xy).xyz;
    u_xlat16_9 = dot(u_xlat16_1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat15 = (-u_xlat16_4.x) + u_xlat16_9;
    u_xlat16 = vs_TEXCOORD1.z + vs_TEXCOORD1.x;
    u_xlat3.xy = vec2(u_xlat16) * vec2(0.230000004, 0.129999995);
    u_xlat13.xy = vs_TEXCOORD1.yy * vec2(0.272000015, 0.463999987);
    u_xlat16 = sin(u_xlat13.x);
    u_xlat16 = u_xlat16 * 1.60000002 + u_xlat3.x;
    u_xlat17 = sin(u_xlat3.y);
    u_xlat17 = u_xlat17 * 1.89999998 + u_xlat13.y;
    u_xlat17 = sin(u_xlat17);
    u_xlat16 = sin(u_xlat16);
    u_xlat16 = u_xlat16 * 0.100000001;
    u_xlat3.xy = vec2(u_xlat16) * vec2(u_xlat17) + vec2(0.219999999, -1.86264515e-09);
    u_xlat16 = u_xlat3.y * 1.20000005 + u_xlat2.y;
    u_xlat16_4.x = u_xlat3.x + 0.0299999993;
    u_xlat17 = u_xlat16_4.x * 2.0999999 + 0.449999988;
    u_xlat15 = u_xlat15 * 0.800000012 + u_xlat16;
    u_xlat15 = u_xlat15 + -0.550000012;
    u_xlat15 = u_xlat15 * 4.0;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat16 = u_xlat15 * -2.0 + 3.0;
    u_xlat15 = u_xlat15 * u_xlat15;
    u_xlat15 = u_xlat15 * u_xlat16;
    u_xlat15 = u_xlat15 * _Moss;
    u_xlat3.xyz = u_xlat16_0.xyz * vec3(u_xlat17);
    u_xlat0.xyz = (-u_xlat16_0.xyz) * vec3(u_xlat17) + u_xlat16_1.xyz;
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + u_xlat3.xyz;
    u_xlat0.xyz = u_xlat0.xyz * _Color.xyz;
    u_xlat16_4.xyz = u_xlat0.xyz * vs_COLOR0.xxx;
    u_xlat0 = u_xlat2.yyyy * vs_TEXCOORD7;
    u_xlat0 = vs_TEXCOORD6 * u_xlat2.xxxx + u_xlat0;
    u_xlat0 = vs_TEXCOORD8 * u_xlat2.zzzz + u_xlat0;
    u_xlat1.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat1.xyz = u_xlat1.xxx * _LightColor0.xyz;
    u_xlat1.xyz = u_xlat1.xyz * vs_TEXCOORD3.www + vs_TEXCOORD3.xyz;
    u_xlat2 = vs_TEXCOORD7 * vs_TEXCOORD7;
    u_xlat2 = vs_TEXCOORD6 * vs_TEXCOORD6 + u_xlat2;
    u_xlat2 = vs_TEXCOORD8 * vs_TEXCOORD8 + u_xlat2;
    u_xlat2 = max(u_xlat2, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat3 = inversesqrt(u_xlat2);
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat0 = max(u_xlat0, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat0 = u_xlat0 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat3 = (-u_xlat2) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat3 = max(u_xlat3, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat3 = u_xlat3 * u_xlat3;
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat3 = u_xlat2 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat2.xy = min(u_xlat2.yw, u_xlat2.xz);
    u_xlat16 = min(u_xlat2.y, u_xlat2.x);
    u_xlatb16 = u_xlat16<1.0;
    u_xlat0 = u_xlat0 / u_xlat3;
    u_xlat2.xyz = u_xlat0.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat0.xxx + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[2].xyz * u_xlat0.zzz + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[3].xyz * u_xlat0.www + u_xlat0.xyz;
    u_xlat0.xyz = bool(u_xlatb16) ? u_xlat0.xyz : vec3(0.0, 0.0, 0.0);
    u_xlat0.xyz = u_xlat0.xyz + u_xlat1.xyz;
    u_xlat0.xyz = u_xlat16_4.xyz * u_xlat0.xyz + (-unity_FogColor.xyz);
    u_xlat15 = vs_TEXCOORD4;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + unity_FogColor.xyz;
    SV_Target0.xyz = u_xlat0.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" }
"// 8575 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "STEREO_MULTIVIEW_ON" }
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
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 unity_FogParams;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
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
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD4;
out highp vec3 vs_TEXCOORD1;
out highp vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out mediump vec4 vs_COLOR0;
flat out highp uint vs_BLENDINDICES0;
vec3 u_xlat0;
vec4 u_xlat1;
mediump vec3 u_xlat16_2;
mediump vec4 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec3 u_xlat5;
vec3 u_xlat6;
float u_xlat7;
float u_xlat11;
float u_xlat12;
vec2 u_xlat13;
vec2 u_xlat17;
float u_xlat18;
int u_xlati18;
float u_xlat19;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlati18 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati18 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati18] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati18 + 2)] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati18 + 3)];
    gl_Position = u_xlat1;
    u_xlat18 = u_xlat1.z * unity_FogParams.x;
    u_xlat18 = u_xlat18 * (-u_xlat18);
    vs_TEXCOORD4 = exp2(u_xlat18);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat0.xyz;
    u_xlat1.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat1.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat1.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat18 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat18 = inversesqrt(u_xlat18);
    u_xlat1.xyz = vec3(u_xlat18) * u_xlat1.xyz;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
    u_xlat16_2.x = u_xlat1.y * u_xlat1.y;
    u_xlat16_2.x = u_xlat1.x * u_xlat1.x + (-u_xlat16_2.x);
    u_xlat16_3 = u_xlat1.yzzx * u_xlat1.xyzz;
    u_xlat16_4.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_4.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_4.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_2.xyz = unity_SHC.xyz * u_xlat16_2.xxx + u_xlat16_4.xyz;
    u_xlat1.w = 1.0;
    u_xlat16_3.x = dot(unity_SHAr, u_xlat1);
    u_xlat16_3.y = dot(unity_SHAg, u_xlat1);
    u_xlat16_3.z = dot(unity_SHAb, u_xlat1);
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat17.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat17.xy = vec2(1.0, 1.0) / u_xlat17.xy;
    u_xlat5.xy = u_xlat17.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat17.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat17.xy;
    u_xlat6.xz = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat6.xz = u_xlat6.xz * vec2(2.5, 2.5);
    u_xlat6.xz = clamp(u_xlat6.xz, 0.0, 1.0);
    u_xlat17.xy = u_xlat6.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat6.xz;
    u_xlat6.xz = (-u_xlat17.xy) * u_xlat6.xz + vec2(1.0, 1.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat5.xy;
    u_xlat5.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat0.xz = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat19 = dot(u_xlat1.xz, u_xlat5.xy);
    u_xlat5.x = dot(u_xlat5.xy, u_xlat5.xy);
    u_xlat5.x = sqrt(u_xlat5.x);
    u_xlat11 = max(u_xlat5.x, 0.00100000005);
    u_xlat5.x = u_xlat5.x / _DimRoomA.w;
    u_xlat5.xz = u_xlat5.xx + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat19 = u_xlat19 / u_xlat11;
    u_xlat7 = abs(u_xlat1.y) * 1.5 + 0.200000003;
    u_xlat1.x = dot(u_xlat1.xz, u_xlat0.xz);
    u_xlat0.x = dot(u_xlat0.xz, u_xlat0.xz);
    u_xlat0.x = sqrt(u_xlat0.x);
    u_xlat12 = (-u_xlat19) * 2.0 + u_xlat7;
    u_xlat12 = clamp(u_xlat12, 0.0, 1.0);
    u_xlat13.xy = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xz * u_xlat5.xz;
    u_xlat13.xy = (-u_xlat13.xy) * u_xlat5.xy + vec2(1.0, 1.0);
    u_xlat12 = u_xlat12 * u_xlat13.y;
    u_xlat12 = max(u_xlat12, u_xlat13.x);
    u_xlat6.x = u_xlat6.x * u_xlat12;
    u_xlat12 = max(u_xlat0.x, 0.00100000005);
    u_xlat0.x = u_xlat0.x / _DimRoomB.w;
    u_xlat13.xy = u_xlat0.xx + vec2(-0.600000024, -0.949999988);
    u_xlat13.xy = u_xlat13.xy * vec2(5.00000048, 6.66666508);
    u_xlat13.xy = clamp(u_xlat13.xy, 0.0, 1.0);
    u_xlat0.x = u_xlat1.x / u_xlat12;
    u_xlat0.x = (-u_xlat0.x) * 2.0 + u_xlat7;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat1.xy = u_xlat13.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat13.xy = u_xlat13.xy * u_xlat13.xy;
    u_xlat1.xy = (-u_xlat1.xy) * u_xlat13.xy + vec2(1.0, 1.0);
    u_xlat0.x = u_xlat0.x * u_xlat1.y;
    u_xlat0.x = max(u_xlat0.x, u_xlat1.x);
    u_xlat0.x = u_xlat6.z * u_xlat0.x;
    u_xlat0.x = max(u_xlat0.x, u_xlat6.x);
    u_xlat0.x = (-_DimLevel) * u_xlat0.x + 1.0;
    vs_TEXCOORD3.xyz = u_xlat0.xxx * u_xlat16_2.xyz;
    vs_TEXCOORD3.w = u_xlat0.x;
    vs_TEXCOORD6 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_COLOR0 = in_COLOR0;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 unity_FogColor;
uniform 	mediump vec4 _LightColor0;
uniform 	mediump vec4 _Color;
uniform 	vec4 _Sizes;
uniform 	float _Moss;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _MossTex;
in highp  float vs_TEXCOORD4;
in highp  vec3 vs_TEXCOORD1;
in highp  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in mediump  vec4 vs_COLOR0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec4 u_xlat1;
mediump vec3 u_xlat16_1;
vec4 u_xlat2;
vec4 u_xlat3;
mediump vec3 u_xlat16_4;
vec2 u_xlat5;
bool u_xlatb5;
mediump float u_xlat16_9;
vec2 u_xlat11;
vec2 u_xlat13;
float u_xlat15;
float u_xlat16;
bool u_xlatb16;
float u_xlat17;
bool u_xlatb17;
void main()
{
    u_xlat0.xyz = vs_TEXCOORD1.xyz / _Sizes.xxx;
    u_xlat1.x = dot(u_xlat0.xz, vec2(0.709999979, 0.529999971));
    u_xlat1.x = sin(u_xlat1.x);
    u_xlat0.w = u_xlat1.x * 0.349999994 + u_xlat0.y;
    u_xlat1 = u_xlat0.xzxw + vec4(0.370000005, 0.370000005, 0.610000014, 0.610000014);
    u_xlat5.x = dot(vs_TEXCOORD2.xyz, vs_TEXCOORD2.xyz);
    u_xlat5.x = inversesqrt(u_xlat5.x);
    u_xlat2.xyz = u_xlat5.xxx * vs_TEXCOORD2.xyz;
    u_xlatb5 = abs(u_xlat2.z)<abs(u_xlat2.x);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat0.zw : u_xlat1.zw;
    u_xlatb17 = 0.75<abs(u_xlat2.y);
    u_xlat1.xy = (bool(u_xlatb17)) ? u_xlat1.xy : u_xlat11.xy;
    u_xlat3.xyz = dFdx(u_xlat0.xwz);
    u_xlat0.xzw = dFdy(u_xlat0.xwz);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat3.zy : u_xlat3.xy;
    u_xlat11.xy = (bool(u_xlatb17)) ? u_xlat3.xz : u_xlat11.xy;
    u_xlat5.xy = (bool(u_xlatb5)) ? u_xlat0.wz : u_xlat0.xz;
    u_xlat0.xy = (bool(u_xlatb17)) ? u_xlat0.xw : u_xlat5.xy;
    u_xlat16_0.xyz = textureGrad(_MainTex, u_xlat1.xy, vec4(u_xlat11.xyxx).xy, vec4(u_xlat0.xyxx).xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_0.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat1.xy = vs_TEXCOORD1.xz / _Sizes.yy;
    u_xlat16_1.xyz = texture(_MossTex, u_xlat1.xy).xyz;
    u_xlat16_9 = dot(u_xlat16_1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat15 = (-u_xlat16_4.x) + u_xlat16_9;
    u_xlat16 = vs_TEXCOORD1.z + vs_TEXCOORD1.x;
    u_xlat3.xy = vec2(u_xlat16) * vec2(0.230000004, 0.129999995);
    u_xlat13.xy = vs_TEXCOORD1.yy * vec2(0.272000015, 0.463999987);
    u_xlat16 = sin(u_xlat13.x);
    u_xlat16 = u_xlat16 * 1.60000002 + u_xlat3.x;
    u_xlat17 = sin(u_xlat3.y);
    u_xlat17 = u_xlat17 * 1.89999998 + u_xlat13.y;
    u_xlat17 = sin(u_xlat17);
    u_xlat16 = sin(u_xlat16);
    u_xlat16 = u_xlat16 * 0.100000001;
    u_xlat3.xy = vec2(u_xlat16) * vec2(u_xlat17) + vec2(0.219999999, -1.86264515e-09);
    u_xlat16 = u_xlat3.y * 1.20000005 + u_xlat2.y;
    u_xlat16_4.x = u_xlat3.x + 0.0299999993;
    u_xlat17 = u_xlat16_4.x * 2.0999999 + 0.449999988;
    u_xlat15 = u_xlat15 * 0.800000012 + u_xlat16;
    u_xlat15 = u_xlat15 + -0.550000012;
    u_xlat15 = u_xlat15 * 4.0;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat16 = u_xlat15 * -2.0 + 3.0;
    u_xlat15 = u_xlat15 * u_xlat15;
    u_xlat15 = u_xlat15 * u_xlat16;
    u_xlat15 = u_xlat15 * _Moss;
    u_xlat3.xyz = u_xlat16_0.xyz * vec3(u_xlat17);
    u_xlat0.xyz = (-u_xlat16_0.xyz) * vec3(u_xlat17) + u_xlat16_1.xyz;
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + u_xlat3.xyz;
    u_xlat0.xyz = u_xlat0.xyz * _Color.xyz;
    u_xlat16_4.xyz = u_xlat0.xyz * vs_COLOR0.xxx;
    u_xlat0 = u_xlat2.yyyy * vs_TEXCOORD7;
    u_xlat0 = vs_TEXCOORD6 * u_xlat2.xxxx + u_xlat0;
    u_xlat0 = vs_TEXCOORD8 * u_xlat2.zzzz + u_xlat0;
    u_xlat1.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat1.xyz = u_xlat1.xxx * _LightColor0.xyz;
    u_xlat1.xyz = u_xlat1.xyz * vs_TEXCOORD3.www + vs_TEXCOORD3.xyz;
    u_xlat2 = vs_TEXCOORD7 * vs_TEXCOORD7;
    u_xlat2 = vs_TEXCOORD6 * vs_TEXCOORD6 + u_xlat2;
    u_xlat2 = vs_TEXCOORD8 * vs_TEXCOORD8 + u_xlat2;
    u_xlat2 = max(u_xlat2, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat3 = inversesqrt(u_xlat2);
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat0 = max(u_xlat0, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat0 = u_xlat0 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat3 = (-u_xlat2) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat3 = max(u_xlat3, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat3 = u_xlat3 * u_xlat3;
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat3 = u_xlat2 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat2.xy = min(u_xlat2.yw, u_xlat2.xz);
    u_xlat16 = min(u_xlat2.y, u_xlat2.x);
    u_xlatb16 = u_xlat16<1.0;
    u_xlat0 = u_xlat0 / u_xlat3;
    u_xlat2.xyz = u_xlat0.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat0.xxx + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[2].xyz * u_xlat0.zzz + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[3].xyz * u_xlat0.www + u_xlat0.xyz;
    u_xlat0.xyz = bool(u_xlatb16) ? u_xlat0.xyz : vec3(0.0, 0.0, 0.0);
    u_xlat0.xyz = u_xlat0.xyz + u_xlat1.xyz;
    u_xlat0.xyz = u_xlat16_4.xyz * u_xlat0.xyz + (-unity_FogColor.xyz);
    u_xlat15 = vs_TEXCOORD4;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + unity_FogColor.xyz;
    SV_Target0.xyz = u_xlat0.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "STEREO_MULTIVIEW_ON" }
"// 9026 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "LIGHTPROBE_SH" }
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
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 unity_FogParams;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD4;
out highp vec3 vs_TEXCOORD1;
out highp vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out mediump vec4 vs_COLOR0;
vec3 u_xlat0;
vec4 u_xlat1;
mediump vec3 u_xlat16_2;
mediump vec4 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec3 u_xlat5;
vec3 u_xlat6;
float u_xlat7;
float u_xlat11;
float u_xlat12;
vec2 u_xlat13;
vec2 u_xlat17;
float u_xlat18;
float u_xlat19;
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
    u_xlat18 = u_xlat1.z * unity_FogParams.x;
    u_xlat18 = u_xlat18 * (-u_xlat18);
    vs_TEXCOORD4 = exp2(u_xlat18);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat0.xyz;
    u_xlat1.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat1.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat1.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat18 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat18 = inversesqrt(u_xlat18);
    u_xlat1.xyz = vec3(u_xlat18) * u_xlat1.xyz;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
    u_xlat16_2.x = u_xlat1.y * u_xlat1.y;
    u_xlat16_2.x = u_xlat1.x * u_xlat1.x + (-u_xlat16_2.x);
    u_xlat16_3 = u_xlat1.yzzx * u_xlat1.xyzz;
    u_xlat16_4.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_4.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_4.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_2.xyz = unity_SHC.xyz * u_xlat16_2.xxx + u_xlat16_4.xyz;
    u_xlat1.w = 1.0;
    u_xlat16_3.x = dot(unity_SHAr, u_xlat1);
    u_xlat16_3.y = dot(unity_SHAg, u_xlat1);
    u_xlat16_3.z = dot(unity_SHAb, u_xlat1);
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat17.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat17.xy = vec2(1.0, 1.0) / u_xlat17.xy;
    u_xlat5.xy = u_xlat17.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat17.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat17.xy;
    u_xlat6.xz = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat6.xz = u_xlat6.xz * vec2(2.5, 2.5);
    u_xlat6.xz = clamp(u_xlat6.xz, 0.0, 1.0);
    u_xlat17.xy = u_xlat6.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat6.xz;
    u_xlat6.xz = (-u_xlat17.xy) * u_xlat6.xz + vec2(1.0, 1.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat5.xy;
    u_xlat5.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat0.xz = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat19 = dot(u_xlat1.xz, u_xlat5.xy);
    u_xlat5.x = dot(u_xlat5.xy, u_xlat5.xy);
    u_xlat5.x = sqrt(u_xlat5.x);
    u_xlat11 = max(u_xlat5.x, 0.00100000005);
    u_xlat5.x = u_xlat5.x / _DimRoomA.w;
    u_xlat5.xz = u_xlat5.xx + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat19 = u_xlat19 / u_xlat11;
    u_xlat7 = abs(u_xlat1.y) * 1.5 + 0.200000003;
    u_xlat1.x = dot(u_xlat1.xz, u_xlat0.xz);
    u_xlat0.x = dot(u_xlat0.xz, u_xlat0.xz);
    u_xlat0.x = sqrt(u_xlat0.x);
    u_xlat12 = (-u_xlat19) * 2.0 + u_xlat7;
    u_xlat12 = clamp(u_xlat12, 0.0, 1.0);
    u_xlat13.xy = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xz * u_xlat5.xz;
    u_xlat13.xy = (-u_xlat13.xy) * u_xlat5.xy + vec2(1.0, 1.0);
    u_xlat12 = u_xlat12 * u_xlat13.y;
    u_xlat12 = max(u_xlat12, u_xlat13.x);
    u_xlat6.x = u_xlat6.x * u_xlat12;
    u_xlat12 = max(u_xlat0.x, 0.00100000005);
    u_xlat0.x = u_xlat0.x / _DimRoomB.w;
    u_xlat13.xy = u_xlat0.xx + vec2(-0.600000024, -0.949999988);
    u_xlat13.xy = u_xlat13.xy * vec2(5.00000048, 6.66666508);
    u_xlat13.xy = clamp(u_xlat13.xy, 0.0, 1.0);
    u_xlat0.x = u_xlat1.x / u_xlat12;
    u_xlat0.x = (-u_xlat0.x) * 2.0 + u_xlat7;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat1.xy = u_xlat13.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat13.xy = u_xlat13.xy * u_xlat13.xy;
    u_xlat1.xy = (-u_xlat1.xy) * u_xlat13.xy + vec2(1.0, 1.0);
    u_xlat0.x = u_xlat0.x * u_xlat1.y;
    u_xlat0.x = max(u_xlat0.x, u_xlat1.x);
    u_xlat0.x = u_xlat6.z * u_xlat0.x;
    u_xlat0.x = max(u_xlat0.x, u_xlat6.x);
    u_xlat0.x = (-_DimLevel) * u_xlat0.x + 1.0;
    vs_TEXCOORD3.xyz = u_xlat0.xxx * u_xlat16_2.xyz;
    vs_TEXCOORD3.w = u_xlat0.x;
    vs_TEXCOORD6 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_COLOR0 = in_COLOR0;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 unity_FogColor;
uniform 	mediump vec4 _LightColor0;
uniform 	mediump vec4 _Color;
uniform 	vec4 _Sizes;
uniform 	float _Moss;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _MossTex;
in highp  float vs_TEXCOORD4;
in highp  vec3 vs_TEXCOORD1;
in highp  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in mediump  vec4 vs_COLOR0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec4 u_xlat1;
mediump vec3 u_xlat16_1;
vec4 u_xlat2;
vec4 u_xlat3;
mediump vec3 u_xlat16_4;
vec2 u_xlat5;
bool u_xlatb5;
mediump float u_xlat16_9;
vec2 u_xlat11;
vec2 u_xlat13;
float u_xlat15;
float u_xlat16;
bool u_xlatb16;
float u_xlat17;
bool u_xlatb17;
void main()
{
    u_xlat0.xyz = vs_TEXCOORD1.xyz / _Sizes.xxx;
    u_xlat1.x = dot(u_xlat0.xz, vec2(0.709999979, 0.529999971));
    u_xlat1.x = sin(u_xlat1.x);
    u_xlat0.w = u_xlat1.x * 0.349999994 + u_xlat0.y;
    u_xlat1 = u_xlat0.xzxw + vec4(0.370000005, 0.370000005, 0.610000014, 0.610000014);
    u_xlat5.x = dot(vs_TEXCOORD2.xyz, vs_TEXCOORD2.xyz);
    u_xlat5.x = inversesqrt(u_xlat5.x);
    u_xlat2.xyz = u_xlat5.xxx * vs_TEXCOORD2.xyz;
    u_xlatb5 = abs(u_xlat2.z)<abs(u_xlat2.x);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat0.zw : u_xlat1.zw;
    u_xlatb17 = 0.75<abs(u_xlat2.y);
    u_xlat1.xy = (bool(u_xlatb17)) ? u_xlat1.xy : u_xlat11.xy;
    u_xlat3.xyz = dFdx(u_xlat0.xwz);
    u_xlat0.xzw = dFdy(u_xlat0.xwz);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat3.zy : u_xlat3.xy;
    u_xlat11.xy = (bool(u_xlatb17)) ? u_xlat3.xz : u_xlat11.xy;
    u_xlat5.xy = (bool(u_xlatb5)) ? u_xlat0.wz : u_xlat0.xz;
    u_xlat0.xy = (bool(u_xlatb17)) ? u_xlat0.xw : u_xlat5.xy;
    u_xlat16_0.xyz = textureGrad(_MainTex, u_xlat1.xy, vec4(u_xlat11.xyxx).xy, vec4(u_xlat0.xyxx).xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_0.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat1.xy = vs_TEXCOORD1.xz / _Sizes.yy;
    u_xlat16_1.xyz = texture(_MossTex, u_xlat1.xy).xyz;
    u_xlat16_9 = dot(u_xlat16_1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat15 = (-u_xlat16_4.x) + u_xlat16_9;
    u_xlat16 = vs_TEXCOORD1.z + vs_TEXCOORD1.x;
    u_xlat3.xy = vec2(u_xlat16) * vec2(0.230000004, 0.129999995);
    u_xlat13.xy = vs_TEXCOORD1.yy * vec2(0.272000015, 0.463999987);
    u_xlat16 = sin(u_xlat13.x);
    u_xlat16 = u_xlat16 * 1.60000002 + u_xlat3.x;
    u_xlat17 = sin(u_xlat3.y);
    u_xlat17 = u_xlat17 * 1.89999998 + u_xlat13.y;
    u_xlat17 = sin(u_xlat17);
    u_xlat16 = sin(u_xlat16);
    u_xlat16 = u_xlat16 * 0.100000001;
    u_xlat3.xy = vec2(u_xlat16) * vec2(u_xlat17) + vec2(0.219999999, -1.86264515e-09);
    u_xlat16 = u_xlat3.y * 1.20000005 + u_xlat2.y;
    u_xlat16_4.x = u_xlat3.x + 0.0299999993;
    u_xlat17 = u_xlat16_4.x * 2.0999999 + 0.449999988;
    u_xlat15 = u_xlat15 * 0.800000012 + u_xlat16;
    u_xlat15 = u_xlat15 + -0.550000012;
    u_xlat15 = u_xlat15 * 4.0;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat16 = u_xlat15 * -2.0 + 3.0;
    u_xlat15 = u_xlat15 * u_xlat15;
    u_xlat15 = u_xlat15 * u_xlat16;
    u_xlat15 = u_xlat15 * _Moss;
    u_xlat3.xyz = u_xlat16_0.xyz * vec3(u_xlat17);
    u_xlat0.xyz = (-u_xlat16_0.xyz) * vec3(u_xlat17) + u_xlat16_1.xyz;
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + u_xlat3.xyz;
    u_xlat0.xyz = u_xlat0.xyz * _Color.xyz;
    u_xlat16_4.xyz = u_xlat0.xyz * vs_COLOR0.xxx;
    u_xlat0 = u_xlat2.yyyy * vs_TEXCOORD7;
    u_xlat0 = vs_TEXCOORD6 * u_xlat2.xxxx + u_xlat0;
    u_xlat0 = vs_TEXCOORD8 * u_xlat2.zzzz + u_xlat0;
    u_xlat1.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat1.xyz = u_xlat1.xxx * _LightColor0.xyz;
    u_xlat1.xyz = u_xlat1.xyz * vs_TEXCOORD3.www + vs_TEXCOORD3.xyz;
    u_xlat2 = vs_TEXCOORD7 * vs_TEXCOORD7;
    u_xlat2 = vs_TEXCOORD6 * vs_TEXCOORD6 + u_xlat2;
    u_xlat2 = vs_TEXCOORD8 * vs_TEXCOORD8 + u_xlat2;
    u_xlat2 = max(u_xlat2, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat3 = inversesqrt(u_xlat2);
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat0 = max(u_xlat0, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat0 = u_xlat0 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat3 = (-u_xlat2) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat3 = max(u_xlat3, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat3 = u_xlat3 * u_xlat3;
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat3 = u_xlat2 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat2.xy = min(u_xlat2.yw, u_xlat2.xz);
    u_xlat16 = min(u_xlat2.y, u_xlat2.x);
    u_xlatb16 = u_xlat16<1.0;
    u_xlat0 = u_xlat0 / u_xlat3;
    u_xlat2.xyz = u_xlat0.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat0.xxx + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[2].xyz * u_xlat0.zzz + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[3].xyz * u_xlat0.www + u_xlat0.xyz;
    u_xlat0.xyz = bool(u_xlatb16) ? u_xlat0.xyz : vec3(0.0, 0.0, 0.0);
    u_xlat0.xyz = u_xlat0.xyz + u_xlat1.xyz;
    u_xlat0.xyz = u_xlat16_4.xyz * u_xlat0.xyz + (-unity_FogColor.xyz);
    u_xlat15 = vs_TEXCOORD4;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + unity_FogColor.xyz;
    SV_Target0.xyz = u_xlat0.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "LIGHTPROBE_SH" }
"// 8575 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "LIGHTPROBE_SH" "STEREO_MULTIVIEW_ON" }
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
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 unity_FogParams;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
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
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD4;
out highp vec3 vs_TEXCOORD1;
out highp vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out mediump vec4 vs_COLOR0;
flat out highp uint vs_BLENDINDICES0;
vec3 u_xlat0;
vec4 u_xlat1;
mediump vec3 u_xlat16_2;
mediump vec4 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec3 u_xlat5;
vec3 u_xlat6;
float u_xlat7;
float u_xlat11;
float u_xlat12;
vec2 u_xlat13;
vec2 u_xlat17;
float u_xlat18;
int u_xlati18;
float u_xlat19;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlati18 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati18 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati18] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati18 + 2)] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati18 + 3)];
    gl_Position = u_xlat1;
    u_xlat18 = u_xlat1.z * unity_FogParams.x;
    u_xlat18 = u_xlat18 * (-u_xlat18);
    vs_TEXCOORD4 = exp2(u_xlat18);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat0.xyz;
    u_xlat1.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat1.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat1.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat18 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat18 = inversesqrt(u_xlat18);
    u_xlat1.xyz = vec3(u_xlat18) * u_xlat1.xyz;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
    u_xlat16_2.x = u_xlat1.y * u_xlat1.y;
    u_xlat16_2.x = u_xlat1.x * u_xlat1.x + (-u_xlat16_2.x);
    u_xlat16_3 = u_xlat1.yzzx * u_xlat1.xyzz;
    u_xlat16_4.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_4.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_4.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_2.xyz = unity_SHC.xyz * u_xlat16_2.xxx + u_xlat16_4.xyz;
    u_xlat1.w = 1.0;
    u_xlat16_3.x = dot(unity_SHAr, u_xlat1);
    u_xlat16_3.y = dot(unity_SHAg, u_xlat1);
    u_xlat16_3.z = dot(unity_SHAb, u_xlat1);
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat17.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat17.xy = vec2(1.0, 1.0) / u_xlat17.xy;
    u_xlat5.xy = u_xlat17.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat17.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat17.xy;
    u_xlat6.xz = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat6.xz = u_xlat6.xz * vec2(2.5, 2.5);
    u_xlat6.xz = clamp(u_xlat6.xz, 0.0, 1.0);
    u_xlat17.xy = u_xlat6.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat6.xz;
    u_xlat6.xz = (-u_xlat17.xy) * u_xlat6.xz + vec2(1.0, 1.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat5.xy;
    u_xlat5.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat0.xz = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat19 = dot(u_xlat1.xz, u_xlat5.xy);
    u_xlat5.x = dot(u_xlat5.xy, u_xlat5.xy);
    u_xlat5.x = sqrt(u_xlat5.x);
    u_xlat11 = max(u_xlat5.x, 0.00100000005);
    u_xlat5.x = u_xlat5.x / _DimRoomA.w;
    u_xlat5.xz = u_xlat5.xx + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat19 = u_xlat19 / u_xlat11;
    u_xlat7 = abs(u_xlat1.y) * 1.5 + 0.200000003;
    u_xlat1.x = dot(u_xlat1.xz, u_xlat0.xz);
    u_xlat0.x = dot(u_xlat0.xz, u_xlat0.xz);
    u_xlat0.x = sqrt(u_xlat0.x);
    u_xlat12 = (-u_xlat19) * 2.0 + u_xlat7;
    u_xlat12 = clamp(u_xlat12, 0.0, 1.0);
    u_xlat13.xy = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xz * u_xlat5.xz;
    u_xlat13.xy = (-u_xlat13.xy) * u_xlat5.xy + vec2(1.0, 1.0);
    u_xlat12 = u_xlat12 * u_xlat13.y;
    u_xlat12 = max(u_xlat12, u_xlat13.x);
    u_xlat6.x = u_xlat6.x * u_xlat12;
    u_xlat12 = max(u_xlat0.x, 0.00100000005);
    u_xlat0.x = u_xlat0.x / _DimRoomB.w;
    u_xlat13.xy = u_xlat0.xx + vec2(-0.600000024, -0.949999988);
    u_xlat13.xy = u_xlat13.xy * vec2(5.00000048, 6.66666508);
    u_xlat13.xy = clamp(u_xlat13.xy, 0.0, 1.0);
    u_xlat0.x = u_xlat1.x / u_xlat12;
    u_xlat0.x = (-u_xlat0.x) * 2.0 + u_xlat7;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat1.xy = u_xlat13.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat13.xy = u_xlat13.xy * u_xlat13.xy;
    u_xlat1.xy = (-u_xlat1.xy) * u_xlat13.xy + vec2(1.0, 1.0);
    u_xlat0.x = u_xlat0.x * u_xlat1.y;
    u_xlat0.x = max(u_xlat0.x, u_xlat1.x);
    u_xlat0.x = u_xlat6.z * u_xlat0.x;
    u_xlat0.x = max(u_xlat0.x, u_xlat6.x);
    u_xlat0.x = (-_DimLevel) * u_xlat0.x + 1.0;
    vs_TEXCOORD3.xyz = u_xlat0.xxx * u_xlat16_2.xyz;
    vs_TEXCOORD3.w = u_xlat0.x;
    vs_TEXCOORD6 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_COLOR0 = in_COLOR0;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 unity_FogColor;
uniform 	mediump vec4 _LightColor0;
uniform 	mediump vec4 _Color;
uniform 	vec4 _Sizes;
uniform 	float _Moss;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _MossTex;
in highp  float vs_TEXCOORD4;
in highp  vec3 vs_TEXCOORD1;
in highp  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in mediump  vec4 vs_COLOR0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec4 u_xlat1;
mediump vec3 u_xlat16_1;
vec4 u_xlat2;
vec4 u_xlat3;
mediump vec3 u_xlat16_4;
vec2 u_xlat5;
bool u_xlatb5;
mediump float u_xlat16_9;
vec2 u_xlat11;
vec2 u_xlat13;
float u_xlat15;
float u_xlat16;
bool u_xlatb16;
float u_xlat17;
bool u_xlatb17;
void main()
{
    u_xlat0.xyz = vs_TEXCOORD1.xyz / _Sizes.xxx;
    u_xlat1.x = dot(u_xlat0.xz, vec2(0.709999979, 0.529999971));
    u_xlat1.x = sin(u_xlat1.x);
    u_xlat0.w = u_xlat1.x * 0.349999994 + u_xlat0.y;
    u_xlat1 = u_xlat0.xzxw + vec4(0.370000005, 0.370000005, 0.610000014, 0.610000014);
    u_xlat5.x = dot(vs_TEXCOORD2.xyz, vs_TEXCOORD2.xyz);
    u_xlat5.x = inversesqrt(u_xlat5.x);
    u_xlat2.xyz = u_xlat5.xxx * vs_TEXCOORD2.xyz;
    u_xlatb5 = abs(u_xlat2.z)<abs(u_xlat2.x);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat0.zw : u_xlat1.zw;
    u_xlatb17 = 0.75<abs(u_xlat2.y);
    u_xlat1.xy = (bool(u_xlatb17)) ? u_xlat1.xy : u_xlat11.xy;
    u_xlat3.xyz = dFdx(u_xlat0.xwz);
    u_xlat0.xzw = dFdy(u_xlat0.xwz);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat3.zy : u_xlat3.xy;
    u_xlat11.xy = (bool(u_xlatb17)) ? u_xlat3.xz : u_xlat11.xy;
    u_xlat5.xy = (bool(u_xlatb5)) ? u_xlat0.wz : u_xlat0.xz;
    u_xlat0.xy = (bool(u_xlatb17)) ? u_xlat0.xw : u_xlat5.xy;
    u_xlat16_0.xyz = textureGrad(_MainTex, u_xlat1.xy, vec4(u_xlat11.xyxx).xy, vec4(u_xlat0.xyxx).xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_0.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat1.xy = vs_TEXCOORD1.xz / _Sizes.yy;
    u_xlat16_1.xyz = texture(_MossTex, u_xlat1.xy).xyz;
    u_xlat16_9 = dot(u_xlat16_1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat15 = (-u_xlat16_4.x) + u_xlat16_9;
    u_xlat16 = vs_TEXCOORD1.z + vs_TEXCOORD1.x;
    u_xlat3.xy = vec2(u_xlat16) * vec2(0.230000004, 0.129999995);
    u_xlat13.xy = vs_TEXCOORD1.yy * vec2(0.272000015, 0.463999987);
    u_xlat16 = sin(u_xlat13.x);
    u_xlat16 = u_xlat16 * 1.60000002 + u_xlat3.x;
    u_xlat17 = sin(u_xlat3.y);
    u_xlat17 = u_xlat17 * 1.89999998 + u_xlat13.y;
    u_xlat17 = sin(u_xlat17);
    u_xlat16 = sin(u_xlat16);
    u_xlat16 = u_xlat16 * 0.100000001;
    u_xlat3.xy = vec2(u_xlat16) * vec2(u_xlat17) + vec2(0.219999999, -1.86264515e-09);
    u_xlat16 = u_xlat3.y * 1.20000005 + u_xlat2.y;
    u_xlat16_4.x = u_xlat3.x + 0.0299999993;
    u_xlat17 = u_xlat16_4.x * 2.0999999 + 0.449999988;
    u_xlat15 = u_xlat15 * 0.800000012 + u_xlat16;
    u_xlat15 = u_xlat15 + -0.550000012;
    u_xlat15 = u_xlat15 * 4.0;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat16 = u_xlat15 * -2.0 + 3.0;
    u_xlat15 = u_xlat15 * u_xlat15;
    u_xlat15 = u_xlat15 * u_xlat16;
    u_xlat15 = u_xlat15 * _Moss;
    u_xlat3.xyz = u_xlat16_0.xyz * vec3(u_xlat17);
    u_xlat0.xyz = (-u_xlat16_0.xyz) * vec3(u_xlat17) + u_xlat16_1.xyz;
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + u_xlat3.xyz;
    u_xlat0.xyz = u_xlat0.xyz * _Color.xyz;
    u_xlat16_4.xyz = u_xlat0.xyz * vs_COLOR0.xxx;
    u_xlat0 = u_xlat2.yyyy * vs_TEXCOORD7;
    u_xlat0 = vs_TEXCOORD6 * u_xlat2.xxxx + u_xlat0;
    u_xlat0 = vs_TEXCOORD8 * u_xlat2.zzzz + u_xlat0;
    u_xlat1.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat1.xyz = u_xlat1.xxx * _LightColor0.xyz;
    u_xlat1.xyz = u_xlat1.xyz * vs_TEXCOORD3.www + vs_TEXCOORD3.xyz;
    u_xlat2 = vs_TEXCOORD7 * vs_TEXCOORD7;
    u_xlat2 = vs_TEXCOORD6 * vs_TEXCOORD6 + u_xlat2;
    u_xlat2 = vs_TEXCOORD8 * vs_TEXCOORD8 + u_xlat2;
    u_xlat2 = max(u_xlat2, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat3 = inversesqrt(u_xlat2);
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat0 = max(u_xlat0, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat0 = u_xlat0 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat3 = (-u_xlat2) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat3 = max(u_xlat3, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat3 = u_xlat3 * u_xlat3;
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat3 = u_xlat2 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat2.xy = min(u_xlat2.yw, u_xlat2.xz);
    u_xlat16 = min(u_xlat2.y, u_xlat2.x);
    u_xlatb16 = u_xlat16<1.0;
    u_xlat0 = u_xlat0 / u_xlat3;
    u_xlat2.xyz = u_xlat0.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat0.xxx + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[2].xyz * u_xlat0.zzz + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[3].xyz * u_xlat0.www + u_xlat0.xyz;
    u_xlat0.xyz = bool(u_xlatb16) ? u_xlat0.xyz : vec3(0.0, 0.0, 0.0);
    u_xlat0.xyz = u_xlat0.xyz + u_xlat1.xyz;
    u_xlat0.xyz = u_xlat16_4.xyz * u_xlat0.xyz + (-unity_FogColor.xyz);
    u_xlat15 = vs_TEXCOORD4;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + unity_FogColor.xyz;
    SV_Target0.xyz = u_xlat0.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "LIGHTPROBE_SH" "STEREO_MULTIVIEW_ON" }
"// 9026 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "FOG_EXP2" "LIGHTMAP_ON" }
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
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 unity_FogParams;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD4;
out highp vec3 vs_TEXCOORD1;
out highp vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out mediump vec4 vs_COLOR0;
vec3 u_xlat0;
vec4 u_xlat1;
mediump vec3 u_xlat16_2;
mediump vec4 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec3 u_xlat5;
vec3 u_xlat6;
float u_xlat7;
float u_xlat11;
float u_xlat12;
vec2 u_xlat13;
vec2 u_xlat17;
float u_xlat18;
float u_xlat19;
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
    u_xlat18 = u_xlat1.z * unity_FogParams.x;
    u_xlat18 = u_xlat18 * (-u_xlat18);
    vs_TEXCOORD4 = exp2(u_xlat18);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat0.xyz;
    u_xlat1.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat1.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat1.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat18 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat18 = inversesqrt(u_xlat18);
    u_xlat1.xyz = vec3(u_xlat18) * u_xlat1.xyz;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
    u_xlat16_2.x = u_xlat1.y * u_xlat1.y;
    u_xlat16_2.x = u_xlat1.x * u_xlat1.x + (-u_xlat16_2.x);
    u_xlat16_3 = u_xlat1.yzzx * u_xlat1.xyzz;
    u_xlat16_4.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_4.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_4.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_2.xyz = unity_SHC.xyz * u_xlat16_2.xxx + u_xlat16_4.xyz;
    u_xlat1.w = 1.0;
    u_xlat16_3.x = dot(unity_SHAr, u_xlat1);
    u_xlat16_3.y = dot(unity_SHAg, u_xlat1);
    u_xlat16_3.z = dot(unity_SHAb, u_xlat1);
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat17.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat17.xy = vec2(1.0, 1.0) / u_xlat17.xy;
    u_xlat5.xy = u_xlat17.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat17.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat17.xy;
    u_xlat6.xz = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat6.xz = u_xlat6.xz * vec2(2.5, 2.5);
    u_xlat6.xz = clamp(u_xlat6.xz, 0.0, 1.0);
    u_xlat17.xy = u_xlat6.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat6.xz;
    u_xlat6.xz = (-u_xlat17.xy) * u_xlat6.xz + vec2(1.0, 1.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat5.xy;
    u_xlat5.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat0.xz = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat19 = dot(u_xlat1.xz, u_xlat5.xy);
    u_xlat5.x = dot(u_xlat5.xy, u_xlat5.xy);
    u_xlat5.x = sqrt(u_xlat5.x);
    u_xlat11 = max(u_xlat5.x, 0.00100000005);
    u_xlat5.x = u_xlat5.x / _DimRoomA.w;
    u_xlat5.xz = u_xlat5.xx + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat19 = u_xlat19 / u_xlat11;
    u_xlat7 = abs(u_xlat1.y) * 1.5 + 0.200000003;
    u_xlat1.x = dot(u_xlat1.xz, u_xlat0.xz);
    u_xlat0.x = dot(u_xlat0.xz, u_xlat0.xz);
    u_xlat0.x = sqrt(u_xlat0.x);
    u_xlat12 = (-u_xlat19) * 2.0 + u_xlat7;
    u_xlat12 = clamp(u_xlat12, 0.0, 1.0);
    u_xlat13.xy = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xz * u_xlat5.xz;
    u_xlat13.xy = (-u_xlat13.xy) * u_xlat5.xy + vec2(1.0, 1.0);
    u_xlat12 = u_xlat12 * u_xlat13.y;
    u_xlat12 = max(u_xlat12, u_xlat13.x);
    u_xlat6.x = u_xlat6.x * u_xlat12;
    u_xlat12 = max(u_xlat0.x, 0.00100000005);
    u_xlat0.x = u_xlat0.x / _DimRoomB.w;
    u_xlat13.xy = u_xlat0.xx + vec2(-0.600000024, -0.949999988);
    u_xlat13.xy = u_xlat13.xy * vec2(5.00000048, 6.66666508);
    u_xlat13.xy = clamp(u_xlat13.xy, 0.0, 1.0);
    u_xlat0.x = u_xlat1.x / u_xlat12;
    u_xlat0.x = (-u_xlat0.x) * 2.0 + u_xlat7;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat1.xy = u_xlat13.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat13.xy = u_xlat13.xy * u_xlat13.xy;
    u_xlat1.xy = (-u_xlat1.xy) * u_xlat13.xy + vec2(1.0, 1.0);
    u_xlat0.x = u_xlat0.x * u_xlat1.y;
    u_xlat0.x = max(u_xlat0.x, u_xlat1.x);
    u_xlat0.x = u_xlat6.z * u_xlat0.x;
    u_xlat0.x = max(u_xlat0.x, u_xlat6.x);
    u_xlat0.x = (-_DimLevel) * u_xlat0.x + 1.0;
    vs_TEXCOORD3.xyz = u_xlat0.xxx * u_xlat16_2.xyz;
    vs_TEXCOORD3.w = u_xlat0.x;
    vs_TEXCOORD6 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_COLOR0 = in_COLOR0;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 unity_FogColor;
uniform 	mediump vec4 _LightColor0;
uniform 	mediump vec4 _Color;
uniform 	vec4 _Sizes;
uniform 	float _Moss;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _MossTex;
in highp  float vs_TEXCOORD4;
in highp  vec3 vs_TEXCOORD1;
in highp  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in mediump  vec4 vs_COLOR0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec4 u_xlat1;
mediump vec3 u_xlat16_1;
vec4 u_xlat2;
vec4 u_xlat3;
mediump vec3 u_xlat16_4;
vec2 u_xlat5;
bool u_xlatb5;
mediump float u_xlat16_9;
vec2 u_xlat11;
vec2 u_xlat13;
float u_xlat15;
float u_xlat16;
bool u_xlatb16;
float u_xlat17;
bool u_xlatb17;
void main()
{
    u_xlat0.xyz = vs_TEXCOORD1.xyz / _Sizes.xxx;
    u_xlat1.x = dot(u_xlat0.xz, vec2(0.709999979, 0.529999971));
    u_xlat1.x = sin(u_xlat1.x);
    u_xlat0.w = u_xlat1.x * 0.349999994 + u_xlat0.y;
    u_xlat1 = u_xlat0.xzxw + vec4(0.370000005, 0.370000005, 0.610000014, 0.610000014);
    u_xlat5.x = dot(vs_TEXCOORD2.xyz, vs_TEXCOORD2.xyz);
    u_xlat5.x = inversesqrt(u_xlat5.x);
    u_xlat2.xyz = u_xlat5.xxx * vs_TEXCOORD2.xyz;
    u_xlatb5 = abs(u_xlat2.z)<abs(u_xlat2.x);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat0.zw : u_xlat1.zw;
    u_xlatb17 = 0.75<abs(u_xlat2.y);
    u_xlat1.xy = (bool(u_xlatb17)) ? u_xlat1.xy : u_xlat11.xy;
    u_xlat3.xyz = dFdx(u_xlat0.xwz);
    u_xlat0.xzw = dFdy(u_xlat0.xwz);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat3.zy : u_xlat3.xy;
    u_xlat11.xy = (bool(u_xlatb17)) ? u_xlat3.xz : u_xlat11.xy;
    u_xlat5.xy = (bool(u_xlatb5)) ? u_xlat0.wz : u_xlat0.xz;
    u_xlat0.xy = (bool(u_xlatb17)) ? u_xlat0.xw : u_xlat5.xy;
    u_xlat16_0.xyz = textureGrad(_MainTex, u_xlat1.xy, vec4(u_xlat11.xyxx).xy, vec4(u_xlat0.xyxx).xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_0.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat1.xy = vs_TEXCOORD1.xz / _Sizes.yy;
    u_xlat16_1.xyz = texture(_MossTex, u_xlat1.xy).xyz;
    u_xlat16_9 = dot(u_xlat16_1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat15 = (-u_xlat16_4.x) + u_xlat16_9;
    u_xlat16 = vs_TEXCOORD1.z + vs_TEXCOORD1.x;
    u_xlat3.xy = vec2(u_xlat16) * vec2(0.230000004, 0.129999995);
    u_xlat13.xy = vs_TEXCOORD1.yy * vec2(0.272000015, 0.463999987);
    u_xlat16 = sin(u_xlat13.x);
    u_xlat16 = u_xlat16 * 1.60000002 + u_xlat3.x;
    u_xlat17 = sin(u_xlat3.y);
    u_xlat17 = u_xlat17 * 1.89999998 + u_xlat13.y;
    u_xlat17 = sin(u_xlat17);
    u_xlat16 = sin(u_xlat16);
    u_xlat16 = u_xlat16 * 0.100000001;
    u_xlat3.xy = vec2(u_xlat16) * vec2(u_xlat17) + vec2(0.219999999, -1.86264515e-09);
    u_xlat16 = u_xlat3.y * 1.20000005 + u_xlat2.y;
    u_xlat16_4.x = u_xlat3.x + 0.0299999993;
    u_xlat17 = u_xlat16_4.x * 2.0999999 + 0.449999988;
    u_xlat15 = u_xlat15 * 0.800000012 + u_xlat16;
    u_xlat15 = u_xlat15 + -0.550000012;
    u_xlat15 = u_xlat15 * 4.0;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat16 = u_xlat15 * -2.0 + 3.0;
    u_xlat15 = u_xlat15 * u_xlat15;
    u_xlat15 = u_xlat15 * u_xlat16;
    u_xlat15 = u_xlat15 * _Moss;
    u_xlat3.xyz = u_xlat16_0.xyz * vec3(u_xlat17);
    u_xlat0.xyz = (-u_xlat16_0.xyz) * vec3(u_xlat17) + u_xlat16_1.xyz;
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + u_xlat3.xyz;
    u_xlat0.xyz = u_xlat0.xyz * _Color.xyz;
    u_xlat16_4.xyz = u_xlat0.xyz * vs_COLOR0.xxx;
    u_xlat0 = u_xlat2.yyyy * vs_TEXCOORD7;
    u_xlat0 = vs_TEXCOORD6 * u_xlat2.xxxx + u_xlat0;
    u_xlat0 = vs_TEXCOORD8 * u_xlat2.zzzz + u_xlat0;
    u_xlat1.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat1.xyz = u_xlat1.xxx * _LightColor0.xyz;
    u_xlat1.xyz = u_xlat1.xyz * vs_TEXCOORD3.www + vs_TEXCOORD3.xyz;
    u_xlat2 = vs_TEXCOORD7 * vs_TEXCOORD7;
    u_xlat2 = vs_TEXCOORD6 * vs_TEXCOORD6 + u_xlat2;
    u_xlat2 = vs_TEXCOORD8 * vs_TEXCOORD8 + u_xlat2;
    u_xlat2 = max(u_xlat2, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat3 = inversesqrt(u_xlat2);
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat0 = max(u_xlat0, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat0 = u_xlat0 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat3 = (-u_xlat2) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat3 = max(u_xlat3, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat3 = u_xlat3 * u_xlat3;
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat3 = u_xlat2 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat2.xy = min(u_xlat2.yw, u_xlat2.xz);
    u_xlat16 = min(u_xlat2.y, u_xlat2.x);
    u_xlatb16 = u_xlat16<1.0;
    u_xlat0 = u_xlat0 / u_xlat3;
    u_xlat2.xyz = u_xlat0.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat0.xxx + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[2].xyz * u_xlat0.zzz + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[3].xyz * u_xlat0.www + u_xlat0.xyz;
    u_xlat0.xyz = bool(u_xlatb16) ? u_xlat0.xyz : vec3(0.0, 0.0, 0.0);
    u_xlat0.xyz = u_xlat0.xyz + u_xlat1.xyz;
    u_xlat0.xyz = u_xlat16_4.xyz * u_xlat0.xyz + (-unity_FogColor.xyz);
    u_xlat15 = vs_TEXCOORD4;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + unity_FogColor.xyz;
    SV_Target0.xyz = u_xlat0.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "FOG_EXP2" "LIGHTMAP_ON" }
"// 8575 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "FOG_EXP2" "LIGHTMAP_ON" "STEREO_MULTIVIEW_ON" }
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
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 unity_FogParams;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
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
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD4;
out highp vec3 vs_TEXCOORD1;
out highp vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out mediump vec4 vs_COLOR0;
flat out highp uint vs_BLENDINDICES0;
vec3 u_xlat0;
vec4 u_xlat1;
mediump vec3 u_xlat16_2;
mediump vec4 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec3 u_xlat5;
vec3 u_xlat6;
float u_xlat7;
float u_xlat11;
float u_xlat12;
vec2 u_xlat13;
vec2 u_xlat17;
float u_xlat18;
int u_xlati18;
float u_xlat19;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlati18 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati18 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati18] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati18 + 2)] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati18 + 3)];
    gl_Position = u_xlat1;
    u_xlat18 = u_xlat1.z * unity_FogParams.x;
    u_xlat18 = u_xlat18 * (-u_xlat18);
    vs_TEXCOORD4 = exp2(u_xlat18);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat0.xyz;
    u_xlat1.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat1.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat1.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat18 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat18 = inversesqrt(u_xlat18);
    u_xlat1.xyz = vec3(u_xlat18) * u_xlat1.xyz;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
    u_xlat16_2.x = u_xlat1.y * u_xlat1.y;
    u_xlat16_2.x = u_xlat1.x * u_xlat1.x + (-u_xlat16_2.x);
    u_xlat16_3 = u_xlat1.yzzx * u_xlat1.xyzz;
    u_xlat16_4.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_4.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_4.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_2.xyz = unity_SHC.xyz * u_xlat16_2.xxx + u_xlat16_4.xyz;
    u_xlat1.w = 1.0;
    u_xlat16_3.x = dot(unity_SHAr, u_xlat1);
    u_xlat16_3.y = dot(unity_SHAg, u_xlat1);
    u_xlat16_3.z = dot(unity_SHAb, u_xlat1);
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat17.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat17.xy = vec2(1.0, 1.0) / u_xlat17.xy;
    u_xlat5.xy = u_xlat17.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat17.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat17.xy;
    u_xlat6.xz = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat6.xz = u_xlat6.xz * vec2(2.5, 2.5);
    u_xlat6.xz = clamp(u_xlat6.xz, 0.0, 1.0);
    u_xlat17.xy = u_xlat6.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat6.xz;
    u_xlat6.xz = (-u_xlat17.xy) * u_xlat6.xz + vec2(1.0, 1.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat5.xy;
    u_xlat5.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat0.xz = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat19 = dot(u_xlat1.xz, u_xlat5.xy);
    u_xlat5.x = dot(u_xlat5.xy, u_xlat5.xy);
    u_xlat5.x = sqrt(u_xlat5.x);
    u_xlat11 = max(u_xlat5.x, 0.00100000005);
    u_xlat5.x = u_xlat5.x / _DimRoomA.w;
    u_xlat5.xz = u_xlat5.xx + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat19 = u_xlat19 / u_xlat11;
    u_xlat7 = abs(u_xlat1.y) * 1.5 + 0.200000003;
    u_xlat1.x = dot(u_xlat1.xz, u_xlat0.xz);
    u_xlat0.x = dot(u_xlat0.xz, u_xlat0.xz);
    u_xlat0.x = sqrt(u_xlat0.x);
    u_xlat12 = (-u_xlat19) * 2.0 + u_xlat7;
    u_xlat12 = clamp(u_xlat12, 0.0, 1.0);
    u_xlat13.xy = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xz * u_xlat5.xz;
    u_xlat13.xy = (-u_xlat13.xy) * u_xlat5.xy + vec2(1.0, 1.0);
    u_xlat12 = u_xlat12 * u_xlat13.y;
    u_xlat12 = max(u_xlat12, u_xlat13.x);
    u_xlat6.x = u_xlat6.x * u_xlat12;
    u_xlat12 = max(u_xlat0.x, 0.00100000005);
    u_xlat0.x = u_xlat0.x / _DimRoomB.w;
    u_xlat13.xy = u_xlat0.xx + vec2(-0.600000024, -0.949999988);
    u_xlat13.xy = u_xlat13.xy * vec2(5.00000048, 6.66666508);
    u_xlat13.xy = clamp(u_xlat13.xy, 0.0, 1.0);
    u_xlat0.x = u_xlat1.x / u_xlat12;
    u_xlat0.x = (-u_xlat0.x) * 2.0 + u_xlat7;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat1.xy = u_xlat13.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat13.xy = u_xlat13.xy * u_xlat13.xy;
    u_xlat1.xy = (-u_xlat1.xy) * u_xlat13.xy + vec2(1.0, 1.0);
    u_xlat0.x = u_xlat0.x * u_xlat1.y;
    u_xlat0.x = max(u_xlat0.x, u_xlat1.x);
    u_xlat0.x = u_xlat6.z * u_xlat0.x;
    u_xlat0.x = max(u_xlat0.x, u_xlat6.x);
    u_xlat0.x = (-_DimLevel) * u_xlat0.x + 1.0;
    vs_TEXCOORD3.xyz = u_xlat0.xxx * u_xlat16_2.xyz;
    vs_TEXCOORD3.w = u_xlat0.x;
    vs_TEXCOORD6 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_COLOR0 = in_COLOR0;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 unity_FogColor;
uniform 	mediump vec4 _LightColor0;
uniform 	mediump vec4 _Color;
uniform 	vec4 _Sizes;
uniform 	float _Moss;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _MossTex;
in highp  float vs_TEXCOORD4;
in highp  vec3 vs_TEXCOORD1;
in highp  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in mediump  vec4 vs_COLOR0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec4 u_xlat1;
mediump vec3 u_xlat16_1;
vec4 u_xlat2;
vec4 u_xlat3;
mediump vec3 u_xlat16_4;
vec2 u_xlat5;
bool u_xlatb5;
mediump float u_xlat16_9;
vec2 u_xlat11;
vec2 u_xlat13;
float u_xlat15;
float u_xlat16;
bool u_xlatb16;
float u_xlat17;
bool u_xlatb17;
void main()
{
    u_xlat0.xyz = vs_TEXCOORD1.xyz / _Sizes.xxx;
    u_xlat1.x = dot(u_xlat0.xz, vec2(0.709999979, 0.529999971));
    u_xlat1.x = sin(u_xlat1.x);
    u_xlat0.w = u_xlat1.x * 0.349999994 + u_xlat0.y;
    u_xlat1 = u_xlat0.xzxw + vec4(0.370000005, 0.370000005, 0.610000014, 0.610000014);
    u_xlat5.x = dot(vs_TEXCOORD2.xyz, vs_TEXCOORD2.xyz);
    u_xlat5.x = inversesqrt(u_xlat5.x);
    u_xlat2.xyz = u_xlat5.xxx * vs_TEXCOORD2.xyz;
    u_xlatb5 = abs(u_xlat2.z)<abs(u_xlat2.x);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat0.zw : u_xlat1.zw;
    u_xlatb17 = 0.75<abs(u_xlat2.y);
    u_xlat1.xy = (bool(u_xlatb17)) ? u_xlat1.xy : u_xlat11.xy;
    u_xlat3.xyz = dFdx(u_xlat0.xwz);
    u_xlat0.xzw = dFdy(u_xlat0.xwz);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat3.zy : u_xlat3.xy;
    u_xlat11.xy = (bool(u_xlatb17)) ? u_xlat3.xz : u_xlat11.xy;
    u_xlat5.xy = (bool(u_xlatb5)) ? u_xlat0.wz : u_xlat0.xz;
    u_xlat0.xy = (bool(u_xlatb17)) ? u_xlat0.xw : u_xlat5.xy;
    u_xlat16_0.xyz = textureGrad(_MainTex, u_xlat1.xy, vec4(u_xlat11.xyxx).xy, vec4(u_xlat0.xyxx).xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_0.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat1.xy = vs_TEXCOORD1.xz / _Sizes.yy;
    u_xlat16_1.xyz = texture(_MossTex, u_xlat1.xy).xyz;
    u_xlat16_9 = dot(u_xlat16_1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat15 = (-u_xlat16_4.x) + u_xlat16_9;
    u_xlat16 = vs_TEXCOORD1.z + vs_TEXCOORD1.x;
    u_xlat3.xy = vec2(u_xlat16) * vec2(0.230000004, 0.129999995);
    u_xlat13.xy = vs_TEXCOORD1.yy * vec2(0.272000015, 0.463999987);
    u_xlat16 = sin(u_xlat13.x);
    u_xlat16 = u_xlat16 * 1.60000002 + u_xlat3.x;
    u_xlat17 = sin(u_xlat3.y);
    u_xlat17 = u_xlat17 * 1.89999998 + u_xlat13.y;
    u_xlat17 = sin(u_xlat17);
    u_xlat16 = sin(u_xlat16);
    u_xlat16 = u_xlat16 * 0.100000001;
    u_xlat3.xy = vec2(u_xlat16) * vec2(u_xlat17) + vec2(0.219999999, -1.86264515e-09);
    u_xlat16 = u_xlat3.y * 1.20000005 + u_xlat2.y;
    u_xlat16_4.x = u_xlat3.x + 0.0299999993;
    u_xlat17 = u_xlat16_4.x * 2.0999999 + 0.449999988;
    u_xlat15 = u_xlat15 * 0.800000012 + u_xlat16;
    u_xlat15 = u_xlat15 + -0.550000012;
    u_xlat15 = u_xlat15 * 4.0;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat16 = u_xlat15 * -2.0 + 3.0;
    u_xlat15 = u_xlat15 * u_xlat15;
    u_xlat15 = u_xlat15 * u_xlat16;
    u_xlat15 = u_xlat15 * _Moss;
    u_xlat3.xyz = u_xlat16_0.xyz * vec3(u_xlat17);
    u_xlat0.xyz = (-u_xlat16_0.xyz) * vec3(u_xlat17) + u_xlat16_1.xyz;
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + u_xlat3.xyz;
    u_xlat0.xyz = u_xlat0.xyz * _Color.xyz;
    u_xlat16_4.xyz = u_xlat0.xyz * vs_COLOR0.xxx;
    u_xlat0 = u_xlat2.yyyy * vs_TEXCOORD7;
    u_xlat0 = vs_TEXCOORD6 * u_xlat2.xxxx + u_xlat0;
    u_xlat0 = vs_TEXCOORD8 * u_xlat2.zzzz + u_xlat0;
    u_xlat1.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat1.xyz = u_xlat1.xxx * _LightColor0.xyz;
    u_xlat1.xyz = u_xlat1.xyz * vs_TEXCOORD3.www + vs_TEXCOORD3.xyz;
    u_xlat2 = vs_TEXCOORD7 * vs_TEXCOORD7;
    u_xlat2 = vs_TEXCOORD6 * vs_TEXCOORD6 + u_xlat2;
    u_xlat2 = vs_TEXCOORD8 * vs_TEXCOORD8 + u_xlat2;
    u_xlat2 = max(u_xlat2, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat3 = inversesqrt(u_xlat2);
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat0 = max(u_xlat0, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat0 = u_xlat0 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat3 = (-u_xlat2) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat3 = max(u_xlat3, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat3 = u_xlat3 * u_xlat3;
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat3 = u_xlat2 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat2.xy = min(u_xlat2.yw, u_xlat2.xz);
    u_xlat16 = min(u_xlat2.y, u_xlat2.x);
    u_xlatb16 = u_xlat16<1.0;
    u_xlat0 = u_xlat0 / u_xlat3;
    u_xlat2.xyz = u_xlat0.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat0.xxx + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[2].xyz * u_xlat0.zzz + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[3].xyz * u_xlat0.www + u_xlat0.xyz;
    u_xlat0.xyz = bool(u_xlatb16) ? u_xlat0.xyz : vec3(0.0, 0.0, 0.0);
    u_xlat0.xyz = u_xlat0.xyz + u_xlat1.xyz;
    u_xlat0.xyz = u_xlat16_4.xyz * u_xlat0.xyz + (-unity_FogColor.xyz);
    u_xlat15 = vs_TEXCOORD4;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + unity_FogColor.xyz;
    SV_Target0.xyz = u_xlat0.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "FOG_EXP2" "LIGHTMAP_ON" "STEREO_MULTIVIEW_ON" }
"// 9026 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "FOG_EXP2" "LIGHTMAP_ON" "LIGHTPROBE_SH" }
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
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 unity_FogParams;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD4;
out highp vec3 vs_TEXCOORD1;
out highp vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out mediump vec4 vs_COLOR0;
vec3 u_xlat0;
vec4 u_xlat1;
mediump vec3 u_xlat16_2;
mediump vec4 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec3 u_xlat5;
vec3 u_xlat6;
float u_xlat7;
float u_xlat11;
float u_xlat12;
vec2 u_xlat13;
vec2 u_xlat17;
float u_xlat18;
float u_xlat19;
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
    u_xlat18 = u_xlat1.z * unity_FogParams.x;
    u_xlat18 = u_xlat18 * (-u_xlat18);
    vs_TEXCOORD4 = exp2(u_xlat18);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat0.xyz;
    u_xlat1.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat1.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat1.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat18 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat18 = inversesqrt(u_xlat18);
    u_xlat1.xyz = vec3(u_xlat18) * u_xlat1.xyz;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
    u_xlat16_2.x = u_xlat1.y * u_xlat1.y;
    u_xlat16_2.x = u_xlat1.x * u_xlat1.x + (-u_xlat16_2.x);
    u_xlat16_3 = u_xlat1.yzzx * u_xlat1.xyzz;
    u_xlat16_4.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_4.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_4.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_2.xyz = unity_SHC.xyz * u_xlat16_2.xxx + u_xlat16_4.xyz;
    u_xlat1.w = 1.0;
    u_xlat16_3.x = dot(unity_SHAr, u_xlat1);
    u_xlat16_3.y = dot(unity_SHAg, u_xlat1);
    u_xlat16_3.z = dot(unity_SHAb, u_xlat1);
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat17.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat17.xy = vec2(1.0, 1.0) / u_xlat17.xy;
    u_xlat5.xy = u_xlat17.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat17.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat17.xy;
    u_xlat6.xz = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat6.xz = u_xlat6.xz * vec2(2.5, 2.5);
    u_xlat6.xz = clamp(u_xlat6.xz, 0.0, 1.0);
    u_xlat17.xy = u_xlat6.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat6.xz;
    u_xlat6.xz = (-u_xlat17.xy) * u_xlat6.xz + vec2(1.0, 1.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat5.xy;
    u_xlat5.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat0.xz = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat19 = dot(u_xlat1.xz, u_xlat5.xy);
    u_xlat5.x = dot(u_xlat5.xy, u_xlat5.xy);
    u_xlat5.x = sqrt(u_xlat5.x);
    u_xlat11 = max(u_xlat5.x, 0.00100000005);
    u_xlat5.x = u_xlat5.x / _DimRoomA.w;
    u_xlat5.xz = u_xlat5.xx + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat19 = u_xlat19 / u_xlat11;
    u_xlat7 = abs(u_xlat1.y) * 1.5 + 0.200000003;
    u_xlat1.x = dot(u_xlat1.xz, u_xlat0.xz);
    u_xlat0.x = dot(u_xlat0.xz, u_xlat0.xz);
    u_xlat0.x = sqrt(u_xlat0.x);
    u_xlat12 = (-u_xlat19) * 2.0 + u_xlat7;
    u_xlat12 = clamp(u_xlat12, 0.0, 1.0);
    u_xlat13.xy = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xz * u_xlat5.xz;
    u_xlat13.xy = (-u_xlat13.xy) * u_xlat5.xy + vec2(1.0, 1.0);
    u_xlat12 = u_xlat12 * u_xlat13.y;
    u_xlat12 = max(u_xlat12, u_xlat13.x);
    u_xlat6.x = u_xlat6.x * u_xlat12;
    u_xlat12 = max(u_xlat0.x, 0.00100000005);
    u_xlat0.x = u_xlat0.x / _DimRoomB.w;
    u_xlat13.xy = u_xlat0.xx + vec2(-0.600000024, -0.949999988);
    u_xlat13.xy = u_xlat13.xy * vec2(5.00000048, 6.66666508);
    u_xlat13.xy = clamp(u_xlat13.xy, 0.0, 1.0);
    u_xlat0.x = u_xlat1.x / u_xlat12;
    u_xlat0.x = (-u_xlat0.x) * 2.0 + u_xlat7;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat1.xy = u_xlat13.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat13.xy = u_xlat13.xy * u_xlat13.xy;
    u_xlat1.xy = (-u_xlat1.xy) * u_xlat13.xy + vec2(1.0, 1.0);
    u_xlat0.x = u_xlat0.x * u_xlat1.y;
    u_xlat0.x = max(u_xlat0.x, u_xlat1.x);
    u_xlat0.x = u_xlat6.z * u_xlat0.x;
    u_xlat0.x = max(u_xlat0.x, u_xlat6.x);
    u_xlat0.x = (-_DimLevel) * u_xlat0.x + 1.0;
    vs_TEXCOORD3.xyz = u_xlat0.xxx * u_xlat16_2.xyz;
    vs_TEXCOORD3.w = u_xlat0.x;
    vs_TEXCOORD6 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_COLOR0 = in_COLOR0;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 unity_FogColor;
uniform 	mediump vec4 _LightColor0;
uniform 	mediump vec4 _Color;
uniform 	vec4 _Sizes;
uniform 	float _Moss;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _MossTex;
in highp  float vs_TEXCOORD4;
in highp  vec3 vs_TEXCOORD1;
in highp  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in mediump  vec4 vs_COLOR0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec4 u_xlat1;
mediump vec3 u_xlat16_1;
vec4 u_xlat2;
vec4 u_xlat3;
mediump vec3 u_xlat16_4;
vec2 u_xlat5;
bool u_xlatb5;
mediump float u_xlat16_9;
vec2 u_xlat11;
vec2 u_xlat13;
float u_xlat15;
float u_xlat16;
bool u_xlatb16;
float u_xlat17;
bool u_xlatb17;
void main()
{
    u_xlat0.xyz = vs_TEXCOORD1.xyz / _Sizes.xxx;
    u_xlat1.x = dot(u_xlat0.xz, vec2(0.709999979, 0.529999971));
    u_xlat1.x = sin(u_xlat1.x);
    u_xlat0.w = u_xlat1.x * 0.349999994 + u_xlat0.y;
    u_xlat1 = u_xlat0.xzxw + vec4(0.370000005, 0.370000005, 0.610000014, 0.610000014);
    u_xlat5.x = dot(vs_TEXCOORD2.xyz, vs_TEXCOORD2.xyz);
    u_xlat5.x = inversesqrt(u_xlat5.x);
    u_xlat2.xyz = u_xlat5.xxx * vs_TEXCOORD2.xyz;
    u_xlatb5 = abs(u_xlat2.z)<abs(u_xlat2.x);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat0.zw : u_xlat1.zw;
    u_xlatb17 = 0.75<abs(u_xlat2.y);
    u_xlat1.xy = (bool(u_xlatb17)) ? u_xlat1.xy : u_xlat11.xy;
    u_xlat3.xyz = dFdx(u_xlat0.xwz);
    u_xlat0.xzw = dFdy(u_xlat0.xwz);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat3.zy : u_xlat3.xy;
    u_xlat11.xy = (bool(u_xlatb17)) ? u_xlat3.xz : u_xlat11.xy;
    u_xlat5.xy = (bool(u_xlatb5)) ? u_xlat0.wz : u_xlat0.xz;
    u_xlat0.xy = (bool(u_xlatb17)) ? u_xlat0.xw : u_xlat5.xy;
    u_xlat16_0.xyz = textureGrad(_MainTex, u_xlat1.xy, vec4(u_xlat11.xyxx).xy, vec4(u_xlat0.xyxx).xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_0.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat1.xy = vs_TEXCOORD1.xz / _Sizes.yy;
    u_xlat16_1.xyz = texture(_MossTex, u_xlat1.xy).xyz;
    u_xlat16_9 = dot(u_xlat16_1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat15 = (-u_xlat16_4.x) + u_xlat16_9;
    u_xlat16 = vs_TEXCOORD1.z + vs_TEXCOORD1.x;
    u_xlat3.xy = vec2(u_xlat16) * vec2(0.230000004, 0.129999995);
    u_xlat13.xy = vs_TEXCOORD1.yy * vec2(0.272000015, 0.463999987);
    u_xlat16 = sin(u_xlat13.x);
    u_xlat16 = u_xlat16 * 1.60000002 + u_xlat3.x;
    u_xlat17 = sin(u_xlat3.y);
    u_xlat17 = u_xlat17 * 1.89999998 + u_xlat13.y;
    u_xlat17 = sin(u_xlat17);
    u_xlat16 = sin(u_xlat16);
    u_xlat16 = u_xlat16 * 0.100000001;
    u_xlat3.xy = vec2(u_xlat16) * vec2(u_xlat17) + vec2(0.219999999, -1.86264515e-09);
    u_xlat16 = u_xlat3.y * 1.20000005 + u_xlat2.y;
    u_xlat16_4.x = u_xlat3.x + 0.0299999993;
    u_xlat17 = u_xlat16_4.x * 2.0999999 + 0.449999988;
    u_xlat15 = u_xlat15 * 0.800000012 + u_xlat16;
    u_xlat15 = u_xlat15 + -0.550000012;
    u_xlat15 = u_xlat15 * 4.0;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat16 = u_xlat15 * -2.0 + 3.0;
    u_xlat15 = u_xlat15 * u_xlat15;
    u_xlat15 = u_xlat15 * u_xlat16;
    u_xlat15 = u_xlat15 * _Moss;
    u_xlat3.xyz = u_xlat16_0.xyz * vec3(u_xlat17);
    u_xlat0.xyz = (-u_xlat16_0.xyz) * vec3(u_xlat17) + u_xlat16_1.xyz;
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + u_xlat3.xyz;
    u_xlat0.xyz = u_xlat0.xyz * _Color.xyz;
    u_xlat16_4.xyz = u_xlat0.xyz * vs_COLOR0.xxx;
    u_xlat0 = u_xlat2.yyyy * vs_TEXCOORD7;
    u_xlat0 = vs_TEXCOORD6 * u_xlat2.xxxx + u_xlat0;
    u_xlat0 = vs_TEXCOORD8 * u_xlat2.zzzz + u_xlat0;
    u_xlat1.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat1.xyz = u_xlat1.xxx * _LightColor0.xyz;
    u_xlat1.xyz = u_xlat1.xyz * vs_TEXCOORD3.www + vs_TEXCOORD3.xyz;
    u_xlat2 = vs_TEXCOORD7 * vs_TEXCOORD7;
    u_xlat2 = vs_TEXCOORD6 * vs_TEXCOORD6 + u_xlat2;
    u_xlat2 = vs_TEXCOORD8 * vs_TEXCOORD8 + u_xlat2;
    u_xlat2 = max(u_xlat2, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat3 = inversesqrt(u_xlat2);
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat0 = max(u_xlat0, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat0 = u_xlat0 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat3 = (-u_xlat2) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat3 = max(u_xlat3, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat3 = u_xlat3 * u_xlat3;
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat3 = u_xlat2 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat2.xy = min(u_xlat2.yw, u_xlat2.xz);
    u_xlat16 = min(u_xlat2.y, u_xlat2.x);
    u_xlatb16 = u_xlat16<1.0;
    u_xlat0 = u_xlat0 / u_xlat3;
    u_xlat2.xyz = u_xlat0.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat0.xxx + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[2].xyz * u_xlat0.zzz + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[3].xyz * u_xlat0.www + u_xlat0.xyz;
    u_xlat0.xyz = bool(u_xlatb16) ? u_xlat0.xyz : vec3(0.0, 0.0, 0.0);
    u_xlat0.xyz = u_xlat0.xyz + u_xlat1.xyz;
    u_xlat0.xyz = u_xlat16_4.xyz * u_xlat0.xyz + (-unity_FogColor.xyz);
    u_xlat15 = vs_TEXCOORD4;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + unity_FogColor.xyz;
    SV_Target0.xyz = u_xlat0.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "FOG_EXP2" "LIGHTMAP_ON" "LIGHTPROBE_SH" }
"// 8575 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "FOG_EXP2" "LIGHTMAP_ON" "LIGHTPROBE_SH" "STEREO_MULTIVIEW_ON" }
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
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 unity_FogParams;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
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
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD4;
out highp vec3 vs_TEXCOORD1;
out highp vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out mediump vec4 vs_COLOR0;
flat out highp uint vs_BLENDINDICES0;
vec3 u_xlat0;
vec4 u_xlat1;
mediump vec3 u_xlat16_2;
mediump vec4 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec3 u_xlat5;
vec3 u_xlat6;
float u_xlat7;
float u_xlat11;
float u_xlat12;
vec2 u_xlat13;
vec2 u_xlat17;
float u_xlat18;
int u_xlati18;
float u_xlat19;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlati18 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati18 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati18] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati18 + 2)] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati18 + 3)];
    gl_Position = u_xlat1;
    u_xlat18 = u_xlat1.z * unity_FogParams.x;
    u_xlat18 = u_xlat18 * (-u_xlat18);
    vs_TEXCOORD4 = exp2(u_xlat18);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat0.xyz;
    u_xlat1.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat1.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat1.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat18 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat18 = inversesqrt(u_xlat18);
    u_xlat1.xyz = vec3(u_xlat18) * u_xlat1.xyz;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
    u_xlat16_2.x = u_xlat1.y * u_xlat1.y;
    u_xlat16_2.x = u_xlat1.x * u_xlat1.x + (-u_xlat16_2.x);
    u_xlat16_3 = u_xlat1.yzzx * u_xlat1.xyzz;
    u_xlat16_4.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_4.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_4.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_2.xyz = unity_SHC.xyz * u_xlat16_2.xxx + u_xlat16_4.xyz;
    u_xlat1.w = 1.0;
    u_xlat16_3.x = dot(unity_SHAr, u_xlat1);
    u_xlat16_3.y = dot(unity_SHAg, u_xlat1);
    u_xlat16_3.z = dot(unity_SHAb, u_xlat1);
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat17.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat17.xy = vec2(1.0, 1.0) / u_xlat17.xy;
    u_xlat5.xy = u_xlat17.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat17.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat17.xy;
    u_xlat6.xz = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat6.xz = u_xlat6.xz * vec2(2.5, 2.5);
    u_xlat6.xz = clamp(u_xlat6.xz, 0.0, 1.0);
    u_xlat17.xy = u_xlat6.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat6.xz;
    u_xlat6.xz = (-u_xlat17.xy) * u_xlat6.xz + vec2(1.0, 1.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat5.xy;
    u_xlat5.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat0.xz = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat19 = dot(u_xlat1.xz, u_xlat5.xy);
    u_xlat5.x = dot(u_xlat5.xy, u_xlat5.xy);
    u_xlat5.x = sqrt(u_xlat5.x);
    u_xlat11 = max(u_xlat5.x, 0.00100000005);
    u_xlat5.x = u_xlat5.x / _DimRoomA.w;
    u_xlat5.xz = u_xlat5.xx + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat19 = u_xlat19 / u_xlat11;
    u_xlat7 = abs(u_xlat1.y) * 1.5 + 0.200000003;
    u_xlat1.x = dot(u_xlat1.xz, u_xlat0.xz);
    u_xlat0.x = dot(u_xlat0.xz, u_xlat0.xz);
    u_xlat0.x = sqrt(u_xlat0.x);
    u_xlat12 = (-u_xlat19) * 2.0 + u_xlat7;
    u_xlat12 = clamp(u_xlat12, 0.0, 1.0);
    u_xlat13.xy = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xz * u_xlat5.xz;
    u_xlat13.xy = (-u_xlat13.xy) * u_xlat5.xy + vec2(1.0, 1.0);
    u_xlat12 = u_xlat12 * u_xlat13.y;
    u_xlat12 = max(u_xlat12, u_xlat13.x);
    u_xlat6.x = u_xlat6.x * u_xlat12;
    u_xlat12 = max(u_xlat0.x, 0.00100000005);
    u_xlat0.x = u_xlat0.x / _DimRoomB.w;
    u_xlat13.xy = u_xlat0.xx + vec2(-0.600000024, -0.949999988);
    u_xlat13.xy = u_xlat13.xy * vec2(5.00000048, 6.66666508);
    u_xlat13.xy = clamp(u_xlat13.xy, 0.0, 1.0);
    u_xlat0.x = u_xlat1.x / u_xlat12;
    u_xlat0.x = (-u_xlat0.x) * 2.0 + u_xlat7;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat1.xy = u_xlat13.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat13.xy = u_xlat13.xy * u_xlat13.xy;
    u_xlat1.xy = (-u_xlat1.xy) * u_xlat13.xy + vec2(1.0, 1.0);
    u_xlat0.x = u_xlat0.x * u_xlat1.y;
    u_xlat0.x = max(u_xlat0.x, u_xlat1.x);
    u_xlat0.x = u_xlat6.z * u_xlat0.x;
    u_xlat0.x = max(u_xlat0.x, u_xlat6.x);
    u_xlat0.x = (-_DimLevel) * u_xlat0.x + 1.0;
    vs_TEXCOORD3.xyz = u_xlat0.xxx * u_xlat16_2.xyz;
    vs_TEXCOORD3.w = u_xlat0.x;
    vs_TEXCOORD6 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_COLOR0 = in_COLOR0;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 unity_FogColor;
uniform 	mediump vec4 _LightColor0;
uniform 	mediump vec4 _Color;
uniform 	vec4 _Sizes;
uniform 	float _Moss;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _MossTex;
in highp  float vs_TEXCOORD4;
in highp  vec3 vs_TEXCOORD1;
in highp  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in mediump  vec4 vs_COLOR0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec4 u_xlat1;
mediump vec3 u_xlat16_1;
vec4 u_xlat2;
vec4 u_xlat3;
mediump vec3 u_xlat16_4;
vec2 u_xlat5;
bool u_xlatb5;
mediump float u_xlat16_9;
vec2 u_xlat11;
vec2 u_xlat13;
float u_xlat15;
float u_xlat16;
bool u_xlatb16;
float u_xlat17;
bool u_xlatb17;
void main()
{
    u_xlat0.xyz = vs_TEXCOORD1.xyz / _Sizes.xxx;
    u_xlat1.x = dot(u_xlat0.xz, vec2(0.709999979, 0.529999971));
    u_xlat1.x = sin(u_xlat1.x);
    u_xlat0.w = u_xlat1.x * 0.349999994 + u_xlat0.y;
    u_xlat1 = u_xlat0.xzxw + vec4(0.370000005, 0.370000005, 0.610000014, 0.610000014);
    u_xlat5.x = dot(vs_TEXCOORD2.xyz, vs_TEXCOORD2.xyz);
    u_xlat5.x = inversesqrt(u_xlat5.x);
    u_xlat2.xyz = u_xlat5.xxx * vs_TEXCOORD2.xyz;
    u_xlatb5 = abs(u_xlat2.z)<abs(u_xlat2.x);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat0.zw : u_xlat1.zw;
    u_xlatb17 = 0.75<abs(u_xlat2.y);
    u_xlat1.xy = (bool(u_xlatb17)) ? u_xlat1.xy : u_xlat11.xy;
    u_xlat3.xyz = dFdx(u_xlat0.xwz);
    u_xlat0.xzw = dFdy(u_xlat0.xwz);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat3.zy : u_xlat3.xy;
    u_xlat11.xy = (bool(u_xlatb17)) ? u_xlat3.xz : u_xlat11.xy;
    u_xlat5.xy = (bool(u_xlatb5)) ? u_xlat0.wz : u_xlat0.xz;
    u_xlat0.xy = (bool(u_xlatb17)) ? u_xlat0.xw : u_xlat5.xy;
    u_xlat16_0.xyz = textureGrad(_MainTex, u_xlat1.xy, vec4(u_xlat11.xyxx).xy, vec4(u_xlat0.xyxx).xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_0.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat1.xy = vs_TEXCOORD1.xz / _Sizes.yy;
    u_xlat16_1.xyz = texture(_MossTex, u_xlat1.xy).xyz;
    u_xlat16_9 = dot(u_xlat16_1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat15 = (-u_xlat16_4.x) + u_xlat16_9;
    u_xlat16 = vs_TEXCOORD1.z + vs_TEXCOORD1.x;
    u_xlat3.xy = vec2(u_xlat16) * vec2(0.230000004, 0.129999995);
    u_xlat13.xy = vs_TEXCOORD1.yy * vec2(0.272000015, 0.463999987);
    u_xlat16 = sin(u_xlat13.x);
    u_xlat16 = u_xlat16 * 1.60000002 + u_xlat3.x;
    u_xlat17 = sin(u_xlat3.y);
    u_xlat17 = u_xlat17 * 1.89999998 + u_xlat13.y;
    u_xlat17 = sin(u_xlat17);
    u_xlat16 = sin(u_xlat16);
    u_xlat16 = u_xlat16 * 0.100000001;
    u_xlat3.xy = vec2(u_xlat16) * vec2(u_xlat17) + vec2(0.219999999, -1.86264515e-09);
    u_xlat16 = u_xlat3.y * 1.20000005 + u_xlat2.y;
    u_xlat16_4.x = u_xlat3.x + 0.0299999993;
    u_xlat17 = u_xlat16_4.x * 2.0999999 + 0.449999988;
    u_xlat15 = u_xlat15 * 0.800000012 + u_xlat16;
    u_xlat15 = u_xlat15 + -0.550000012;
    u_xlat15 = u_xlat15 * 4.0;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat16 = u_xlat15 * -2.0 + 3.0;
    u_xlat15 = u_xlat15 * u_xlat15;
    u_xlat15 = u_xlat15 * u_xlat16;
    u_xlat15 = u_xlat15 * _Moss;
    u_xlat3.xyz = u_xlat16_0.xyz * vec3(u_xlat17);
    u_xlat0.xyz = (-u_xlat16_0.xyz) * vec3(u_xlat17) + u_xlat16_1.xyz;
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + u_xlat3.xyz;
    u_xlat0.xyz = u_xlat0.xyz * _Color.xyz;
    u_xlat16_4.xyz = u_xlat0.xyz * vs_COLOR0.xxx;
    u_xlat0 = u_xlat2.yyyy * vs_TEXCOORD7;
    u_xlat0 = vs_TEXCOORD6 * u_xlat2.xxxx + u_xlat0;
    u_xlat0 = vs_TEXCOORD8 * u_xlat2.zzzz + u_xlat0;
    u_xlat1.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat1.xyz = u_xlat1.xxx * _LightColor0.xyz;
    u_xlat1.xyz = u_xlat1.xyz * vs_TEXCOORD3.www + vs_TEXCOORD3.xyz;
    u_xlat2 = vs_TEXCOORD7 * vs_TEXCOORD7;
    u_xlat2 = vs_TEXCOORD6 * vs_TEXCOORD6 + u_xlat2;
    u_xlat2 = vs_TEXCOORD8 * vs_TEXCOORD8 + u_xlat2;
    u_xlat2 = max(u_xlat2, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat3 = inversesqrt(u_xlat2);
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat0 = max(u_xlat0, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat0 = u_xlat0 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat3 = (-u_xlat2) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat3 = max(u_xlat3, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat3 = u_xlat3 * u_xlat3;
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat3 = u_xlat2 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat2.xy = min(u_xlat2.yw, u_xlat2.xz);
    u_xlat16 = min(u_xlat2.y, u_xlat2.x);
    u_xlatb16 = u_xlat16<1.0;
    u_xlat0 = u_xlat0 / u_xlat3;
    u_xlat2.xyz = u_xlat0.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat0.xxx + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[2].xyz * u_xlat0.zzz + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[3].xyz * u_xlat0.www + u_xlat0.xyz;
    u_xlat0.xyz = bool(u_xlatb16) ? u_xlat0.xyz : vec3(0.0, 0.0, 0.0);
    u_xlat0.xyz = u_xlat0.xyz + u_xlat1.xyz;
    u_xlat0.xyz = u_xlat16_4.xyz * u_xlat0.xyz + (-unity_FogColor.xyz);
    u_xlat15 = vs_TEXCOORD4;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + unity_FogColor.xyz;
    SV_Target0.xyz = u_xlat0.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "FOG_EXP2" "LIGHTMAP_ON" "LIGHTPROBE_SH" "STEREO_MULTIVIEW_ON" }
"// 9026 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "SHADOWS_SCREEN" }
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
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 unity_FogParams;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD4;
out highp vec3 vs_TEXCOORD1;
out highp vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD5;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out mediump vec4 vs_COLOR0;
vec4 u_xlat0;
vec4 u_xlat1;
mediump vec3 u_xlat16_2;
mediump vec4 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec3 u_xlat5;
vec3 u_xlat6;
float u_xlat7;
float u_xlat11;
float u_xlat12;
vec2 u_xlat13;
vec2 u_xlat17;
float u_xlat18;
float u_xlat19;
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
    u_xlat18 = u_xlat1.z * unity_FogParams.x;
    u_xlat18 = u_xlat18 * (-u_xlat18);
    vs_TEXCOORD4 = exp2(u_xlat18);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat0.xyz;
    u_xlat1.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat1.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat1.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat18 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat18 = inversesqrt(u_xlat18);
    u_xlat1.xyz = vec3(u_xlat18) * u_xlat1.xyz;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
    u_xlat16_2.x = u_xlat1.y * u_xlat1.y;
    u_xlat16_2.x = u_xlat1.x * u_xlat1.x + (-u_xlat16_2.x);
    u_xlat16_3 = u_xlat1.yzzx * u_xlat1.xyzz;
    u_xlat16_4.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_4.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_4.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_2.xyz = unity_SHC.xyz * u_xlat16_2.xxx + u_xlat16_4.xyz;
    u_xlat1.w = 1.0;
    u_xlat16_3.x = dot(unity_SHAr, u_xlat1);
    u_xlat16_3.y = dot(unity_SHAg, u_xlat1);
    u_xlat16_3.z = dot(unity_SHAb, u_xlat1);
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat17.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat17.xy = vec2(1.0, 1.0) / u_xlat17.xy;
    u_xlat5.xy = u_xlat17.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat17.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat17.xy;
    u_xlat6.xz = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat6.xz = u_xlat6.xz * vec2(2.5, 2.5);
    u_xlat6.xz = clamp(u_xlat6.xz, 0.0, 1.0);
    u_xlat17.xy = u_xlat6.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat6.xz;
    u_xlat6.xz = (-u_xlat17.xy) * u_xlat6.xz + vec2(1.0, 1.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat5.xy;
    u_xlat5.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat0.xz = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat19 = dot(u_xlat1.xz, u_xlat5.xy);
    u_xlat5.x = dot(u_xlat5.xy, u_xlat5.xy);
    u_xlat5.x = sqrt(u_xlat5.x);
    u_xlat11 = max(u_xlat5.x, 0.00100000005);
    u_xlat5.x = u_xlat5.x / _DimRoomA.w;
    u_xlat5.xz = u_xlat5.xx + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat19 = u_xlat19 / u_xlat11;
    u_xlat7 = abs(u_xlat1.y) * 1.5 + 0.200000003;
    u_xlat1.x = dot(u_xlat1.xz, u_xlat0.xz);
    u_xlat0.x = dot(u_xlat0.xz, u_xlat0.xz);
    u_xlat0.x = sqrt(u_xlat0.x);
    u_xlat12 = (-u_xlat19) * 2.0 + u_xlat7;
    u_xlat12 = clamp(u_xlat12, 0.0, 1.0);
    u_xlat13.xy = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xz * u_xlat5.xz;
    u_xlat13.xy = (-u_xlat13.xy) * u_xlat5.xy + vec2(1.0, 1.0);
    u_xlat12 = u_xlat12 * u_xlat13.y;
    u_xlat12 = max(u_xlat12, u_xlat13.x);
    u_xlat6.x = u_xlat6.x * u_xlat12;
    u_xlat12 = max(u_xlat0.x, 0.00100000005);
    u_xlat0.x = u_xlat0.x / _DimRoomB.w;
    u_xlat13.xy = u_xlat0.xx + vec2(-0.600000024, -0.949999988);
    u_xlat13.xy = u_xlat13.xy * vec2(5.00000048, 6.66666508);
    u_xlat13.xy = clamp(u_xlat13.xy, 0.0, 1.0);
    u_xlat0.x = u_xlat1.x / u_xlat12;
    u_xlat0.x = (-u_xlat0.x) * 2.0 + u_xlat7;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat1.xy = u_xlat13.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat13.xy = u_xlat13.xy * u_xlat13.xy;
    u_xlat1.xy = (-u_xlat1.xy) * u_xlat13.xy + vec2(1.0, 1.0);
    u_xlat0.x = u_xlat0.x * u_xlat1.y;
    u_xlat0.x = max(u_xlat0.x, u_xlat1.x);
    u_xlat0.x = u_xlat6.z * u_xlat0.x;
    u_xlat0.x = max(u_xlat0.x, u_xlat6.x);
    u_xlat0.x = (-_DimLevel) * u_xlat0.x + 1.0;
    vs_TEXCOORD3.xyz = u_xlat0.xxx * u_xlat16_2.xyz;
    vs_TEXCOORD3.w = u_xlat0.x;
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat0.zzzz + u_xlat1;
    vs_TEXCOORD5 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat0.wwww + u_xlat1;
    vs_TEXCOORD6 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_COLOR0 = in_COLOR0;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 unity_FogColor;
uniform 	mediump vec4 _LightColor0;
uniform 	mediump vec4 _Color;
uniform 	vec4 _Sizes;
uniform 	float _Moss;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _MossTex;
UNITY_LOCATION(2) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(3) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  float vs_TEXCOORD4;
in highp  vec3 vs_TEXCOORD1;
in highp  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD5;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in mediump  vec4 vs_COLOR0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec4 u_xlat1;
mediump vec3 u_xlat16_1;
vec4 u_xlat2;
vec4 u_xlat3;
mediump vec3 u_xlat16_4;
vec2 u_xlat5;
bool u_xlatb5;
mediump float u_xlat16_9;
vec2 u_xlat11;
vec2 u_xlat13;
float u_xlat15;
float u_xlat16;
bool u_xlatb16;
float u_xlat17;
bool u_xlatb17;
void main()
{
    u_xlat0.xyz = vs_TEXCOORD1.xyz / _Sizes.xxx;
    u_xlat1.x = dot(u_xlat0.xz, vec2(0.709999979, 0.529999971));
    u_xlat1.x = sin(u_xlat1.x);
    u_xlat0.w = u_xlat1.x * 0.349999994 + u_xlat0.y;
    u_xlat1 = u_xlat0.xzxw + vec4(0.370000005, 0.370000005, 0.610000014, 0.610000014);
    u_xlat5.x = dot(vs_TEXCOORD2.xyz, vs_TEXCOORD2.xyz);
    u_xlat5.x = inversesqrt(u_xlat5.x);
    u_xlat2.xyz = u_xlat5.xxx * vs_TEXCOORD2.xyz;
    u_xlatb5 = abs(u_xlat2.z)<abs(u_xlat2.x);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat0.zw : u_xlat1.zw;
    u_xlatb17 = 0.75<abs(u_xlat2.y);
    u_xlat1.xy = (bool(u_xlatb17)) ? u_xlat1.xy : u_xlat11.xy;
    u_xlat3.xyz = dFdx(u_xlat0.xwz);
    u_xlat0.xzw = dFdy(u_xlat0.xwz);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat3.zy : u_xlat3.xy;
    u_xlat11.xy = (bool(u_xlatb17)) ? u_xlat3.xz : u_xlat11.xy;
    u_xlat5.xy = (bool(u_xlatb5)) ? u_xlat0.wz : u_xlat0.xz;
    u_xlat0.xy = (bool(u_xlatb17)) ? u_xlat0.xw : u_xlat5.xy;
    u_xlat16_0.xyz = textureGrad(_MainTex, u_xlat1.xy, vec4(u_xlat11.xyxx).xy, vec4(u_xlat0.xyxx).xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_0.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat1.xy = vs_TEXCOORD1.xz / _Sizes.yy;
    u_xlat16_1.xyz = texture(_MossTex, u_xlat1.xy).xyz;
    u_xlat16_9 = dot(u_xlat16_1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat15 = (-u_xlat16_4.x) + u_xlat16_9;
    u_xlat16 = vs_TEXCOORD1.z + vs_TEXCOORD1.x;
    u_xlat3.xy = vec2(u_xlat16) * vec2(0.230000004, 0.129999995);
    u_xlat13.xy = vs_TEXCOORD1.yy * vec2(0.272000015, 0.463999987);
    u_xlat16 = sin(u_xlat13.x);
    u_xlat16 = u_xlat16 * 1.60000002 + u_xlat3.x;
    u_xlat17 = sin(u_xlat3.y);
    u_xlat17 = u_xlat17 * 1.89999998 + u_xlat13.y;
    u_xlat17 = sin(u_xlat17);
    u_xlat16 = sin(u_xlat16);
    u_xlat16 = u_xlat16 * 0.100000001;
    u_xlat3.xy = vec2(u_xlat16) * vec2(u_xlat17) + vec2(0.219999999, -1.86264515e-09);
    u_xlat16 = u_xlat3.y * 1.20000005 + u_xlat2.y;
    u_xlat16_4.x = u_xlat3.x + 0.0299999993;
    u_xlat17 = u_xlat16_4.x * 2.0999999 + 0.449999988;
    u_xlat15 = u_xlat15 * 0.800000012 + u_xlat16;
    u_xlat15 = u_xlat15 + -0.550000012;
    u_xlat15 = u_xlat15 * 4.0;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat16 = u_xlat15 * -2.0 + 3.0;
    u_xlat15 = u_xlat15 * u_xlat15;
    u_xlat15 = u_xlat15 * u_xlat16;
    u_xlat15 = u_xlat15 * _Moss;
    u_xlat3.xyz = u_xlat16_0.xyz * vec3(u_xlat17);
    u_xlat0.xyz = (-u_xlat16_0.xyz) * vec3(u_xlat17) + u_xlat16_1.xyz;
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + u_xlat3.xyz;
    u_xlat0.xyz = u_xlat0.xyz * _Color.xyz;
    u_xlat16_4.xyz = u_xlat0.xyz * vs_COLOR0.xxx;
    u_xlat0 = u_xlat2.yyyy * vs_TEXCOORD7;
    u_xlat0 = vs_TEXCOORD6 * u_xlat2.xxxx + u_xlat0;
    u_xlat0 = vs_TEXCOORD8 * u_xlat2.zzzz + u_xlat0;
    u_xlat1.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat1.xyz = u_xlat1.xxx * _LightColor0.xyz;
    u_xlat2 = vs_TEXCOORD7 * vs_TEXCOORD7;
    u_xlat2 = vs_TEXCOORD6 * vs_TEXCOORD6 + u_xlat2;
    u_xlat2 = vs_TEXCOORD8 * vs_TEXCOORD8 + u_xlat2;
    u_xlat2 = max(u_xlat2, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat3 = inversesqrt(u_xlat2);
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat0 = max(u_xlat0, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat0 = u_xlat0 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat3 = (-u_xlat2) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat3 = max(u_xlat3, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat3 = u_xlat3 * u_xlat3;
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat3 = u_xlat2 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat2.xy = min(u_xlat2.yw, u_xlat2.xz);
    u_xlat16 = min(u_xlat2.y, u_xlat2.x);
    u_xlatb16 = u_xlat16<1.0;
    u_xlat0 = u_xlat0 / u_xlat3;
    u_xlat2.xyz = u_xlat0.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat0.xxx + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[2].xyz * u_xlat0.zzz + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[3].xyz * u_xlat0.www + u_xlat0.xyz;
    u_xlat0.xyz = bool(u_xlatb16) ? u_xlat0.xyz : vec3(0.0, 0.0, 0.0);
    vec3 txVec0 = vec3(vs_TEXCOORD5.xy,vs_TEXCOORD5.z);
    u_xlat15 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat16 = (-_LightShadowData.x) + 1.0;
    u_xlat15 = u_xlat15 * u_xlat16 + _LightShadowData.x;
    u_xlat1.xyz = vec3(u_xlat15) * u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz * vs_TEXCOORD3.www + vs_TEXCOORD3.xyz;
    u_xlat0.xyz = u_xlat0.xyz + u_xlat1.xyz;
    u_xlat0.xyz = u_xlat16_4.xyz * u_xlat0.xyz + (-unity_FogColor.xyz);
    u_xlat15 = vs_TEXCOORD4;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + unity_FogColor.xyz;
    SV_Target0.xyz = u_xlat0.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "SHADOWS_SCREEN" }
"// 9408 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" }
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
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 unity_FogParams;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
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
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD4;
out highp vec3 vs_TEXCOORD1;
out highp vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD5;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out mediump vec4 vs_COLOR0;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec4 u_xlat1;
mediump vec3 u_xlat16_2;
mediump vec4 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec3 u_xlat5;
vec3 u_xlat6;
float u_xlat7;
float u_xlat11;
float u_xlat12;
vec2 u_xlat13;
vec2 u_xlat17;
float u_xlat18;
int u_xlati18;
float u_xlat19;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlati18 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati18 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati18] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati18 + 2)] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati18 + 3)];
    gl_Position = u_xlat1;
    u_xlat18 = u_xlat1.z * unity_FogParams.x;
    u_xlat18 = u_xlat18 * (-u_xlat18);
    vs_TEXCOORD4 = exp2(u_xlat18);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat0.xyz;
    u_xlat1.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat1.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat1.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat18 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat18 = inversesqrt(u_xlat18);
    u_xlat1.xyz = vec3(u_xlat18) * u_xlat1.xyz;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
    u_xlat16_2.x = u_xlat1.y * u_xlat1.y;
    u_xlat16_2.x = u_xlat1.x * u_xlat1.x + (-u_xlat16_2.x);
    u_xlat16_3 = u_xlat1.yzzx * u_xlat1.xyzz;
    u_xlat16_4.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_4.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_4.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_2.xyz = unity_SHC.xyz * u_xlat16_2.xxx + u_xlat16_4.xyz;
    u_xlat1.w = 1.0;
    u_xlat16_3.x = dot(unity_SHAr, u_xlat1);
    u_xlat16_3.y = dot(unity_SHAg, u_xlat1);
    u_xlat16_3.z = dot(unity_SHAb, u_xlat1);
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat17.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat17.xy = vec2(1.0, 1.0) / u_xlat17.xy;
    u_xlat5.xy = u_xlat17.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat17.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat17.xy;
    u_xlat6.xz = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat6.xz = u_xlat6.xz * vec2(2.5, 2.5);
    u_xlat6.xz = clamp(u_xlat6.xz, 0.0, 1.0);
    u_xlat17.xy = u_xlat6.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat6.xz;
    u_xlat6.xz = (-u_xlat17.xy) * u_xlat6.xz + vec2(1.0, 1.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat5.xy;
    u_xlat5.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat0.xz = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat19 = dot(u_xlat1.xz, u_xlat5.xy);
    u_xlat5.x = dot(u_xlat5.xy, u_xlat5.xy);
    u_xlat5.x = sqrt(u_xlat5.x);
    u_xlat11 = max(u_xlat5.x, 0.00100000005);
    u_xlat5.x = u_xlat5.x / _DimRoomA.w;
    u_xlat5.xz = u_xlat5.xx + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat19 = u_xlat19 / u_xlat11;
    u_xlat7 = abs(u_xlat1.y) * 1.5 + 0.200000003;
    u_xlat1.x = dot(u_xlat1.xz, u_xlat0.xz);
    u_xlat0.x = dot(u_xlat0.xz, u_xlat0.xz);
    u_xlat0.x = sqrt(u_xlat0.x);
    u_xlat12 = (-u_xlat19) * 2.0 + u_xlat7;
    u_xlat12 = clamp(u_xlat12, 0.0, 1.0);
    u_xlat13.xy = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xz * u_xlat5.xz;
    u_xlat13.xy = (-u_xlat13.xy) * u_xlat5.xy + vec2(1.0, 1.0);
    u_xlat12 = u_xlat12 * u_xlat13.y;
    u_xlat12 = max(u_xlat12, u_xlat13.x);
    u_xlat6.x = u_xlat6.x * u_xlat12;
    u_xlat12 = max(u_xlat0.x, 0.00100000005);
    u_xlat0.x = u_xlat0.x / _DimRoomB.w;
    u_xlat13.xy = u_xlat0.xx + vec2(-0.600000024, -0.949999988);
    u_xlat13.xy = u_xlat13.xy * vec2(5.00000048, 6.66666508);
    u_xlat13.xy = clamp(u_xlat13.xy, 0.0, 1.0);
    u_xlat0.x = u_xlat1.x / u_xlat12;
    u_xlat0.x = (-u_xlat0.x) * 2.0 + u_xlat7;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat1.xy = u_xlat13.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat13.xy = u_xlat13.xy * u_xlat13.xy;
    u_xlat1.xy = (-u_xlat1.xy) * u_xlat13.xy + vec2(1.0, 1.0);
    u_xlat0.x = u_xlat0.x * u_xlat1.y;
    u_xlat0.x = max(u_xlat0.x, u_xlat1.x);
    u_xlat0.x = u_xlat6.z * u_xlat0.x;
    u_xlat0.x = max(u_xlat0.x, u_xlat6.x);
    u_xlat0.x = (-_DimLevel) * u_xlat0.x + 1.0;
    vs_TEXCOORD3.xyz = u_xlat0.xxx * u_xlat16_2.xyz;
    vs_TEXCOORD3.w = u_xlat0.x;
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat0.zzzz + u_xlat1;
    vs_TEXCOORD5 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat0.wwww + u_xlat1;
    vs_TEXCOORD6 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_COLOR0 = in_COLOR0;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 unity_FogColor;
uniform 	mediump vec4 _LightColor0;
uniform 	mediump vec4 _Color;
uniform 	vec4 _Sizes;
uniform 	float _Moss;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _MossTex;
UNITY_LOCATION(2) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(3) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  float vs_TEXCOORD4;
in highp  vec3 vs_TEXCOORD1;
in highp  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD5;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in mediump  vec4 vs_COLOR0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec4 u_xlat1;
mediump vec3 u_xlat16_1;
vec4 u_xlat2;
vec4 u_xlat3;
mediump vec3 u_xlat16_4;
vec2 u_xlat5;
bool u_xlatb5;
mediump float u_xlat16_9;
vec2 u_xlat11;
vec2 u_xlat13;
float u_xlat15;
float u_xlat16;
bool u_xlatb16;
float u_xlat17;
bool u_xlatb17;
void main()
{
    u_xlat0.xyz = vs_TEXCOORD1.xyz / _Sizes.xxx;
    u_xlat1.x = dot(u_xlat0.xz, vec2(0.709999979, 0.529999971));
    u_xlat1.x = sin(u_xlat1.x);
    u_xlat0.w = u_xlat1.x * 0.349999994 + u_xlat0.y;
    u_xlat1 = u_xlat0.xzxw + vec4(0.370000005, 0.370000005, 0.610000014, 0.610000014);
    u_xlat5.x = dot(vs_TEXCOORD2.xyz, vs_TEXCOORD2.xyz);
    u_xlat5.x = inversesqrt(u_xlat5.x);
    u_xlat2.xyz = u_xlat5.xxx * vs_TEXCOORD2.xyz;
    u_xlatb5 = abs(u_xlat2.z)<abs(u_xlat2.x);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat0.zw : u_xlat1.zw;
    u_xlatb17 = 0.75<abs(u_xlat2.y);
    u_xlat1.xy = (bool(u_xlatb17)) ? u_xlat1.xy : u_xlat11.xy;
    u_xlat3.xyz = dFdx(u_xlat0.xwz);
    u_xlat0.xzw = dFdy(u_xlat0.xwz);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat3.zy : u_xlat3.xy;
    u_xlat11.xy = (bool(u_xlatb17)) ? u_xlat3.xz : u_xlat11.xy;
    u_xlat5.xy = (bool(u_xlatb5)) ? u_xlat0.wz : u_xlat0.xz;
    u_xlat0.xy = (bool(u_xlatb17)) ? u_xlat0.xw : u_xlat5.xy;
    u_xlat16_0.xyz = textureGrad(_MainTex, u_xlat1.xy, vec4(u_xlat11.xyxx).xy, vec4(u_xlat0.xyxx).xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_0.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat1.xy = vs_TEXCOORD1.xz / _Sizes.yy;
    u_xlat16_1.xyz = texture(_MossTex, u_xlat1.xy).xyz;
    u_xlat16_9 = dot(u_xlat16_1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat15 = (-u_xlat16_4.x) + u_xlat16_9;
    u_xlat16 = vs_TEXCOORD1.z + vs_TEXCOORD1.x;
    u_xlat3.xy = vec2(u_xlat16) * vec2(0.230000004, 0.129999995);
    u_xlat13.xy = vs_TEXCOORD1.yy * vec2(0.272000015, 0.463999987);
    u_xlat16 = sin(u_xlat13.x);
    u_xlat16 = u_xlat16 * 1.60000002 + u_xlat3.x;
    u_xlat17 = sin(u_xlat3.y);
    u_xlat17 = u_xlat17 * 1.89999998 + u_xlat13.y;
    u_xlat17 = sin(u_xlat17);
    u_xlat16 = sin(u_xlat16);
    u_xlat16 = u_xlat16 * 0.100000001;
    u_xlat3.xy = vec2(u_xlat16) * vec2(u_xlat17) + vec2(0.219999999, -1.86264515e-09);
    u_xlat16 = u_xlat3.y * 1.20000005 + u_xlat2.y;
    u_xlat16_4.x = u_xlat3.x + 0.0299999993;
    u_xlat17 = u_xlat16_4.x * 2.0999999 + 0.449999988;
    u_xlat15 = u_xlat15 * 0.800000012 + u_xlat16;
    u_xlat15 = u_xlat15 + -0.550000012;
    u_xlat15 = u_xlat15 * 4.0;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat16 = u_xlat15 * -2.0 + 3.0;
    u_xlat15 = u_xlat15 * u_xlat15;
    u_xlat15 = u_xlat15 * u_xlat16;
    u_xlat15 = u_xlat15 * _Moss;
    u_xlat3.xyz = u_xlat16_0.xyz * vec3(u_xlat17);
    u_xlat0.xyz = (-u_xlat16_0.xyz) * vec3(u_xlat17) + u_xlat16_1.xyz;
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + u_xlat3.xyz;
    u_xlat0.xyz = u_xlat0.xyz * _Color.xyz;
    u_xlat16_4.xyz = u_xlat0.xyz * vs_COLOR0.xxx;
    u_xlat0 = u_xlat2.yyyy * vs_TEXCOORD7;
    u_xlat0 = vs_TEXCOORD6 * u_xlat2.xxxx + u_xlat0;
    u_xlat0 = vs_TEXCOORD8 * u_xlat2.zzzz + u_xlat0;
    u_xlat1.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat1.xyz = u_xlat1.xxx * _LightColor0.xyz;
    u_xlat2 = vs_TEXCOORD7 * vs_TEXCOORD7;
    u_xlat2 = vs_TEXCOORD6 * vs_TEXCOORD6 + u_xlat2;
    u_xlat2 = vs_TEXCOORD8 * vs_TEXCOORD8 + u_xlat2;
    u_xlat2 = max(u_xlat2, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat3 = inversesqrt(u_xlat2);
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat0 = max(u_xlat0, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat0 = u_xlat0 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat3 = (-u_xlat2) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat3 = max(u_xlat3, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat3 = u_xlat3 * u_xlat3;
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat3 = u_xlat2 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat2.xy = min(u_xlat2.yw, u_xlat2.xz);
    u_xlat16 = min(u_xlat2.y, u_xlat2.x);
    u_xlatb16 = u_xlat16<1.0;
    u_xlat0 = u_xlat0 / u_xlat3;
    u_xlat2.xyz = u_xlat0.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat0.xxx + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[2].xyz * u_xlat0.zzz + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[3].xyz * u_xlat0.www + u_xlat0.xyz;
    u_xlat0.xyz = bool(u_xlatb16) ? u_xlat0.xyz : vec3(0.0, 0.0, 0.0);
    vec3 txVec0 = vec3(vs_TEXCOORD5.xy,vs_TEXCOORD5.z);
    u_xlat15 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat16 = (-_LightShadowData.x) + 1.0;
    u_xlat15 = u_xlat15 * u_xlat16 + _LightShadowData.x;
    u_xlat1.xyz = vec3(u_xlat15) * u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz * vs_TEXCOORD3.www + vs_TEXCOORD3.xyz;
    u_xlat0.xyz = u_xlat0.xyz + u_xlat1.xyz;
    u_xlat0.xyz = u_xlat16_4.xyz * u_xlat0.xyz + (-unity_FogColor.xyz);
    u_xlat15 = vs_TEXCOORD4;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + unity_FogColor.xyz;
    SV_Target0.xyz = u_xlat0.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" }
"// 9811 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "LIGHTPROBE_SH" "SHADOWS_SCREEN" }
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
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 unity_FogParams;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD4;
out highp vec3 vs_TEXCOORD1;
out highp vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD5;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out mediump vec4 vs_COLOR0;
vec4 u_xlat0;
vec4 u_xlat1;
mediump vec3 u_xlat16_2;
mediump vec4 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec3 u_xlat5;
vec3 u_xlat6;
float u_xlat7;
float u_xlat11;
float u_xlat12;
vec2 u_xlat13;
vec2 u_xlat17;
float u_xlat18;
float u_xlat19;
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
    u_xlat18 = u_xlat1.z * unity_FogParams.x;
    u_xlat18 = u_xlat18 * (-u_xlat18);
    vs_TEXCOORD4 = exp2(u_xlat18);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat0.xyz;
    u_xlat1.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat1.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat1.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat18 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat18 = inversesqrt(u_xlat18);
    u_xlat1.xyz = vec3(u_xlat18) * u_xlat1.xyz;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
    u_xlat16_2.x = u_xlat1.y * u_xlat1.y;
    u_xlat16_2.x = u_xlat1.x * u_xlat1.x + (-u_xlat16_2.x);
    u_xlat16_3 = u_xlat1.yzzx * u_xlat1.xyzz;
    u_xlat16_4.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_4.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_4.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_2.xyz = unity_SHC.xyz * u_xlat16_2.xxx + u_xlat16_4.xyz;
    u_xlat1.w = 1.0;
    u_xlat16_3.x = dot(unity_SHAr, u_xlat1);
    u_xlat16_3.y = dot(unity_SHAg, u_xlat1);
    u_xlat16_3.z = dot(unity_SHAb, u_xlat1);
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat17.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat17.xy = vec2(1.0, 1.0) / u_xlat17.xy;
    u_xlat5.xy = u_xlat17.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat17.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat17.xy;
    u_xlat6.xz = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat6.xz = u_xlat6.xz * vec2(2.5, 2.5);
    u_xlat6.xz = clamp(u_xlat6.xz, 0.0, 1.0);
    u_xlat17.xy = u_xlat6.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat6.xz;
    u_xlat6.xz = (-u_xlat17.xy) * u_xlat6.xz + vec2(1.0, 1.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat5.xy;
    u_xlat5.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat0.xz = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat19 = dot(u_xlat1.xz, u_xlat5.xy);
    u_xlat5.x = dot(u_xlat5.xy, u_xlat5.xy);
    u_xlat5.x = sqrt(u_xlat5.x);
    u_xlat11 = max(u_xlat5.x, 0.00100000005);
    u_xlat5.x = u_xlat5.x / _DimRoomA.w;
    u_xlat5.xz = u_xlat5.xx + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat19 = u_xlat19 / u_xlat11;
    u_xlat7 = abs(u_xlat1.y) * 1.5 + 0.200000003;
    u_xlat1.x = dot(u_xlat1.xz, u_xlat0.xz);
    u_xlat0.x = dot(u_xlat0.xz, u_xlat0.xz);
    u_xlat0.x = sqrt(u_xlat0.x);
    u_xlat12 = (-u_xlat19) * 2.0 + u_xlat7;
    u_xlat12 = clamp(u_xlat12, 0.0, 1.0);
    u_xlat13.xy = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xz * u_xlat5.xz;
    u_xlat13.xy = (-u_xlat13.xy) * u_xlat5.xy + vec2(1.0, 1.0);
    u_xlat12 = u_xlat12 * u_xlat13.y;
    u_xlat12 = max(u_xlat12, u_xlat13.x);
    u_xlat6.x = u_xlat6.x * u_xlat12;
    u_xlat12 = max(u_xlat0.x, 0.00100000005);
    u_xlat0.x = u_xlat0.x / _DimRoomB.w;
    u_xlat13.xy = u_xlat0.xx + vec2(-0.600000024, -0.949999988);
    u_xlat13.xy = u_xlat13.xy * vec2(5.00000048, 6.66666508);
    u_xlat13.xy = clamp(u_xlat13.xy, 0.0, 1.0);
    u_xlat0.x = u_xlat1.x / u_xlat12;
    u_xlat0.x = (-u_xlat0.x) * 2.0 + u_xlat7;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat1.xy = u_xlat13.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat13.xy = u_xlat13.xy * u_xlat13.xy;
    u_xlat1.xy = (-u_xlat1.xy) * u_xlat13.xy + vec2(1.0, 1.0);
    u_xlat0.x = u_xlat0.x * u_xlat1.y;
    u_xlat0.x = max(u_xlat0.x, u_xlat1.x);
    u_xlat0.x = u_xlat6.z * u_xlat0.x;
    u_xlat0.x = max(u_xlat0.x, u_xlat6.x);
    u_xlat0.x = (-_DimLevel) * u_xlat0.x + 1.0;
    vs_TEXCOORD3.xyz = u_xlat0.xxx * u_xlat16_2.xyz;
    vs_TEXCOORD3.w = u_xlat0.x;
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat0.zzzz + u_xlat1;
    vs_TEXCOORD5 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat0.wwww + u_xlat1;
    vs_TEXCOORD6 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_COLOR0 = in_COLOR0;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 unity_FogColor;
uniform 	mediump vec4 _LightColor0;
uniform 	mediump vec4 _Color;
uniform 	vec4 _Sizes;
uniform 	float _Moss;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _MossTex;
UNITY_LOCATION(2) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(3) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  float vs_TEXCOORD4;
in highp  vec3 vs_TEXCOORD1;
in highp  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD5;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in mediump  vec4 vs_COLOR0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec4 u_xlat1;
mediump vec3 u_xlat16_1;
vec4 u_xlat2;
vec4 u_xlat3;
mediump vec3 u_xlat16_4;
vec2 u_xlat5;
bool u_xlatb5;
mediump float u_xlat16_9;
vec2 u_xlat11;
vec2 u_xlat13;
float u_xlat15;
float u_xlat16;
bool u_xlatb16;
float u_xlat17;
bool u_xlatb17;
void main()
{
    u_xlat0.xyz = vs_TEXCOORD1.xyz / _Sizes.xxx;
    u_xlat1.x = dot(u_xlat0.xz, vec2(0.709999979, 0.529999971));
    u_xlat1.x = sin(u_xlat1.x);
    u_xlat0.w = u_xlat1.x * 0.349999994 + u_xlat0.y;
    u_xlat1 = u_xlat0.xzxw + vec4(0.370000005, 0.370000005, 0.610000014, 0.610000014);
    u_xlat5.x = dot(vs_TEXCOORD2.xyz, vs_TEXCOORD2.xyz);
    u_xlat5.x = inversesqrt(u_xlat5.x);
    u_xlat2.xyz = u_xlat5.xxx * vs_TEXCOORD2.xyz;
    u_xlatb5 = abs(u_xlat2.z)<abs(u_xlat2.x);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat0.zw : u_xlat1.zw;
    u_xlatb17 = 0.75<abs(u_xlat2.y);
    u_xlat1.xy = (bool(u_xlatb17)) ? u_xlat1.xy : u_xlat11.xy;
    u_xlat3.xyz = dFdx(u_xlat0.xwz);
    u_xlat0.xzw = dFdy(u_xlat0.xwz);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat3.zy : u_xlat3.xy;
    u_xlat11.xy = (bool(u_xlatb17)) ? u_xlat3.xz : u_xlat11.xy;
    u_xlat5.xy = (bool(u_xlatb5)) ? u_xlat0.wz : u_xlat0.xz;
    u_xlat0.xy = (bool(u_xlatb17)) ? u_xlat0.xw : u_xlat5.xy;
    u_xlat16_0.xyz = textureGrad(_MainTex, u_xlat1.xy, vec4(u_xlat11.xyxx).xy, vec4(u_xlat0.xyxx).xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_0.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat1.xy = vs_TEXCOORD1.xz / _Sizes.yy;
    u_xlat16_1.xyz = texture(_MossTex, u_xlat1.xy).xyz;
    u_xlat16_9 = dot(u_xlat16_1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat15 = (-u_xlat16_4.x) + u_xlat16_9;
    u_xlat16 = vs_TEXCOORD1.z + vs_TEXCOORD1.x;
    u_xlat3.xy = vec2(u_xlat16) * vec2(0.230000004, 0.129999995);
    u_xlat13.xy = vs_TEXCOORD1.yy * vec2(0.272000015, 0.463999987);
    u_xlat16 = sin(u_xlat13.x);
    u_xlat16 = u_xlat16 * 1.60000002 + u_xlat3.x;
    u_xlat17 = sin(u_xlat3.y);
    u_xlat17 = u_xlat17 * 1.89999998 + u_xlat13.y;
    u_xlat17 = sin(u_xlat17);
    u_xlat16 = sin(u_xlat16);
    u_xlat16 = u_xlat16 * 0.100000001;
    u_xlat3.xy = vec2(u_xlat16) * vec2(u_xlat17) + vec2(0.219999999, -1.86264515e-09);
    u_xlat16 = u_xlat3.y * 1.20000005 + u_xlat2.y;
    u_xlat16_4.x = u_xlat3.x + 0.0299999993;
    u_xlat17 = u_xlat16_4.x * 2.0999999 + 0.449999988;
    u_xlat15 = u_xlat15 * 0.800000012 + u_xlat16;
    u_xlat15 = u_xlat15 + -0.550000012;
    u_xlat15 = u_xlat15 * 4.0;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat16 = u_xlat15 * -2.0 + 3.0;
    u_xlat15 = u_xlat15 * u_xlat15;
    u_xlat15 = u_xlat15 * u_xlat16;
    u_xlat15 = u_xlat15 * _Moss;
    u_xlat3.xyz = u_xlat16_0.xyz * vec3(u_xlat17);
    u_xlat0.xyz = (-u_xlat16_0.xyz) * vec3(u_xlat17) + u_xlat16_1.xyz;
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + u_xlat3.xyz;
    u_xlat0.xyz = u_xlat0.xyz * _Color.xyz;
    u_xlat16_4.xyz = u_xlat0.xyz * vs_COLOR0.xxx;
    u_xlat0 = u_xlat2.yyyy * vs_TEXCOORD7;
    u_xlat0 = vs_TEXCOORD6 * u_xlat2.xxxx + u_xlat0;
    u_xlat0 = vs_TEXCOORD8 * u_xlat2.zzzz + u_xlat0;
    u_xlat1.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat1.xyz = u_xlat1.xxx * _LightColor0.xyz;
    u_xlat2 = vs_TEXCOORD7 * vs_TEXCOORD7;
    u_xlat2 = vs_TEXCOORD6 * vs_TEXCOORD6 + u_xlat2;
    u_xlat2 = vs_TEXCOORD8 * vs_TEXCOORD8 + u_xlat2;
    u_xlat2 = max(u_xlat2, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat3 = inversesqrt(u_xlat2);
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat0 = max(u_xlat0, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat0 = u_xlat0 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat3 = (-u_xlat2) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat3 = max(u_xlat3, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat3 = u_xlat3 * u_xlat3;
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat3 = u_xlat2 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat2.xy = min(u_xlat2.yw, u_xlat2.xz);
    u_xlat16 = min(u_xlat2.y, u_xlat2.x);
    u_xlatb16 = u_xlat16<1.0;
    u_xlat0 = u_xlat0 / u_xlat3;
    u_xlat2.xyz = u_xlat0.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat0.xxx + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[2].xyz * u_xlat0.zzz + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[3].xyz * u_xlat0.www + u_xlat0.xyz;
    u_xlat0.xyz = bool(u_xlatb16) ? u_xlat0.xyz : vec3(0.0, 0.0, 0.0);
    vec3 txVec0 = vec3(vs_TEXCOORD5.xy,vs_TEXCOORD5.z);
    u_xlat15 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat16 = (-_LightShadowData.x) + 1.0;
    u_xlat15 = u_xlat15 * u_xlat16 + _LightShadowData.x;
    u_xlat1.xyz = vec3(u_xlat15) * u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz * vs_TEXCOORD3.www + vs_TEXCOORD3.xyz;
    u_xlat0.xyz = u_xlat0.xyz + u_xlat1.xyz;
    u_xlat0.xyz = u_xlat16_4.xyz * u_xlat0.xyz + (-unity_FogColor.xyz);
    u_xlat15 = vs_TEXCOORD4;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + unity_FogColor.xyz;
    SV_Target0.xyz = u_xlat0.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "LIGHTPROBE_SH" "SHADOWS_SCREEN" }
"// 9408 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "LIGHTPROBE_SH" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" }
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
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 unity_FogParams;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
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
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD4;
out highp vec3 vs_TEXCOORD1;
out highp vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD5;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out mediump vec4 vs_COLOR0;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec4 u_xlat1;
mediump vec3 u_xlat16_2;
mediump vec4 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec3 u_xlat5;
vec3 u_xlat6;
float u_xlat7;
float u_xlat11;
float u_xlat12;
vec2 u_xlat13;
vec2 u_xlat17;
float u_xlat18;
int u_xlati18;
float u_xlat19;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlati18 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati18 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati18] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati18 + 2)] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati18 + 3)];
    gl_Position = u_xlat1;
    u_xlat18 = u_xlat1.z * unity_FogParams.x;
    u_xlat18 = u_xlat18 * (-u_xlat18);
    vs_TEXCOORD4 = exp2(u_xlat18);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat0.xyz;
    u_xlat1.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat1.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat1.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat18 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat18 = inversesqrt(u_xlat18);
    u_xlat1.xyz = vec3(u_xlat18) * u_xlat1.xyz;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
    u_xlat16_2.x = u_xlat1.y * u_xlat1.y;
    u_xlat16_2.x = u_xlat1.x * u_xlat1.x + (-u_xlat16_2.x);
    u_xlat16_3 = u_xlat1.yzzx * u_xlat1.xyzz;
    u_xlat16_4.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_4.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_4.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_2.xyz = unity_SHC.xyz * u_xlat16_2.xxx + u_xlat16_4.xyz;
    u_xlat1.w = 1.0;
    u_xlat16_3.x = dot(unity_SHAr, u_xlat1);
    u_xlat16_3.y = dot(unity_SHAg, u_xlat1);
    u_xlat16_3.z = dot(unity_SHAb, u_xlat1);
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat17.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat17.xy = vec2(1.0, 1.0) / u_xlat17.xy;
    u_xlat5.xy = u_xlat17.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat17.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat17.xy;
    u_xlat6.xz = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat6.xz = u_xlat6.xz * vec2(2.5, 2.5);
    u_xlat6.xz = clamp(u_xlat6.xz, 0.0, 1.0);
    u_xlat17.xy = u_xlat6.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat6.xz;
    u_xlat6.xz = (-u_xlat17.xy) * u_xlat6.xz + vec2(1.0, 1.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat5.xy;
    u_xlat5.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat0.xz = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat19 = dot(u_xlat1.xz, u_xlat5.xy);
    u_xlat5.x = dot(u_xlat5.xy, u_xlat5.xy);
    u_xlat5.x = sqrt(u_xlat5.x);
    u_xlat11 = max(u_xlat5.x, 0.00100000005);
    u_xlat5.x = u_xlat5.x / _DimRoomA.w;
    u_xlat5.xz = u_xlat5.xx + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat19 = u_xlat19 / u_xlat11;
    u_xlat7 = abs(u_xlat1.y) * 1.5 + 0.200000003;
    u_xlat1.x = dot(u_xlat1.xz, u_xlat0.xz);
    u_xlat0.x = dot(u_xlat0.xz, u_xlat0.xz);
    u_xlat0.x = sqrt(u_xlat0.x);
    u_xlat12 = (-u_xlat19) * 2.0 + u_xlat7;
    u_xlat12 = clamp(u_xlat12, 0.0, 1.0);
    u_xlat13.xy = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xz * u_xlat5.xz;
    u_xlat13.xy = (-u_xlat13.xy) * u_xlat5.xy + vec2(1.0, 1.0);
    u_xlat12 = u_xlat12 * u_xlat13.y;
    u_xlat12 = max(u_xlat12, u_xlat13.x);
    u_xlat6.x = u_xlat6.x * u_xlat12;
    u_xlat12 = max(u_xlat0.x, 0.00100000005);
    u_xlat0.x = u_xlat0.x / _DimRoomB.w;
    u_xlat13.xy = u_xlat0.xx + vec2(-0.600000024, -0.949999988);
    u_xlat13.xy = u_xlat13.xy * vec2(5.00000048, 6.66666508);
    u_xlat13.xy = clamp(u_xlat13.xy, 0.0, 1.0);
    u_xlat0.x = u_xlat1.x / u_xlat12;
    u_xlat0.x = (-u_xlat0.x) * 2.0 + u_xlat7;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat1.xy = u_xlat13.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat13.xy = u_xlat13.xy * u_xlat13.xy;
    u_xlat1.xy = (-u_xlat1.xy) * u_xlat13.xy + vec2(1.0, 1.0);
    u_xlat0.x = u_xlat0.x * u_xlat1.y;
    u_xlat0.x = max(u_xlat0.x, u_xlat1.x);
    u_xlat0.x = u_xlat6.z * u_xlat0.x;
    u_xlat0.x = max(u_xlat0.x, u_xlat6.x);
    u_xlat0.x = (-_DimLevel) * u_xlat0.x + 1.0;
    vs_TEXCOORD3.xyz = u_xlat0.xxx * u_xlat16_2.xyz;
    vs_TEXCOORD3.w = u_xlat0.x;
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat0.zzzz + u_xlat1;
    vs_TEXCOORD5 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat0.wwww + u_xlat1;
    vs_TEXCOORD6 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_COLOR0 = in_COLOR0;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 unity_FogColor;
uniform 	mediump vec4 _LightColor0;
uniform 	mediump vec4 _Color;
uniform 	vec4 _Sizes;
uniform 	float _Moss;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _MossTex;
UNITY_LOCATION(2) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(3) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  float vs_TEXCOORD4;
in highp  vec3 vs_TEXCOORD1;
in highp  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD5;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in mediump  vec4 vs_COLOR0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec4 u_xlat1;
mediump vec3 u_xlat16_1;
vec4 u_xlat2;
vec4 u_xlat3;
mediump vec3 u_xlat16_4;
vec2 u_xlat5;
bool u_xlatb5;
mediump float u_xlat16_9;
vec2 u_xlat11;
vec2 u_xlat13;
float u_xlat15;
float u_xlat16;
bool u_xlatb16;
float u_xlat17;
bool u_xlatb17;
void main()
{
    u_xlat0.xyz = vs_TEXCOORD1.xyz / _Sizes.xxx;
    u_xlat1.x = dot(u_xlat0.xz, vec2(0.709999979, 0.529999971));
    u_xlat1.x = sin(u_xlat1.x);
    u_xlat0.w = u_xlat1.x * 0.349999994 + u_xlat0.y;
    u_xlat1 = u_xlat0.xzxw + vec4(0.370000005, 0.370000005, 0.610000014, 0.610000014);
    u_xlat5.x = dot(vs_TEXCOORD2.xyz, vs_TEXCOORD2.xyz);
    u_xlat5.x = inversesqrt(u_xlat5.x);
    u_xlat2.xyz = u_xlat5.xxx * vs_TEXCOORD2.xyz;
    u_xlatb5 = abs(u_xlat2.z)<abs(u_xlat2.x);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat0.zw : u_xlat1.zw;
    u_xlatb17 = 0.75<abs(u_xlat2.y);
    u_xlat1.xy = (bool(u_xlatb17)) ? u_xlat1.xy : u_xlat11.xy;
    u_xlat3.xyz = dFdx(u_xlat0.xwz);
    u_xlat0.xzw = dFdy(u_xlat0.xwz);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat3.zy : u_xlat3.xy;
    u_xlat11.xy = (bool(u_xlatb17)) ? u_xlat3.xz : u_xlat11.xy;
    u_xlat5.xy = (bool(u_xlatb5)) ? u_xlat0.wz : u_xlat0.xz;
    u_xlat0.xy = (bool(u_xlatb17)) ? u_xlat0.xw : u_xlat5.xy;
    u_xlat16_0.xyz = textureGrad(_MainTex, u_xlat1.xy, vec4(u_xlat11.xyxx).xy, vec4(u_xlat0.xyxx).xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_0.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat1.xy = vs_TEXCOORD1.xz / _Sizes.yy;
    u_xlat16_1.xyz = texture(_MossTex, u_xlat1.xy).xyz;
    u_xlat16_9 = dot(u_xlat16_1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat15 = (-u_xlat16_4.x) + u_xlat16_9;
    u_xlat16 = vs_TEXCOORD1.z + vs_TEXCOORD1.x;
    u_xlat3.xy = vec2(u_xlat16) * vec2(0.230000004, 0.129999995);
    u_xlat13.xy = vs_TEXCOORD1.yy * vec2(0.272000015, 0.463999987);
    u_xlat16 = sin(u_xlat13.x);
    u_xlat16 = u_xlat16 * 1.60000002 + u_xlat3.x;
    u_xlat17 = sin(u_xlat3.y);
    u_xlat17 = u_xlat17 * 1.89999998 + u_xlat13.y;
    u_xlat17 = sin(u_xlat17);
    u_xlat16 = sin(u_xlat16);
    u_xlat16 = u_xlat16 * 0.100000001;
    u_xlat3.xy = vec2(u_xlat16) * vec2(u_xlat17) + vec2(0.219999999, -1.86264515e-09);
    u_xlat16 = u_xlat3.y * 1.20000005 + u_xlat2.y;
    u_xlat16_4.x = u_xlat3.x + 0.0299999993;
    u_xlat17 = u_xlat16_4.x * 2.0999999 + 0.449999988;
    u_xlat15 = u_xlat15 * 0.800000012 + u_xlat16;
    u_xlat15 = u_xlat15 + -0.550000012;
    u_xlat15 = u_xlat15 * 4.0;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat16 = u_xlat15 * -2.0 + 3.0;
    u_xlat15 = u_xlat15 * u_xlat15;
    u_xlat15 = u_xlat15 * u_xlat16;
    u_xlat15 = u_xlat15 * _Moss;
    u_xlat3.xyz = u_xlat16_0.xyz * vec3(u_xlat17);
    u_xlat0.xyz = (-u_xlat16_0.xyz) * vec3(u_xlat17) + u_xlat16_1.xyz;
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + u_xlat3.xyz;
    u_xlat0.xyz = u_xlat0.xyz * _Color.xyz;
    u_xlat16_4.xyz = u_xlat0.xyz * vs_COLOR0.xxx;
    u_xlat0 = u_xlat2.yyyy * vs_TEXCOORD7;
    u_xlat0 = vs_TEXCOORD6 * u_xlat2.xxxx + u_xlat0;
    u_xlat0 = vs_TEXCOORD8 * u_xlat2.zzzz + u_xlat0;
    u_xlat1.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat1.xyz = u_xlat1.xxx * _LightColor0.xyz;
    u_xlat2 = vs_TEXCOORD7 * vs_TEXCOORD7;
    u_xlat2 = vs_TEXCOORD6 * vs_TEXCOORD6 + u_xlat2;
    u_xlat2 = vs_TEXCOORD8 * vs_TEXCOORD8 + u_xlat2;
    u_xlat2 = max(u_xlat2, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat3 = inversesqrt(u_xlat2);
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat0 = max(u_xlat0, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat0 = u_xlat0 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat3 = (-u_xlat2) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat3 = max(u_xlat3, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat3 = u_xlat3 * u_xlat3;
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat3 = u_xlat2 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat2.xy = min(u_xlat2.yw, u_xlat2.xz);
    u_xlat16 = min(u_xlat2.y, u_xlat2.x);
    u_xlatb16 = u_xlat16<1.0;
    u_xlat0 = u_xlat0 / u_xlat3;
    u_xlat2.xyz = u_xlat0.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat0.xxx + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[2].xyz * u_xlat0.zzz + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[3].xyz * u_xlat0.www + u_xlat0.xyz;
    u_xlat0.xyz = bool(u_xlatb16) ? u_xlat0.xyz : vec3(0.0, 0.0, 0.0);
    vec3 txVec0 = vec3(vs_TEXCOORD5.xy,vs_TEXCOORD5.z);
    u_xlat15 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat16 = (-_LightShadowData.x) + 1.0;
    u_xlat15 = u_xlat15 * u_xlat16 + _LightShadowData.x;
    u_xlat1.xyz = vec3(u_xlat15) * u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz * vs_TEXCOORD3.www + vs_TEXCOORD3.xyz;
    u_xlat0.xyz = u_xlat0.xyz + u_xlat1.xyz;
    u_xlat0.xyz = u_xlat16_4.xyz * u_xlat0.xyz + (-unity_FogColor.xyz);
    u_xlat15 = vs_TEXCOORD4;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + unity_FogColor.xyz;
    SV_Target0.xyz = u_xlat0.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "LIGHTPROBE_SH" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" }
"// 9811 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "FOG_EXP2" "LIGHTMAP_ON" "SHADOWS_SCREEN" }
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
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 unity_FogParams;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD4;
out highp vec3 vs_TEXCOORD1;
out highp vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD5;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out mediump vec4 vs_COLOR0;
vec4 u_xlat0;
vec4 u_xlat1;
mediump vec3 u_xlat16_2;
mediump vec4 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec3 u_xlat5;
vec3 u_xlat6;
float u_xlat7;
float u_xlat11;
float u_xlat12;
vec2 u_xlat13;
vec2 u_xlat17;
float u_xlat18;
float u_xlat19;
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
    u_xlat18 = u_xlat1.z * unity_FogParams.x;
    u_xlat18 = u_xlat18 * (-u_xlat18);
    vs_TEXCOORD4 = exp2(u_xlat18);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat0.xyz;
    u_xlat1.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat1.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat1.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat18 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat18 = inversesqrt(u_xlat18);
    u_xlat1.xyz = vec3(u_xlat18) * u_xlat1.xyz;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
    u_xlat16_2.x = u_xlat1.y * u_xlat1.y;
    u_xlat16_2.x = u_xlat1.x * u_xlat1.x + (-u_xlat16_2.x);
    u_xlat16_3 = u_xlat1.yzzx * u_xlat1.xyzz;
    u_xlat16_4.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_4.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_4.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_2.xyz = unity_SHC.xyz * u_xlat16_2.xxx + u_xlat16_4.xyz;
    u_xlat1.w = 1.0;
    u_xlat16_3.x = dot(unity_SHAr, u_xlat1);
    u_xlat16_3.y = dot(unity_SHAg, u_xlat1);
    u_xlat16_3.z = dot(unity_SHAb, u_xlat1);
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat17.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat17.xy = vec2(1.0, 1.0) / u_xlat17.xy;
    u_xlat5.xy = u_xlat17.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat17.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat17.xy;
    u_xlat6.xz = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat6.xz = u_xlat6.xz * vec2(2.5, 2.5);
    u_xlat6.xz = clamp(u_xlat6.xz, 0.0, 1.0);
    u_xlat17.xy = u_xlat6.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat6.xz;
    u_xlat6.xz = (-u_xlat17.xy) * u_xlat6.xz + vec2(1.0, 1.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat5.xy;
    u_xlat5.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat0.xz = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat19 = dot(u_xlat1.xz, u_xlat5.xy);
    u_xlat5.x = dot(u_xlat5.xy, u_xlat5.xy);
    u_xlat5.x = sqrt(u_xlat5.x);
    u_xlat11 = max(u_xlat5.x, 0.00100000005);
    u_xlat5.x = u_xlat5.x / _DimRoomA.w;
    u_xlat5.xz = u_xlat5.xx + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat19 = u_xlat19 / u_xlat11;
    u_xlat7 = abs(u_xlat1.y) * 1.5 + 0.200000003;
    u_xlat1.x = dot(u_xlat1.xz, u_xlat0.xz);
    u_xlat0.x = dot(u_xlat0.xz, u_xlat0.xz);
    u_xlat0.x = sqrt(u_xlat0.x);
    u_xlat12 = (-u_xlat19) * 2.0 + u_xlat7;
    u_xlat12 = clamp(u_xlat12, 0.0, 1.0);
    u_xlat13.xy = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xz * u_xlat5.xz;
    u_xlat13.xy = (-u_xlat13.xy) * u_xlat5.xy + vec2(1.0, 1.0);
    u_xlat12 = u_xlat12 * u_xlat13.y;
    u_xlat12 = max(u_xlat12, u_xlat13.x);
    u_xlat6.x = u_xlat6.x * u_xlat12;
    u_xlat12 = max(u_xlat0.x, 0.00100000005);
    u_xlat0.x = u_xlat0.x / _DimRoomB.w;
    u_xlat13.xy = u_xlat0.xx + vec2(-0.600000024, -0.949999988);
    u_xlat13.xy = u_xlat13.xy * vec2(5.00000048, 6.66666508);
    u_xlat13.xy = clamp(u_xlat13.xy, 0.0, 1.0);
    u_xlat0.x = u_xlat1.x / u_xlat12;
    u_xlat0.x = (-u_xlat0.x) * 2.0 + u_xlat7;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat1.xy = u_xlat13.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat13.xy = u_xlat13.xy * u_xlat13.xy;
    u_xlat1.xy = (-u_xlat1.xy) * u_xlat13.xy + vec2(1.0, 1.0);
    u_xlat0.x = u_xlat0.x * u_xlat1.y;
    u_xlat0.x = max(u_xlat0.x, u_xlat1.x);
    u_xlat0.x = u_xlat6.z * u_xlat0.x;
    u_xlat0.x = max(u_xlat0.x, u_xlat6.x);
    u_xlat0.x = (-_DimLevel) * u_xlat0.x + 1.0;
    vs_TEXCOORD3.xyz = u_xlat0.xxx * u_xlat16_2.xyz;
    vs_TEXCOORD3.w = u_xlat0.x;
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat0.zzzz + u_xlat1;
    vs_TEXCOORD5 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat0.wwww + u_xlat1;
    vs_TEXCOORD6 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_COLOR0 = in_COLOR0;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 unity_FogColor;
uniform 	mediump vec4 _LightColor0;
uniform 	mediump vec4 _Color;
uniform 	vec4 _Sizes;
uniform 	float _Moss;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _MossTex;
UNITY_LOCATION(2) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(3) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  float vs_TEXCOORD4;
in highp  vec3 vs_TEXCOORD1;
in highp  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD5;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in mediump  vec4 vs_COLOR0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec4 u_xlat1;
mediump vec3 u_xlat16_1;
vec4 u_xlat2;
vec4 u_xlat3;
mediump vec3 u_xlat16_4;
vec2 u_xlat5;
bool u_xlatb5;
mediump float u_xlat16_9;
vec2 u_xlat11;
vec2 u_xlat13;
float u_xlat15;
float u_xlat16;
bool u_xlatb16;
float u_xlat17;
bool u_xlatb17;
void main()
{
    u_xlat0.xyz = vs_TEXCOORD1.xyz / _Sizes.xxx;
    u_xlat1.x = dot(u_xlat0.xz, vec2(0.709999979, 0.529999971));
    u_xlat1.x = sin(u_xlat1.x);
    u_xlat0.w = u_xlat1.x * 0.349999994 + u_xlat0.y;
    u_xlat1 = u_xlat0.xzxw + vec4(0.370000005, 0.370000005, 0.610000014, 0.610000014);
    u_xlat5.x = dot(vs_TEXCOORD2.xyz, vs_TEXCOORD2.xyz);
    u_xlat5.x = inversesqrt(u_xlat5.x);
    u_xlat2.xyz = u_xlat5.xxx * vs_TEXCOORD2.xyz;
    u_xlatb5 = abs(u_xlat2.z)<abs(u_xlat2.x);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat0.zw : u_xlat1.zw;
    u_xlatb17 = 0.75<abs(u_xlat2.y);
    u_xlat1.xy = (bool(u_xlatb17)) ? u_xlat1.xy : u_xlat11.xy;
    u_xlat3.xyz = dFdx(u_xlat0.xwz);
    u_xlat0.xzw = dFdy(u_xlat0.xwz);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat3.zy : u_xlat3.xy;
    u_xlat11.xy = (bool(u_xlatb17)) ? u_xlat3.xz : u_xlat11.xy;
    u_xlat5.xy = (bool(u_xlatb5)) ? u_xlat0.wz : u_xlat0.xz;
    u_xlat0.xy = (bool(u_xlatb17)) ? u_xlat0.xw : u_xlat5.xy;
    u_xlat16_0.xyz = textureGrad(_MainTex, u_xlat1.xy, vec4(u_xlat11.xyxx).xy, vec4(u_xlat0.xyxx).xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_0.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat1.xy = vs_TEXCOORD1.xz / _Sizes.yy;
    u_xlat16_1.xyz = texture(_MossTex, u_xlat1.xy).xyz;
    u_xlat16_9 = dot(u_xlat16_1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat15 = (-u_xlat16_4.x) + u_xlat16_9;
    u_xlat16 = vs_TEXCOORD1.z + vs_TEXCOORD1.x;
    u_xlat3.xy = vec2(u_xlat16) * vec2(0.230000004, 0.129999995);
    u_xlat13.xy = vs_TEXCOORD1.yy * vec2(0.272000015, 0.463999987);
    u_xlat16 = sin(u_xlat13.x);
    u_xlat16 = u_xlat16 * 1.60000002 + u_xlat3.x;
    u_xlat17 = sin(u_xlat3.y);
    u_xlat17 = u_xlat17 * 1.89999998 + u_xlat13.y;
    u_xlat17 = sin(u_xlat17);
    u_xlat16 = sin(u_xlat16);
    u_xlat16 = u_xlat16 * 0.100000001;
    u_xlat3.xy = vec2(u_xlat16) * vec2(u_xlat17) + vec2(0.219999999, -1.86264515e-09);
    u_xlat16 = u_xlat3.y * 1.20000005 + u_xlat2.y;
    u_xlat16_4.x = u_xlat3.x + 0.0299999993;
    u_xlat17 = u_xlat16_4.x * 2.0999999 + 0.449999988;
    u_xlat15 = u_xlat15 * 0.800000012 + u_xlat16;
    u_xlat15 = u_xlat15 + -0.550000012;
    u_xlat15 = u_xlat15 * 4.0;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat16 = u_xlat15 * -2.0 + 3.0;
    u_xlat15 = u_xlat15 * u_xlat15;
    u_xlat15 = u_xlat15 * u_xlat16;
    u_xlat15 = u_xlat15 * _Moss;
    u_xlat3.xyz = u_xlat16_0.xyz * vec3(u_xlat17);
    u_xlat0.xyz = (-u_xlat16_0.xyz) * vec3(u_xlat17) + u_xlat16_1.xyz;
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + u_xlat3.xyz;
    u_xlat0.xyz = u_xlat0.xyz * _Color.xyz;
    u_xlat16_4.xyz = u_xlat0.xyz * vs_COLOR0.xxx;
    u_xlat0 = u_xlat2.yyyy * vs_TEXCOORD7;
    u_xlat0 = vs_TEXCOORD6 * u_xlat2.xxxx + u_xlat0;
    u_xlat0 = vs_TEXCOORD8 * u_xlat2.zzzz + u_xlat0;
    u_xlat1.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat1.xyz = u_xlat1.xxx * _LightColor0.xyz;
    u_xlat2 = vs_TEXCOORD7 * vs_TEXCOORD7;
    u_xlat2 = vs_TEXCOORD6 * vs_TEXCOORD6 + u_xlat2;
    u_xlat2 = vs_TEXCOORD8 * vs_TEXCOORD8 + u_xlat2;
    u_xlat2 = max(u_xlat2, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat3 = inversesqrt(u_xlat2);
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat0 = max(u_xlat0, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat0 = u_xlat0 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat3 = (-u_xlat2) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat3 = max(u_xlat3, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat3 = u_xlat3 * u_xlat3;
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat3 = u_xlat2 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat2.xy = min(u_xlat2.yw, u_xlat2.xz);
    u_xlat16 = min(u_xlat2.y, u_xlat2.x);
    u_xlatb16 = u_xlat16<1.0;
    u_xlat0 = u_xlat0 / u_xlat3;
    u_xlat2.xyz = u_xlat0.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat0.xxx + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[2].xyz * u_xlat0.zzz + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[3].xyz * u_xlat0.www + u_xlat0.xyz;
    u_xlat0.xyz = bool(u_xlatb16) ? u_xlat0.xyz : vec3(0.0, 0.0, 0.0);
    vec3 txVec0 = vec3(vs_TEXCOORD5.xy,vs_TEXCOORD5.z);
    u_xlat15 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat16 = (-_LightShadowData.x) + 1.0;
    u_xlat15 = u_xlat15 * u_xlat16 + _LightShadowData.x;
    u_xlat1.xyz = vec3(u_xlat15) * u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz * vs_TEXCOORD3.www + vs_TEXCOORD3.xyz;
    u_xlat0.xyz = u_xlat0.xyz + u_xlat1.xyz;
    u_xlat0.xyz = u_xlat16_4.xyz * u_xlat0.xyz + (-unity_FogColor.xyz);
    u_xlat15 = vs_TEXCOORD4;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + unity_FogColor.xyz;
    SV_Target0.xyz = u_xlat0.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "FOG_EXP2" "LIGHTMAP_ON" "SHADOWS_SCREEN" }
"// 9408 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "FOG_EXP2" "LIGHTMAP_ON" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" }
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
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 unity_FogParams;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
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
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD4;
out highp vec3 vs_TEXCOORD1;
out highp vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD5;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out mediump vec4 vs_COLOR0;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec4 u_xlat1;
mediump vec3 u_xlat16_2;
mediump vec4 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec3 u_xlat5;
vec3 u_xlat6;
float u_xlat7;
float u_xlat11;
float u_xlat12;
vec2 u_xlat13;
vec2 u_xlat17;
float u_xlat18;
int u_xlati18;
float u_xlat19;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlati18 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati18 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati18] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati18 + 2)] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati18 + 3)];
    gl_Position = u_xlat1;
    u_xlat18 = u_xlat1.z * unity_FogParams.x;
    u_xlat18 = u_xlat18 * (-u_xlat18);
    vs_TEXCOORD4 = exp2(u_xlat18);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat0.xyz;
    u_xlat1.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat1.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat1.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat18 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat18 = inversesqrt(u_xlat18);
    u_xlat1.xyz = vec3(u_xlat18) * u_xlat1.xyz;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
    u_xlat16_2.x = u_xlat1.y * u_xlat1.y;
    u_xlat16_2.x = u_xlat1.x * u_xlat1.x + (-u_xlat16_2.x);
    u_xlat16_3 = u_xlat1.yzzx * u_xlat1.xyzz;
    u_xlat16_4.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_4.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_4.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_2.xyz = unity_SHC.xyz * u_xlat16_2.xxx + u_xlat16_4.xyz;
    u_xlat1.w = 1.0;
    u_xlat16_3.x = dot(unity_SHAr, u_xlat1);
    u_xlat16_3.y = dot(unity_SHAg, u_xlat1);
    u_xlat16_3.z = dot(unity_SHAb, u_xlat1);
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat17.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat17.xy = vec2(1.0, 1.0) / u_xlat17.xy;
    u_xlat5.xy = u_xlat17.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat17.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat17.xy;
    u_xlat6.xz = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat6.xz = u_xlat6.xz * vec2(2.5, 2.5);
    u_xlat6.xz = clamp(u_xlat6.xz, 0.0, 1.0);
    u_xlat17.xy = u_xlat6.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat6.xz;
    u_xlat6.xz = (-u_xlat17.xy) * u_xlat6.xz + vec2(1.0, 1.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat5.xy;
    u_xlat5.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat0.xz = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat19 = dot(u_xlat1.xz, u_xlat5.xy);
    u_xlat5.x = dot(u_xlat5.xy, u_xlat5.xy);
    u_xlat5.x = sqrt(u_xlat5.x);
    u_xlat11 = max(u_xlat5.x, 0.00100000005);
    u_xlat5.x = u_xlat5.x / _DimRoomA.w;
    u_xlat5.xz = u_xlat5.xx + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat19 = u_xlat19 / u_xlat11;
    u_xlat7 = abs(u_xlat1.y) * 1.5 + 0.200000003;
    u_xlat1.x = dot(u_xlat1.xz, u_xlat0.xz);
    u_xlat0.x = dot(u_xlat0.xz, u_xlat0.xz);
    u_xlat0.x = sqrt(u_xlat0.x);
    u_xlat12 = (-u_xlat19) * 2.0 + u_xlat7;
    u_xlat12 = clamp(u_xlat12, 0.0, 1.0);
    u_xlat13.xy = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xz * u_xlat5.xz;
    u_xlat13.xy = (-u_xlat13.xy) * u_xlat5.xy + vec2(1.0, 1.0);
    u_xlat12 = u_xlat12 * u_xlat13.y;
    u_xlat12 = max(u_xlat12, u_xlat13.x);
    u_xlat6.x = u_xlat6.x * u_xlat12;
    u_xlat12 = max(u_xlat0.x, 0.00100000005);
    u_xlat0.x = u_xlat0.x / _DimRoomB.w;
    u_xlat13.xy = u_xlat0.xx + vec2(-0.600000024, -0.949999988);
    u_xlat13.xy = u_xlat13.xy * vec2(5.00000048, 6.66666508);
    u_xlat13.xy = clamp(u_xlat13.xy, 0.0, 1.0);
    u_xlat0.x = u_xlat1.x / u_xlat12;
    u_xlat0.x = (-u_xlat0.x) * 2.0 + u_xlat7;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat1.xy = u_xlat13.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat13.xy = u_xlat13.xy * u_xlat13.xy;
    u_xlat1.xy = (-u_xlat1.xy) * u_xlat13.xy + vec2(1.0, 1.0);
    u_xlat0.x = u_xlat0.x * u_xlat1.y;
    u_xlat0.x = max(u_xlat0.x, u_xlat1.x);
    u_xlat0.x = u_xlat6.z * u_xlat0.x;
    u_xlat0.x = max(u_xlat0.x, u_xlat6.x);
    u_xlat0.x = (-_DimLevel) * u_xlat0.x + 1.0;
    vs_TEXCOORD3.xyz = u_xlat0.xxx * u_xlat16_2.xyz;
    vs_TEXCOORD3.w = u_xlat0.x;
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat0.zzzz + u_xlat1;
    vs_TEXCOORD5 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat0.wwww + u_xlat1;
    vs_TEXCOORD6 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_COLOR0 = in_COLOR0;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 unity_FogColor;
uniform 	mediump vec4 _LightColor0;
uniform 	mediump vec4 _Color;
uniform 	vec4 _Sizes;
uniform 	float _Moss;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _MossTex;
UNITY_LOCATION(2) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(3) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  float vs_TEXCOORD4;
in highp  vec3 vs_TEXCOORD1;
in highp  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD5;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in mediump  vec4 vs_COLOR0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec4 u_xlat1;
mediump vec3 u_xlat16_1;
vec4 u_xlat2;
vec4 u_xlat3;
mediump vec3 u_xlat16_4;
vec2 u_xlat5;
bool u_xlatb5;
mediump float u_xlat16_9;
vec2 u_xlat11;
vec2 u_xlat13;
float u_xlat15;
float u_xlat16;
bool u_xlatb16;
float u_xlat17;
bool u_xlatb17;
void main()
{
    u_xlat0.xyz = vs_TEXCOORD1.xyz / _Sizes.xxx;
    u_xlat1.x = dot(u_xlat0.xz, vec2(0.709999979, 0.529999971));
    u_xlat1.x = sin(u_xlat1.x);
    u_xlat0.w = u_xlat1.x * 0.349999994 + u_xlat0.y;
    u_xlat1 = u_xlat0.xzxw + vec4(0.370000005, 0.370000005, 0.610000014, 0.610000014);
    u_xlat5.x = dot(vs_TEXCOORD2.xyz, vs_TEXCOORD2.xyz);
    u_xlat5.x = inversesqrt(u_xlat5.x);
    u_xlat2.xyz = u_xlat5.xxx * vs_TEXCOORD2.xyz;
    u_xlatb5 = abs(u_xlat2.z)<abs(u_xlat2.x);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat0.zw : u_xlat1.zw;
    u_xlatb17 = 0.75<abs(u_xlat2.y);
    u_xlat1.xy = (bool(u_xlatb17)) ? u_xlat1.xy : u_xlat11.xy;
    u_xlat3.xyz = dFdx(u_xlat0.xwz);
    u_xlat0.xzw = dFdy(u_xlat0.xwz);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat3.zy : u_xlat3.xy;
    u_xlat11.xy = (bool(u_xlatb17)) ? u_xlat3.xz : u_xlat11.xy;
    u_xlat5.xy = (bool(u_xlatb5)) ? u_xlat0.wz : u_xlat0.xz;
    u_xlat0.xy = (bool(u_xlatb17)) ? u_xlat0.xw : u_xlat5.xy;
    u_xlat16_0.xyz = textureGrad(_MainTex, u_xlat1.xy, vec4(u_xlat11.xyxx).xy, vec4(u_xlat0.xyxx).xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_0.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat1.xy = vs_TEXCOORD1.xz / _Sizes.yy;
    u_xlat16_1.xyz = texture(_MossTex, u_xlat1.xy).xyz;
    u_xlat16_9 = dot(u_xlat16_1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat15 = (-u_xlat16_4.x) + u_xlat16_9;
    u_xlat16 = vs_TEXCOORD1.z + vs_TEXCOORD1.x;
    u_xlat3.xy = vec2(u_xlat16) * vec2(0.230000004, 0.129999995);
    u_xlat13.xy = vs_TEXCOORD1.yy * vec2(0.272000015, 0.463999987);
    u_xlat16 = sin(u_xlat13.x);
    u_xlat16 = u_xlat16 * 1.60000002 + u_xlat3.x;
    u_xlat17 = sin(u_xlat3.y);
    u_xlat17 = u_xlat17 * 1.89999998 + u_xlat13.y;
    u_xlat17 = sin(u_xlat17);
    u_xlat16 = sin(u_xlat16);
    u_xlat16 = u_xlat16 * 0.100000001;
    u_xlat3.xy = vec2(u_xlat16) * vec2(u_xlat17) + vec2(0.219999999, -1.86264515e-09);
    u_xlat16 = u_xlat3.y * 1.20000005 + u_xlat2.y;
    u_xlat16_4.x = u_xlat3.x + 0.0299999993;
    u_xlat17 = u_xlat16_4.x * 2.0999999 + 0.449999988;
    u_xlat15 = u_xlat15 * 0.800000012 + u_xlat16;
    u_xlat15 = u_xlat15 + -0.550000012;
    u_xlat15 = u_xlat15 * 4.0;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat16 = u_xlat15 * -2.0 + 3.0;
    u_xlat15 = u_xlat15 * u_xlat15;
    u_xlat15 = u_xlat15 * u_xlat16;
    u_xlat15 = u_xlat15 * _Moss;
    u_xlat3.xyz = u_xlat16_0.xyz * vec3(u_xlat17);
    u_xlat0.xyz = (-u_xlat16_0.xyz) * vec3(u_xlat17) + u_xlat16_1.xyz;
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + u_xlat3.xyz;
    u_xlat0.xyz = u_xlat0.xyz * _Color.xyz;
    u_xlat16_4.xyz = u_xlat0.xyz * vs_COLOR0.xxx;
    u_xlat0 = u_xlat2.yyyy * vs_TEXCOORD7;
    u_xlat0 = vs_TEXCOORD6 * u_xlat2.xxxx + u_xlat0;
    u_xlat0 = vs_TEXCOORD8 * u_xlat2.zzzz + u_xlat0;
    u_xlat1.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat1.xyz = u_xlat1.xxx * _LightColor0.xyz;
    u_xlat2 = vs_TEXCOORD7 * vs_TEXCOORD7;
    u_xlat2 = vs_TEXCOORD6 * vs_TEXCOORD6 + u_xlat2;
    u_xlat2 = vs_TEXCOORD8 * vs_TEXCOORD8 + u_xlat2;
    u_xlat2 = max(u_xlat2, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat3 = inversesqrt(u_xlat2);
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat0 = max(u_xlat0, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat0 = u_xlat0 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat3 = (-u_xlat2) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat3 = max(u_xlat3, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat3 = u_xlat3 * u_xlat3;
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat3 = u_xlat2 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat2.xy = min(u_xlat2.yw, u_xlat2.xz);
    u_xlat16 = min(u_xlat2.y, u_xlat2.x);
    u_xlatb16 = u_xlat16<1.0;
    u_xlat0 = u_xlat0 / u_xlat3;
    u_xlat2.xyz = u_xlat0.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat0.xxx + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[2].xyz * u_xlat0.zzz + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[3].xyz * u_xlat0.www + u_xlat0.xyz;
    u_xlat0.xyz = bool(u_xlatb16) ? u_xlat0.xyz : vec3(0.0, 0.0, 0.0);
    vec3 txVec0 = vec3(vs_TEXCOORD5.xy,vs_TEXCOORD5.z);
    u_xlat15 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat16 = (-_LightShadowData.x) + 1.0;
    u_xlat15 = u_xlat15 * u_xlat16 + _LightShadowData.x;
    u_xlat1.xyz = vec3(u_xlat15) * u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz * vs_TEXCOORD3.www + vs_TEXCOORD3.xyz;
    u_xlat0.xyz = u_xlat0.xyz + u_xlat1.xyz;
    u_xlat0.xyz = u_xlat16_4.xyz * u_xlat0.xyz + (-unity_FogColor.xyz);
    u_xlat15 = vs_TEXCOORD4;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + unity_FogColor.xyz;
    SV_Target0.xyz = u_xlat0.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "FOG_EXP2" "LIGHTMAP_ON" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" }
"// 9811 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "FOG_EXP2" "LIGHTMAP_ON" "LIGHTPROBE_SH" "SHADOWS_SCREEN" }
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
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 unity_FogParams;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD4;
out highp vec3 vs_TEXCOORD1;
out highp vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD5;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out mediump vec4 vs_COLOR0;
vec4 u_xlat0;
vec4 u_xlat1;
mediump vec3 u_xlat16_2;
mediump vec4 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec3 u_xlat5;
vec3 u_xlat6;
float u_xlat7;
float u_xlat11;
float u_xlat12;
vec2 u_xlat13;
vec2 u_xlat17;
float u_xlat18;
float u_xlat19;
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
    u_xlat18 = u_xlat1.z * unity_FogParams.x;
    u_xlat18 = u_xlat18 * (-u_xlat18);
    vs_TEXCOORD4 = exp2(u_xlat18);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat0.xyz;
    u_xlat1.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat1.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat1.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat18 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat18 = inversesqrt(u_xlat18);
    u_xlat1.xyz = vec3(u_xlat18) * u_xlat1.xyz;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
    u_xlat16_2.x = u_xlat1.y * u_xlat1.y;
    u_xlat16_2.x = u_xlat1.x * u_xlat1.x + (-u_xlat16_2.x);
    u_xlat16_3 = u_xlat1.yzzx * u_xlat1.xyzz;
    u_xlat16_4.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_4.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_4.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_2.xyz = unity_SHC.xyz * u_xlat16_2.xxx + u_xlat16_4.xyz;
    u_xlat1.w = 1.0;
    u_xlat16_3.x = dot(unity_SHAr, u_xlat1);
    u_xlat16_3.y = dot(unity_SHAg, u_xlat1);
    u_xlat16_3.z = dot(unity_SHAb, u_xlat1);
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat17.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat17.xy = vec2(1.0, 1.0) / u_xlat17.xy;
    u_xlat5.xy = u_xlat17.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat17.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat17.xy;
    u_xlat6.xz = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat6.xz = u_xlat6.xz * vec2(2.5, 2.5);
    u_xlat6.xz = clamp(u_xlat6.xz, 0.0, 1.0);
    u_xlat17.xy = u_xlat6.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat6.xz;
    u_xlat6.xz = (-u_xlat17.xy) * u_xlat6.xz + vec2(1.0, 1.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat5.xy;
    u_xlat5.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat0.xz = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat19 = dot(u_xlat1.xz, u_xlat5.xy);
    u_xlat5.x = dot(u_xlat5.xy, u_xlat5.xy);
    u_xlat5.x = sqrt(u_xlat5.x);
    u_xlat11 = max(u_xlat5.x, 0.00100000005);
    u_xlat5.x = u_xlat5.x / _DimRoomA.w;
    u_xlat5.xz = u_xlat5.xx + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat19 = u_xlat19 / u_xlat11;
    u_xlat7 = abs(u_xlat1.y) * 1.5 + 0.200000003;
    u_xlat1.x = dot(u_xlat1.xz, u_xlat0.xz);
    u_xlat0.x = dot(u_xlat0.xz, u_xlat0.xz);
    u_xlat0.x = sqrt(u_xlat0.x);
    u_xlat12 = (-u_xlat19) * 2.0 + u_xlat7;
    u_xlat12 = clamp(u_xlat12, 0.0, 1.0);
    u_xlat13.xy = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xz * u_xlat5.xz;
    u_xlat13.xy = (-u_xlat13.xy) * u_xlat5.xy + vec2(1.0, 1.0);
    u_xlat12 = u_xlat12 * u_xlat13.y;
    u_xlat12 = max(u_xlat12, u_xlat13.x);
    u_xlat6.x = u_xlat6.x * u_xlat12;
    u_xlat12 = max(u_xlat0.x, 0.00100000005);
    u_xlat0.x = u_xlat0.x / _DimRoomB.w;
    u_xlat13.xy = u_xlat0.xx + vec2(-0.600000024, -0.949999988);
    u_xlat13.xy = u_xlat13.xy * vec2(5.00000048, 6.66666508);
    u_xlat13.xy = clamp(u_xlat13.xy, 0.0, 1.0);
    u_xlat0.x = u_xlat1.x / u_xlat12;
    u_xlat0.x = (-u_xlat0.x) * 2.0 + u_xlat7;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat1.xy = u_xlat13.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat13.xy = u_xlat13.xy * u_xlat13.xy;
    u_xlat1.xy = (-u_xlat1.xy) * u_xlat13.xy + vec2(1.0, 1.0);
    u_xlat0.x = u_xlat0.x * u_xlat1.y;
    u_xlat0.x = max(u_xlat0.x, u_xlat1.x);
    u_xlat0.x = u_xlat6.z * u_xlat0.x;
    u_xlat0.x = max(u_xlat0.x, u_xlat6.x);
    u_xlat0.x = (-_DimLevel) * u_xlat0.x + 1.0;
    vs_TEXCOORD3.xyz = u_xlat0.xxx * u_xlat16_2.xyz;
    vs_TEXCOORD3.w = u_xlat0.x;
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat0.zzzz + u_xlat1;
    vs_TEXCOORD5 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat0.wwww + u_xlat1;
    vs_TEXCOORD6 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_COLOR0 = in_COLOR0;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 unity_FogColor;
uniform 	mediump vec4 _LightColor0;
uniform 	mediump vec4 _Color;
uniform 	vec4 _Sizes;
uniform 	float _Moss;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _MossTex;
UNITY_LOCATION(2) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(3) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  float vs_TEXCOORD4;
in highp  vec3 vs_TEXCOORD1;
in highp  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD5;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in mediump  vec4 vs_COLOR0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec4 u_xlat1;
mediump vec3 u_xlat16_1;
vec4 u_xlat2;
vec4 u_xlat3;
mediump vec3 u_xlat16_4;
vec2 u_xlat5;
bool u_xlatb5;
mediump float u_xlat16_9;
vec2 u_xlat11;
vec2 u_xlat13;
float u_xlat15;
float u_xlat16;
bool u_xlatb16;
float u_xlat17;
bool u_xlatb17;
void main()
{
    u_xlat0.xyz = vs_TEXCOORD1.xyz / _Sizes.xxx;
    u_xlat1.x = dot(u_xlat0.xz, vec2(0.709999979, 0.529999971));
    u_xlat1.x = sin(u_xlat1.x);
    u_xlat0.w = u_xlat1.x * 0.349999994 + u_xlat0.y;
    u_xlat1 = u_xlat0.xzxw + vec4(0.370000005, 0.370000005, 0.610000014, 0.610000014);
    u_xlat5.x = dot(vs_TEXCOORD2.xyz, vs_TEXCOORD2.xyz);
    u_xlat5.x = inversesqrt(u_xlat5.x);
    u_xlat2.xyz = u_xlat5.xxx * vs_TEXCOORD2.xyz;
    u_xlatb5 = abs(u_xlat2.z)<abs(u_xlat2.x);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat0.zw : u_xlat1.zw;
    u_xlatb17 = 0.75<abs(u_xlat2.y);
    u_xlat1.xy = (bool(u_xlatb17)) ? u_xlat1.xy : u_xlat11.xy;
    u_xlat3.xyz = dFdx(u_xlat0.xwz);
    u_xlat0.xzw = dFdy(u_xlat0.xwz);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat3.zy : u_xlat3.xy;
    u_xlat11.xy = (bool(u_xlatb17)) ? u_xlat3.xz : u_xlat11.xy;
    u_xlat5.xy = (bool(u_xlatb5)) ? u_xlat0.wz : u_xlat0.xz;
    u_xlat0.xy = (bool(u_xlatb17)) ? u_xlat0.xw : u_xlat5.xy;
    u_xlat16_0.xyz = textureGrad(_MainTex, u_xlat1.xy, vec4(u_xlat11.xyxx).xy, vec4(u_xlat0.xyxx).xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_0.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat1.xy = vs_TEXCOORD1.xz / _Sizes.yy;
    u_xlat16_1.xyz = texture(_MossTex, u_xlat1.xy).xyz;
    u_xlat16_9 = dot(u_xlat16_1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat15 = (-u_xlat16_4.x) + u_xlat16_9;
    u_xlat16 = vs_TEXCOORD1.z + vs_TEXCOORD1.x;
    u_xlat3.xy = vec2(u_xlat16) * vec2(0.230000004, 0.129999995);
    u_xlat13.xy = vs_TEXCOORD1.yy * vec2(0.272000015, 0.463999987);
    u_xlat16 = sin(u_xlat13.x);
    u_xlat16 = u_xlat16 * 1.60000002 + u_xlat3.x;
    u_xlat17 = sin(u_xlat3.y);
    u_xlat17 = u_xlat17 * 1.89999998 + u_xlat13.y;
    u_xlat17 = sin(u_xlat17);
    u_xlat16 = sin(u_xlat16);
    u_xlat16 = u_xlat16 * 0.100000001;
    u_xlat3.xy = vec2(u_xlat16) * vec2(u_xlat17) + vec2(0.219999999, -1.86264515e-09);
    u_xlat16 = u_xlat3.y * 1.20000005 + u_xlat2.y;
    u_xlat16_4.x = u_xlat3.x + 0.0299999993;
    u_xlat17 = u_xlat16_4.x * 2.0999999 + 0.449999988;
    u_xlat15 = u_xlat15 * 0.800000012 + u_xlat16;
    u_xlat15 = u_xlat15 + -0.550000012;
    u_xlat15 = u_xlat15 * 4.0;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat16 = u_xlat15 * -2.0 + 3.0;
    u_xlat15 = u_xlat15 * u_xlat15;
    u_xlat15 = u_xlat15 * u_xlat16;
    u_xlat15 = u_xlat15 * _Moss;
    u_xlat3.xyz = u_xlat16_0.xyz * vec3(u_xlat17);
    u_xlat0.xyz = (-u_xlat16_0.xyz) * vec3(u_xlat17) + u_xlat16_1.xyz;
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + u_xlat3.xyz;
    u_xlat0.xyz = u_xlat0.xyz * _Color.xyz;
    u_xlat16_4.xyz = u_xlat0.xyz * vs_COLOR0.xxx;
    u_xlat0 = u_xlat2.yyyy * vs_TEXCOORD7;
    u_xlat0 = vs_TEXCOORD6 * u_xlat2.xxxx + u_xlat0;
    u_xlat0 = vs_TEXCOORD8 * u_xlat2.zzzz + u_xlat0;
    u_xlat1.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat1.xyz = u_xlat1.xxx * _LightColor0.xyz;
    u_xlat2 = vs_TEXCOORD7 * vs_TEXCOORD7;
    u_xlat2 = vs_TEXCOORD6 * vs_TEXCOORD6 + u_xlat2;
    u_xlat2 = vs_TEXCOORD8 * vs_TEXCOORD8 + u_xlat2;
    u_xlat2 = max(u_xlat2, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat3 = inversesqrt(u_xlat2);
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat0 = max(u_xlat0, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat0 = u_xlat0 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat3 = (-u_xlat2) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat3 = max(u_xlat3, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat3 = u_xlat3 * u_xlat3;
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat3 = u_xlat2 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat2.xy = min(u_xlat2.yw, u_xlat2.xz);
    u_xlat16 = min(u_xlat2.y, u_xlat2.x);
    u_xlatb16 = u_xlat16<1.0;
    u_xlat0 = u_xlat0 / u_xlat3;
    u_xlat2.xyz = u_xlat0.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat0.xxx + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[2].xyz * u_xlat0.zzz + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[3].xyz * u_xlat0.www + u_xlat0.xyz;
    u_xlat0.xyz = bool(u_xlatb16) ? u_xlat0.xyz : vec3(0.0, 0.0, 0.0);
    vec3 txVec0 = vec3(vs_TEXCOORD5.xy,vs_TEXCOORD5.z);
    u_xlat15 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat16 = (-_LightShadowData.x) + 1.0;
    u_xlat15 = u_xlat15 * u_xlat16 + _LightShadowData.x;
    u_xlat1.xyz = vec3(u_xlat15) * u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz * vs_TEXCOORD3.www + vs_TEXCOORD3.xyz;
    u_xlat0.xyz = u_xlat0.xyz + u_xlat1.xyz;
    u_xlat0.xyz = u_xlat16_4.xyz * u_xlat0.xyz + (-unity_FogColor.xyz);
    u_xlat15 = vs_TEXCOORD4;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + unity_FogColor.xyz;
    SV_Target0.xyz = u_xlat0.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "FOG_EXP2" "LIGHTMAP_ON" "LIGHTPROBE_SH" "SHADOWS_SCREEN" }
"// 9408 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "FOG_EXP2" "LIGHTMAP_ON" "LIGHTPROBE_SH" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" }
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
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 unity_FogParams;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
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
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD4;
out highp vec3 vs_TEXCOORD1;
out highp vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD5;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out mediump vec4 vs_COLOR0;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec4 u_xlat1;
mediump vec3 u_xlat16_2;
mediump vec4 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec3 u_xlat5;
vec3 u_xlat6;
float u_xlat7;
float u_xlat11;
float u_xlat12;
vec2 u_xlat13;
vec2 u_xlat17;
float u_xlat18;
int u_xlati18;
float u_xlat19;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlati18 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati18 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati18] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati18 + 2)] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati18 + 3)];
    gl_Position = u_xlat1;
    u_xlat18 = u_xlat1.z * unity_FogParams.x;
    u_xlat18 = u_xlat18 * (-u_xlat18);
    vs_TEXCOORD4 = exp2(u_xlat18);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat0.xyz;
    u_xlat1.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat1.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat1.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat18 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat18 = inversesqrt(u_xlat18);
    u_xlat1.xyz = vec3(u_xlat18) * u_xlat1.xyz;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
    u_xlat16_2.x = u_xlat1.y * u_xlat1.y;
    u_xlat16_2.x = u_xlat1.x * u_xlat1.x + (-u_xlat16_2.x);
    u_xlat16_3 = u_xlat1.yzzx * u_xlat1.xyzz;
    u_xlat16_4.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_4.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_4.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_2.xyz = unity_SHC.xyz * u_xlat16_2.xxx + u_xlat16_4.xyz;
    u_xlat1.w = 1.0;
    u_xlat16_3.x = dot(unity_SHAr, u_xlat1);
    u_xlat16_3.y = dot(unity_SHAg, u_xlat1);
    u_xlat16_3.z = dot(unity_SHAb, u_xlat1);
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat17.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat17.xy = vec2(1.0, 1.0) / u_xlat17.xy;
    u_xlat5.xy = u_xlat17.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat17.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat17.xy;
    u_xlat6.xz = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat6.xz = u_xlat6.xz * vec2(2.5, 2.5);
    u_xlat6.xz = clamp(u_xlat6.xz, 0.0, 1.0);
    u_xlat17.xy = u_xlat6.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat6.xz;
    u_xlat6.xz = (-u_xlat17.xy) * u_xlat6.xz + vec2(1.0, 1.0);
    u_xlat6.xz = u_xlat6.xz * u_xlat5.xy;
    u_xlat5.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat0.xz = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat19 = dot(u_xlat1.xz, u_xlat5.xy);
    u_xlat5.x = dot(u_xlat5.xy, u_xlat5.xy);
    u_xlat5.x = sqrt(u_xlat5.x);
    u_xlat11 = max(u_xlat5.x, 0.00100000005);
    u_xlat5.x = u_xlat5.x / _DimRoomA.w;
    u_xlat5.xz = u_xlat5.xx + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat19 = u_xlat19 / u_xlat11;
    u_xlat7 = abs(u_xlat1.y) * 1.5 + 0.200000003;
    u_xlat1.x = dot(u_xlat1.xz, u_xlat0.xz);
    u_xlat0.x = dot(u_xlat0.xz, u_xlat0.xz);
    u_xlat0.x = sqrt(u_xlat0.x);
    u_xlat12 = (-u_xlat19) * 2.0 + u_xlat7;
    u_xlat12 = clamp(u_xlat12, 0.0, 1.0);
    u_xlat13.xy = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xz * u_xlat5.xz;
    u_xlat13.xy = (-u_xlat13.xy) * u_xlat5.xy + vec2(1.0, 1.0);
    u_xlat12 = u_xlat12 * u_xlat13.y;
    u_xlat12 = max(u_xlat12, u_xlat13.x);
    u_xlat6.x = u_xlat6.x * u_xlat12;
    u_xlat12 = max(u_xlat0.x, 0.00100000005);
    u_xlat0.x = u_xlat0.x / _DimRoomB.w;
    u_xlat13.xy = u_xlat0.xx + vec2(-0.600000024, -0.949999988);
    u_xlat13.xy = u_xlat13.xy * vec2(5.00000048, 6.66666508);
    u_xlat13.xy = clamp(u_xlat13.xy, 0.0, 1.0);
    u_xlat0.x = u_xlat1.x / u_xlat12;
    u_xlat0.x = (-u_xlat0.x) * 2.0 + u_xlat7;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat1.xy = u_xlat13.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat13.xy = u_xlat13.xy * u_xlat13.xy;
    u_xlat1.xy = (-u_xlat1.xy) * u_xlat13.xy + vec2(1.0, 1.0);
    u_xlat0.x = u_xlat0.x * u_xlat1.y;
    u_xlat0.x = max(u_xlat0.x, u_xlat1.x);
    u_xlat0.x = u_xlat6.z * u_xlat0.x;
    u_xlat0.x = max(u_xlat0.x, u_xlat6.x);
    u_xlat0.x = (-_DimLevel) * u_xlat0.x + 1.0;
    vs_TEXCOORD3.xyz = u_xlat0.xxx * u_xlat16_2.xyz;
    vs_TEXCOORD3.w = u_xlat0.x;
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat0.zzzz + u_xlat1;
    vs_TEXCOORD5 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat0.wwww + u_xlat1;
    vs_TEXCOORD6 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_COLOR0 = in_COLOR0;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 unity_FogColor;
uniform 	mediump vec4 _LightColor0;
uniform 	mediump vec4 _Color;
uniform 	vec4 _Sizes;
uniform 	float _Moss;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _MossTex;
UNITY_LOCATION(2) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(3) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  float vs_TEXCOORD4;
in highp  vec3 vs_TEXCOORD1;
in highp  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD5;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in mediump  vec4 vs_COLOR0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec4 u_xlat1;
mediump vec3 u_xlat16_1;
vec4 u_xlat2;
vec4 u_xlat3;
mediump vec3 u_xlat16_4;
vec2 u_xlat5;
bool u_xlatb5;
mediump float u_xlat16_9;
vec2 u_xlat11;
vec2 u_xlat13;
float u_xlat15;
float u_xlat16;
bool u_xlatb16;
float u_xlat17;
bool u_xlatb17;
void main()
{
    u_xlat0.xyz = vs_TEXCOORD1.xyz / _Sizes.xxx;
    u_xlat1.x = dot(u_xlat0.xz, vec2(0.709999979, 0.529999971));
    u_xlat1.x = sin(u_xlat1.x);
    u_xlat0.w = u_xlat1.x * 0.349999994 + u_xlat0.y;
    u_xlat1 = u_xlat0.xzxw + vec4(0.370000005, 0.370000005, 0.610000014, 0.610000014);
    u_xlat5.x = dot(vs_TEXCOORD2.xyz, vs_TEXCOORD2.xyz);
    u_xlat5.x = inversesqrt(u_xlat5.x);
    u_xlat2.xyz = u_xlat5.xxx * vs_TEXCOORD2.xyz;
    u_xlatb5 = abs(u_xlat2.z)<abs(u_xlat2.x);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat0.zw : u_xlat1.zw;
    u_xlatb17 = 0.75<abs(u_xlat2.y);
    u_xlat1.xy = (bool(u_xlatb17)) ? u_xlat1.xy : u_xlat11.xy;
    u_xlat3.xyz = dFdx(u_xlat0.xwz);
    u_xlat0.xzw = dFdy(u_xlat0.xwz);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat3.zy : u_xlat3.xy;
    u_xlat11.xy = (bool(u_xlatb17)) ? u_xlat3.xz : u_xlat11.xy;
    u_xlat5.xy = (bool(u_xlatb5)) ? u_xlat0.wz : u_xlat0.xz;
    u_xlat0.xy = (bool(u_xlatb17)) ? u_xlat0.xw : u_xlat5.xy;
    u_xlat16_0.xyz = textureGrad(_MainTex, u_xlat1.xy, vec4(u_xlat11.xyxx).xy, vec4(u_xlat0.xyxx).xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_0.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat1.xy = vs_TEXCOORD1.xz / _Sizes.yy;
    u_xlat16_1.xyz = texture(_MossTex, u_xlat1.xy).xyz;
    u_xlat16_9 = dot(u_xlat16_1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat15 = (-u_xlat16_4.x) + u_xlat16_9;
    u_xlat16 = vs_TEXCOORD1.z + vs_TEXCOORD1.x;
    u_xlat3.xy = vec2(u_xlat16) * vec2(0.230000004, 0.129999995);
    u_xlat13.xy = vs_TEXCOORD1.yy * vec2(0.272000015, 0.463999987);
    u_xlat16 = sin(u_xlat13.x);
    u_xlat16 = u_xlat16 * 1.60000002 + u_xlat3.x;
    u_xlat17 = sin(u_xlat3.y);
    u_xlat17 = u_xlat17 * 1.89999998 + u_xlat13.y;
    u_xlat17 = sin(u_xlat17);
    u_xlat16 = sin(u_xlat16);
    u_xlat16 = u_xlat16 * 0.100000001;
    u_xlat3.xy = vec2(u_xlat16) * vec2(u_xlat17) + vec2(0.219999999, -1.86264515e-09);
    u_xlat16 = u_xlat3.y * 1.20000005 + u_xlat2.y;
    u_xlat16_4.x = u_xlat3.x + 0.0299999993;
    u_xlat17 = u_xlat16_4.x * 2.0999999 + 0.449999988;
    u_xlat15 = u_xlat15 * 0.800000012 + u_xlat16;
    u_xlat15 = u_xlat15 + -0.550000012;
    u_xlat15 = u_xlat15 * 4.0;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat16 = u_xlat15 * -2.0 + 3.0;
    u_xlat15 = u_xlat15 * u_xlat15;
    u_xlat15 = u_xlat15 * u_xlat16;
    u_xlat15 = u_xlat15 * _Moss;
    u_xlat3.xyz = u_xlat16_0.xyz * vec3(u_xlat17);
    u_xlat0.xyz = (-u_xlat16_0.xyz) * vec3(u_xlat17) + u_xlat16_1.xyz;
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + u_xlat3.xyz;
    u_xlat0.xyz = u_xlat0.xyz * _Color.xyz;
    u_xlat16_4.xyz = u_xlat0.xyz * vs_COLOR0.xxx;
    u_xlat0 = u_xlat2.yyyy * vs_TEXCOORD7;
    u_xlat0 = vs_TEXCOORD6 * u_xlat2.xxxx + u_xlat0;
    u_xlat0 = vs_TEXCOORD8 * u_xlat2.zzzz + u_xlat0;
    u_xlat1.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat1.xyz = u_xlat1.xxx * _LightColor0.xyz;
    u_xlat2 = vs_TEXCOORD7 * vs_TEXCOORD7;
    u_xlat2 = vs_TEXCOORD6 * vs_TEXCOORD6 + u_xlat2;
    u_xlat2 = vs_TEXCOORD8 * vs_TEXCOORD8 + u_xlat2;
    u_xlat2 = max(u_xlat2, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat3 = inversesqrt(u_xlat2);
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat0 = max(u_xlat0, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat0 = u_xlat0 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat3 = (-u_xlat2) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat3 = max(u_xlat3, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat3 = u_xlat3 * u_xlat3;
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat3 = u_xlat2 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat2.xy = min(u_xlat2.yw, u_xlat2.xz);
    u_xlat16 = min(u_xlat2.y, u_xlat2.x);
    u_xlatb16 = u_xlat16<1.0;
    u_xlat0 = u_xlat0 / u_xlat3;
    u_xlat2.xyz = u_xlat0.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat0.xxx + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[2].xyz * u_xlat0.zzz + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[3].xyz * u_xlat0.www + u_xlat0.xyz;
    u_xlat0.xyz = bool(u_xlatb16) ? u_xlat0.xyz : vec3(0.0, 0.0, 0.0);
    vec3 txVec0 = vec3(vs_TEXCOORD5.xy,vs_TEXCOORD5.z);
    u_xlat15 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat16 = (-_LightShadowData.x) + 1.0;
    u_xlat15 = u_xlat15 * u_xlat16 + _LightShadowData.x;
    u_xlat1.xyz = vec3(u_xlat15) * u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz * vs_TEXCOORD3.www + vs_TEXCOORD3.xyz;
    u_xlat0.xyz = u_xlat0.xyz + u_xlat1.xyz;
    u_xlat0.xyz = u_xlat16_4.xyz * u_xlat0.xyz + (-unity_FogColor.xyz);
    u_xlat15 = vs_TEXCOORD4;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + unity_FogColor.xyz;
    SV_Target0.xyz = u_xlat0.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "FOG_EXP2" "LIGHTMAP_ON" "LIGHTPROBE_SH" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" }
"// 9811 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "VERTEXLIGHT_ON" }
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
uniform 	vec4 unity_4LightPosX0;
uniform 	vec4 unity_4LightPosY0;
uniform 	vec4 unity_4LightPosZ0;
uniform 	mediump vec4 unity_4LightAtten0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 unity_FogParams;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD4;
out highp vec3 vs_TEXCOORD1;
out highp vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out mediump vec4 vs_COLOR0;
vec4 u_xlat0;
vec4 u_xlat1;
mediump vec4 u_xlat16_2;
mediump vec4 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec2 u_xlat6;
vec3 u_xlat8;
vec2 u_xlat12;
float u_xlat15;
vec2 u_xlat19;
float u_xlat21;
float u_xlat22;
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
    u_xlat21 = u_xlat1.z * unity_FogParams.x;
    u_xlat21 = u_xlat21 * (-u_xlat21);
    vs_TEXCOORD4 = exp2(u_xlat21);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat0.xyz;
    u_xlat1.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat1.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat1.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat21 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat21 = inversesqrt(u_xlat21);
    u_xlat1.xyz = vec3(u_xlat21) * u_xlat1.xyz;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
    u_xlat16_2.x = u_xlat1.y * u_xlat1.y;
    u_xlat16_2.x = u_xlat1.x * u_xlat1.x + (-u_xlat16_2.x);
    u_xlat16_3 = u_xlat1.yzzx * u_xlat1.xyzz;
    u_xlat16_4.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_4.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_4.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_2.xyz = unity_SHC.xyz * u_xlat16_2.xxx + u_xlat16_4.xyz;
    u_xlat1.w = 1.0;
    u_xlat16_3.x = dot(unity_SHAr, u_xlat1);
    u_xlat16_3.y = dot(unity_SHAg, u_xlat1);
    u_xlat16_3.z = dot(unity_SHAb, u_xlat1);
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat21 = abs(u_xlat1.y) * 1.5 + 0.200000003;
    u_xlat8.xz = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat5.x = dot(u_xlat1.xz, u_xlat8.xz);
    u_xlat8.x = dot(u_xlat8.xz, u_xlat8.xz);
    u_xlat8.x = sqrt(u_xlat8.x);
    u_xlat22 = max(u_xlat8.x, 0.00100000005);
    u_xlat8.x = u_xlat8.x / _DimRoomA.w;
    u_xlat12.xy = u_xlat8.xx + vec2(-0.600000024, -0.949999988);
    u_xlat12.xy = u_xlat12.xy * vec2(5.00000048, 6.66666508);
    u_xlat12.xy = clamp(u_xlat12.xy, 0.0, 1.0);
    u_xlat8.x = u_xlat5.x / u_xlat22;
    u_xlat8.x = (-u_xlat8.x) * 2.0 + u_xlat21;
    u_xlat8.x = clamp(u_xlat8.x, 0.0, 1.0);
    u_xlat5.xw = u_xlat12.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat12.xy = u_xlat12.xy * u_xlat12.xy;
    u_xlat5.xy = (-u_xlat5.xw) * u_xlat12.xy + vec2(1.0, 1.0);
    u_xlat8.x = u_xlat8.x * u_xlat5.y;
    u_xlat8.x = max(u_xlat8.x, u_xlat5.x);
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat19.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat19.xy = vec2(1.0, 1.0) / u_xlat19.xy;
    u_xlat5.xy = u_xlat19.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat19.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat19.xy;
    u_xlat19.xy = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat19.xy = u_xlat19.xy * vec2(2.5, 2.5);
    u_xlat19.xy = clamp(u_xlat19.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat19.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat19.xy = u_xlat19.xy * u_xlat19.xy;
    u_xlat19.xy = (-u_xlat6.xy) * u_xlat19.xy + vec2(1.0, 1.0);
    u_xlat5.xy = u_xlat19.xy * u_xlat5.xy;
    u_xlat8.x = u_xlat8.x * u_xlat5.x;
    u_xlat5.xz = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat1.x = dot(u_xlat1.xz, u_xlat5.xz);
    u_xlat15 = dot(u_xlat5.xz, u_xlat5.xz);
    u_xlat15 = sqrt(u_xlat15);
    u_xlat22 = max(u_xlat15, 0.00100000005);
    u_xlat15 = u_xlat15 / _DimRoomB.w;
    u_xlat5.xz = vec2(u_xlat15) + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat1.x = u_xlat1.x / u_xlat22;
    u_xlat21 = (-u_xlat1.x) * 2.0 + u_xlat21;
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat1.xz = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xz = u_xlat5.xz * u_xlat5.xz;
    u_xlat1.xz = (-u_xlat1.xz) * u_xlat5.xz + vec2(1.0, 1.0);
    u_xlat21 = u_xlat21 * u_xlat1.z;
    u_xlat21 = max(u_xlat21, u_xlat1.x);
    u_xlat21 = u_xlat5.y * u_xlat21;
    u_xlat21 = max(u_xlat21, u_xlat8.x);
    u_xlat21 = (-_DimLevel) * u_xlat21 + 1.0;
    vs_TEXCOORD3.xyz = vec3(u_xlat21) * u_xlat16_2.xyz;
    vs_TEXCOORD3.w = u_xlat21;
    u_xlat1 = (-u_xlat0.xxxx) + unity_4LightPosX0;
    u_xlat16_2 = unity_4LightAtten0 * vec4(0.0399999991, 0.0399999991, 0.0399999991, 0.0399999991);
    u_xlat16_2 = sqrt(u_xlat16_2);
    vs_TEXCOORD6 = u_xlat1 * u_xlat16_2;
    u_xlat1 = (-u_xlat0.yyyy) + unity_4LightPosY0;
    u_xlat0 = (-u_xlat0.zzzz) + unity_4LightPosZ0;
    vs_TEXCOORD8 = u_xlat16_2 * u_xlat0;
    vs_TEXCOORD7 = u_xlat16_2 * u_xlat1;
    vs_COLOR0 = in_COLOR0;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 unity_FogColor;
uniform 	mediump vec4 _LightColor0;
uniform 	mediump vec4 _Color;
uniform 	vec4 _Sizes;
uniform 	float _Moss;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _MossTex;
in highp  float vs_TEXCOORD4;
in highp  vec3 vs_TEXCOORD1;
in highp  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in mediump  vec4 vs_COLOR0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec4 u_xlat1;
mediump vec3 u_xlat16_1;
vec4 u_xlat2;
vec4 u_xlat3;
mediump vec3 u_xlat16_4;
vec2 u_xlat5;
bool u_xlatb5;
mediump float u_xlat16_9;
vec2 u_xlat11;
vec2 u_xlat13;
float u_xlat15;
float u_xlat16;
bool u_xlatb16;
float u_xlat17;
bool u_xlatb17;
void main()
{
    u_xlat0.xyz = vs_TEXCOORD1.xyz / _Sizes.xxx;
    u_xlat1.x = dot(u_xlat0.xz, vec2(0.709999979, 0.529999971));
    u_xlat1.x = sin(u_xlat1.x);
    u_xlat0.w = u_xlat1.x * 0.349999994 + u_xlat0.y;
    u_xlat1 = u_xlat0.xzxw + vec4(0.370000005, 0.370000005, 0.610000014, 0.610000014);
    u_xlat5.x = dot(vs_TEXCOORD2.xyz, vs_TEXCOORD2.xyz);
    u_xlat5.x = inversesqrt(u_xlat5.x);
    u_xlat2.xyz = u_xlat5.xxx * vs_TEXCOORD2.xyz;
    u_xlatb5 = abs(u_xlat2.z)<abs(u_xlat2.x);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat0.zw : u_xlat1.zw;
    u_xlatb17 = 0.75<abs(u_xlat2.y);
    u_xlat1.xy = (bool(u_xlatb17)) ? u_xlat1.xy : u_xlat11.xy;
    u_xlat3.xyz = dFdx(u_xlat0.xwz);
    u_xlat0.xzw = dFdy(u_xlat0.xwz);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat3.zy : u_xlat3.xy;
    u_xlat11.xy = (bool(u_xlatb17)) ? u_xlat3.xz : u_xlat11.xy;
    u_xlat5.xy = (bool(u_xlatb5)) ? u_xlat0.wz : u_xlat0.xz;
    u_xlat0.xy = (bool(u_xlatb17)) ? u_xlat0.xw : u_xlat5.xy;
    u_xlat16_0.xyz = textureGrad(_MainTex, u_xlat1.xy, vec4(u_xlat11.xyxx).xy, vec4(u_xlat0.xyxx).xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_0.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat1.xy = vs_TEXCOORD1.xz / _Sizes.yy;
    u_xlat16_1.xyz = texture(_MossTex, u_xlat1.xy).xyz;
    u_xlat16_9 = dot(u_xlat16_1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat15 = (-u_xlat16_4.x) + u_xlat16_9;
    u_xlat16 = vs_TEXCOORD1.z + vs_TEXCOORD1.x;
    u_xlat3.xy = vec2(u_xlat16) * vec2(0.230000004, 0.129999995);
    u_xlat13.xy = vs_TEXCOORD1.yy * vec2(0.272000015, 0.463999987);
    u_xlat16 = sin(u_xlat13.x);
    u_xlat16 = u_xlat16 * 1.60000002 + u_xlat3.x;
    u_xlat17 = sin(u_xlat3.y);
    u_xlat17 = u_xlat17 * 1.89999998 + u_xlat13.y;
    u_xlat17 = sin(u_xlat17);
    u_xlat16 = sin(u_xlat16);
    u_xlat16 = u_xlat16 * 0.100000001;
    u_xlat3.xy = vec2(u_xlat16) * vec2(u_xlat17) + vec2(0.219999999, -1.86264515e-09);
    u_xlat16 = u_xlat3.y * 1.20000005 + u_xlat2.y;
    u_xlat16_4.x = u_xlat3.x + 0.0299999993;
    u_xlat17 = u_xlat16_4.x * 2.0999999 + 0.449999988;
    u_xlat15 = u_xlat15 * 0.800000012 + u_xlat16;
    u_xlat15 = u_xlat15 + -0.550000012;
    u_xlat15 = u_xlat15 * 4.0;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat16 = u_xlat15 * -2.0 + 3.0;
    u_xlat15 = u_xlat15 * u_xlat15;
    u_xlat15 = u_xlat15 * u_xlat16;
    u_xlat15 = u_xlat15 * _Moss;
    u_xlat3.xyz = u_xlat16_0.xyz * vec3(u_xlat17);
    u_xlat0.xyz = (-u_xlat16_0.xyz) * vec3(u_xlat17) + u_xlat16_1.xyz;
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + u_xlat3.xyz;
    u_xlat0.xyz = u_xlat0.xyz * _Color.xyz;
    u_xlat16_4.xyz = u_xlat0.xyz * vs_COLOR0.xxx;
    u_xlat0 = u_xlat2.yyyy * vs_TEXCOORD7;
    u_xlat0 = vs_TEXCOORD6 * u_xlat2.xxxx + u_xlat0;
    u_xlat0 = vs_TEXCOORD8 * u_xlat2.zzzz + u_xlat0;
    u_xlat1.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat1.xyz = u_xlat1.xxx * _LightColor0.xyz;
    u_xlat1.xyz = u_xlat1.xyz * vs_TEXCOORD3.www + vs_TEXCOORD3.xyz;
    u_xlat2 = vs_TEXCOORD7 * vs_TEXCOORD7;
    u_xlat2 = vs_TEXCOORD6 * vs_TEXCOORD6 + u_xlat2;
    u_xlat2 = vs_TEXCOORD8 * vs_TEXCOORD8 + u_xlat2;
    u_xlat2 = max(u_xlat2, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat3 = inversesqrt(u_xlat2);
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat0 = max(u_xlat0, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat0 = u_xlat0 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat3 = (-u_xlat2) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat3 = max(u_xlat3, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat3 = u_xlat3 * u_xlat3;
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat3 = u_xlat2 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat2.xy = min(u_xlat2.yw, u_xlat2.xz);
    u_xlat16 = min(u_xlat2.y, u_xlat2.x);
    u_xlatb16 = u_xlat16<1.0;
    u_xlat0 = u_xlat0 / u_xlat3;
    u_xlat2.xyz = u_xlat0.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat0.xxx + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[2].xyz * u_xlat0.zzz + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[3].xyz * u_xlat0.www + u_xlat0.xyz;
    u_xlat0.xyz = bool(u_xlatb16) ? u_xlat0.xyz : vec3(0.0, 0.0, 0.0);
    u_xlat0.xyz = u_xlat0.xyz + u_xlat1.xyz;
    u_xlat0.xyz = u_xlat16_4.xyz * u_xlat0.xyz + (-unity_FogColor.xyz);
    u_xlat15 = vs_TEXCOORD4;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + unity_FogColor.xyz;
    SV_Target0.xyz = u_xlat0.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "VERTEXLIGHT_ON" }
"// 9033 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "STEREO_MULTIVIEW_ON" "VERTEXLIGHT_ON" }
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
uniform 	vec4 unity_4LightPosX0;
uniform 	vec4 unity_4LightPosY0;
uniform 	vec4 unity_4LightPosZ0;
uniform 	mediump vec4 unity_4LightAtten0;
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
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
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
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD4;
out highp vec3 vs_TEXCOORD1;
out highp vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out mediump vec4 vs_COLOR0;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
int u_xlati0;
vec4 u_xlat1;
mediump vec4 u_xlat16_2;
mediump vec4 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec2 u_xlat6;
vec3 u_xlat7;
vec3 u_xlat8;
vec2 u_xlat12;
float u_xlat15;
vec2 u_xlat19;
float u_xlat22;
void main()
{
    u_xlati0 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat7.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat7.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat7.xyz;
    u_xlat7.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat7.xyz;
    u_xlat7.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat7.xyz;
    u_xlat1 = u_xlat7.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati0 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati0] * u_xlat7.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati0 + 2)] * u_xlat7.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati0 + 3)];
    gl_Position = u_xlat1;
    u_xlat0.x = u_xlat1.z * unity_FogParams.x;
    u_xlat0.x = u_xlat0.x * (-u_xlat0.x);
    vs_TEXCOORD4 = exp2(u_xlat0.x);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat7.xyz;
    u_xlat1.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat1.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat1.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat0.x = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat0.x = inversesqrt(u_xlat0.x);
    u_xlat1.xyz = u_xlat0.xxx * u_xlat1.xyz;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
    u_xlat16_2.x = u_xlat1.y * u_xlat1.y;
    u_xlat16_2.x = u_xlat1.x * u_xlat1.x + (-u_xlat16_2.x);
    u_xlat16_3 = u_xlat1.yzzx * u_xlat1.xyzz;
    u_xlat16_4.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_4.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_4.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_2.xyz = unity_SHC.xyz * u_xlat16_2.xxx + u_xlat16_4.xyz;
    u_xlat1.w = 1.0;
    u_xlat16_3.x = dot(unity_SHAr, u_xlat1);
    u_xlat16_3.y = dot(unity_SHAg, u_xlat1);
    u_xlat16_3.z = dot(unity_SHAb, u_xlat1);
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat0.x = abs(u_xlat1.y) * 1.5 + 0.200000003;
    u_xlat8.xz = u_xlat7.xz + (-_DimRoomA.xz);
    u_xlat5.x = dot(u_xlat1.xz, u_xlat8.xz);
    u_xlat8.x = dot(u_xlat8.xz, u_xlat8.xz);
    u_xlat8.x = sqrt(u_xlat8.x);
    u_xlat22 = max(u_xlat8.x, 0.00100000005);
    u_xlat8.x = u_xlat8.x / _DimRoomA.w;
    u_xlat12.xy = u_xlat8.xx + vec2(-0.600000024, -0.949999988);
    u_xlat12.xy = u_xlat12.xy * vec2(5.00000048, 6.66666508);
    u_xlat12.xy = clamp(u_xlat12.xy, 0.0, 1.0);
    u_xlat8.x = u_xlat5.x / u_xlat22;
    u_xlat8.x = (-u_xlat8.x) * 2.0 + u_xlat0.x;
    u_xlat8.x = clamp(u_xlat8.x, 0.0, 1.0);
    u_xlat5.xw = u_xlat12.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat12.xy = u_xlat12.xy * u_xlat12.xy;
    u_xlat5.xy = (-u_xlat5.xw) * u_xlat12.xy + vec2(1.0, 1.0);
    u_xlat8.x = u_xlat8.x * u_xlat5.y;
    u_xlat8.x = max(u_xlat8.x, u_xlat5.x);
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat19.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat7.yy + (-u_xlat5.xy);
    u_xlat19.xy = vec2(1.0, 1.0) / u_xlat19.xy;
    u_xlat5.xy = u_xlat19.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat19.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat19.xy;
    u_xlat19.xy = u_xlat7.yy + (-_DimHeights.yw);
    u_xlat19.xy = u_xlat19.xy * vec2(2.5, 2.5);
    u_xlat19.xy = clamp(u_xlat19.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat19.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat19.xy = u_xlat19.xy * u_xlat19.xy;
    u_xlat19.xy = (-u_xlat6.xy) * u_xlat19.xy + vec2(1.0, 1.0);
    u_xlat5.xy = u_xlat19.xy * u_xlat5.xy;
    u_xlat8.x = u_xlat8.x * u_xlat5.x;
    u_xlat5.xz = u_xlat7.xz + (-_DimRoomB.xz);
    u_xlat1.x = dot(u_xlat1.xz, u_xlat5.xz);
    u_xlat15 = dot(u_xlat5.xz, u_xlat5.xz);
    u_xlat15 = sqrt(u_xlat15);
    u_xlat22 = max(u_xlat15, 0.00100000005);
    u_xlat15 = u_xlat15 / _DimRoomB.w;
    u_xlat5.xz = vec2(u_xlat15) + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat1.x = u_xlat1.x / u_xlat22;
    u_xlat0.x = (-u_xlat1.x) * 2.0 + u_xlat0.x;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat1.xz = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xz = u_xlat5.xz * u_xlat5.xz;
    u_xlat1.xz = (-u_xlat1.xz) * u_xlat5.xz + vec2(1.0, 1.0);
    u_xlat0.x = u_xlat0.x * u_xlat1.z;
    u_xlat0.x = max(u_xlat0.x, u_xlat1.x);
    u_xlat0.x = u_xlat5.y * u_xlat0.x;
    u_xlat0.x = max(u_xlat0.x, u_xlat8.x);
    u_xlat0.x = (-_DimLevel) * u_xlat0.x + 1.0;
    vs_TEXCOORD3.xyz = u_xlat0.xxx * u_xlat16_2.xyz;
    vs_TEXCOORD3.w = u_xlat0.x;
    u_xlat1 = (-u_xlat7.xxxx) + unity_4LightPosX0;
    u_xlat16_2 = unity_4LightAtten0 * vec4(0.0399999991, 0.0399999991, 0.0399999991, 0.0399999991);
    u_xlat16_2 = sqrt(u_xlat16_2);
    vs_TEXCOORD6 = u_xlat1 * u_xlat16_2;
    u_xlat1 = (-u_xlat7.yyyy) + unity_4LightPosY0;
    u_xlat0 = (-u_xlat7.zzzz) + unity_4LightPosZ0;
    vs_TEXCOORD8 = u_xlat16_2 * u_xlat0;
    vs_TEXCOORD7 = u_xlat16_2 * u_xlat1;
    vs_COLOR0 = in_COLOR0;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 unity_FogColor;
uniform 	mediump vec4 _LightColor0;
uniform 	mediump vec4 _Color;
uniform 	vec4 _Sizes;
uniform 	float _Moss;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _MossTex;
in highp  float vs_TEXCOORD4;
in highp  vec3 vs_TEXCOORD1;
in highp  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in mediump  vec4 vs_COLOR0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec4 u_xlat1;
mediump vec3 u_xlat16_1;
vec4 u_xlat2;
vec4 u_xlat3;
mediump vec3 u_xlat16_4;
vec2 u_xlat5;
bool u_xlatb5;
mediump float u_xlat16_9;
vec2 u_xlat11;
vec2 u_xlat13;
float u_xlat15;
float u_xlat16;
bool u_xlatb16;
float u_xlat17;
bool u_xlatb17;
void main()
{
    u_xlat0.xyz = vs_TEXCOORD1.xyz / _Sizes.xxx;
    u_xlat1.x = dot(u_xlat0.xz, vec2(0.709999979, 0.529999971));
    u_xlat1.x = sin(u_xlat1.x);
    u_xlat0.w = u_xlat1.x * 0.349999994 + u_xlat0.y;
    u_xlat1 = u_xlat0.xzxw + vec4(0.370000005, 0.370000005, 0.610000014, 0.610000014);
    u_xlat5.x = dot(vs_TEXCOORD2.xyz, vs_TEXCOORD2.xyz);
    u_xlat5.x = inversesqrt(u_xlat5.x);
    u_xlat2.xyz = u_xlat5.xxx * vs_TEXCOORD2.xyz;
    u_xlatb5 = abs(u_xlat2.z)<abs(u_xlat2.x);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat0.zw : u_xlat1.zw;
    u_xlatb17 = 0.75<abs(u_xlat2.y);
    u_xlat1.xy = (bool(u_xlatb17)) ? u_xlat1.xy : u_xlat11.xy;
    u_xlat3.xyz = dFdx(u_xlat0.xwz);
    u_xlat0.xzw = dFdy(u_xlat0.xwz);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat3.zy : u_xlat3.xy;
    u_xlat11.xy = (bool(u_xlatb17)) ? u_xlat3.xz : u_xlat11.xy;
    u_xlat5.xy = (bool(u_xlatb5)) ? u_xlat0.wz : u_xlat0.xz;
    u_xlat0.xy = (bool(u_xlatb17)) ? u_xlat0.xw : u_xlat5.xy;
    u_xlat16_0.xyz = textureGrad(_MainTex, u_xlat1.xy, vec4(u_xlat11.xyxx).xy, vec4(u_xlat0.xyxx).xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_0.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat1.xy = vs_TEXCOORD1.xz / _Sizes.yy;
    u_xlat16_1.xyz = texture(_MossTex, u_xlat1.xy).xyz;
    u_xlat16_9 = dot(u_xlat16_1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat15 = (-u_xlat16_4.x) + u_xlat16_9;
    u_xlat16 = vs_TEXCOORD1.z + vs_TEXCOORD1.x;
    u_xlat3.xy = vec2(u_xlat16) * vec2(0.230000004, 0.129999995);
    u_xlat13.xy = vs_TEXCOORD1.yy * vec2(0.272000015, 0.463999987);
    u_xlat16 = sin(u_xlat13.x);
    u_xlat16 = u_xlat16 * 1.60000002 + u_xlat3.x;
    u_xlat17 = sin(u_xlat3.y);
    u_xlat17 = u_xlat17 * 1.89999998 + u_xlat13.y;
    u_xlat17 = sin(u_xlat17);
    u_xlat16 = sin(u_xlat16);
    u_xlat16 = u_xlat16 * 0.100000001;
    u_xlat3.xy = vec2(u_xlat16) * vec2(u_xlat17) + vec2(0.219999999, -1.86264515e-09);
    u_xlat16 = u_xlat3.y * 1.20000005 + u_xlat2.y;
    u_xlat16_4.x = u_xlat3.x + 0.0299999993;
    u_xlat17 = u_xlat16_4.x * 2.0999999 + 0.449999988;
    u_xlat15 = u_xlat15 * 0.800000012 + u_xlat16;
    u_xlat15 = u_xlat15 + -0.550000012;
    u_xlat15 = u_xlat15 * 4.0;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat16 = u_xlat15 * -2.0 + 3.0;
    u_xlat15 = u_xlat15 * u_xlat15;
    u_xlat15 = u_xlat15 * u_xlat16;
    u_xlat15 = u_xlat15 * _Moss;
    u_xlat3.xyz = u_xlat16_0.xyz * vec3(u_xlat17);
    u_xlat0.xyz = (-u_xlat16_0.xyz) * vec3(u_xlat17) + u_xlat16_1.xyz;
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + u_xlat3.xyz;
    u_xlat0.xyz = u_xlat0.xyz * _Color.xyz;
    u_xlat16_4.xyz = u_xlat0.xyz * vs_COLOR0.xxx;
    u_xlat0 = u_xlat2.yyyy * vs_TEXCOORD7;
    u_xlat0 = vs_TEXCOORD6 * u_xlat2.xxxx + u_xlat0;
    u_xlat0 = vs_TEXCOORD8 * u_xlat2.zzzz + u_xlat0;
    u_xlat1.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat1.xyz = u_xlat1.xxx * _LightColor0.xyz;
    u_xlat1.xyz = u_xlat1.xyz * vs_TEXCOORD3.www + vs_TEXCOORD3.xyz;
    u_xlat2 = vs_TEXCOORD7 * vs_TEXCOORD7;
    u_xlat2 = vs_TEXCOORD6 * vs_TEXCOORD6 + u_xlat2;
    u_xlat2 = vs_TEXCOORD8 * vs_TEXCOORD8 + u_xlat2;
    u_xlat2 = max(u_xlat2, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat3 = inversesqrt(u_xlat2);
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat0 = max(u_xlat0, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat0 = u_xlat0 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat3 = (-u_xlat2) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat3 = max(u_xlat3, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat3 = u_xlat3 * u_xlat3;
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat3 = u_xlat2 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat2.xy = min(u_xlat2.yw, u_xlat2.xz);
    u_xlat16 = min(u_xlat2.y, u_xlat2.x);
    u_xlatb16 = u_xlat16<1.0;
    u_xlat0 = u_xlat0 / u_xlat3;
    u_xlat2.xyz = u_xlat0.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat0.xxx + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[2].xyz * u_xlat0.zzz + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[3].xyz * u_xlat0.www + u_xlat0.xyz;
    u_xlat0.xyz = bool(u_xlatb16) ? u_xlat0.xyz : vec3(0.0, 0.0, 0.0);
    u_xlat0.xyz = u_xlat0.xyz + u_xlat1.xyz;
    u_xlat0.xyz = u_xlat16_4.xyz * u_xlat0.xyz + (-unity_FogColor.xyz);
    u_xlat15 = vs_TEXCOORD4;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + unity_FogColor.xyz;
    SV_Target0.xyz = u_xlat0.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "STEREO_MULTIVIEW_ON" "VERTEXLIGHT_ON" }
"// 9379 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "LIGHTPROBE_SH" "VERTEXLIGHT_ON" }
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
uniform 	vec4 unity_4LightPosX0;
uniform 	vec4 unity_4LightPosY0;
uniform 	vec4 unity_4LightPosZ0;
uniform 	mediump vec4 unity_4LightAtten0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 unity_FogParams;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD4;
out highp vec3 vs_TEXCOORD1;
out highp vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out mediump vec4 vs_COLOR0;
vec4 u_xlat0;
vec4 u_xlat1;
mediump vec4 u_xlat16_2;
mediump vec4 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec2 u_xlat6;
vec3 u_xlat8;
vec2 u_xlat12;
float u_xlat15;
vec2 u_xlat19;
float u_xlat21;
float u_xlat22;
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
    u_xlat21 = u_xlat1.z * unity_FogParams.x;
    u_xlat21 = u_xlat21 * (-u_xlat21);
    vs_TEXCOORD4 = exp2(u_xlat21);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat0.xyz;
    u_xlat1.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat1.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat1.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat21 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat21 = inversesqrt(u_xlat21);
    u_xlat1.xyz = vec3(u_xlat21) * u_xlat1.xyz;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
    u_xlat16_2.x = u_xlat1.y * u_xlat1.y;
    u_xlat16_2.x = u_xlat1.x * u_xlat1.x + (-u_xlat16_2.x);
    u_xlat16_3 = u_xlat1.yzzx * u_xlat1.xyzz;
    u_xlat16_4.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_4.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_4.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_2.xyz = unity_SHC.xyz * u_xlat16_2.xxx + u_xlat16_4.xyz;
    u_xlat1.w = 1.0;
    u_xlat16_3.x = dot(unity_SHAr, u_xlat1);
    u_xlat16_3.y = dot(unity_SHAg, u_xlat1);
    u_xlat16_3.z = dot(unity_SHAb, u_xlat1);
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat21 = abs(u_xlat1.y) * 1.5 + 0.200000003;
    u_xlat8.xz = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat5.x = dot(u_xlat1.xz, u_xlat8.xz);
    u_xlat8.x = dot(u_xlat8.xz, u_xlat8.xz);
    u_xlat8.x = sqrt(u_xlat8.x);
    u_xlat22 = max(u_xlat8.x, 0.00100000005);
    u_xlat8.x = u_xlat8.x / _DimRoomA.w;
    u_xlat12.xy = u_xlat8.xx + vec2(-0.600000024, -0.949999988);
    u_xlat12.xy = u_xlat12.xy * vec2(5.00000048, 6.66666508);
    u_xlat12.xy = clamp(u_xlat12.xy, 0.0, 1.0);
    u_xlat8.x = u_xlat5.x / u_xlat22;
    u_xlat8.x = (-u_xlat8.x) * 2.0 + u_xlat21;
    u_xlat8.x = clamp(u_xlat8.x, 0.0, 1.0);
    u_xlat5.xw = u_xlat12.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat12.xy = u_xlat12.xy * u_xlat12.xy;
    u_xlat5.xy = (-u_xlat5.xw) * u_xlat12.xy + vec2(1.0, 1.0);
    u_xlat8.x = u_xlat8.x * u_xlat5.y;
    u_xlat8.x = max(u_xlat8.x, u_xlat5.x);
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat19.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat19.xy = vec2(1.0, 1.0) / u_xlat19.xy;
    u_xlat5.xy = u_xlat19.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat19.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat19.xy;
    u_xlat19.xy = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat19.xy = u_xlat19.xy * vec2(2.5, 2.5);
    u_xlat19.xy = clamp(u_xlat19.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat19.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat19.xy = u_xlat19.xy * u_xlat19.xy;
    u_xlat19.xy = (-u_xlat6.xy) * u_xlat19.xy + vec2(1.0, 1.0);
    u_xlat5.xy = u_xlat19.xy * u_xlat5.xy;
    u_xlat8.x = u_xlat8.x * u_xlat5.x;
    u_xlat5.xz = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat1.x = dot(u_xlat1.xz, u_xlat5.xz);
    u_xlat15 = dot(u_xlat5.xz, u_xlat5.xz);
    u_xlat15 = sqrt(u_xlat15);
    u_xlat22 = max(u_xlat15, 0.00100000005);
    u_xlat15 = u_xlat15 / _DimRoomB.w;
    u_xlat5.xz = vec2(u_xlat15) + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat1.x = u_xlat1.x / u_xlat22;
    u_xlat21 = (-u_xlat1.x) * 2.0 + u_xlat21;
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat1.xz = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xz = u_xlat5.xz * u_xlat5.xz;
    u_xlat1.xz = (-u_xlat1.xz) * u_xlat5.xz + vec2(1.0, 1.0);
    u_xlat21 = u_xlat21 * u_xlat1.z;
    u_xlat21 = max(u_xlat21, u_xlat1.x);
    u_xlat21 = u_xlat5.y * u_xlat21;
    u_xlat21 = max(u_xlat21, u_xlat8.x);
    u_xlat21 = (-_DimLevel) * u_xlat21 + 1.0;
    vs_TEXCOORD3.xyz = vec3(u_xlat21) * u_xlat16_2.xyz;
    vs_TEXCOORD3.w = u_xlat21;
    u_xlat1 = (-u_xlat0.xxxx) + unity_4LightPosX0;
    u_xlat16_2 = unity_4LightAtten0 * vec4(0.0399999991, 0.0399999991, 0.0399999991, 0.0399999991);
    u_xlat16_2 = sqrt(u_xlat16_2);
    vs_TEXCOORD6 = u_xlat1 * u_xlat16_2;
    u_xlat1 = (-u_xlat0.yyyy) + unity_4LightPosY0;
    u_xlat0 = (-u_xlat0.zzzz) + unity_4LightPosZ0;
    vs_TEXCOORD8 = u_xlat16_2 * u_xlat0;
    vs_TEXCOORD7 = u_xlat16_2 * u_xlat1;
    vs_COLOR0 = in_COLOR0;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 unity_FogColor;
uniform 	mediump vec4 _LightColor0;
uniform 	mediump vec4 _Color;
uniform 	vec4 _Sizes;
uniform 	float _Moss;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _MossTex;
in highp  float vs_TEXCOORD4;
in highp  vec3 vs_TEXCOORD1;
in highp  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in mediump  vec4 vs_COLOR0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec4 u_xlat1;
mediump vec3 u_xlat16_1;
vec4 u_xlat2;
vec4 u_xlat3;
mediump vec3 u_xlat16_4;
vec2 u_xlat5;
bool u_xlatb5;
mediump float u_xlat16_9;
vec2 u_xlat11;
vec2 u_xlat13;
float u_xlat15;
float u_xlat16;
bool u_xlatb16;
float u_xlat17;
bool u_xlatb17;
void main()
{
    u_xlat0.xyz = vs_TEXCOORD1.xyz / _Sizes.xxx;
    u_xlat1.x = dot(u_xlat0.xz, vec2(0.709999979, 0.529999971));
    u_xlat1.x = sin(u_xlat1.x);
    u_xlat0.w = u_xlat1.x * 0.349999994 + u_xlat0.y;
    u_xlat1 = u_xlat0.xzxw + vec4(0.370000005, 0.370000005, 0.610000014, 0.610000014);
    u_xlat5.x = dot(vs_TEXCOORD2.xyz, vs_TEXCOORD2.xyz);
    u_xlat5.x = inversesqrt(u_xlat5.x);
    u_xlat2.xyz = u_xlat5.xxx * vs_TEXCOORD2.xyz;
    u_xlatb5 = abs(u_xlat2.z)<abs(u_xlat2.x);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat0.zw : u_xlat1.zw;
    u_xlatb17 = 0.75<abs(u_xlat2.y);
    u_xlat1.xy = (bool(u_xlatb17)) ? u_xlat1.xy : u_xlat11.xy;
    u_xlat3.xyz = dFdx(u_xlat0.xwz);
    u_xlat0.xzw = dFdy(u_xlat0.xwz);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat3.zy : u_xlat3.xy;
    u_xlat11.xy = (bool(u_xlatb17)) ? u_xlat3.xz : u_xlat11.xy;
    u_xlat5.xy = (bool(u_xlatb5)) ? u_xlat0.wz : u_xlat0.xz;
    u_xlat0.xy = (bool(u_xlatb17)) ? u_xlat0.xw : u_xlat5.xy;
    u_xlat16_0.xyz = textureGrad(_MainTex, u_xlat1.xy, vec4(u_xlat11.xyxx).xy, vec4(u_xlat0.xyxx).xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_0.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat1.xy = vs_TEXCOORD1.xz / _Sizes.yy;
    u_xlat16_1.xyz = texture(_MossTex, u_xlat1.xy).xyz;
    u_xlat16_9 = dot(u_xlat16_1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat15 = (-u_xlat16_4.x) + u_xlat16_9;
    u_xlat16 = vs_TEXCOORD1.z + vs_TEXCOORD1.x;
    u_xlat3.xy = vec2(u_xlat16) * vec2(0.230000004, 0.129999995);
    u_xlat13.xy = vs_TEXCOORD1.yy * vec2(0.272000015, 0.463999987);
    u_xlat16 = sin(u_xlat13.x);
    u_xlat16 = u_xlat16 * 1.60000002 + u_xlat3.x;
    u_xlat17 = sin(u_xlat3.y);
    u_xlat17 = u_xlat17 * 1.89999998 + u_xlat13.y;
    u_xlat17 = sin(u_xlat17);
    u_xlat16 = sin(u_xlat16);
    u_xlat16 = u_xlat16 * 0.100000001;
    u_xlat3.xy = vec2(u_xlat16) * vec2(u_xlat17) + vec2(0.219999999, -1.86264515e-09);
    u_xlat16 = u_xlat3.y * 1.20000005 + u_xlat2.y;
    u_xlat16_4.x = u_xlat3.x + 0.0299999993;
    u_xlat17 = u_xlat16_4.x * 2.0999999 + 0.449999988;
    u_xlat15 = u_xlat15 * 0.800000012 + u_xlat16;
    u_xlat15 = u_xlat15 + -0.550000012;
    u_xlat15 = u_xlat15 * 4.0;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat16 = u_xlat15 * -2.0 + 3.0;
    u_xlat15 = u_xlat15 * u_xlat15;
    u_xlat15 = u_xlat15 * u_xlat16;
    u_xlat15 = u_xlat15 * _Moss;
    u_xlat3.xyz = u_xlat16_0.xyz * vec3(u_xlat17);
    u_xlat0.xyz = (-u_xlat16_0.xyz) * vec3(u_xlat17) + u_xlat16_1.xyz;
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + u_xlat3.xyz;
    u_xlat0.xyz = u_xlat0.xyz * _Color.xyz;
    u_xlat16_4.xyz = u_xlat0.xyz * vs_COLOR0.xxx;
    u_xlat0 = u_xlat2.yyyy * vs_TEXCOORD7;
    u_xlat0 = vs_TEXCOORD6 * u_xlat2.xxxx + u_xlat0;
    u_xlat0 = vs_TEXCOORD8 * u_xlat2.zzzz + u_xlat0;
    u_xlat1.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat1.xyz = u_xlat1.xxx * _LightColor0.xyz;
    u_xlat1.xyz = u_xlat1.xyz * vs_TEXCOORD3.www + vs_TEXCOORD3.xyz;
    u_xlat2 = vs_TEXCOORD7 * vs_TEXCOORD7;
    u_xlat2 = vs_TEXCOORD6 * vs_TEXCOORD6 + u_xlat2;
    u_xlat2 = vs_TEXCOORD8 * vs_TEXCOORD8 + u_xlat2;
    u_xlat2 = max(u_xlat2, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat3 = inversesqrt(u_xlat2);
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat0 = max(u_xlat0, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat0 = u_xlat0 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat3 = (-u_xlat2) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat3 = max(u_xlat3, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat3 = u_xlat3 * u_xlat3;
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat3 = u_xlat2 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat2.xy = min(u_xlat2.yw, u_xlat2.xz);
    u_xlat16 = min(u_xlat2.y, u_xlat2.x);
    u_xlatb16 = u_xlat16<1.0;
    u_xlat0 = u_xlat0 / u_xlat3;
    u_xlat2.xyz = u_xlat0.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat0.xxx + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[2].xyz * u_xlat0.zzz + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[3].xyz * u_xlat0.www + u_xlat0.xyz;
    u_xlat0.xyz = bool(u_xlatb16) ? u_xlat0.xyz : vec3(0.0, 0.0, 0.0);
    u_xlat0.xyz = u_xlat0.xyz + u_xlat1.xyz;
    u_xlat0.xyz = u_xlat16_4.xyz * u_xlat0.xyz + (-unity_FogColor.xyz);
    u_xlat15 = vs_TEXCOORD4;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + unity_FogColor.xyz;
    SV_Target0.xyz = u_xlat0.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "LIGHTPROBE_SH" "VERTEXLIGHT_ON" }
"// 9033 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "LIGHTPROBE_SH" "STEREO_MULTIVIEW_ON" "VERTEXLIGHT_ON" }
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
uniform 	vec4 unity_4LightPosX0;
uniform 	vec4 unity_4LightPosY0;
uniform 	vec4 unity_4LightPosZ0;
uniform 	mediump vec4 unity_4LightAtten0;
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
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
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
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD4;
out highp vec3 vs_TEXCOORD1;
out highp vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out mediump vec4 vs_COLOR0;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
int u_xlati0;
vec4 u_xlat1;
mediump vec4 u_xlat16_2;
mediump vec4 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec2 u_xlat6;
vec3 u_xlat7;
vec3 u_xlat8;
vec2 u_xlat12;
float u_xlat15;
vec2 u_xlat19;
float u_xlat22;
void main()
{
    u_xlati0 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat7.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat7.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat7.xyz;
    u_xlat7.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat7.xyz;
    u_xlat7.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat7.xyz;
    u_xlat1 = u_xlat7.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati0 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati0] * u_xlat7.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati0 + 2)] * u_xlat7.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati0 + 3)];
    gl_Position = u_xlat1;
    u_xlat0.x = u_xlat1.z * unity_FogParams.x;
    u_xlat0.x = u_xlat0.x * (-u_xlat0.x);
    vs_TEXCOORD4 = exp2(u_xlat0.x);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat7.xyz;
    u_xlat1.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat1.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat1.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat0.x = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat0.x = inversesqrt(u_xlat0.x);
    u_xlat1.xyz = u_xlat0.xxx * u_xlat1.xyz;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
    u_xlat16_2.x = u_xlat1.y * u_xlat1.y;
    u_xlat16_2.x = u_xlat1.x * u_xlat1.x + (-u_xlat16_2.x);
    u_xlat16_3 = u_xlat1.yzzx * u_xlat1.xyzz;
    u_xlat16_4.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_4.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_4.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_2.xyz = unity_SHC.xyz * u_xlat16_2.xxx + u_xlat16_4.xyz;
    u_xlat1.w = 1.0;
    u_xlat16_3.x = dot(unity_SHAr, u_xlat1);
    u_xlat16_3.y = dot(unity_SHAg, u_xlat1);
    u_xlat16_3.z = dot(unity_SHAb, u_xlat1);
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat0.x = abs(u_xlat1.y) * 1.5 + 0.200000003;
    u_xlat8.xz = u_xlat7.xz + (-_DimRoomA.xz);
    u_xlat5.x = dot(u_xlat1.xz, u_xlat8.xz);
    u_xlat8.x = dot(u_xlat8.xz, u_xlat8.xz);
    u_xlat8.x = sqrt(u_xlat8.x);
    u_xlat22 = max(u_xlat8.x, 0.00100000005);
    u_xlat8.x = u_xlat8.x / _DimRoomA.w;
    u_xlat12.xy = u_xlat8.xx + vec2(-0.600000024, -0.949999988);
    u_xlat12.xy = u_xlat12.xy * vec2(5.00000048, 6.66666508);
    u_xlat12.xy = clamp(u_xlat12.xy, 0.0, 1.0);
    u_xlat8.x = u_xlat5.x / u_xlat22;
    u_xlat8.x = (-u_xlat8.x) * 2.0 + u_xlat0.x;
    u_xlat8.x = clamp(u_xlat8.x, 0.0, 1.0);
    u_xlat5.xw = u_xlat12.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat12.xy = u_xlat12.xy * u_xlat12.xy;
    u_xlat5.xy = (-u_xlat5.xw) * u_xlat12.xy + vec2(1.0, 1.0);
    u_xlat8.x = u_xlat8.x * u_xlat5.y;
    u_xlat8.x = max(u_xlat8.x, u_xlat5.x);
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat19.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat7.yy + (-u_xlat5.xy);
    u_xlat19.xy = vec2(1.0, 1.0) / u_xlat19.xy;
    u_xlat5.xy = u_xlat19.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat19.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat19.xy;
    u_xlat19.xy = u_xlat7.yy + (-_DimHeights.yw);
    u_xlat19.xy = u_xlat19.xy * vec2(2.5, 2.5);
    u_xlat19.xy = clamp(u_xlat19.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat19.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat19.xy = u_xlat19.xy * u_xlat19.xy;
    u_xlat19.xy = (-u_xlat6.xy) * u_xlat19.xy + vec2(1.0, 1.0);
    u_xlat5.xy = u_xlat19.xy * u_xlat5.xy;
    u_xlat8.x = u_xlat8.x * u_xlat5.x;
    u_xlat5.xz = u_xlat7.xz + (-_DimRoomB.xz);
    u_xlat1.x = dot(u_xlat1.xz, u_xlat5.xz);
    u_xlat15 = dot(u_xlat5.xz, u_xlat5.xz);
    u_xlat15 = sqrt(u_xlat15);
    u_xlat22 = max(u_xlat15, 0.00100000005);
    u_xlat15 = u_xlat15 / _DimRoomB.w;
    u_xlat5.xz = vec2(u_xlat15) + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat1.x = u_xlat1.x / u_xlat22;
    u_xlat0.x = (-u_xlat1.x) * 2.0 + u_xlat0.x;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat1.xz = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xz = u_xlat5.xz * u_xlat5.xz;
    u_xlat1.xz = (-u_xlat1.xz) * u_xlat5.xz + vec2(1.0, 1.0);
    u_xlat0.x = u_xlat0.x * u_xlat1.z;
    u_xlat0.x = max(u_xlat0.x, u_xlat1.x);
    u_xlat0.x = u_xlat5.y * u_xlat0.x;
    u_xlat0.x = max(u_xlat0.x, u_xlat8.x);
    u_xlat0.x = (-_DimLevel) * u_xlat0.x + 1.0;
    vs_TEXCOORD3.xyz = u_xlat0.xxx * u_xlat16_2.xyz;
    vs_TEXCOORD3.w = u_xlat0.x;
    u_xlat1 = (-u_xlat7.xxxx) + unity_4LightPosX0;
    u_xlat16_2 = unity_4LightAtten0 * vec4(0.0399999991, 0.0399999991, 0.0399999991, 0.0399999991);
    u_xlat16_2 = sqrt(u_xlat16_2);
    vs_TEXCOORD6 = u_xlat1 * u_xlat16_2;
    u_xlat1 = (-u_xlat7.yyyy) + unity_4LightPosY0;
    u_xlat0 = (-u_xlat7.zzzz) + unity_4LightPosZ0;
    vs_TEXCOORD8 = u_xlat16_2 * u_xlat0;
    vs_TEXCOORD7 = u_xlat16_2 * u_xlat1;
    vs_COLOR0 = in_COLOR0;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 unity_FogColor;
uniform 	mediump vec4 _LightColor0;
uniform 	mediump vec4 _Color;
uniform 	vec4 _Sizes;
uniform 	float _Moss;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _MossTex;
in highp  float vs_TEXCOORD4;
in highp  vec3 vs_TEXCOORD1;
in highp  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in mediump  vec4 vs_COLOR0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec4 u_xlat1;
mediump vec3 u_xlat16_1;
vec4 u_xlat2;
vec4 u_xlat3;
mediump vec3 u_xlat16_4;
vec2 u_xlat5;
bool u_xlatb5;
mediump float u_xlat16_9;
vec2 u_xlat11;
vec2 u_xlat13;
float u_xlat15;
float u_xlat16;
bool u_xlatb16;
float u_xlat17;
bool u_xlatb17;
void main()
{
    u_xlat0.xyz = vs_TEXCOORD1.xyz / _Sizes.xxx;
    u_xlat1.x = dot(u_xlat0.xz, vec2(0.709999979, 0.529999971));
    u_xlat1.x = sin(u_xlat1.x);
    u_xlat0.w = u_xlat1.x * 0.349999994 + u_xlat0.y;
    u_xlat1 = u_xlat0.xzxw + vec4(0.370000005, 0.370000005, 0.610000014, 0.610000014);
    u_xlat5.x = dot(vs_TEXCOORD2.xyz, vs_TEXCOORD2.xyz);
    u_xlat5.x = inversesqrt(u_xlat5.x);
    u_xlat2.xyz = u_xlat5.xxx * vs_TEXCOORD2.xyz;
    u_xlatb5 = abs(u_xlat2.z)<abs(u_xlat2.x);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat0.zw : u_xlat1.zw;
    u_xlatb17 = 0.75<abs(u_xlat2.y);
    u_xlat1.xy = (bool(u_xlatb17)) ? u_xlat1.xy : u_xlat11.xy;
    u_xlat3.xyz = dFdx(u_xlat0.xwz);
    u_xlat0.xzw = dFdy(u_xlat0.xwz);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat3.zy : u_xlat3.xy;
    u_xlat11.xy = (bool(u_xlatb17)) ? u_xlat3.xz : u_xlat11.xy;
    u_xlat5.xy = (bool(u_xlatb5)) ? u_xlat0.wz : u_xlat0.xz;
    u_xlat0.xy = (bool(u_xlatb17)) ? u_xlat0.xw : u_xlat5.xy;
    u_xlat16_0.xyz = textureGrad(_MainTex, u_xlat1.xy, vec4(u_xlat11.xyxx).xy, vec4(u_xlat0.xyxx).xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_0.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat1.xy = vs_TEXCOORD1.xz / _Sizes.yy;
    u_xlat16_1.xyz = texture(_MossTex, u_xlat1.xy).xyz;
    u_xlat16_9 = dot(u_xlat16_1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat15 = (-u_xlat16_4.x) + u_xlat16_9;
    u_xlat16 = vs_TEXCOORD1.z + vs_TEXCOORD1.x;
    u_xlat3.xy = vec2(u_xlat16) * vec2(0.230000004, 0.129999995);
    u_xlat13.xy = vs_TEXCOORD1.yy * vec2(0.272000015, 0.463999987);
    u_xlat16 = sin(u_xlat13.x);
    u_xlat16 = u_xlat16 * 1.60000002 + u_xlat3.x;
    u_xlat17 = sin(u_xlat3.y);
    u_xlat17 = u_xlat17 * 1.89999998 + u_xlat13.y;
    u_xlat17 = sin(u_xlat17);
    u_xlat16 = sin(u_xlat16);
    u_xlat16 = u_xlat16 * 0.100000001;
    u_xlat3.xy = vec2(u_xlat16) * vec2(u_xlat17) + vec2(0.219999999, -1.86264515e-09);
    u_xlat16 = u_xlat3.y * 1.20000005 + u_xlat2.y;
    u_xlat16_4.x = u_xlat3.x + 0.0299999993;
    u_xlat17 = u_xlat16_4.x * 2.0999999 + 0.449999988;
    u_xlat15 = u_xlat15 * 0.800000012 + u_xlat16;
    u_xlat15 = u_xlat15 + -0.550000012;
    u_xlat15 = u_xlat15 * 4.0;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat16 = u_xlat15 * -2.0 + 3.0;
    u_xlat15 = u_xlat15 * u_xlat15;
    u_xlat15 = u_xlat15 * u_xlat16;
    u_xlat15 = u_xlat15 * _Moss;
    u_xlat3.xyz = u_xlat16_0.xyz * vec3(u_xlat17);
    u_xlat0.xyz = (-u_xlat16_0.xyz) * vec3(u_xlat17) + u_xlat16_1.xyz;
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + u_xlat3.xyz;
    u_xlat0.xyz = u_xlat0.xyz * _Color.xyz;
    u_xlat16_4.xyz = u_xlat0.xyz * vs_COLOR0.xxx;
    u_xlat0 = u_xlat2.yyyy * vs_TEXCOORD7;
    u_xlat0 = vs_TEXCOORD6 * u_xlat2.xxxx + u_xlat0;
    u_xlat0 = vs_TEXCOORD8 * u_xlat2.zzzz + u_xlat0;
    u_xlat1.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat1.xyz = u_xlat1.xxx * _LightColor0.xyz;
    u_xlat1.xyz = u_xlat1.xyz * vs_TEXCOORD3.www + vs_TEXCOORD3.xyz;
    u_xlat2 = vs_TEXCOORD7 * vs_TEXCOORD7;
    u_xlat2 = vs_TEXCOORD6 * vs_TEXCOORD6 + u_xlat2;
    u_xlat2 = vs_TEXCOORD8 * vs_TEXCOORD8 + u_xlat2;
    u_xlat2 = max(u_xlat2, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat3 = inversesqrt(u_xlat2);
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat0 = max(u_xlat0, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat0 = u_xlat0 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat3 = (-u_xlat2) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat3 = max(u_xlat3, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat3 = u_xlat3 * u_xlat3;
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat3 = u_xlat2 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat2.xy = min(u_xlat2.yw, u_xlat2.xz);
    u_xlat16 = min(u_xlat2.y, u_xlat2.x);
    u_xlatb16 = u_xlat16<1.0;
    u_xlat0 = u_xlat0 / u_xlat3;
    u_xlat2.xyz = u_xlat0.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat0.xxx + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[2].xyz * u_xlat0.zzz + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[3].xyz * u_xlat0.www + u_xlat0.xyz;
    u_xlat0.xyz = bool(u_xlatb16) ? u_xlat0.xyz : vec3(0.0, 0.0, 0.0);
    u_xlat0.xyz = u_xlat0.xyz + u_xlat1.xyz;
    u_xlat0.xyz = u_xlat16_4.xyz * u_xlat0.xyz + (-unity_FogColor.xyz);
    u_xlat15 = vs_TEXCOORD4;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + unity_FogColor.xyz;
    SV_Target0.xyz = u_xlat0.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "LIGHTPROBE_SH" "STEREO_MULTIVIEW_ON" "VERTEXLIGHT_ON" }
"// 9379 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "SHADOWS_SCREEN" "VERTEXLIGHT_ON" }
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
uniform 	vec4 unity_4LightPosX0;
uniform 	vec4 unity_4LightPosY0;
uniform 	vec4 unity_4LightPosZ0;
uniform 	mediump vec4 unity_4LightAtten0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 unity_FogParams;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD4;
out highp vec3 vs_TEXCOORD1;
out highp vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD5;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out mediump vec4 vs_COLOR0;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
mediump vec4 u_xlat16_2;
mediump vec4 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec2 u_xlat6;
vec3 u_xlat8;
vec2 u_xlat12;
float u_xlat15;
vec2 u_xlat19;
float u_xlat21;
float u_xlat22;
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
    u_xlat21 = u_xlat1.z * unity_FogParams.x;
    u_xlat21 = u_xlat21 * (-u_xlat21);
    vs_TEXCOORD4 = exp2(u_xlat21);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat0.xyz;
    u_xlat1.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat1.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat1.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat21 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat21 = inversesqrt(u_xlat21);
    u_xlat1.xyz = vec3(u_xlat21) * u_xlat1.xyz;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
    u_xlat16_2.x = u_xlat1.y * u_xlat1.y;
    u_xlat16_2.x = u_xlat1.x * u_xlat1.x + (-u_xlat16_2.x);
    u_xlat16_3 = u_xlat1.yzzx * u_xlat1.xyzz;
    u_xlat16_4.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_4.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_4.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_2.xyz = unity_SHC.xyz * u_xlat16_2.xxx + u_xlat16_4.xyz;
    u_xlat1.w = 1.0;
    u_xlat16_3.x = dot(unity_SHAr, u_xlat1);
    u_xlat16_3.y = dot(unity_SHAg, u_xlat1);
    u_xlat16_3.z = dot(unity_SHAb, u_xlat1);
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat21 = abs(u_xlat1.y) * 1.5 + 0.200000003;
    u_xlat8.xz = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat5.x = dot(u_xlat1.xz, u_xlat8.xz);
    u_xlat8.x = dot(u_xlat8.xz, u_xlat8.xz);
    u_xlat8.x = sqrt(u_xlat8.x);
    u_xlat22 = max(u_xlat8.x, 0.00100000005);
    u_xlat8.x = u_xlat8.x / _DimRoomA.w;
    u_xlat12.xy = u_xlat8.xx + vec2(-0.600000024, -0.949999988);
    u_xlat12.xy = u_xlat12.xy * vec2(5.00000048, 6.66666508);
    u_xlat12.xy = clamp(u_xlat12.xy, 0.0, 1.0);
    u_xlat8.x = u_xlat5.x / u_xlat22;
    u_xlat8.x = (-u_xlat8.x) * 2.0 + u_xlat21;
    u_xlat8.x = clamp(u_xlat8.x, 0.0, 1.0);
    u_xlat5.xw = u_xlat12.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat12.xy = u_xlat12.xy * u_xlat12.xy;
    u_xlat5.xy = (-u_xlat5.xw) * u_xlat12.xy + vec2(1.0, 1.0);
    u_xlat8.x = u_xlat8.x * u_xlat5.y;
    u_xlat8.x = max(u_xlat8.x, u_xlat5.x);
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat19.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat19.xy = vec2(1.0, 1.0) / u_xlat19.xy;
    u_xlat5.xy = u_xlat19.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat19.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat19.xy;
    u_xlat19.xy = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat19.xy = u_xlat19.xy * vec2(2.5, 2.5);
    u_xlat19.xy = clamp(u_xlat19.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat19.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat19.xy = u_xlat19.xy * u_xlat19.xy;
    u_xlat19.xy = (-u_xlat6.xy) * u_xlat19.xy + vec2(1.0, 1.0);
    u_xlat5.xy = u_xlat19.xy * u_xlat5.xy;
    u_xlat8.x = u_xlat8.x * u_xlat5.x;
    u_xlat5.xz = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat1.x = dot(u_xlat1.xz, u_xlat5.xz);
    u_xlat15 = dot(u_xlat5.xz, u_xlat5.xz);
    u_xlat15 = sqrt(u_xlat15);
    u_xlat22 = max(u_xlat15, 0.00100000005);
    u_xlat15 = u_xlat15 / _DimRoomB.w;
    u_xlat5.xz = vec2(u_xlat15) + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat1.x = u_xlat1.x / u_xlat22;
    u_xlat21 = (-u_xlat1.x) * 2.0 + u_xlat21;
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat1.xz = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xz = u_xlat5.xz * u_xlat5.xz;
    u_xlat1.xz = (-u_xlat1.xz) * u_xlat5.xz + vec2(1.0, 1.0);
    u_xlat21 = u_xlat21 * u_xlat1.z;
    u_xlat21 = max(u_xlat21, u_xlat1.x);
    u_xlat21 = u_xlat5.y * u_xlat21;
    u_xlat21 = max(u_xlat21, u_xlat8.x);
    u_xlat21 = (-_DimLevel) * u_xlat21 + 1.0;
    vs_TEXCOORD3.xyz = vec3(u_xlat21) * u_xlat16_2.xyz;
    vs_TEXCOORD3.w = u_xlat21;
    u_xlat1 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat1;
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat2 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat1.zzzz + u_xlat2;
    vs_TEXCOORD5 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat1.wwww + u_xlat2;
    u_xlat1 = (-u_xlat0.xxxx) + unity_4LightPosX0;
    u_xlat16_2 = unity_4LightAtten0 * vec4(0.0399999991, 0.0399999991, 0.0399999991, 0.0399999991);
    u_xlat16_2 = sqrt(u_xlat16_2);
    vs_TEXCOORD6 = u_xlat1 * u_xlat16_2;
    u_xlat1 = (-u_xlat0.yyyy) + unity_4LightPosY0;
    u_xlat0 = (-u_xlat0.zzzz) + unity_4LightPosZ0;
    vs_TEXCOORD8 = u_xlat16_2 * u_xlat0;
    vs_TEXCOORD7 = u_xlat16_2 * u_xlat1;
    vs_COLOR0 = in_COLOR0;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 unity_FogColor;
uniform 	mediump vec4 _LightColor0;
uniform 	mediump vec4 _Color;
uniform 	vec4 _Sizes;
uniform 	float _Moss;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _MossTex;
UNITY_LOCATION(2) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(3) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  float vs_TEXCOORD4;
in highp  vec3 vs_TEXCOORD1;
in highp  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD5;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in mediump  vec4 vs_COLOR0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec4 u_xlat1;
mediump vec3 u_xlat16_1;
vec4 u_xlat2;
vec4 u_xlat3;
mediump vec3 u_xlat16_4;
vec2 u_xlat5;
bool u_xlatb5;
mediump float u_xlat16_9;
vec2 u_xlat11;
vec2 u_xlat13;
float u_xlat15;
float u_xlat16;
bool u_xlatb16;
float u_xlat17;
bool u_xlatb17;
void main()
{
    u_xlat0.xyz = vs_TEXCOORD1.xyz / _Sizes.xxx;
    u_xlat1.x = dot(u_xlat0.xz, vec2(0.709999979, 0.529999971));
    u_xlat1.x = sin(u_xlat1.x);
    u_xlat0.w = u_xlat1.x * 0.349999994 + u_xlat0.y;
    u_xlat1 = u_xlat0.xzxw + vec4(0.370000005, 0.370000005, 0.610000014, 0.610000014);
    u_xlat5.x = dot(vs_TEXCOORD2.xyz, vs_TEXCOORD2.xyz);
    u_xlat5.x = inversesqrt(u_xlat5.x);
    u_xlat2.xyz = u_xlat5.xxx * vs_TEXCOORD2.xyz;
    u_xlatb5 = abs(u_xlat2.z)<abs(u_xlat2.x);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat0.zw : u_xlat1.zw;
    u_xlatb17 = 0.75<abs(u_xlat2.y);
    u_xlat1.xy = (bool(u_xlatb17)) ? u_xlat1.xy : u_xlat11.xy;
    u_xlat3.xyz = dFdx(u_xlat0.xwz);
    u_xlat0.xzw = dFdy(u_xlat0.xwz);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat3.zy : u_xlat3.xy;
    u_xlat11.xy = (bool(u_xlatb17)) ? u_xlat3.xz : u_xlat11.xy;
    u_xlat5.xy = (bool(u_xlatb5)) ? u_xlat0.wz : u_xlat0.xz;
    u_xlat0.xy = (bool(u_xlatb17)) ? u_xlat0.xw : u_xlat5.xy;
    u_xlat16_0.xyz = textureGrad(_MainTex, u_xlat1.xy, vec4(u_xlat11.xyxx).xy, vec4(u_xlat0.xyxx).xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_0.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat1.xy = vs_TEXCOORD1.xz / _Sizes.yy;
    u_xlat16_1.xyz = texture(_MossTex, u_xlat1.xy).xyz;
    u_xlat16_9 = dot(u_xlat16_1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat15 = (-u_xlat16_4.x) + u_xlat16_9;
    u_xlat16 = vs_TEXCOORD1.z + vs_TEXCOORD1.x;
    u_xlat3.xy = vec2(u_xlat16) * vec2(0.230000004, 0.129999995);
    u_xlat13.xy = vs_TEXCOORD1.yy * vec2(0.272000015, 0.463999987);
    u_xlat16 = sin(u_xlat13.x);
    u_xlat16 = u_xlat16 * 1.60000002 + u_xlat3.x;
    u_xlat17 = sin(u_xlat3.y);
    u_xlat17 = u_xlat17 * 1.89999998 + u_xlat13.y;
    u_xlat17 = sin(u_xlat17);
    u_xlat16 = sin(u_xlat16);
    u_xlat16 = u_xlat16 * 0.100000001;
    u_xlat3.xy = vec2(u_xlat16) * vec2(u_xlat17) + vec2(0.219999999, -1.86264515e-09);
    u_xlat16 = u_xlat3.y * 1.20000005 + u_xlat2.y;
    u_xlat16_4.x = u_xlat3.x + 0.0299999993;
    u_xlat17 = u_xlat16_4.x * 2.0999999 + 0.449999988;
    u_xlat15 = u_xlat15 * 0.800000012 + u_xlat16;
    u_xlat15 = u_xlat15 + -0.550000012;
    u_xlat15 = u_xlat15 * 4.0;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat16 = u_xlat15 * -2.0 + 3.0;
    u_xlat15 = u_xlat15 * u_xlat15;
    u_xlat15 = u_xlat15 * u_xlat16;
    u_xlat15 = u_xlat15 * _Moss;
    u_xlat3.xyz = u_xlat16_0.xyz * vec3(u_xlat17);
    u_xlat0.xyz = (-u_xlat16_0.xyz) * vec3(u_xlat17) + u_xlat16_1.xyz;
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + u_xlat3.xyz;
    u_xlat0.xyz = u_xlat0.xyz * _Color.xyz;
    u_xlat16_4.xyz = u_xlat0.xyz * vs_COLOR0.xxx;
    u_xlat0 = u_xlat2.yyyy * vs_TEXCOORD7;
    u_xlat0 = vs_TEXCOORD6 * u_xlat2.xxxx + u_xlat0;
    u_xlat0 = vs_TEXCOORD8 * u_xlat2.zzzz + u_xlat0;
    u_xlat1.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat1.xyz = u_xlat1.xxx * _LightColor0.xyz;
    u_xlat2 = vs_TEXCOORD7 * vs_TEXCOORD7;
    u_xlat2 = vs_TEXCOORD6 * vs_TEXCOORD6 + u_xlat2;
    u_xlat2 = vs_TEXCOORD8 * vs_TEXCOORD8 + u_xlat2;
    u_xlat2 = max(u_xlat2, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat3 = inversesqrt(u_xlat2);
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat0 = max(u_xlat0, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat0 = u_xlat0 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat3 = (-u_xlat2) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat3 = max(u_xlat3, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat3 = u_xlat3 * u_xlat3;
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat3 = u_xlat2 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat2.xy = min(u_xlat2.yw, u_xlat2.xz);
    u_xlat16 = min(u_xlat2.y, u_xlat2.x);
    u_xlatb16 = u_xlat16<1.0;
    u_xlat0 = u_xlat0 / u_xlat3;
    u_xlat2.xyz = u_xlat0.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat0.xxx + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[2].xyz * u_xlat0.zzz + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[3].xyz * u_xlat0.www + u_xlat0.xyz;
    u_xlat0.xyz = bool(u_xlatb16) ? u_xlat0.xyz : vec3(0.0, 0.0, 0.0);
    vec3 txVec0 = vec3(vs_TEXCOORD5.xy,vs_TEXCOORD5.z);
    u_xlat15 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat16 = (-_LightShadowData.x) + 1.0;
    u_xlat15 = u_xlat15 * u_xlat16 + _LightShadowData.x;
    u_xlat1.xyz = vec3(u_xlat15) * u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz * vs_TEXCOORD3.www + vs_TEXCOORD3.xyz;
    u_xlat0.xyz = u_xlat0.xyz + u_xlat1.xyz;
    u_xlat0.xyz = u_xlat16_4.xyz * u_xlat0.xyz + (-unity_FogColor.xyz);
    u_xlat15 = vs_TEXCOORD4;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + unity_FogColor.xyz;
    SV_Target0.xyz = u_xlat0.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "SHADOWS_SCREEN" "VERTEXLIGHT_ON" }
"// 9658 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" "VERTEXLIGHT_ON" }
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
uniform 	vec4 unity_4LightPosX0;
uniform 	vec4 unity_4LightPosY0;
uniform 	vec4 unity_4LightPosZ0;
uniform 	mediump vec4 unity_4LightAtten0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 unity_FogParams;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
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
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD4;
out highp vec3 vs_TEXCOORD1;
out highp vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD5;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out mediump vec4 vs_COLOR0;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
int u_xlati0;
vec4 u_xlat1;
vec4 u_xlat2;
mediump vec4 u_xlat16_2;
mediump vec4 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec2 u_xlat6;
vec3 u_xlat7;
vec3 u_xlat8;
vec2 u_xlat12;
float u_xlat15;
vec2 u_xlat19;
float u_xlat22;
void main()
{
    u_xlati0 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat7.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat7.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat7.xyz;
    u_xlat7.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat7.xyz;
    u_xlat7.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat7.xyz;
    u_xlat1 = u_xlat7.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati0 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati0] * u_xlat7.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati0 + 2)] * u_xlat7.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati0 + 3)];
    gl_Position = u_xlat1;
    u_xlat0.x = u_xlat1.z * unity_FogParams.x;
    u_xlat0.x = u_xlat0.x * (-u_xlat0.x);
    vs_TEXCOORD4 = exp2(u_xlat0.x);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat7.xyz;
    u_xlat1.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat1.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat1.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat0.x = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat0.x = inversesqrt(u_xlat0.x);
    u_xlat1.xyz = u_xlat0.xxx * u_xlat1.xyz;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
    u_xlat16_2.x = u_xlat1.y * u_xlat1.y;
    u_xlat16_2.x = u_xlat1.x * u_xlat1.x + (-u_xlat16_2.x);
    u_xlat16_3 = u_xlat1.yzzx * u_xlat1.xyzz;
    u_xlat16_4.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_4.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_4.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_2.xyz = unity_SHC.xyz * u_xlat16_2.xxx + u_xlat16_4.xyz;
    u_xlat1.w = 1.0;
    u_xlat16_3.x = dot(unity_SHAr, u_xlat1);
    u_xlat16_3.y = dot(unity_SHAg, u_xlat1);
    u_xlat16_3.z = dot(unity_SHAb, u_xlat1);
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat0.x = abs(u_xlat1.y) * 1.5 + 0.200000003;
    u_xlat8.xz = u_xlat7.xz + (-_DimRoomA.xz);
    u_xlat5.x = dot(u_xlat1.xz, u_xlat8.xz);
    u_xlat8.x = dot(u_xlat8.xz, u_xlat8.xz);
    u_xlat8.x = sqrt(u_xlat8.x);
    u_xlat22 = max(u_xlat8.x, 0.00100000005);
    u_xlat8.x = u_xlat8.x / _DimRoomA.w;
    u_xlat12.xy = u_xlat8.xx + vec2(-0.600000024, -0.949999988);
    u_xlat12.xy = u_xlat12.xy * vec2(5.00000048, 6.66666508);
    u_xlat12.xy = clamp(u_xlat12.xy, 0.0, 1.0);
    u_xlat8.x = u_xlat5.x / u_xlat22;
    u_xlat8.x = (-u_xlat8.x) * 2.0 + u_xlat0.x;
    u_xlat8.x = clamp(u_xlat8.x, 0.0, 1.0);
    u_xlat5.xw = u_xlat12.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat12.xy = u_xlat12.xy * u_xlat12.xy;
    u_xlat5.xy = (-u_xlat5.xw) * u_xlat12.xy + vec2(1.0, 1.0);
    u_xlat8.x = u_xlat8.x * u_xlat5.y;
    u_xlat8.x = max(u_xlat8.x, u_xlat5.x);
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat19.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat7.yy + (-u_xlat5.xy);
    u_xlat19.xy = vec2(1.0, 1.0) / u_xlat19.xy;
    u_xlat5.xy = u_xlat19.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat19.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat19.xy;
    u_xlat19.xy = u_xlat7.yy + (-_DimHeights.yw);
    u_xlat19.xy = u_xlat19.xy * vec2(2.5, 2.5);
    u_xlat19.xy = clamp(u_xlat19.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat19.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat19.xy = u_xlat19.xy * u_xlat19.xy;
    u_xlat19.xy = (-u_xlat6.xy) * u_xlat19.xy + vec2(1.0, 1.0);
    u_xlat5.xy = u_xlat19.xy * u_xlat5.xy;
    u_xlat8.x = u_xlat8.x * u_xlat5.x;
    u_xlat5.xz = u_xlat7.xz + (-_DimRoomB.xz);
    u_xlat1.x = dot(u_xlat1.xz, u_xlat5.xz);
    u_xlat15 = dot(u_xlat5.xz, u_xlat5.xz);
    u_xlat15 = sqrt(u_xlat15);
    u_xlat22 = max(u_xlat15, 0.00100000005);
    u_xlat15 = u_xlat15 / _DimRoomB.w;
    u_xlat5.xz = vec2(u_xlat15) + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat1.x = u_xlat1.x / u_xlat22;
    u_xlat0.x = (-u_xlat1.x) * 2.0 + u_xlat0.x;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat1.xz = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xz = u_xlat5.xz * u_xlat5.xz;
    u_xlat1.xz = (-u_xlat1.xz) * u_xlat5.xz + vec2(1.0, 1.0);
    u_xlat0.x = u_xlat0.x * u_xlat1.z;
    u_xlat0.x = max(u_xlat0.x, u_xlat1.x);
    u_xlat0.x = u_xlat5.y * u_xlat0.x;
    u_xlat0.x = max(u_xlat0.x, u_xlat8.x);
    u_xlat0.x = (-_DimLevel) * u_xlat0.x + 1.0;
    vs_TEXCOORD3.xyz = u_xlat0.xxx * u_xlat16_2.xyz;
    vs_TEXCOORD3.w = u_xlat0.x;
    u_xlat1 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat1;
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat2 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat1.zzzz + u_xlat2;
    vs_TEXCOORD5 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat1.wwww + u_xlat2;
    u_xlat1 = (-u_xlat7.xxxx) + unity_4LightPosX0;
    u_xlat16_2 = unity_4LightAtten0 * vec4(0.0399999991, 0.0399999991, 0.0399999991, 0.0399999991);
    u_xlat16_2 = sqrt(u_xlat16_2);
    vs_TEXCOORD6 = u_xlat1 * u_xlat16_2;
    u_xlat1 = (-u_xlat7.yyyy) + unity_4LightPosY0;
    u_xlat0 = (-u_xlat7.zzzz) + unity_4LightPosZ0;
    vs_TEXCOORD8 = u_xlat16_2 * u_xlat0;
    vs_TEXCOORD7 = u_xlat16_2 * u_xlat1;
    vs_COLOR0 = in_COLOR0;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 unity_FogColor;
uniform 	mediump vec4 _LightColor0;
uniform 	mediump vec4 _Color;
uniform 	vec4 _Sizes;
uniform 	float _Moss;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _MossTex;
UNITY_LOCATION(2) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(3) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  float vs_TEXCOORD4;
in highp  vec3 vs_TEXCOORD1;
in highp  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD5;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in mediump  vec4 vs_COLOR0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec4 u_xlat1;
mediump vec3 u_xlat16_1;
vec4 u_xlat2;
vec4 u_xlat3;
mediump vec3 u_xlat16_4;
vec2 u_xlat5;
bool u_xlatb5;
mediump float u_xlat16_9;
vec2 u_xlat11;
vec2 u_xlat13;
float u_xlat15;
float u_xlat16;
bool u_xlatb16;
float u_xlat17;
bool u_xlatb17;
void main()
{
    u_xlat0.xyz = vs_TEXCOORD1.xyz / _Sizes.xxx;
    u_xlat1.x = dot(u_xlat0.xz, vec2(0.709999979, 0.529999971));
    u_xlat1.x = sin(u_xlat1.x);
    u_xlat0.w = u_xlat1.x * 0.349999994 + u_xlat0.y;
    u_xlat1 = u_xlat0.xzxw + vec4(0.370000005, 0.370000005, 0.610000014, 0.610000014);
    u_xlat5.x = dot(vs_TEXCOORD2.xyz, vs_TEXCOORD2.xyz);
    u_xlat5.x = inversesqrt(u_xlat5.x);
    u_xlat2.xyz = u_xlat5.xxx * vs_TEXCOORD2.xyz;
    u_xlatb5 = abs(u_xlat2.z)<abs(u_xlat2.x);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat0.zw : u_xlat1.zw;
    u_xlatb17 = 0.75<abs(u_xlat2.y);
    u_xlat1.xy = (bool(u_xlatb17)) ? u_xlat1.xy : u_xlat11.xy;
    u_xlat3.xyz = dFdx(u_xlat0.xwz);
    u_xlat0.xzw = dFdy(u_xlat0.xwz);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat3.zy : u_xlat3.xy;
    u_xlat11.xy = (bool(u_xlatb17)) ? u_xlat3.xz : u_xlat11.xy;
    u_xlat5.xy = (bool(u_xlatb5)) ? u_xlat0.wz : u_xlat0.xz;
    u_xlat0.xy = (bool(u_xlatb17)) ? u_xlat0.xw : u_xlat5.xy;
    u_xlat16_0.xyz = textureGrad(_MainTex, u_xlat1.xy, vec4(u_xlat11.xyxx).xy, vec4(u_xlat0.xyxx).xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_0.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat1.xy = vs_TEXCOORD1.xz / _Sizes.yy;
    u_xlat16_1.xyz = texture(_MossTex, u_xlat1.xy).xyz;
    u_xlat16_9 = dot(u_xlat16_1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat15 = (-u_xlat16_4.x) + u_xlat16_9;
    u_xlat16 = vs_TEXCOORD1.z + vs_TEXCOORD1.x;
    u_xlat3.xy = vec2(u_xlat16) * vec2(0.230000004, 0.129999995);
    u_xlat13.xy = vs_TEXCOORD1.yy * vec2(0.272000015, 0.463999987);
    u_xlat16 = sin(u_xlat13.x);
    u_xlat16 = u_xlat16 * 1.60000002 + u_xlat3.x;
    u_xlat17 = sin(u_xlat3.y);
    u_xlat17 = u_xlat17 * 1.89999998 + u_xlat13.y;
    u_xlat17 = sin(u_xlat17);
    u_xlat16 = sin(u_xlat16);
    u_xlat16 = u_xlat16 * 0.100000001;
    u_xlat3.xy = vec2(u_xlat16) * vec2(u_xlat17) + vec2(0.219999999, -1.86264515e-09);
    u_xlat16 = u_xlat3.y * 1.20000005 + u_xlat2.y;
    u_xlat16_4.x = u_xlat3.x + 0.0299999993;
    u_xlat17 = u_xlat16_4.x * 2.0999999 + 0.449999988;
    u_xlat15 = u_xlat15 * 0.800000012 + u_xlat16;
    u_xlat15 = u_xlat15 + -0.550000012;
    u_xlat15 = u_xlat15 * 4.0;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat16 = u_xlat15 * -2.0 + 3.0;
    u_xlat15 = u_xlat15 * u_xlat15;
    u_xlat15 = u_xlat15 * u_xlat16;
    u_xlat15 = u_xlat15 * _Moss;
    u_xlat3.xyz = u_xlat16_0.xyz * vec3(u_xlat17);
    u_xlat0.xyz = (-u_xlat16_0.xyz) * vec3(u_xlat17) + u_xlat16_1.xyz;
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + u_xlat3.xyz;
    u_xlat0.xyz = u_xlat0.xyz * _Color.xyz;
    u_xlat16_4.xyz = u_xlat0.xyz * vs_COLOR0.xxx;
    u_xlat0 = u_xlat2.yyyy * vs_TEXCOORD7;
    u_xlat0 = vs_TEXCOORD6 * u_xlat2.xxxx + u_xlat0;
    u_xlat0 = vs_TEXCOORD8 * u_xlat2.zzzz + u_xlat0;
    u_xlat1.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat1.xyz = u_xlat1.xxx * _LightColor0.xyz;
    u_xlat2 = vs_TEXCOORD7 * vs_TEXCOORD7;
    u_xlat2 = vs_TEXCOORD6 * vs_TEXCOORD6 + u_xlat2;
    u_xlat2 = vs_TEXCOORD8 * vs_TEXCOORD8 + u_xlat2;
    u_xlat2 = max(u_xlat2, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat3 = inversesqrt(u_xlat2);
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat0 = max(u_xlat0, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat0 = u_xlat0 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat3 = (-u_xlat2) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat3 = max(u_xlat3, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat3 = u_xlat3 * u_xlat3;
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat3 = u_xlat2 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat2.xy = min(u_xlat2.yw, u_xlat2.xz);
    u_xlat16 = min(u_xlat2.y, u_xlat2.x);
    u_xlatb16 = u_xlat16<1.0;
    u_xlat0 = u_xlat0 / u_xlat3;
    u_xlat2.xyz = u_xlat0.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat0.xxx + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[2].xyz * u_xlat0.zzz + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[3].xyz * u_xlat0.www + u_xlat0.xyz;
    u_xlat0.xyz = bool(u_xlatb16) ? u_xlat0.xyz : vec3(0.0, 0.0, 0.0);
    vec3 txVec0 = vec3(vs_TEXCOORD5.xy,vs_TEXCOORD5.z);
    u_xlat15 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat16 = (-_LightShadowData.x) + 1.0;
    u_xlat15 = u_xlat15 * u_xlat16 + _LightShadowData.x;
    u_xlat1.xyz = vec3(u_xlat15) * u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz * vs_TEXCOORD3.www + vs_TEXCOORD3.xyz;
    u_xlat0.xyz = u_xlat0.xyz + u_xlat1.xyz;
    u_xlat0.xyz = u_xlat16_4.xyz * u_xlat0.xyz + (-unity_FogColor.xyz);
    u_xlat15 = vs_TEXCOORD4;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + unity_FogColor.xyz;
    SV_Target0.xyz = u_xlat0.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" "VERTEXLIGHT_ON" }
"// 10073 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "LIGHTPROBE_SH" "SHADOWS_SCREEN" "VERTEXLIGHT_ON" }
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
uniform 	vec4 unity_4LightPosX0;
uniform 	vec4 unity_4LightPosY0;
uniform 	vec4 unity_4LightPosZ0;
uniform 	mediump vec4 unity_4LightAtten0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 unity_FogParams;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD4;
out highp vec3 vs_TEXCOORD1;
out highp vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD5;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out mediump vec4 vs_COLOR0;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
mediump vec4 u_xlat16_2;
mediump vec4 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec2 u_xlat6;
vec3 u_xlat8;
vec2 u_xlat12;
float u_xlat15;
vec2 u_xlat19;
float u_xlat21;
float u_xlat22;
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
    u_xlat21 = u_xlat1.z * unity_FogParams.x;
    u_xlat21 = u_xlat21 * (-u_xlat21);
    vs_TEXCOORD4 = exp2(u_xlat21);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat0.xyz;
    u_xlat1.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat1.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat1.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat21 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat21 = inversesqrt(u_xlat21);
    u_xlat1.xyz = vec3(u_xlat21) * u_xlat1.xyz;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
    u_xlat16_2.x = u_xlat1.y * u_xlat1.y;
    u_xlat16_2.x = u_xlat1.x * u_xlat1.x + (-u_xlat16_2.x);
    u_xlat16_3 = u_xlat1.yzzx * u_xlat1.xyzz;
    u_xlat16_4.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_4.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_4.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_2.xyz = unity_SHC.xyz * u_xlat16_2.xxx + u_xlat16_4.xyz;
    u_xlat1.w = 1.0;
    u_xlat16_3.x = dot(unity_SHAr, u_xlat1);
    u_xlat16_3.y = dot(unity_SHAg, u_xlat1);
    u_xlat16_3.z = dot(unity_SHAb, u_xlat1);
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat21 = abs(u_xlat1.y) * 1.5 + 0.200000003;
    u_xlat8.xz = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat5.x = dot(u_xlat1.xz, u_xlat8.xz);
    u_xlat8.x = dot(u_xlat8.xz, u_xlat8.xz);
    u_xlat8.x = sqrt(u_xlat8.x);
    u_xlat22 = max(u_xlat8.x, 0.00100000005);
    u_xlat8.x = u_xlat8.x / _DimRoomA.w;
    u_xlat12.xy = u_xlat8.xx + vec2(-0.600000024, -0.949999988);
    u_xlat12.xy = u_xlat12.xy * vec2(5.00000048, 6.66666508);
    u_xlat12.xy = clamp(u_xlat12.xy, 0.0, 1.0);
    u_xlat8.x = u_xlat5.x / u_xlat22;
    u_xlat8.x = (-u_xlat8.x) * 2.0 + u_xlat21;
    u_xlat8.x = clamp(u_xlat8.x, 0.0, 1.0);
    u_xlat5.xw = u_xlat12.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat12.xy = u_xlat12.xy * u_xlat12.xy;
    u_xlat5.xy = (-u_xlat5.xw) * u_xlat12.xy + vec2(1.0, 1.0);
    u_xlat8.x = u_xlat8.x * u_xlat5.y;
    u_xlat8.x = max(u_xlat8.x, u_xlat5.x);
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat19.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat19.xy = vec2(1.0, 1.0) / u_xlat19.xy;
    u_xlat5.xy = u_xlat19.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat19.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat19.xy;
    u_xlat19.xy = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat19.xy = u_xlat19.xy * vec2(2.5, 2.5);
    u_xlat19.xy = clamp(u_xlat19.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat19.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat19.xy = u_xlat19.xy * u_xlat19.xy;
    u_xlat19.xy = (-u_xlat6.xy) * u_xlat19.xy + vec2(1.0, 1.0);
    u_xlat5.xy = u_xlat19.xy * u_xlat5.xy;
    u_xlat8.x = u_xlat8.x * u_xlat5.x;
    u_xlat5.xz = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat1.x = dot(u_xlat1.xz, u_xlat5.xz);
    u_xlat15 = dot(u_xlat5.xz, u_xlat5.xz);
    u_xlat15 = sqrt(u_xlat15);
    u_xlat22 = max(u_xlat15, 0.00100000005);
    u_xlat15 = u_xlat15 / _DimRoomB.w;
    u_xlat5.xz = vec2(u_xlat15) + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat1.x = u_xlat1.x / u_xlat22;
    u_xlat21 = (-u_xlat1.x) * 2.0 + u_xlat21;
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat1.xz = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xz = u_xlat5.xz * u_xlat5.xz;
    u_xlat1.xz = (-u_xlat1.xz) * u_xlat5.xz + vec2(1.0, 1.0);
    u_xlat21 = u_xlat21 * u_xlat1.z;
    u_xlat21 = max(u_xlat21, u_xlat1.x);
    u_xlat21 = u_xlat5.y * u_xlat21;
    u_xlat21 = max(u_xlat21, u_xlat8.x);
    u_xlat21 = (-_DimLevel) * u_xlat21 + 1.0;
    vs_TEXCOORD3.xyz = vec3(u_xlat21) * u_xlat16_2.xyz;
    vs_TEXCOORD3.w = u_xlat21;
    u_xlat1 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat1;
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat2 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat1.zzzz + u_xlat2;
    vs_TEXCOORD5 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat1.wwww + u_xlat2;
    u_xlat1 = (-u_xlat0.xxxx) + unity_4LightPosX0;
    u_xlat16_2 = unity_4LightAtten0 * vec4(0.0399999991, 0.0399999991, 0.0399999991, 0.0399999991);
    u_xlat16_2 = sqrt(u_xlat16_2);
    vs_TEXCOORD6 = u_xlat1 * u_xlat16_2;
    u_xlat1 = (-u_xlat0.yyyy) + unity_4LightPosY0;
    u_xlat0 = (-u_xlat0.zzzz) + unity_4LightPosZ0;
    vs_TEXCOORD8 = u_xlat16_2 * u_xlat0;
    vs_TEXCOORD7 = u_xlat16_2 * u_xlat1;
    vs_COLOR0 = in_COLOR0;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 unity_FogColor;
uniform 	mediump vec4 _LightColor0;
uniform 	mediump vec4 _Color;
uniform 	vec4 _Sizes;
uniform 	float _Moss;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _MossTex;
UNITY_LOCATION(2) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(3) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  float vs_TEXCOORD4;
in highp  vec3 vs_TEXCOORD1;
in highp  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD5;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in mediump  vec4 vs_COLOR0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec4 u_xlat1;
mediump vec3 u_xlat16_1;
vec4 u_xlat2;
vec4 u_xlat3;
mediump vec3 u_xlat16_4;
vec2 u_xlat5;
bool u_xlatb5;
mediump float u_xlat16_9;
vec2 u_xlat11;
vec2 u_xlat13;
float u_xlat15;
float u_xlat16;
bool u_xlatb16;
float u_xlat17;
bool u_xlatb17;
void main()
{
    u_xlat0.xyz = vs_TEXCOORD1.xyz / _Sizes.xxx;
    u_xlat1.x = dot(u_xlat0.xz, vec2(0.709999979, 0.529999971));
    u_xlat1.x = sin(u_xlat1.x);
    u_xlat0.w = u_xlat1.x * 0.349999994 + u_xlat0.y;
    u_xlat1 = u_xlat0.xzxw + vec4(0.370000005, 0.370000005, 0.610000014, 0.610000014);
    u_xlat5.x = dot(vs_TEXCOORD2.xyz, vs_TEXCOORD2.xyz);
    u_xlat5.x = inversesqrt(u_xlat5.x);
    u_xlat2.xyz = u_xlat5.xxx * vs_TEXCOORD2.xyz;
    u_xlatb5 = abs(u_xlat2.z)<abs(u_xlat2.x);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat0.zw : u_xlat1.zw;
    u_xlatb17 = 0.75<abs(u_xlat2.y);
    u_xlat1.xy = (bool(u_xlatb17)) ? u_xlat1.xy : u_xlat11.xy;
    u_xlat3.xyz = dFdx(u_xlat0.xwz);
    u_xlat0.xzw = dFdy(u_xlat0.xwz);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat3.zy : u_xlat3.xy;
    u_xlat11.xy = (bool(u_xlatb17)) ? u_xlat3.xz : u_xlat11.xy;
    u_xlat5.xy = (bool(u_xlatb5)) ? u_xlat0.wz : u_xlat0.xz;
    u_xlat0.xy = (bool(u_xlatb17)) ? u_xlat0.xw : u_xlat5.xy;
    u_xlat16_0.xyz = textureGrad(_MainTex, u_xlat1.xy, vec4(u_xlat11.xyxx).xy, vec4(u_xlat0.xyxx).xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_0.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat1.xy = vs_TEXCOORD1.xz / _Sizes.yy;
    u_xlat16_1.xyz = texture(_MossTex, u_xlat1.xy).xyz;
    u_xlat16_9 = dot(u_xlat16_1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat15 = (-u_xlat16_4.x) + u_xlat16_9;
    u_xlat16 = vs_TEXCOORD1.z + vs_TEXCOORD1.x;
    u_xlat3.xy = vec2(u_xlat16) * vec2(0.230000004, 0.129999995);
    u_xlat13.xy = vs_TEXCOORD1.yy * vec2(0.272000015, 0.463999987);
    u_xlat16 = sin(u_xlat13.x);
    u_xlat16 = u_xlat16 * 1.60000002 + u_xlat3.x;
    u_xlat17 = sin(u_xlat3.y);
    u_xlat17 = u_xlat17 * 1.89999998 + u_xlat13.y;
    u_xlat17 = sin(u_xlat17);
    u_xlat16 = sin(u_xlat16);
    u_xlat16 = u_xlat16 * 0.100000001;
    u_xlat3.xy = vec2(u_xlat16) * vec2(u_xlat17) + vec2(0.219999999, -1.86264515e-09);
    u_xlat16 = u_xlat3.y * 1.20000005 + u_xlat2.y;
    u_xlat16_4.x = u_xlat3.x + 0.0299999993;
    u_xlat17 = u_xlat16_4.x * 2.0999999 + 0.449999988;
    u_xlat15 = u_xlat15 * 0.800000012 + u_xlat16;
    u_xlat15 = u_xlat15 + -0.550000012;
    u_xlat15 = u_xlat15 * 4.0;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat16 = u_xlat15 * -2.0 + 3.0;
    u_xlat15 = u_xlat15 * u_xlat15;
    u_xlat15 = u_xlat15 * u_xlat16;
    u_xlat15 = u_xlat15 * _Moss;
    u_xlat3.xyz = u_xlat16_0.xyz * vec3(u_xlat17);
    u_xlat0.xyz = (-u_xlat16_0.xyz) * vec3(u_xlat17) + u_xlat16_1.xyz;
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + u_xlat3.xyz;
    u_xlat0.xyz = u_xlat0.xyz * _Color.xyz;
    u_xlat16_4.xyz = u_xlat0.xyz * vs_COLOR0.xxx;
    u_xlat0 = u_xlat2.yyyy * vs_TEXCOORD7;
    u_xlat0 = vs_TEXCOORD6 * u_xlat2.xxxx + u_xlat0;
    u_xlat0 = vs_TEXCOORD8 * u_xlat2.zzzz + u_xlat0;
    u_xlat1.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat1.xyz = u_xlat1.xxx * _LightColor0.xyz;
    u_xlat2 = vs_TEXCOORD7 * vs_TEXCOORD7;
    u_xlat2 = vs_TEXCOORD6 * vs_TEXCOORD6 + u_xlat2;
    u_xlat2 = vs_TEXCOORD8 * vs_TEXCOORD8 + u_xlat2;
    u_xlat2 = max(u_xlat2, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat3 = inversesqrt(u_xlat2);
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat0 = max(u_xlat0, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat0 = u_xlat0 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat3 = (-u_xlat2) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat3 = max(u_xlat3, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat3 = u_xlat3 * u_xlat3;
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat3 = u_xlat2 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat2.xy = min(u_xlat2.yw, u_xlat2.xz);
    u_xlat16 = min(u_xlat2.y, u_xlat2.x);
    u_xlatb16 = u_xlat16<1.0;
    u_xlat0 = u_xlat0 / u_xlat3;
    u_xlat2.xyz = u_xlat0.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat0.xxx + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[2].xyz * u_xlat0.zzz + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[3].xyz * u_xlat0.www + u_xlat0.xyz;
    u_xlat0.xyz = bool(u_xlatb16) ? u_xlat0.xyz : vec3(0.0, 0.0, 0.0);
    vec3 txVec0 = vec3(vs_TEXCOORD5.xy,vs_TEXCOORD5.z);
    u_xlat15 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat16 = (-_LightShadowData.x) + 1.0;
    u_xlat15 = u_xlat15 * u_xlat16 + _LightShadowData.x;
    u_xlat1.xyz = vec3(u_xlat15) * u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz * vs_TEXCOORD3.www + vs_TEXCOORD3.xyz;
    u_xlat0.xyz = u_xlat0.xyz + u_xlat1.xyz;
    u_xlat0.xyz = u_xlat16_4.xyz * u_xlat0.xyz + (-unity_FogColor.xyz);
    u_xlat15 = vs_TEXCOORD4;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + unity_FogColor.xyz;
    SV_Target0.xyz = u_xlat0.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "LIGHTPROBE_SH" "SHADOWS_SCREEN" "VERTEXLIGHT_ON" }
"// 9658 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "LIGHTPROBE_SH" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" "VERTEXLIGHT_ON" }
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
uniform 	vec4 unity_4LightPosX0;
uniform 	vec4 unity_4LightPosY0;
uniform 	vec4 unity_4LightPosZ0;
uniform 	mediump vec4 unity_4LightAtten0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 unity_FogParams;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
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
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD4;
out highp vec3 vs_TEXCOORD1;
out highp vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD5;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out mediump vec4 vs_COLOR0;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
int u_xlati0;
vec4 u_xlat1;
vec4 u_xlat2;
mediump vec4 u_xlat16_2;
mediump vec4 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec2 u_xlat6;
vec3 u_xlat7;
vec3 u_xlat8;
vec2 u_xlat12;
float u_xlat15;
vec2 u_xlat19;
float u_xlat22;
void main()
{
    u_xlati0 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat7.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat7.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat7.xyz;
    u_xlat7.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat7.xyz;
    u_xlat7.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat7.xyz;
    u_xlat1 = u_xlat7.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati0 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati0] * u_xlat7.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati0 + 2)] * u_xlat7.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati0 + 3)];
    gl_Position = u_xlat1;
    u_xlat0.x = u_xlat1.z * unity_FogParams.x;
    u_xlat0.x = u_xlat0.x * (-u_xlat0.x);
    vs_TEXCOORD4 = exp2(u_xlat0.x);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat7.xyz;
    u_xlat1.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat1.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat1.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat0.x = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat0.x = inversesqrt(u_xlat0.x);
    u_xlat1.xyz = u_xlat0.xxx * u_xlat1.xyz;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
    u_xlat16_2.x = u_xlat1.y * u_xlat1.y;
    u_xlat16_2.x = u_xlat1.x * u_xlat1.x + (-u_xlat16_2.x);
    u_xlat16_3 = u_xlat1.yzzx * u_xlat1.xyzz;
    u_xlat16_4.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_4.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_4.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_2.xyz = unity_SHC.xyz * u_xlat16_2.xxx + u_xlat16_4.xyz;
    u_xlat1.w = 1.0;
    u_xlat16_3.x = dot(unity_SHAr, u_xlat1);
    u_xlat16_3.y = dot(unity_SHAg, u_xlat1);
    u_xlat16_3.z = dot(unity_SHAb, u_xlat1);
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat0.x = abs(u_xlat1.y) * 1.5 + 0.200000003;
    u_xlat8.xz = u_xlat7.xz + (-_DimRoomA.xz);
    u_xlat5.x = dot(u_xlat1.xz, u_xlat8.xz);
    u_xlat8.x = dot(u_xlat8.xz, u_xlat8.xz);
    u_xlat8.x = sqrt(u_xlat8.x);
    u_xlat22 = max(u_xlat8.x, 0.00100000005);
    u_xlat8.x = u_xlat8.x / _DimRoomA.w;
    u_xlat12.xy = u_xlat8.xx + vec2(-0.600000024, -0.949999988);
    u_xlat12.xy = u_xlat12.xy * vec2(5.00000048, 6.66666508);
    u_xlat12.xy = clamp(u_xlat12.xy, 0.0, 1.0);
    u_xlat8.x = u_xlat5.x / u_xlat22;
    u_xlat8.x = (-u_xlat8.x) * 2.0 + u_xlat0.x;
    u_xlat8.x = clamp(u_xlat8.x, 0.0, 1.0);
    u_xlat5.xw = u_xlat12.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat12.xy = u_xlat12.xy * u_xlat12.xy;
    u_xlat5.xy = (-u_xlat5.xw) * u_xlat12.xy + vec2(1.0, 1.0);
    u_xlat8.x = u_xlat8.x * u_xlat5.y;
    u_xlat8.x = max(u_xlat8.x, u_xlat5.x);
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat19.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat7.yy + (-u_xlat5.xy);
    u_xlat19.xy = vec2(1.0, 1.0) / u_xlat19.xy;
    u_xlat5.xy = u_xlat19.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat19.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat19.xy;
    u_xlat19.xy = u_xlat7.yy + (-_DimHeights.yw);
    u_xlat19.xy = u_xlat19.xy * vec2(2.5, 2.5);
    u_xlat19.xy = clamp(u_xlat19.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat19.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat19.xy = u_xlat19.xy * u_xlat19.xy;
    u_xlat19.xy = (-u_xlat6.xy) * u_xlat19.xy + vec2(1.0, 1.0);
    u_xlat5.xy = u_xlat19.xy * u_xlat5.xy;
    u_xlat8.x = u_xlat8.x * u_xlat5.x;
    u_xlat5.xz = u_xlat7.xz + (-_DimRoomB.xz);
    u_xlat1.x = dot(u_xlat1.xz, u_xlat5.xz);
    u_xlat15 = dot(u_xlat5.xz, u_xlat5.xz);
    u_xlat15 = sqrt(u_xlat15);
    u_xlat22 = max(u_xlat15, 0.00100000005);
    u_xlat15 = u_xlat15 / _DimRoomB.w;
    u_xlat5.xz = vec2(u_xlat15) + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat1.x = u_xlat1.x / u_xlat22;
    u_xlat0.x = (-u_xlat1.x) * 2.0 + u_xlat0.x;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat1.xz = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xz = u_xlat5.xz * u_xlat5.xz;
    u_xlat1.xz = (-u_xlat1.xz) * u_xlat5.xz + vec2(1.0, 1.0);
    u_xlat0.x = u_xlat0.x * u_xlat1.z;
    u_xlat0.x = max(u_xlat0.x, u_xlat1.x);
    u_xlat0.x = u_xlat5.y * u_xlat0.x;
    u_xlat0.x = max(u_xlat0.x, u_xlat8.x);
    u_xlat0.x = (-_DimLevel) * u_xlat0.x + 1.0;
    vs_TEXCOORD3.xyz = u_xlat0.xxx * u_xlat16_2.xyz;
    vs_TEXCOORD3.w = u_xlat0.x;
    u_xlat1 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat1;
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat2 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat1.zzzz + u_xlat2;
    vs_TEXCOORD5 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat1.wwww + u_xlat2;
    u_xlat1 = (-u_xlat7.xxxx) + unity_4LightPosX0;
    u_xlat16_2 = unity_4LightAtten0 * vec4(0.0399999991, 0.0399999991, 0.0399999991, 0.0399999991);
    u_xlat16_2 = sqrt(u_xlat16_2);
    vs_TEXCOORD6 = u_xlat1 * u_xlat16_2;
    u_xlat1 = (-u_xlat7.yyyy) + unity_4LightPosY0;
    u_xlat0 = (-u_xlat7.zzzz) + unity_4LightPosZ0;
    vs_TEXCOORD8 = u_xlat16_2 * u_xlat0;
    vs_TEXCOORD7 = u_xlat16_2 * u_xlat1;
    vs_COLOR0 = in_COLOR0;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 unity_FogColor;
uniform 	mediump vec4 _LightColor0;
uniform 	mediump vec4 _Color;
uniform 	vec4 _Sizes;
uniform 	float _Moss;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _MossTex;
UNITY_LOCATION(2) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(3) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  float vs_TEXCOORD4;
in highp  vec3 vs_TEXCOORD1;
in highp  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD5;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in mediump  vec4 vs_COLOR0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec4 u_xlat1;
mediump vec3 u_xlat16_1;
vec4 u_xlat2;
vec4 u_xlat3;
mediump vec3 u_xlat16_4;
vec2 u_xlat5;
bool u_xlatb5;
mediump float u_xlat16_9;
vec2 u_xlat11;
vec2 u_xlat13;
float u_xlat15;
float u_xlat16;
bool u_xlatb16;
float u_xlat17;
bool u_xlatb17;
void main()
{
    u_xlat0.xyz = vs_TEXCOORD1.xyz / _Sizes.xxx;
    u_xlat1.x = dot(u_xlat0.xz, vec2(0.709999979, 0.529999971));
    u_xlat1.x = sin(u_xlat1.x);
    u_xlat0.w = u_xlat1.x * 0.349999994 + u_xlat0.y;
    u_xlat1 = u_xlat0.xzxw + vec4(0.370000005, 0.370000005, 0.610000014, 0.610000014);
    u_xlat5.x = dot(vs_TEXCOORD2.xyz, vs_TEXCOORD2.xyz);
    u_xlat5.x = inversesqrt(u_xlat5.x);
    u_xlat2.xyz = u_xlat5.xxx * vs_TEXCOORD2.xyz;
    u_xlatb5 = abs(u_xlat2.z)<abs(u_xlat2.x);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat0.zw : u_xlat1.zw;
    u_xlatb17 = 0.75<abs(u_xlat2.y);
    u_xlat1.xy = (bool(u_xlatb17)) ? u_xlat1.xy : u_xlat11.xy;
    u_xlat3.xyz = dFdx(u_xlat0.xwz);
    u_xlat0.xzw = dFdy(u_xlat0.xwz);
    u_xlat11.xy = (bool(u_xlatb5)) ? u_xlat3.zy : u_xlat3.xy;
    u_xlat11.xy = (bool(u_xlatb17)) ? u_xlat3.xz : u_xlat11.xy;
    u_xlat5.xy = (bool(u_xlatb5)) ? u_xlat0.wz : u_xlat0.xz;
    u_xlat0.xy = (bool(u_xlatb17)) ? u_xlat0.xw : u_xlat5.xy;
    u_xlat16_0.xyz = textureGrad(_MainTex, u_xlat1.xy, vec4(u_xlat11.xyxx).xy, vec4(u_xlat0.xyxx).xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_0.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat1.xy = vs_TEXCOORD1.xz / _Sizes.yy;
    u_xlat16_1.xyz = texture(_MossTex, u_xlat1.xy).xyz;
    u_xlat16_9 = dot(u_xlat16_1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat15 = (-u_xlat16_4.x) + u_xlat16_9;
    u_xlat16 = vs_TEXCOORD1.z + vs_TEXCOORD1.x;
    u_xlat3.xy = vec2(u_xlat16) * vec2(0.230000004, 0.129999995);
    u_xlat13.xy = vs_TEXCOORD1.yy * vec2(0.272000015, 0.463999987);
    u_xlat16 = sin(u_xlat13.x);
    u_xlat16 = u_xlat16 * 1.60000002 + u_xlat3.x;
    u_xlat17 = sin(u_xlat3.y);
    u_xlat17 = u_xlat17 * 1.89999998 + u_xlat13.y;
    u_xlat17 = sin(u_xlat17);
    u_xlat16 = sin(u_xlat16);
    u_xlat16 = u_xlat16 * 0.100000001;
    u_xlat3.xy = vec2(u_xlat16) * vec2(u_xlat17) + vec2(0.219999999, -1.86264515e-09);
    u_xlat16 = u_xlat3.y * 1.20000005 + u_xlat2.y;
    u_xlat16_4.x = u_xlat3.x + 0.0299999993;
    u_xlat17 = u_xlat16_4.x * 2.0999999 + 0.449999988;
    u_xlat15 = u_xlat15 * 0.800000012 + u_xlat16;
    u_xlat15 = u_xlat15 + -0.550000012;
    u_xlat15 = u_xlat15 * 4.0;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat16 = u_xlat15 * -2.0 + 3.0;
    u_xlat15 = u_xlat15 * u_xlat15;
    u_xlat15 = u_xlat15 * u_xlat16;
    u_xlat15 = u_xlat15 * _Moss;
    u_xlat3.xyz = u_xlat16_0.xyz * vec3(u_xlat17);
    u_xlat0.xyz = (-u_xlat16_0.xyz) * vec3(u_xlat17) + u_xlat16_1.xyz;
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + u_xlat3.xyz;
    u_xlat0.xyz = u_xlat0.xyz * _Color.xyz;
    u_xlat16_4.xyz = u_xlat0.xyz * vs_COLOR0.xxx;
    u_xlat0 = u_xlat2.yyyy * vs_TEXCOORD7;
    u_xlat0 = vs_TEXCOORD6 * u_xlat2.xxxx + u_xlat0;
    u_xlat0 = vs_TEXCOORD8 * u_xlat2.zzzz + u_xlat0;
    u_xlat1.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat1.xyz = u_xlat1.xxx * _LightColor0.xyz;
    u_xlat2 = vs_TEXCOORD7 * vs_TEXCOORD7;
    u_xlat2 = vs_TEXCOORD6 * vs_TEXCOORD6 + u_xlat2;
    u_xlat2 = vs_TEXCOORD8 * vs_TEXCOORD8 + u_xlat2;
    u_xlat2 = max(u_xlat2, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat3 = inversesqrt(u_xlat2);
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat0 = max(u_xlat0, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat0 = u_xlat0 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat3 = (-u_xlat2) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat3 = max(u_xlat3, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat3 = u_xlat3 * u_xlat3;
    u_xlat0 = u_xlat0 * u_xlat3;
    u_xlat3 = u_xlat2 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat2.xy = min(u_xlat2.yw, u_xlat2.xz);
    u_xlat16 = min(u_xlat2.y, u_xlat2.x);
    u_xlatb16 = u_xlat16<1.0;
    u_xlat0 = u_xlat0 / u_xlat3;
    u_xlat2.xyz = u_xlat0.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat0.xxx + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[2].xyz * u_xlat0.zzz + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[3].xyz * u_xlat0.www + u_xlat0.xyz;
    u_xlat0.xyz = bool(u_xlatb16) ? u_xlat0.xyz : vec3(0.0, 0.0, 0.0);
    vec3 txVec0 = vec3(vs_TEXCOORD5.xy,vs_TEXCOORD5.z);
    u_xlat15 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat16 = (-_LightShadowData.x) + 1.0;
    u_xlat15 = u_xlat15 * u_xlat16 + _LightShadowData.x;
    u_xlat1.xyz = vec3(u_xlat15) * u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz * vs_TEXCOORD3.www + vs_TEXCOORD3.xyz;
    u_xlat0.xyz = u_xlat0.xyz + u_xlat1.xyz;
    u_xlat0.xyz = u_xlat16_4.xyz * u_xlat0.xyz + (-unity_FogColor.xyz);
    u_xlat15 = vs_TEXCOORD4;
    u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + unity_FogColor.xyz;
    SV_Target0.xyz = u_xlat0.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "LIGHTPROBE_SH" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" "VERTEXLIGHT_ON" }
"// 10073 bytes of SPIR-V for Vulkan, which is not text"
}
}
}
}
Fall back "VertexLit"
}