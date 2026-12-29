//////////////////////////////////////////
//
// NOTE: This is *not* a valid shader file
//
///////////////////////////////////////////
Shader "War/Trench Sky" {
Properties {

_MainTex ("Sky", 2D) = "gray" { }

_Color ("Tint", Color) = (1,1,1,1)

_Bright ("Brightness", Float) = 1.100000023841858

_Lift ("Horizon Height", Range(0, 0.3)) = 0.12999999523162842

_Haze ("Haze Height", Range(0.01, 0.5)) = 0.14000000059604645

_Turn ("Turn", Range(0, 1)) = 0.0

_StormTex ("Storm Sky", 2D) = "gray" { }

_StormTint ("Storm Tint", Color) = (0.2,0.24,0.34,1)

_Storm ("Storm", Range(0, 1)) = 0.0

_Flash ("Flash", Range(0, 1)) = 0.0

_FlashFrom ("Flash From", Vector) = (0,1,0,0)

}
SubShader {
 Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent-20" "RenderType" = "Background" }
 Pass {
  Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent-20" "RenderType" = "Background" }
 ZWrite Off
 Cull Off
  GpuProgramID 23322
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
out highp vec3 vs_TEXCOORD0;
vec4 u_xlat0;
vec3 u_xlat1;
void main()
{
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = u_xlat0 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_MatrixVP[1].xyw;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixVP[0].xyw * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_MatrixVP[2].xyw * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_MatrixVP[3].xyw * u_xlat0.www + u_xlat0.xyz;
    gl_Position.z = u_xlat0.z * 0.999998987;
    gl_Position.xyw = u_xlat0.xyz;
    vs_TEXCOORD0.xyz = in_POSITION0.xyz;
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
uniform 	mediump vec4 unity_FogColor;
uniform 	mediump vec4 _Color;
uniform 	mediump vec4 _StormTint;
uniform 	mediump float _Bright;
uniform 	mediump float _Lift;
uniform 	mediump float _Haze;
uniform 	mediump float _Turn;
uniform 	mediump float _Storm;
uniform 	mediump float _Flash;
uniform 	vec4 _FlashFrom;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _StormTex;
in highp  vec3 vs_TEXCOORD0;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
vec2 u_xlat1;
mediump vec3 u_xlat10_1;
mediump vec3 u_xlat16_2;
mediump vec3 u_xlat16_3;
vec3 u_xlat4;
vec3 u_xlat5;
mediump vec3 u_xlat16_6;
mediump vec3 u_xlat16_7;
float u_xlat8;
float u_xlat9;
bool u_xlatb9;
mediump vec3 u_xlat16_10;
mediump vec3 u_xlat16_14;
float u_xlat17;
bool u_xlatb17;
float u_xlat24;
bool u_xlatb24;
bool u_xlatb25;
void main()
{
    u_xlat0.x = dot(vs_TEXCOORD0.xyz, vs_TEXCOORD0.xyz);
    u_xlat0.x = inversesqrt(u_xlat0.x);
    u_xlat0.xyz = u_xlat0.xxx * vs_TEXCOORD0.xyz;
    u_xlat24 = max(u_xlat0.y, -1.0);
    u_xlat24 = min(u_xlat24, 1.0);
    u_xlat1.x = -abs(u_xlat24) + 1.0;
    u_xlat1.x = sqrt(u_xlat1.x);
    u_xlat9 = abs(u_xlat24) * -0.0187292993 + 0.0742610022;
    u_xlat9 = u_xlat9 * abs(u_xlat24) + -0.212114394;
    u_xlat9 = u_xlat9 * abs(u_xlat24) + 1.57072878;
    u_xlat17 = u_xlat1.x * u_xlat9;
    u_xlat17 = u_xlat17 * -2.0 + 3.14159274;
    u_xlatb24 = u_xlat24<(-u_xlat24);
    u_xlat24 = u_xlatb24 ? u_xlat17 : float(0.0);
    u_xlat24 = u_xlat9 * u_xlat1.x + u_xlat24;
    u_xlat24 = (-u_xlat24) + 1.57079637;
    u_xlat1.x = min(abs(u_xlat0.z), abs(u_xlat0.x));
    u_xlat9 = max(abs(u_xlat0.z), abs(u_xlat0.x));
    u_xlat9 = float(1.0) / u_xlat9;
    u_xlat1.x = u_xlat9 * u_xlat1.x;
    u_xlat9 = u_xlat1.x * u_xlat1.x;
    u_xlat17 = u_xlat9 * 0.0208350997 + -0.0851330012;
    u_xlat17 = u_xlat9 * u_xlat17 + 0.180141002;
    u_xlat17 = u_xlat9 * u_xlat17 + -0.330299497;
    u_xlat9 = u_xlat9 * u_xlat17 + 0.999866009;
    u_xlat17 = u_xlat9 * u_xlat1.x;
    u_xlatb25 = abs(u_xlat0.z)<abs(u_xlat0.x);
    u_xlat17 = u_xlat17 * -2.0 + 1.57079637;
    u_xlat17 = u_xlatb25 ? u_xlat17 : float(0.0);
    u_xlat1.x = u_xlat1.x * u_xlat9 + u_xlat17;
    u_xlatb9 = u_xlat0.z<(-u_xlat0.z);
    u_xlat9 = u_xlatb9 ? -3.14159274 : float(0.0);
    u_xlat1.x = u_xlat9 + u_xlat1.x;
    u_xlat9 = min(u_xlat0.z, u_xlat0.x);
    u_xlat17 = max(u_xlat0.z, u_xlat0.x);
    u_xlatb9 = u_xlat9<(-u_xlat9);
    u_xlatb17 = u_xlat17>=(-u_xlat17);
    u_xlatb9 = u_xlatb17 && u_xlatb9;
    u_xlat1.x = (u_xlatb9) ? (-u_xlat1.x) : u_xlat1.x;
    u_xlat1.x = u_xlat1.x * 0.159154937 + 0.5;
    u_xlat1.x = u_xlat1.x + _Turn;
    u_xlat16_2.x = _Lift * 0.5;
    u_xlat24 = u_xlat24 * 0.318309903 + (-u_xlat16_2.x);
    u_xlat1.y = u_xlat24 + 0.5;
    u_xlat1.y = clamp(u_xlat1.y, 0.0, 1.0);
    u_xlat16_3.xyz = textureLod(_MainTex, u_xlat1.xy, 0.0).xyz;
    u_xlat4.xyz = u_xlat16_3.xyz * vec3(_Bright);
    u_xlatb24 = 0.00100000005<_Storm;
    if(u_xlatb24){
        u_xlat10_1.xyz = textureLod(_StormTex, u_xlat1.xy, 0.0).xyz;
        u_xlat16_2.x = u_xlat10_1.y * 1.5 + -0.25;
        u_xlat16_2.x = clamp(u_xlat16_2.x, 0.0, 1.0);
        u_xlat24 = dot(_FlashFrom.xyz, _FlashFrom.xyz);
        u_xlat24 = inversesqrt(u_xlat24);
        u_xlat5.xyz = vec3(u_xlat24) * _FlashFrom.xyz;
        u_xlat0.x = dot(u_xlat0.xyz, u_xlat5.xyz);
        u_xlat0.x = u_xlat0.x * 0.5 + 0.5;
        u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
        u_xlat0.x = log2(u_xlat0.x);
        u_xlat0.x = u_xlat0.x * 7.0;
        u_xlat0.x = exp2(u_xlat0.x);
        u_xlat16_10.xyz = u_xlat10_1.xyz * _StormTint.xyz;
        u_xlat16_6.x = u_xlat16_2.x + 0.550000012;
        u_xlat16_2.x = u_xlat16_2.x * u_xlat16_2.x;
        u_xlat16_7.xy = vec2(vec2(vec2(_Flash, _Flash)));
        u_xlat16_7.z = 1.0;
        u_xlat16_14.xyz = u_xlat16_2.xxx * u_xlat16_7.xyz;
        u_xlat16_7.x = float(0.620000005);
        u_xlat16_7.y = float(0.720000029);
        u_xlat16_7.z = _Flash;
        u_xlat16_14.xyz = u_xlat16_14.xyz * u_xlat16_7.xyz;
        u_xlat16_2.x = u_xlat0.x * 1.5 + 0.119999997;
        u_xlat16_14.xyz = u_xlat16_2.xxx * u_xlat16_14.xyz;
        u_xlat16_2.xyz = u_xlat16_10.xyz * u_xlat16_6.xxx + u_xlat16_14.xyz;
        u_xlat16_2.xyz = (-u_xlat16_3.xyz) * vec3(_Bright) + u_xlat16_2.xyz;
        u_xlat16_2.xyz = vec3(_Storm) * u_xlat16_2.xyz + u_xlat4.xyz;
    } else {
        u_xlat16_2.xyz = u_xlat4.xyz;
    }
    u_xlat0.x = float(1.0) / _Haze;
    u_xlat0.x = u_xlat0.x * u_xlat0.y;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat8 = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = (-u_xlat8) * u_xlat0.x + 1.0;
    u_xlat16_6.xyz = (-u_xlat16_2.xyz) + unity_FogColor.xyz;
    SV_Target0.xyz = u_xlat0.xxx * u_xlat16_6.xyz + u_xlat16_2.xyz;
    SV_Target0.w = _Color.w;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
"// 4412 bytes of SPIR-V for Vulkan, which is not text"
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
out highp vec3 vs_TEXCOORD0;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
int u_xlati1;
vec3 u_xlat3;
void main()
{
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = u_xlat0 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlati1 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat3.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati1 + 1)].xyw;
    u_xlat3.xyz = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati1].xyw * u_xlat0.xxx + u_xlat3.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati1 + 2)].xyw * u_xlat0.zzz + u_xlat3.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati1 + 3)].xyw * u_xlat0.www + u_xlat0.xyz;
    gl_Position.z = u_xlat0.z * 0.999998987;
    gl_Position.xyw = u_xlat0.xyz;
    vs_TEXCOORD0.xyz = in_POSITION0.xyz;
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
uniform 	mediump vec4 unity_FogColor;
uniform 	mediump vec4 _Color;
uniform 	mediump vec4 _StormTint;
uniform 	mediump float _Bright;
uniform 	mediump float _Lift;
uniform 	mediump float _Haze;
uniform 	mediump float _Turn;
uniform 	mediump float _Storm;
uniform 	mediump float _Flash;
uniform 	vec4 _FlashFrom;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _StormTex;
in highp  vec3 vs_TEXCOORD0;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
vec2 u_xlat1;
mediump vec3 u_xlat10_1;
mediump vec3 u_xlat16_2;
mediump vec3 u_xlat16_3;
vec3 u_xlat4;
vec3 u_xlat5;
mediump vec3 u_xlat16_6;
mediump vec3 u_xlat16_7;
float u_xlat8;
float u_xlat9;
bool u_xlatb9;
mediump vec3 u_xlat16_10;
mediump vec3 u_xlat16_14;
float u_xlat17;
bool u_xlatb17;
float u_xlat24;
bool u_xlatb24;
bool u_xlatb25;
void main()
{
    u_xlat0.x = dot(vs_TEXCOORD0.xyz, vs_TEXCOORD0.xyz);
    u_xlat0.x = inversesqrt(u_xlat0.x);
    u_xlat0.xyz = u_xlat0.xxx * vs_TEXCOORD0.xyz;
    u_xlat24 = max(u_xlat0.y, -1.0);
    u_xlat24 = min(u_xlat24, 1.0);
    u_xlat1.x = -abs(u_xlat24) + 1.0;
    u_xlat1.x = sqrt(u_xlat1.x);
    u_xlat9 = abs(u_xlat24) * -0.0187292993 + 0.0742610022;
    u_xlat9 = u_xlat9 * abs(u_xlat24) + -0.212114394;
    u_xlat9 = u_xlat9 * abs(u_xlat24) + 1.57072878;
    u_xlat17 = u_xlat1.x * u_xlat9;
    u_xlat17 = u_xlat17 * -2.0 + 3.14159274;
    u_xlatb24 = u_xlat24<(-u_xlat24);
    u_xlat24 = u_xlatb24 ? u_xlat17 : float(0.0);
    u_xlat24 = u_xlat9 * u_xlat1.x + u_xlat24;
    u_xlat24 = (-u_xlat24) + 1.57079637;
    u_xlat1.x = min(abs(u_xlat0.z), abs(u_xlat0.x));
    u_xlat9 = max(abs(u_xlat0.z), abs(u_xlat0.x));
    u_xlat9 = float(1.0) / u_xlat9;
    u_xlat1.x = u_xlat9 * u_xlat1.x;
    u_xlat9 = u_xlat1.x * u_xlat1.x;
    u_xlat17 = u_xlat9 * 0.0208350997 + -0.0851330012;
    u_xlat17 = u_xlat9 * u_xlat17 + 0.180141002;
    u_xlat17 = u_xlat9 * u_xlat17 + -0.330299497;
    u_xlat9 = u_xlat9 * u_xlat17 + 0.999866009;
    u_xlat17 = u_xlat9 * u_xlat1.x;
    u_xlatb25 = abs(u_xlat0.z)<abs(u_xlat0.x);
    u_xlat17 = u_xlat17 * -2.0 + 1.57079637;
    u_xlat17 = u_xlatb25 ? u_xlat17 : float(0.0);
    u_xlat1.x = u_xlat1.x * u_xlat9 + u_xlat17;
    u_xlatb9 = u_xlat0.z<(-u_xlat0.z);
    u_xlat9 = u_xlatb9 ? -3.14159274 : float(0.0);
    u_xlat1.x = u_xlat9 + u_xlat1.x;
    u_xlat9 = min(u_xlat0.z, u_xlat0.x);
    u_xlat17 = max(u_xlat0.z, u_xlat0.x);
    u_xlatb9 = u_xlat9<(-u_xlat9);
    u_xlatb17 = u_xlat17>=(-u_xlat17);
    u_xlatb9 = u_xlatb17 && u_xlatb9;
    u_xlat1.x = (u_xlatb9) ? (-u_xlat1.x) : u_xlat1.x;
    u_xlat1.x = u_xlat1.x * 0.159154937 + 0.5;
    u_xlat1.x = u_xlat1.x + _Turn;
    u_xlat16_2.x = _Lift * 0.5;
    u_xlat24 = u_xlat24 * 0.318309903 + (-u_xlat16_2.x);
    u_xlat1.y = u_xlat24 + 0.5;
    u_xlat1.y = clamp(u_xlat1.y, 0.0, 1.0);
    u_xlat16_3.xyz = textureLod(_MainTex, u_xlat1.xy, 0.0).xyz;
    u_xlat4.xyz = u_xlat16_3.xyz * vec3(_Bright);
    u_xlatb24 = 0.00100000005<_Storm;
    if(u_xlatb24){
        u_xlat10_1.xyz = textureLod(_StormTex, u_xlat1.xy, 0.0).xyz;
        u_xlat16_2.x = u_xlat10_1.y * 1.5 + -0.25;
        u_xlat16_2.x = clamp(u_xlat16_2.x, 0.0, 1.0);
        u_xlat24 = dot(_FlashFrom.xyz, _FlashFrom.xyz);
        u_xlat24 = inversesqrt(u_xlat24);
        u_xlat5.xyz = vec3(u_xlat24) * _FlashFrom.xyz;
        u_xlat0.x = dot(u_xlat0.xyz, u_xlat5.xyz);
        u_xlat0.x = u_xlat0.x * 0.5 + 0.5;
        u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
        u_xlat0.x = log2(u_xlat0.x);
        u_xlat0.x = u_xlat0.x * 7.0;
        u_xlat0.x = exp2(u_xlat0.x);
        u_xlat16_10.xyz = u_xlat10_1.xyz * _StormTint.xyz;
        u_xlat16_6.x = u_xlat16_2.x + 0.550000012;
        u_xlat16_2.x = u_xlat16_2.x * u_xlat16_2.x;
        u_xlat16_7.xy = vec2(vec2(vec2(_Flash, _Flash)));
        u_xlat16_7.z = 1.0;
        u_xlat16_14.xyz = u_xlat16_2.xxx * u_xlat16_7.xyz;
        u_xlat16_7.x = float(0.620000005);
        u_xlat16_7.y = float(0.720000029);
        u_xlat16_7.z = _Flash;
        u_xlat16_14.xyz = u_xlat16_14.xyz * u_xlat16_7.xyz;
        u_xlat16_2.x = u_xlat0.x * 1.5 + 0.119999997;
        u_xlat16_14.xyz = u_xlat16_2.xxx * u_xlat16_14.xyz;
        u_xlat16_2.xyz = u_xlat16_10.xyz * u_xlat16_6.xxx + u_xlat16_14.xyz;
        u_xlat16_2.xyz = (-u_xlat16_3.xyz) * vec3(_Bright) + u_xlat16_2.xyz;
        u_xlat16_2.xyz = vec3(_Storm) * u_xlat16_2.xyz + u_xlat4.xyz;
    } else {
        u_xlat16_2.xyz = u_xlat4.xyz;
    }
    u_xlat0.x = float(1.0) / _Haze;
    u_xlat0.x = u_xlat0.x * u_xlat0.y;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat8 = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = (-u_xlat8) * u_xlat0.x + 1.0;
    u_xlat16_6.xyz = (-u_xlat16_2.xyz) + unity_FogColor.xyz;
    SV_Target0.xyz = u_xlat0.xxx * u_xlat16_6.xyz + u_xlat16_2.xyz;
    SV_Target0.w = _Color.w;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "STEREO_MULTIVIEW_ON" }
"// 4708 bytes of SPIR-V for Vulkan, which is not text"
}
}
}
}
}